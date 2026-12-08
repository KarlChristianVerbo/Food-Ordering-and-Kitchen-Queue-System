using System;
using System.Collections.Generic;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string SpecialInstructions { get; set; }
        public bool IsCancelled { get; set; }
        public List<Modifier> Modifiers { get; set; }
    }
}
