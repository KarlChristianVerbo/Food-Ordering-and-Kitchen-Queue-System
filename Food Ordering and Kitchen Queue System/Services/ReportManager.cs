using System;
using System.Collections.Generic;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    /// <summary>
    /// Sales are counted on the day they were paid. Net sales are what was paid minus what was
    /// refunded for those payments. Preparation time is from received to ready.
    /// </summary>
    public class ReportManager : IReportManager
    {
        private const string InRangeAndType = " >= @From AND {0} < @To AND (@Type IS NULL OR o.OrderType = @Type) ";

        private readonly IDatabase database;

        public ReportManager(IDatabase database)
        {
            this.database = database;
        }

        public DashboardSummary GetDashboard()
        {
            var today = new ReportFilter { From = DateTime.Today, To = DateTime.Today };
            DashboardSummary dashboard = database.Query(
                @"SELECT
                    (SELECT COUNT(*) FROM Orders WHERE Status NOT IN ('ServedOrPickedUp', 'Cancelled')) AS OpenOrders,
                    (SELECT COUNT(*) FROM Orders WHERE Status IN ('New', 'Accepted', 'Preparing')) AS KitchenQueue,
                    (SELECT COUNT(*) FROM Orders WHERE Status = 'Ready') AS ReadyOrders,
                    (SELECT COUNT(*) FROM Orders WHERE OrderType = 'DineIn' AND CreatedAt >= @From) AS DineIn,
                    (SELECT COUNT(*) FROM Orders WHERE OrderType = 'Takeout' AND CreatedAt >= @From) AS Takeout,
                    (SELECT COUNT(*) FROM Orders WHERE OrderType = 'Pickup' AND CreatedAt >= @From) AS Pickup",
                row => new DashboardSummary
                {
                    OpenOrders = row.Get<int>("OpenOrders"),
                    KitchenQueue = row.Get<int>("KitchenQueue"),
                    ReadyOrders = row.Get<int>("ReadyOrders"),
                    DineInToday = row.Get<int>("DineIn"),
                    TakeoutToday = row.Get<int>("Takeout"),
                    PickupToday = row.Get<int>("Pickup")
                },
                new { today.From }).Single();

            dashboard.Today = GetSummary(today);
            dashboard.TopItem = GetTopItems(today).Select(item => item.ItemName).FirstOrDefault();
            return dashboard;
        }

        public ReportSummary GetSummary(ReportFilter filter)
        {
            return database.Query(
                "SELECT (SELECT IFNULL(SUM(p.AmountPaid - p.AmountRefunded), 0) FROM OrderPayments p "
                + "JOIN Orders o ON o.OrderId = p.OrderId WHERE " + InRange("p.PaidAt") + ") AS TotalSales, "
                + "(SELECT COUNT(*) FROM OrderTimeline t JOIN Orders o ON o.OrderId = t.OrderId "
                + "WHERE o.Status = 'ServedOrPickedUp' AND " + InRange("t.CompletedAt") + ") AS Completed, "
                + "(SELECT IFNULL(AVG(TIMESTAMPDIFF(SECOND, t.ReceivedAt, t.ReadyAt) / 60.0), 0) FROM OrderTimeline t "
                + "JOIN Orders o ON o.OrderId = t.OrderId WHERE " + InRange("t.ReadyAt") + ") AS PrepMinutes, "
                + "(SELECT COUNT(*) FROM OrderTimeline t JOIN Orders o ON o.OrderId = t.OrderId "
                + "WHERE o.Status = 'Cancelled' AND " + InRange("t.CompletedAt") + ") AS Cancelled, "
                + "(SELECT COUNT(DISTINCT r.OrderId) FROM Refunds r JOIN Orders o ON o.OrderId = r.OrderId "
                + "WHERE r.RefundType = 'Refund' AND r.Status = 'Approved' AND " + InRange("r.ApprovedAt") + ") AS Refunded, "
                + "(SELECT IFNULL(SUM(r.Amount), 0) FROM Refunds r JOIN Orders o ON o.OrderId = r.OrderId "
                + "WHERE r.RefundType = 'Refund' AND r.Status = 'Approved' AND " + InRange("r.ApprovedAt") + ") AS RefundedAmount",
                row => new ReportSummary
                {
                    TotalSales = row.Get<decimal>("TotalSales"),
                    OrdersCompleted = row.Get<int>("Completed"),
                    AveragePrepMinutes = row.Get<decimal>("PrepMinutes"),
                    CancelledOrders = row.Get<int>("Cancelled"),
                    RefundedOrders = row.Get<int>("Refunded"),
                    RefundedAmount = row.Get<decimal>("RefundedAmount")
                },
                CreateParameters(filter)).Single();
        }

        public List<SalesByDateRow> GetSalesByDate(ReportFilter filter)
        {
            return database.Query(
                @"SELECT CAST(p.PaidAt AS DATE) AS SalesDate, o.OrderType, COUNT(*) AS Orders,
                         SUM(o.Subtotal) AS Gross, SUM(o.Discount) AS Discounts, SUM(o.Tax) AS Tax,
                         SUM(p.AmountPaid - p.AmountRefunded) AS Net
                  FROM OrderPayments p
                  JOIN Orders o ON o.OrderId = p.OrderId
                  WHERE " + InRange("p.PaidAt") + @"
                  GROUP BY CAST(p.PaidAt AS DATE), o.OrderType
                  ORDER BY SalesDate, o.OrderType",
                row => new SalesByDateRow
                {
                    Date = row.Get<DateTime>("SalesDate"),
                    Type = row.Get<OrderType>("OrderType"),
                    Orders = row.Get<int>("Orders"),
                    GrossSales = row.Get<decimal>("Gross"),
                    Discounts = row.Get<decimal>("Discounts"),
                    Tax = row.Get<decimal>("Tax"),
                    NetSales = row.Get<decimal>("Net")
                },
                CreateParameters(filter));
        }

        /// <summary>Best sellers before discount and tax. Fully refunded orders and cancelled items are left out.</summary>
        public List<ItemSalesRow> GetTopItems(ReportFilter filter)
        {
            return database.Query(
                @"SELECT m.Name, c.Name AS CategoryName, SUM(i.Quantity) AS Quantity,
                         SUM(i.Quantity * (i.UnitPrice + IFNULL(x.Extra, 0))) AS Sales
                  FROM OrderPayments p
                  JOIN Orders o ON o.OrderId = p.OrderId
                  JOIN OrderItems i ON i.OrderId = o.OrderId AND i.IsCancelled = 0
                  JOIN MenuItems m ON m.MenuItemId = i.MenuItemId
                  JOIN MenuCategories c ON c.CategoryId = m.CategoryId
                  LEFT JOIN (SELECT OrderItemId, SUM(ExtraPrice) AS Extra FROM OrderItemModifiers
                             GROUP BY OrderItemId) x ON x.OrderItemId = i.OrderItemId
                  WHERE (p.AmountRefunded < p.AmountPaid OR p.AmountPaid = 0) AND " + InRange("p.PaidAt") + @"
                  GROUP BY m.MenuItemId, m.Name, c.Name
                  ORDER BY Quantity DESC, Sales DESC",
                row => new ItemSalesRow
                {
                    ItemName = row.Get<string>("Name"),
                    CategoryName = row.Get<string>("CategoryName"),
                    QuantitySold = row.Get<int>("Quantity"),
                    Sales = row.Get<decimal>("Sales")
                },
                CreateParameters(filter));
        }

        public List<CategorySalesRow> GetCategoryTotals(ReportFilter filter)
        {
            List<ItemSalesRow> items = GetTopItems(filter);
            decimal total = items.Sum(item => item.Sales);
            return items
                .GroupBy(item => item.CategoryName)
                .Select(group => new CategorySalesRow
                {
                    CategoryName = group.Key,
                    QuantitySold = group.Sum(item => item.QuantitySold),
                    Sales = group.Sum(item => item.Sales),
                    SharePercent = total == 0 ? 0 : Money.Round(group.Sum(item => item.Sales) / total * 100)
                })
                .OrderByDescending(category => category.Sales)
                .ToList();
        }

        public List<PrepTimeRow> GetPreparationTimes(ReportFilter filter)
        {
            return database.Query(
                @"SELECT o.OrderNumber, o.OrderType, t.ReceivedAt, t.ReadyAt, o.Status
                  FROM OrderTimeline t
                  JOIN Orders o ON o.OrderId = t.OrderId
                  WHERE " + InRange("t.ReadyAt") + @"
                  ORDER BY o.OrderId",
                row => new PrepTimeRow
                {
                    OrderNumber = row.Get<string>("OrderNumber"),
                    Type = row.Get<OrderType>("OrderType"),
                    ReceivedAt = row.Get<DateTime>("ReceivedAt"),
                    ReadyAt = row.Get<DateTime>("ReadyAt"),
                    Status = row.Get<OrderStatus>("Status")
                },
                CreateParameters(filter));
        }

        public List<CancelledRefundedRow> GetCancelledAndRefunded(ReportFilter filter)
        {
            return database.Query(
                @"SELECT o.OrderNumber, 'Cancelled' AS Kind, o.Total AS Amount, h.Remarks AS Reason,
                         u.FullName AS AuthorizedBy, h.ChangedAt AS HappenedAt
                  FROM OrderStatusHistory h
                  JOIN Orders o ON o.OrderId = h.OrderId
                  JOIN Users u ON u.UserId = h.ChangedByUserId
                  WHERE h.Status = 'Cancelled' AND " + InRange("h.ChangedAt") + @"
                  UNION ALL
                  SELECT o.OrderNumber, CASE r.RefundType WHEN 'Refund' THEN 'Refunded' ELSE 'Voided item' END,
                         r.Amount, r.Reason, IFNULL(u.FullName, 'Not required'), r.ApprovedAt
                  FROM Refunds r
                  JOIN Orders o ON o.OrderId = r.OrderId
                  LEFT JOIN Users u ON u.UserId = r.ApprovedByUserId
                  WHERE r.RefundType IN ('Refund', 'VoidItem') AND r.Status = 'Approved' AND " + InRange("r.ApprovedAt") + @"
                  ORDER BY HappenedAt",
                row => new CancelledRefundedRow
                {
                    OrderNumber = row.Get<string>("OrderNumber"),
                    Kind = row.Get<string>("Kind"),
                    Amount = row.Get<decimal>("Amount"),
                    Reason = row.Get<string>("Reason"),
                    AuthorizedBy = row.Get<string>("AuthorizedBy"),
                    Date = row.Get<DateTime>("HappenedAt")
                },
                CreateParameters(filter));
        }

        private static string InRange(string dateColumn)
        {
            return dateColumn + string.Format(InRangeAndType, dateColumn);
        }

        private static object CreateParameters(ReportFilter filter)
        {
            InputValidator.RequireDateRange(filter.From, filter.To);
            return new { From = filter.From.Date, To = filter.To.Date.AddDays(1), filter.Type };
        }
    }
}
