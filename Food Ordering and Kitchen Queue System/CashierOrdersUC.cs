using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class CashierOrdersUC : PageBase
    {
        private readonly GridBinder<Order> orders;

        public CashierOrdersUC()
        {
            InitializeComponent();
            lstStatusHistory.HorizontalScrollbar = true;
            ResponsiveLayout.ShareWidth(this, pnlOrders, grpOrderDetails);

            orders = new GridBinder<Order>(dgvOrders, order => order.OrderId, order => new object[]
            {
                order.OrderNumber, order.Type.ToDisplay(), order.TableOrName, Money.Format(order.Totals.Total),
                order.Status.ToDisplay(), order.CreatedByName, order.UpdatedByName ?? "-"
            })
            {
                SelectFirst = true,
                StyleRow = (row, order) => row.DefaultCellStyle.ForeColor = GetStatusColor(order.Status)
            };
            orders.SelectedChanged += (sender, e) => Run(ShowDetails);
        }

        public override void LoadPage()
        {
            Ui.SetEnumFilter<OrderStatus>(cboStatusFilter, "All");
            Ui.SetEnumFilter<OrderType>(cboOrderTypeFilter, "All");
            LoadOrders();
        }

        public override void AutoRefresh()
        {
            LoadOrders();
        }

        private static Color GetStatusColor(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Ready: return Color.Green;
                case OrderStatus.Cancelled: return Color.Firebrick;
                default: return Color.Black;
            }
        }

        private void LoadOrders()
        {
            OrderStatus? status = Ui.GetValue<OrderStatus?>(cboStatusFilter);
            bool isSearching = txtOrderSearch.Text.Trim().Length > 0;
            bool showsOpenOrders = status != null && OrderWorkflow.IsActive(status.Value);

            orders.Fill(Services.Orders.GetOrders(new OrderFilter
            {
                Status = status,
                Type = Ui.GetValue<OrderType?>(cboOrderTypeFilter),
                Search = txtOrderSearch.Text,

                // A searched or open order must be found even if it is from another day.
                Date = isSearching || showsOpenOrders ? (DateTime?)null : dtpOrderDate.Value
            }).AsEnumerable().Reverse());
        }

        private void ShowDetails()
        {
            Order order = orders.Selected;
            lblDetailOrderNo.Text = "Order #: " + (order?.OrderNumber ?? "-");
            lblDetailStatus.Text = "Status: " + (order == null ? "-" : order.Status.ToDisplay() + GetPaymentText(order));
            lblDetailCreatedBy.Text = "Created by: " + (order?.CreatedByName ?? "-");
            lblDetailUpdatedBy.Text = "Last changed by: " + (order?.UpdatedByName ?? "-");

            lstDetailItems.Items.Clear();
            lstStatusHistory.Items.Clear();
            if (order != null)
            {
                foreach (OrderItem item in order.Items)
                {
                    lstDetailItems.Items.Add(item.ToString());
                    if (item.SpecialInstructions.Length > 0)
                    {
                        lstDetailItems.Items.Add("     Note: " + item.SpecialInstructions);
                    }
                }
                foreach (OrderStatusHistory change in Services.Orders.GetStatusHistory(order.OrderId))
                {
                    lstStatusHistory.Items.Add(change.ChangedAt.ToString("hh:mm tt") + "  " + change.Status.ToDisplay()
                        + " - " + change.ChangedByName
                        + (change.Status == OrderStatus.Cancelled ? ": " + change.Remarks : string.Empty));
                }
            }

            bool isActive = order != null && OrderWorkflow.IsActive(order.Status);
            btnEditItems.Enabled = isActive && !order.IsPaid;
            btnCancelOrder.Enabled = isActive && !order.IsPaid;
            btnPayOrder.Enabled = order != null && !order.IsPaid && order.Status != OrderStatus.Cancelled;
            btnMarkServed.Enabled = order != null && order.Status == OrderStatus.Ready;
            btnMarkServed.Text = order == null || order.Type == OrderType.DineIn ? "Mark Served" : "Mark Picked Up";
        }

        private static string GetPaymentText(Order order)
        {
            if (!order.IsPaid)
            {
                return " (Unpaid)";
            }
            return order.AmountRefunded > 0 ? " (Refunded " + Money.Format(order.AmountRefunded) + ")" : " (Paid)";
        }

        private void btnEditItems_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                Order order = orders.Selected;
                if (!OrderWorkflow.CanEdit(order.Status, Services.Settings.GetSettings().EditAllowedUntil))
                {
                    throw new BusinessRuleException("Order " + order.OrderNumber + " is already " + order.Status.ToDisplay()
                        + " and can no longer be changed.");
                }
                ((CashierDash)FindForm()).EditOrder(order.OrderId);
            });
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                OrderActions.Cancel(FindForm(), Services, CurrentUser, orders.Selected);
                LoadOrders();
            });
        }

        private void btnPayOrder_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var paymentForm = new FrmPayment(Services, CurrentUser, orders.Selected, null))
                {
                    paymentForm.ShowDialog(FindForm());
                }
                LoadOrders();
            });
        }

        private void btnMarkServed_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                OrderActions.Complete(FindForm(), Services, CurrentUser, orders.Selected);
                LoadOrders();
            });
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            Run(LoadOrders);
        }
    }
}
