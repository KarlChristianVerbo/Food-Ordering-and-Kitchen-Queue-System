using System;
using System.Drawing;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    /// <summary>
    /// Kitchen page with the finished and cancelled orders of a day.
    /// Opened from the History button in the Kitchen window.
    /// </summary>
    public partial class KitchenHistoryUC : PageBase
    {
        private readonly GridBinder<KitchenTicket> history;

        public KitchenHistoryUC()
        {
            InitializeComponent();

            history = new GridBinder<KitchenTicket>(dgvKitchenHistory, ticket => ticket.TicketId, ticket => new object[]
            {
                ticket.Order.OrderNumber, ticket.Order.Type.ToDisplay(), ticket.Order.ItemSummary, ticket.Order.Status.ToDisplay(),
                ((DateTime?)ticket.ReceivedAt).ToTimeText(), ticket.AcceptedAt.ToTimeText(), ticket.ReadyAt.ToTimeText(),
                ticket.CompletedAt.ToTimeText(), ticket.PreparationTime?.ToClock() ?? "-"
            })
            {
                StyleRow = (row, ticket) => row.DefaultCellStyle.ForeColor =
                    ticket.Order.Status == OrderStatus.Cancelled ? Color.Firebrick : Color.Black
            };
        }

        public override void LoadPage()
        {
            Ui.SetOptions(cboHistoryStatus, new[]
            {
                new Option<OrderStatus?>("All", null),
                new Option<OrderStatus?>(OrderStatus.ServedOrPickedUp.ToDisplay(), OrderStatus.ServedOrPickedUp),
                new Option<OrderStatus?>(OrderStatus.Cancelled.ToDisplay(), OrderStatus.Cancelled)
            });
            LoadHistory();
        }

        public override void AutoRefresh()
        {
            LoadHistory();
        }

        private void LoadHistory()
        {
            history.Fill(Services.KitchenQueue.GetHistory(dtpHistoryDate.Value, Ui.GetValue<OrderStatus?>(cboHistoryStatus)));
        }

        private void HistoryFilter_Changed(object sender, EventArgs e)
        {
            Run(LoadHistory);
        }
    }
}
