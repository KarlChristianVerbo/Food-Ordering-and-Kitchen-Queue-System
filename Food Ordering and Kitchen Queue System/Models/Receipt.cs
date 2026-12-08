using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Receipt
    {
        public int ReceiptId { get; set; }
        public int OrderId { get; set; }
        public int PaymentId { get; set; }
        public string ReceiptNumber { get; set; }
        public DateTime IssuedAt { get; set; }
    }
}
