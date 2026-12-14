using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class DashboardSummary
    {
        public int OpenOrders { get; set; }
        public int KitchenQueue { get; set; }
        public int ReadyOrders { get; set; }
        public int DineInToday { get; set; }
        public int TakeoutToday { get; set; }
        public int PickupToday { get; set; }
        public ReportSummary Today { get; set; }
        public string TopItem { get; set; }
    }

    public class ReportSummary
    {
        public decimal TotalSales { get; set; }
        public int OrdersCompleted { get; set; }
        public decimal AveragePrepMinutes { get; set; }
        public int CancelledOrders { get; set; }
        public int RefundedOrders { get; set; }
        public decimal RefundedAmount { get; set; }
    }

    public class SalesByDateRow
    {
        public DateTime Date { get; set; }
        public OrderType Type { get; set; }
        public int Orders { get; set; }
        public decimal GrossSales { get; set; }
        public decimal Discounts { get; set; }
        public decimal Tax { get; set; }
        public decimal NetSales { get; set; }
    }

    public class ItemSalesRow
    {
        public string ItemName { get; set; }
        public string CategoryName { get; set; }
        public int QuantitySold { get; set; }
        public decimal Sales { get; set; }
    }

    public class CategorySalesRow
    {
        public string CategoryName { get; set; }
        public int QuantitySold { get; set; }
        public decimal Sales { get; set; }
        public decimal SharePercent { get; set; }
    }

    public class PrepTimeRow
    {
        public string OrderNumber { get; set; }
        public OrderType Type { get; set; }
        public DateTime ReceivedAt { get; set; }
        public DateTime ReadyAt { get; set; }
        public OrderStatus Status { get; set; }
        public double PrepMinutes => (ReadyAt - ReceivedAt).TotalMinutes;
    }

    public class CancelledRefundedRow
    {
        public string OrderNumber { get; set; }
        public string Kind { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; }
        public string AuthorizedBy { get; set; }
        public DateTime Date { get; set; }
    }
}
