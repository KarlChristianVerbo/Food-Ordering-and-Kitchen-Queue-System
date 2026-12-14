using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IReportManager
    {
        DashboardSummary GetDashboard();
        ReportSummary GetSummary(ReportFilter filter);
        List<SalesByDateRow> GetSalesByDate(ReportFilter filter);
        List<ItemSalesRow> GetTopItems(ReportFilter filter);
        List<CategorySalesRow> GetCategoryTotals(ReportFilter filter);
        List<PrepTimeRow> GetPreparationTimes(ReportFilter filter);
        List<CancelledRefundedRow> GetCancelledAndRefunded(ReportFilter filter);
    }
}
