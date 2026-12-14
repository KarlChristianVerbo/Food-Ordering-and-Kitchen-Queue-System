using System;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class AdminReportsUC : PageBase
    {
        private string reportPeriod;

        public AdminReportsUC()
        {
            InitializeComponent();
            VisualStyle.ShrinkToFit(lblTotalSalesValue);
            ResponsiveLayout.ShareWidth(this, pnlTotalSalesCard, pnlOrdersCompletedCard, pnlAvgPrepTimeCard, pnlCancelledRefundedCard);
            foreach (DataGridView grid in ReportGrids)
            {
                grid.SizeChanged += (sender, e) => ColumnFitter.Fit(grid);
            }
        }

        private DataGridView[] ReportGrids => new[] { dgvSalesByDate, dgvTopItems, dgvCategoryTotals, dgvPrepTime, dgvCancelledRefunded };

        private DataGridView CurrentGrid => tabReports.SelectedTab.Controls.OfType<DataGridView>().Single();

        public override void LoadPage()
        {
            Ui.SetEnumFilter<OrderType>(cboReportOrderType, "All");
            dtpDateFrom.Value = DateTime.Today.AddDays(1 - DateTime.Today.Day);
            dtpDateTo.Value = DateTime.Today;
            GenerateReport();
        }

        private void GenerateReport()
        {
            var filter = new ReportFilter
            {
                From = dtpDateFrom.Value,
                To = dtpDateTo.Value,
                Type = Ui.GetValue<OrderType?>(cboReportOrderType)
            };

            ReportSummary summary = Services.Reports.GetSummary(filter);
            lblTotalSalesValue.Text = Money.Format(summary.TotalSales);
            lblOrdersCompletedValue.Text = summary.OrdersCompleted.ToString();
            lblAvgPrepTimeValue.Text = summary.AveragePrepMinutes.ToString("0.#") + " min";
            lblCancelledRefundedValue.Text = summary.CancelledOrders + " / " + summary.RefundedOrders;

            dgvSalesByDate.Rows.Clear();
            foreach (SalesByDateRow row in Services.Reports.GetSalesByDate(filter))
            {
                dgvSalesByDate.Rows.Add(row.Date.ToString("MM/dd/yyyy"), row.Type.ToDisplay(), row.Orders, Money.Format(row.GrossSales),
                    Money.Format(row.Discounts), Money.Format(row.Tax), Money.Format(row.NetSales));
            }

            dgvTopItems.Rows.Clear();
            foreach (ItemSalesRow row in Services.Reports.GetTopItems(filter))
            {
                dgvTopItems.Rows.Add(dgvTopItems.Rows.Count + 1, row.ItemName, row.CategoryName, row.QuantitySold, Money.Format(row.Sales));
            }

            dgvCategoryTotals.Rows.Clear();
            foreach (CategorySalesRow row in Services.Reports.GetCategoryTotals(filter))
            {
                dgvCategoryTotals.Rows.Add(row.CategoryName, row.QuantitySold, Money.Format(row.Sales), row.SharePercent.ToString("0.00") + "%");
            }

            dgvPrepTime.Rows.Clear();
            foreach (PrepTimeRow row in Services.Reports.GetPreparationTimes(filter))
            {
                dgvPrepTime.Rows.Add(row.OrderNumber, row.Type.ToDisplay(), row.ReceivedAt.ToDateTimeText(), row.ReadyAt.ToDateTimeText(),
                    row.PrepMinutes.ToString("0.0"), row.Status.ToDisplay());
            }

            dgvCancelledRefunded.Rows.Clear();
            foreach (CancelledRefundedRow row in Services.Reports.GetCancelledAndRefunded(filter))
            {
                dgvCancelledRefunded.Rows.Add(row.OrderNumber, row.Kind, Money.Format(row.Amount), row.Reason, row.AuthorizedBy,
                    row.Date.ToDateTimeText());
            }

            foreach (DataGridView grid in ReportGrids)
            {
                ColumnFitter.Fit(grid);
            }
            reportPeriod = filter.From.ToString("MM/dd/yyyy") + " to " + filter.To.ToString("MM/dd/yyyy")
                + ", order type: " + cboReportOrderType.Text;
        }

        private void RequireRows()
        {
            if (CurrentGrid.Rows.Count == 0)
            {
                throw new BusinessRuleException("This report has no records for the chosen dates.");
            }
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            Run(GenerateReport);
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                RequireRows();
                using (var dialog = new SaveFileDialog { Filter = "CSV file|*.csv", FileName = tabReports.SelectedTab.Text + ".csv" })
                {
                    if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        GridExporter.SaveCsv(CurrentGrid, dialog.FileName);
                        Ui.ShowInfo(FindForm(), "The report was saved to:\n" + dialog.FileName);
                    }
                }
            });
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                RequireRows();
                GridExporter.ShowPrintPreview(FindForm(), CurrentGrid, "OrderNamo - " + tabReports.SelectedTab.Text, reportPeriod);
            });
        }
    }
}
