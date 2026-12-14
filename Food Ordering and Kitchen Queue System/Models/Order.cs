using System;
using System.Collections.Generic;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>
    /// An order and its items. Items, status and totals can only be changed through the
    /// methods of this class, never directly from a screen.
    /// </summary>
    public class Order
    {
        private readonly List<OrderItem> items = new List<OrderItem>();

        public Order(PricingRules pricing)
        {
            Pricing = pricing;
            Discount = new NoDiscount();
            Totals = new OrderTotals(0, 0, 0, 0, 0);
        }

        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public OrderType Type { get; set; }
        public int? TableId { get; set; }
        public string TableNumber { get; set; }
        public string CustomerName { get; set; }

        public OrderStatus Status { get; private set; }
        public PricingRules Pricing { get; }
        public DiscountPolicy Discount { get; private set; }
        public OrderTotals Totals { get; private set; }

        public string CreatedByName { get; set; }
        public string UpdatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int? PaymentId { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal AmountRefunded { get; set; }

        public IReadOnlyList<OrderItem> Items => items;
        public IEnumerable<OrderItem> ActiveItems => items.Where(item => !item.IsCancelled);
        public bool IsSaved => OrderId > 0;
        public bool IsPaid => PaymentId != null;

        /// <summary>The table of a dine-in order, or the customer name.</summary>
        public string TableOrName
        {
            get
            {
                string table = Type == OrderType.DineIn ? TableNumber : null;
                string text = string.Join(" / ", new[] { table, CustomerName }.Where(part => !string.IsNullOrEmpty(part)));
                return text.Length > 0 ? text : "-";
            }
        }

        public string ItemSummary => string.Join(", ", items.Select(item => item.ToString()));

        public string InstructionSummary => string.Join("; ", ActiveItems
            .Where(item => item.SpecialInstructions.Length > 0)
            .Select(item => item.ItemName + ": " + item.SpecialInstructions));

        public OrderItem FindDuplicate(OrderItem candidate)
        {
            return ActiveItems.FirstOrDefault(item => item.IsSameAs(candidate));
        }

        /// <summary>Adds an item. If the same item is already there, its quantity goes up instead.</summary>
        public void AddItem(OrderItem item, int maxQuantity)
        {
            OrderItem existing = FindDuplicate(item);
            if (existing != null)
            {
                existing.SetQuantity(existing.Quantity + item.Quantity, maxQuantity);
                return;
            }

            item.SetQuantity(item.Quantity, maxQuantity);
            items.Add(item);
        }

        public void ChangeQuantity(OrderItem item, int quantity, int maxQuantity)
        {
            item.SetQuantity(quantity, maxQuantity);
        }

        /// <summary>
        /// Removes an item. Items that were already sent to the kitchen are marked as cancelled
        /// instead, so they stay visible in the history.
        /// </summary>
        public void RemoveItem(OrderItem item)
        {
            if (item.OrderItemId == 0)
            {
                items.Remove(item);
            }
            else
            {
                item.Cancel();
            }
        }

        public void ApplyDiscount(DiscountPolicy discount)
        {
            Discount = discount;
        }

        public void Recalculate(IOrderCalculator calculator)
        {
            Totals = calculator.Calculate(items, Discount, Pricing);
        }

        /// <summary>Moves to the next status, or stops when the workflow does not allow it.</summary>
        public void ChangeStatus(OrderStatus newStatus)
        {
            if (!OrderWorkflow.CanMove(Status, newStatus))
            {
                throw new BusinessRuleException("Order " + OrderNumber + " is already " + Status.ToDisplay()
                    + ", so it cannot be changed to " + newStatus.ToDisplay() + ".");
            }
            Status = newStatus;
        }

        /// <summary>Fills in the values of an order that is read from the database.</summary>
        internal void Restore(OrderStatus status, DiscountPolicy discount, OrderTotals totals)
        {
            Status = status;
            Discount = discount;
            Totals = totals;
        }

        internal void RestoreItem(OrderItem item)
        {
            items.Add(item);
        }
    }
}
