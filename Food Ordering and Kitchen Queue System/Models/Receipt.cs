using System;
using System.Collections.Generic;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>Everything that is printed on a receipt.</summary>
    public class Receipt
    {
        public string ReceiptNumber { get; set; }
        public DateTime IssuedAt { get; set; }
        public Order Order { get; set; }
        public Payment Payment { get; set; }
        public IReadOnlyList<Refund> Refunds { get; set; }
    }
}
