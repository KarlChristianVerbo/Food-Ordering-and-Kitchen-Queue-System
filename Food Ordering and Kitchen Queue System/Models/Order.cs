using System;
using System.Collections.Generic;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public OrderType Type { get; set; }
        public OrderStatus Status { get; set; }
        public int? TableId { get; set; }
        public string CustomerName { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public int CreatedByUserId { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<OrderItem> Items { get; set; }
    }
}
