using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.DBContext
{
    public class OrderRepository : IOrderRepository
    {
        private const string SelectColumns =
            @"SELECT o.OrderId, o.OrderNumber, o.OrderType, o.Status, o.TableId, t.TableNumber, o.CustomerName,
                     o.DiscountKind, o.DiscountRate, o.TaxRate, o.ServiceChargeRate, o.PricesIncludeTax,
                     o.Subtotal, o.Discount, o.ServiceCharge, o.Tax, o.Total, o.CreatedAt, o.UpdatedAt,
                     creator.FullName AS CreatedByName, editor.FullName AS UpdatedByName,
                     p.PaymentId, p.AmountPaid, p.AmountRefunded ";

        private const string Joins =
            @"LEFT JOIN Tables t ON t.TableId = o.TableId
              JOIN Users creator ON creator.UserId = o.CreatedByUserId
              LEFT JOIN Users editor ON editor.UserId = o.UpdatedByUserId
              LEFT JOIN OrderPayments p ON p.OrderId = o.OrderId ";

        /// <param name="session">The open transaction, or the database when only reading.</param>
        /// <param name="orderId">The order to read.</param>
        /// <param name="lockForUpdate">
        /// Makes other stations wait until the transaction ends, so two people cannot change
        /// the same order at the same time.
        /// </param>
        public Order Find(IDbSession session, int orderId, bool lockForUpdate)
        {
            if (lockForUpdate)
            {
                session.Scalar<int>("SELECT OrderId FROM Orders WHERE OrderId = @OrderId FOR UPDATE", new { OrderId = orderId });
            }

            List<Order> orders = session.Query(
                SelectColumns + "FROM Orders o " + Joins + "WHERE o.OrderId = @OrderId",
                MapOrder, new { OrderId = orderId });
            LoadItems(session, orders);
            return orders.FirstOrDefault();
        }

        /// <summary>Oldest orders first, the same order the kitchen works in.</summary>
        public List<Order> Search(IDbSession session, OrderFilter filter)
        {
            List<Order> orders = session.Query(
                SelectColumns + "FROM Orders o " + Joins +
                @"WHERE (@Status IS NULL OR o.Status = @Status)
                    AND (@Type IS NULL OR o.OrderType = @Type)
                    AND (@From IS NULL OR (o.CreatedAt >= @From AND o.CreatedAt < @To))
                    AND (@Search = '' OR LOCATE(@Search, o.OrderNumber) > 0 OR LOCATE(@Search, o.CustomerName) > 0)
                    AND (@ActiveOnly = 0 OR o.Status NOT IN ('ServedOrPickedUp', 'Cancelled'))
                    AND (@UnpaidOnly = 0 OR (p.PaymentId IS NULL AND o.Status <> 'Cancelled'))
                  ORDER BY o.OrderId",
                MapOrder,
                new
                {
                    filter.Status,
                    filter.Type,
                    From = filter.Date?.Date,
                    To = filter.Date?.Date.AddDays(1),
                    Search = (filter.Search ?? string.Empty).Trim(),
                    filter.ActiveOnly,
                    filter.UnpaidOnly
                });
            LoadItems(session, orders);
            return orders;
        }

        public void Insert(IDbSession session, User user, Order order)
        {
            order.CreatedAt = DateTime.Now;
            order.OrderId = session.Scalar<int>(
                @"INSERT INTO Orders (OrderType, Status, TableId, CustomerName, DiscountKind, DiscountRate, TaxRate,
                                      ServiceChargeRate, PricesIncludeTax, Subtotal, Discount, ServiceCharge, Tax, Total,
                                      CreatedByUserId, CreatedAt)
                  VALUES (@Type, @Status, @TableId, @CustomerName, @Kind, @Rate, @TaxRate,
                          @ServiceChargeRate, @PricesIncludeTax, @Subtotal, @Discount, @ServiceCharge, @Tax, @Total,
                          @UserId, @CreatedAt);
                  SELECT LAST_INSERT_ID();",
                new
                {
                    order.Type,
                    order.Status,
                    order.TableId,
                    order.CustomerName,
                    order.Discount.Kind,
                    order.Discount.Rate,
                    order.Pricing.TaxRate,
                    order.Pricing.ServiceChargeRate,
                    order.Pricing.PricesIncludeTax,
                    order.Totals.Subtotal,
                    order.Totals.Discount,
                    order.Totals.ServiceCharge,
                    order.Totals.Tax,
                    order.Totals.Total,
                    user.UserId,
                    order.CreatedAt
                });
            order.OrderNumber = "ORD-" + order.OrderId.ToString("D4");
            session.Execute("UPDATE Orders SET OrderNumber = @OrderNumber WHERE OrderId = @OrderId",
                new { order.OrderNumber, order.OrderId });
            InsertNewItems(session, order);
        }

        public void Update(IDbSession session, User user, Order order)
        {
            order.UpdatedAt = DateTime.Now;
            session.Execute(
                @"UPDATE Orders
                  SET OrderType = @Type, TableId = @TableId, CustomerName = @CustomerName,
                      DiscountKind = @Kind, DiscountRate = @Rate, Subtotal = @Subtotal, Discount = @Discount,
                      ServiceCharge = @ServiceCharge, Tax = @Tax, Total = @Total,
                      UpdatedByUserId = @UserId, UpdatedAt = @UpdatedAt
                  WHERE OrderId = @OrderId",
                new
                {
                    order.Type,
                    order.TableId,
                    order.CustomerName,
                    order.Discount.Kind,
                    order.Discount.Rate,
                    order.Totals.Subtotal,
                    order.Totals.Discount,
                    order.Totals.ServiceCharge,
                    order.Totals.Tax,
                    order.Totals.Total,
                    user.UserId,
                    order.UpdatedAt,
                    order.OrderId
                });

            foreach (OrderItem item in order.Items.Where(item => item.OrderItemId > 0))
            {
                session.Execute(
                    "UPDATE OrderItems SET Quantity = @Quantity, IsCancelled = @IsCancelled WHERE OrderItemId = @OrderItemId",
                    new { item.Quantity, item.IsCancelled, item.OrderItemId });
            }
            InsertNewItems(session, order);
        }

        private static void InsertNewItems(IDbSession session, Order order)
        {
            foreach (OrderItem item in order.Items.Where(item => item.OrderItemId == 0))
            {
                int orderItemId = session.Scalar<int>(
                    @"INSERT INTO OrderItems (OrderId, MenuItemId, ItemName, Quantity, UnitPrice, SpecialInstructions)
                      VALUES (@OrderId, @MenuItemId, @ItemName, @Quantity, @UnitPrice, @SpecialInstructions);
                      SELECT LAST_INSERT_ID();",
                    new { order.OrderId, item.MenuItemId, item.ItemName, item.Quantity, item.UnitPrice, item.SpecialInstructions });

                foreach (Modifier modifier in item.Modifiers)
                {
                    session.Execute(
                        @"INSERT INTO OrderItemModifiers (OrderItemId, ModifierId, ModifierName, ExtraPrice)
                          VALUES (@OrderItemId, @ModifierId, @Name, @ExtraPrice)",
                        new { OrderItemId = orderItemId, modifier.ModifierId, modifier.Name, modifier.ExtraPrice });
                }
            }
        }

        private static void LoadItems(IDbSession session, List<Order> orders)
        {
            if (orders.Count == 0)
            {
                return;
            }

            // The ids are numbers that came from the database, so they are safe inside the command.
            string orderIds = string.Join(",", orders.Select(order => order.OrderId));

            ILookup<int, Modifier> modifiers = session.Query(
                @"SELECT im.OrderItemId, im.ModifierId, im.ModifierName, im.ExtraPrice, m.Type
                  FROM OrderItemModifiers im
                  JOIN OrderItems i ON i.OrderItemId = im.OrderItemId
                  JOIN Modifiers m ON m.ModifierId = im.ModifierId
                  WHERE i.OrderId IN (" + orderIds + @")
                  ORDER BY im.ModifierId",
                row => new
                {
                    OrderItemId = row.Get<int>("OrderItemId"),
                    Modifier = new Modifier
                    {
                        ModifierId = row.Get<int>("ModifierId"),
                        Name = row.Get<string>("ModifierName"),
                        Type = row.Get<ModifierType>("Type"),
                        ExtraPrice = row.Get<decimal>("ExtraPrice")
                    }
                }).ToLookup(row => row.OrderItemId, row => row.Modifier);

            var items = session.Query(
                @"SELECT OrderItemId, OrderId, MenuItemId, ItemName, Quantity, UnitPrice, SpecialInstructions, IsCancelled
                  FROM OrderItems
                  WHERE OrderId IN (" + orderIds + @")
                  ORDER BY OrderItemId",
                row => new
                {
                    OrderId = row.Get<int>("OrderId"),
                    Item = new OrderItem(
                        row.Get<int>("OrderItemId"),
                        row.Get<int>("MenuItemId"),
                        row.Get<string>("ItemName"),
                        row.Get<decimal>("UnitPrice"),
                        row.Get<int>("Quantity"),
                        modifiers[row.Get<int>("OrderItemId")],
                        row.Get<string>("SpecialInstructions"),
                        row.Get<bool>("IsCancelled"))
                });

            Dictionary<int, Order> ordersById = orders.ToDictionary(order => order.OrderId);
            foreach (var row in items)
            {
                ordersById[row.OrderId].RestoreItem(row.Item);
            }
        }

        private static Order MapOrder(IDataRecord row)
        {
            var pricing = new PricingRules(
                row.Get<decimal>("TaxRate"), row.Get<decimal>("ServiceChargeRate"), row.Get<bool>("PricesIncludeTax"));
            var order = new Order(pricing)
            {
                OrderId = row.Get<int>("OrderId"),
                OrderNumber = row.Get<string>("OrderNumber"),
                Type = row.Get<OrderType>("OrderType"),
                TableId = row.Get<int?>("TableId"),
                TableNumber = row.Get<string>("TableNumber"),
                CustomerName = row.Get<string>("CustomerName"),
                CreatedByName = row.Get<string>("CreatedByName"),
                UpdatedByName = row.Get<string>("UpdatedByName"),
                CreatedAt = row.Get<DateTime>("CreatedAt"),
                UpdatedAt = row.Get<DateTime?>("UpdatedAt"),
                PaymentId = row.Get<int?>("PaymentId"),
                AmountPaid = row.Get<decimal>("AmountPaid"),
                AmountRefunded = row.Get<decimal>("AmountRefunded")
            };
            order.Restore(
                row.Get<OrderStatus>("Status"),
                DiscountPolicy.Restore(row.Get<DiscountKind>("DiscountKind"), row.Get<decimal>("DiscountRate")),
                new OrderTotals(row.Get<decimal>("Subtotal"), row.Get<decimal>("Discount"),
                    row.Get<decimal>("ServiceCharge"), row.Get<decimal>("Tax"), row.Get<decimal>("Total")));
            return order;
        }
    }
}
