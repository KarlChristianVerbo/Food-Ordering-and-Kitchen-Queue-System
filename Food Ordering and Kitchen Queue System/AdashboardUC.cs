using System;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class AdashboardUC : PageBase
    {
        private readonly GridBinder<Order> openOrders;

        public AdashboardUC()
        {
            InitializeComponent();
            ResponsiveLayout.ShareWidth(this, pnlOpenOrdersCard, pnlKitchenQueueCard, pnlReadyOrdersCard, pnlSalesTodayCard,
                pnlOrderQueue, pnlSalesSummary);
            VisualStyle.ShrinkToFit(lblSalesTodayValue);

            openOrders = new GridBinder<Order>(dgvOrderQueue, order => order.OrderId, order => new object[]
            {
                order.OrderNumber, order.Type.ToDisplay(), order.TableOrName, order.ItemSummary, order.Status.ToDisplay(),
                (DateTime.Now - order.CreatedAt).ToClock()
            });
        }

        public override void LoadPage()
        {
            AutoRefresh();
        }

        public override void AutoRefresh()
        {
            DashboardSummary dashboard = Services.Reports.GetDashboard();
            ReportSummary today = dashboard.Today;

            lblToday.Text = "Today: " + DateTime.Today.ToString("MM/dd/yyyy");
            lblOpenOrdersValue.Text = dashboard.OpenOrders.ToString();
            lblKitchenQueueValue.Text = dashboard.KitchenQueue.ToString();
            lblReadyOrdersValue.Text = dashboard.ReadyOrders.ToString();
            lblSalesTodayValue.Text = Money.Format(today.TotalSales);

            lblOrdersCompleted.Text = today.OrdersCompleted.ToString();
            lblAvgPrepTime.Text = today.AveragePrepMinutes.ToString("0.#") + " min";
            lblDineInCount.Text = dashboard.DineInToday.ToString();
            lblTakeoutCount.Text = dashboard.TakeoutToday.ToString();
            lblPickupCount.Text = dashboard.PickupToday.ToString();
            lblCancelledCount.Text = today.CancelledOrders.ToString();
            lblRefundedAmount.Text = Money.Format(today.RefundedAmount);
            lblTopItem.Text = dashboard.TopItem ?? "-";

            openOrders.Fill(Services.Orders.GetOrders(new OrderFilter { ActiveOnly = true }));
        }
    }
}
