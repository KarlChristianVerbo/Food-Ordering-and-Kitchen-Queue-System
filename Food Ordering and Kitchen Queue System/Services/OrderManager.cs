using System;
using System.Collections.Generic;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    public class OrderManager : IOrderManager
    {
        private const string UseVoidHint = " Use Void / Refund in Payments & Receipts instead.";

        private readonly IDatabase database;
        private readonly IOrderRepository orders;
        private readonly IOrderStatusChanger statusChanger;
        private readonly IOrderCalculator calculator;
        private readonly ISettingsManager settingsManager;
        private readonly IActivityLogger logger;

        public OrderManager(IDatabase database, IOrderRepository orders, IOrderStatusChanger statusChanger,
            IOrderCalculator calculator, ISettingsManager settingsManager, IActivityLogger logger)
        {
            this.database = database;
            this.orders = orders;
            this.statusChanger = statusChanger;
            this.calculator = calculator;
            this.settingsManager = settingsManager;
            this.logger = logger;
        }

        /// <summary>A new, empty order that uses the current tax and service charge.</summary>
        public Order StartOrder()
        {
            return new Order(settingsManager.GetSettings().CreatePricingRules());
        }

        public void CreateOrder(User user, Order order)
        {
            user.Demand(Permission.ManageOrders);
            if (order.IsSaved)
            {
                throw new BusinessRuleException("This order was already sent to the kitchen.");
            }
            Validate(order);

            try
            {
                database.InTransaction(session =>
                {
                    CheckNewItems(session, order);
                    order.Recalculate(calculator);
                    orders.Insert(session, user, order);
                    statusChanger.RecordNew(session, user, order);
                    logger.Log(session, user, ActivityType.Order, "Created order " + DescribeItems(order));
                });
            }
            catch
            {
                // Nothing was saved, so the cart must count as a new order again.
                order.OrderId = 0;
                order.OrderNumber = null;
                throw;
            }
        }

        /// <summary>Saves the changed items. Read the order again before changing it once more.</summary>
        public void UpdateOrder(User user, Order order)
        {
            user.Demand(Permission.ManageOrders);
            Validate(order);

            database.InTransaction(session =>
            {
                Order saved = FindForUpdate(session, order.OrderId);
                if (saved.UpdatedAt != order.UpdatedAt)
                {
                    throw new BusinessRuleException("Order " + order.OrderNumber
                        + " was changed on another screen. Please open it again from the Orders page.");
                }
                RequireEditable(saved);
                CheckNewItems(session, order);
                order.Recalculate(calculator);
                orders.Update(session, user, order);
                logger.Log(session, user, ActivityType.Order, "Changed order " + DescribeItems(order));
            });
        }

        public void CancelOrder(User user, int orderId, string reason)
        {
            user.Demand(Permission.ManageOrders);
            string remarks = InputValidator.RequireText(reason, "The reason", 300);

            database.InTransaction(session =>
            {
                Order order = FindForUpdate(session, orderId);
                RequireEditable(order);
                statusChanger.Change(session, user, order, OrderStatus.Cancelled, remarks);
            });
        }

        public void CompleteOrder(User user, int orderId)
        {
            user.Demand(Permission.CompleteOrders);
            database.InTransaction(session =>
            {
                Order order = FindForUpdate(session, orderId);
                statusChanger.Change(session, user, order, OrderStatus.ServedOrPickedUp,
                    order.Type == OrderType.DineIn ? "Served" : "Picked up");
            });
        }

        public void AssignTable(User user, int orderId, int tableId)
        {
            user.Demand(Permission.CompleteOrders);
            database.InTransaction(session =>
            {
                Order order = FindForUpdate(session, orderId);
                if (order.Type != OrderType.DineIn)
                {
                    throw new BusinessRuleException("Only dine-in orders have a table.");
                }
                if (!OrderWorkflow.IsActive(order.Status))
                {
                    throw new BusinessRuleException("Order " + order.OrderNumber + " is already " + order.Status.ToDisplay() + ".");
                }

                order.TableId = tableId;
                orders.Update(session, user, order);
                string tableNumber = session.Scalar<string>(
                    "SELECT TableNumber FROM Tables WHERE TableId = @TableId", new { TableId = tableId });
                logger.Log(session, user, ActivityType.Order,
                    "Assigned table " + tableNumber + " to order " + order.OrderNumber);
            });
        }

        public Order GetOrder(int orderId)
        {
            Order order = orders.Find(database, orderId, false);
            if (order == null)
            {
                throw new BusinessRuleException("The order was not found.");
            }
            return order;
        }

        /// <summary>Accepts the full order number (ORD-0012) or only the number (12).</summary>
        public Order FindByNumber(string orderNumber)
        {
            string text = InputValidator.RequireText(orderNumber, "The order number", 20);
            int orderId;
            Order order = int.TryParse(text.ToUpper().Replace("ORD-", string.Empty), out orderId)
                ? orders.Find(database, orderId, false)
                : null;
            if (order == null)
            {
                throw new BusinessRuleException("There is no order with the number '" + text + "'.");
            }
            return order;
        }

        public List<Order> GetOrders(OrderFilter filter)
        {
            return orders.Search(database, filter);
        }

        public List<OrderStatusHistory> GetStatusHistory(int orderId)
        {
            return database.Query(
                @"SELECT h.HistoryId, h.OrderId, h.Status, u.FullName, h.ChangedAt, h.Remarks
                  FROM OrderStatusHistory h
                  JOIN Users u ON u.UserId = h.ChangedByUserId
                  WHERE h.OrderId = @OrderId
                  ORDER BY h.HistoryId",
                row => new OrderStatusHistory
                {
                    HistoryId = row.Get<int>("HistoryId"),
                    OrderId = row.Get<int>("OrderId"),
                    Status = row.Get<OrderStatus>("Status"),
                    ChangedByName = row.Get<string>("FullName"),
                    ChangedAt = row.Get<DateTime>("ChangedAt"),
                    Remarks = row.Get<string>("Remarks")
                },
                new { OrderId = orderId });
        }

        public List<Table> GetTables()
        {
            return database.Query(
                @"SELECT t.TableId, t.TableNumber, t.Capacity,
                         CASE WHEN EXISTS (SELECT 1 FROM Orders o
                                                WHERE o.TableId = t.TableId AND o.OrderType = 'DineIn'
                                                  AND o.Status NOT IN ('ServedOrPickedUp', 'Cancelled'))
                                   THEN 1 ELSE 0 END AS IsOccupied
                  FROM Tables t
                  ORDER BY t.TableId",
                row => new Table
                {
                    TableId = row.Get<int>("TableId"),
                    TableNumber = row.Get<string>("TableNumber"),
                    Capacity = row.Get<int>("Capacity"),
                    IsOccupied = row.Get<bool>("IsOccupied")
                });
        }

        private Order FindForUpdate(IDbSession session, int orderId)
        {
            Order order = orders.Find(session, orderId, true);
            if (order == null)
            {
                throw new BusinessRuleException("The order was not found.");
            }
            return order;
        }

        private void RequireEditable(Order order)
        {
            if (order.IsPaid)
            {
                throw new BusinessRuleException("Order " + order.OrderNumber + " is already paid." + UseVoidHint);
            }
            if (!OrderWorkflow.IsActive(order.Status))
            {
                throw new BusinessRuleException("Order " + order.OrderNumber + " is already " + order.Status.ToDisplay() + ".");
            }
            if (!OrderWorkflow.CanEdit(order.Status, settingsManager.GetSettings().EditAllowedUntil))
            {
                throw new BusinessRuleException("Order " + order.OrderNumber + " is already " + order.Status.ToDisplay()
                    + " and can no longer be changed." + UseVoidHint);
            }
        }

        public void Validate(Order order)
        {
            order.CustomerName = InputValidator.LimitText(order.CustomerName, "The customer name", 100);

            if (!order.ActiveItems.Any())
            {
                throw new BusinessRuleException("Please add at least one item to the order.");
            }
            if (order.Type == OrderType.DineIn && order.TableId == null)
            {
                throw new BusinessRuleException("Please choose a table for the dine-in order.");
            }
            if (order.Type == OrderType.Pickup && order.CustomerName.Length == 0)
            {
                throw new BusinessRuleException("Please enter the pickup name.");
            }
            if (order.Type != OrderType.DineIn)
            {
                order.TableId = null;
            }

            int maxQuantity = settingsManager.GetSettings().MaxQuantityPerItem;
            foreach (OrderItem item in order.ActiveItems)
            {
                order.ChangeQuantity(item, item.Quantity, maxQuantity);
            }
        }

        /// <summary>The menu may have changed while the cashier was typing, so it is checked again before saving.</summary>
        private static void CheckNewItems(IDbSession session, Order order)
        {
            foreach (OrderItem item in order.ActiveItems.Where(item => item.OrderItemId == 0))
            {
                List<decimal> price = session.Query(
                    @"SELECT i.Price FROM MenuItems i
                      JOIN MenuCategories c ON c.CategoryId = i.CategoryId
                      WHERE i.MenuItemId = @MenuItemId AND i.IsDeleted = 0 AND i.IsAvailable = 1 AND c.IsActive = 1",
                    row => row.Get<decimal>("Price"), new { item.MenuItemId });
                if (price.Count == 0)
                {
                    throw new BusinessRuleException(item.ItemName + " is no longer available. Please remove it from the order.");
                }

                bool modifiersChanged = item.Modifiers.Any(modifier => session.Scalar<int>(
                    "SELECT COUNT(*) FROM Modifiers WHERE ModifierId = @ModifierId AND ExtraPrice = @ExtraPrice AND IsDeleted = 0",
                    new { modifier.ModifierId, modifier.ExtraPrice }) == 0);
                if (price[0] != item.UnitPrice || modifiersChanged)
                {
                    throw new BusinessRuleException("The price of " + item.ItemName
                        + " has changed. Please remove it and add it again.");
                }
            }
        }

        private static string DescribeItems(Order order)
        {
            return order.OrderNumber + ", total " + Money.Format(order.Totals.Total) + ": " + order.ItemSummary;
        }
    }
}
