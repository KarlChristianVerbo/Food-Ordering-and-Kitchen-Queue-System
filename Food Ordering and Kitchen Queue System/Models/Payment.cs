using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string ReceiptNumber { get; set; }
        public string MethodName { get; set; }
        public decimal AmountDue { get; set; }
        public decimal AmountTendered { get; set; }
        public decimal Change { get; set; }
        public string ReferenceNumber { get; set; }
        public string ReceivedByName { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
