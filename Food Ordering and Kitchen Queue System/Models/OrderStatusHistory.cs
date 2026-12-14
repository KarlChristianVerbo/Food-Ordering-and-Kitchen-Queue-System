using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class OrderStatusHistory
    {
        public int HistoryId { get; set; }
        public int OrderId { get; set; }
        public OrderStatus Status { get; set; }
        public string ChangedByName { get; set; }
        public DateTime ChangedAt { get; set; }
        public string Remarks { get; set; }
    }
}
