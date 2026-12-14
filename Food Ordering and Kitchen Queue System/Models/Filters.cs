using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>What to look for in a list of orders. Empty values are ignored.</summary>
    public class OrderFilter
    {
        public OrderStatus? Status { get; set; }
        public OrderType? Type { get; set; }
        public DateTime? Date { get; set; }

        /// <summary>Part of the order number or customer name.</summary>
        public string Search { get; set; }
        public bool ActiveOnly { get; set; }
        public bool UnpaidOnly { get; set; }
    }

    public class PaymentFilter
    {
        public DateTime? Date { get; set; }
        public string OrderNumber { get; set; }
        public int? PaymentMethodId { get; set; }
    }

    public class ReportFilter
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public OrderType? Type { get; set; }
    }
}
