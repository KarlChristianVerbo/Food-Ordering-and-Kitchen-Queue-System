using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class PriceChange
    {
        public int PriceHistoryId { get; set; }
        public string ItemName { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public string ChangedByName { get; set; }
        public DateTime ChangedAt { get; set; }
    }
}
