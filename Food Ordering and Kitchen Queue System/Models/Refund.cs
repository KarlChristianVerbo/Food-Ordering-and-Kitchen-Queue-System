using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Refund
    {
        public int RefundId { get; set; }
        public int OrderId { get; set; }
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public int RequestedByUserId { get; set; }
        public int? ApprovedByUserId { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }
}
