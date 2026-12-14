using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>A void of an unpaid order or item, or a refund of a paid order.</summary>
    public class Refund
    {
        public int RefundId { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public int? OrderItemId { get; set; }
        public RefundType Type { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public RefundStatus Status { get; set; }
        public int RequestedByUserId { get; set; }
        public string RequestedByName { get; set; }
        public DateTime RequestedAt { get; set; }
        public string ApprovedByName { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string ManagerRemarks { get; set; }
    }
}
