using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class KitchenDash : DashboardBase
    {
        private readonly GridBinder<KitchenTicket> queue;
        private readonly GridBinder<KitchenTicket> readyOrders;
        private readonly GridBinder<Order> lookupOrders;
        private readonly Timer clock = new Timer { Interval = 1000 };
        private int lateThresholdMinutes;
        private KitchenHistoryUC historyPage;

        public KitchenDash(AppServices services, User currentUser) : base(services, currentUser)
        {
            InitializeComponent();
            MinimumSize = new Size(1150, 720);
            VisualStyle.GrayDisabledButtons(this);

            queue = new GridBinder<KitchenTicket>(dgvKitchenQueue, ticket => ticket.TicketId, ticket => new object[]
            {
                ticket.Order.OrderNumber, ticket.Order.Type.ToDisplay(), ticket.GetElapsed(DateTime.Now).ToClock(),
                ticket.Order.ItemSummary, ticket.Order.ActiveItems.Sum(item => item.Quantity),
                ticket.Order.InstructionSummary, ticket.Order.Status.ToDisplay()
            })
            { SelectFirst = true, StyleRow = StyleQueueRow };
            queue.SelectedChanged += (sender, e) => ShowTicket();

            readyOrders = new GridBinder<KitchenTicket>(dgvReadyOrders, ticket => ticket.TicketId, ticket => new object[]
            {
                ticket.Order.OrderNumber, ticket.Order.Type.ToDisplay(), ticket.Order.TableOrName, ticket.Order.ItemSummary,
                ticket.ReadyAt.ToTimeText(), ticket.GetTimeSinceReady(DateTime.Now).ToClock()
            }) { SelectFirst = true };
            readyOrders.SelectedChanged += (sender, e) => ShowReadyOrder();

            lookupOrders = new GridBinder<Order>(dgvOrderLookup, order => order.OrderId, order => new object[]
            {
                order.OrderNumber, order.Type.ToDisplay(), order.TableNumber ?? "-",
                string.IsNullOrEmpty(order.CustomerName) ? "-" : order.CustomerName,
                order.Status.ToDisplay(), order.CreatedAt.ToDateTimeText()
            }) { SelectFirst = true };
            lookupOrders.SelectedChanged += (sender, e) => ShowTableAssignment();

            clock.Tick += Clock_Tick;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            lblKitchenSubtitle.Text = "OrderNamo - " + CurrentUser.FullName;
            Ui.Run(this, () =>
            {
                Ui.SetEnumFilter<OrderStatus>(cboLookupStatus, "All");
                Ui.SetOptions(cboAssignTable, Services.Orders.GetTables()
                    .Select(table => new Option<int?>(table.TableNumber + " (" + table.Capacity + " seats)", table.TableId)));
                AutoRefresh();
            });
            dgvKitchenQueue.Select();
            clock.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            clock.Dispose();
            base.OnFormClosed(e);
        }

        /// <summary>Reads everything again, so new orders and cancellations appear by themselves.</summary>
        protected override void AutoRefresh()
        {
            lateThresholdMinutes = Services.Settings.GetSettings().LateThresholdMinutes;
            lblLateLegend.Text = "Orders waiting more than " + lateThresholdMinutes + " minutes are highlighted in red.";

            List<KitchenTicket> tickets = Services.KitchenQueue.GetQueue();
            queue.Fill(tickets);
            lblQueueSection.Text = "KITCHEN QUEUE (" + tickets.Count + ")";

            List<KitchenTicket> ready = Services.KitchenQueue.GetReadyOrders();
            readyOrders.Fill(ready);
            lblReadySection.Text = "READY ORDERS (" + ready.Count + ")";

            // The board shows an order under Preparing only after Preparing (F6) is pressed,
            // and moves it to Now Serving when Ready (F7) is pressed. New and Accepted orders are not shown.
            queueBoard.ShowOrders(tickets.Where(ticket => ticket.Order.Status == OrderStatus.Preparing), ready);

            LoadLookup();
            if (IsShowingHistory)
            {
                historyPage.AutoRefresh();
            }
        }

        private bool IsShowingHistory => historyPage != null && historyPage.Visible;

        /// <summary>Switches between the kitchen work view and the History page.</summary>
        private void ShowHistory(bool show)
        {
            if (show && historyPage == null)
            {
                historyPage = new KitchenHistoryUC { Dock = DockStyle.Fill, Visible = false };
                historyPage.Initialize(Services, CurrentUser);
                Controls.Add(historyPage);
                // In front, so it fills the space below the header like the kitchen view does.
                historyPage.BringToFront();
                if (!Ui.Run(this, historyPage.LoadPage))
                {
                    return;
                }
            }
            else if (show)
            {
                Ui.Run(this, historyPage.AutoRefresh);
            }

            if (historyPage != null)
            {
                historyPage.Visible = show;
            }
            splitMain.Visible = !show;
            lblLateLegend.Visible = !show;
            btnKitchenHistory.Text = show ? "Kitchen (F8)" : "History (F8)";
            if (!show)
            {
                dgvKitchenQueue.Select();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F5: btnAcceptOrder.PerformClick(); return true;
                case Keys.F6: btnStartPreparing.PerformClick(); return true;
                case Keys.F7: btnMarkReady.PerformClick(); return true;
                case Keys.F8: ShowHistory(!IsShowingHistory); return true;
                default: return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private void LoadLookup()
        {
            OrderStatus? status = Ui.GetValue<OrderStatus?>(cboLookupStatus);
            bool isSearching = txtLookupSearch.Text.Trim().Length > 0;
            bool showsOpenOrders = status != null && OrderWorkflow.IsActive(status.Value);
            lookupOrders.Fill(Services.Orders.GetOrders(new OrderFilter
            {
                Status = status,
                Search = txtLookupSearch.Text,
                Date = isSearching || showsOpenOrders ? (DateTime?)null : DateTime.Today
            }).AsEnumerable().Reverse());
        }

        private void StyleQueueRow(DataGridViewRow row, KitchenTicket ticket)
        {
            bool isLate = ticket.IsLate(DateTime.Now, lateThresholdMinutes);
            row.DefaultCellStyle.BackColor = isLate ? Color.MistyRose : Color.White;
            row.DefaultCellStyle.ForeColor = isLate ? Color.Firebrick : Color.Black;
            row.DefaultCellStyle.SelectionBackColor = isLate ? Color.Firebrick : Color.FromArgb(46, 110, 46);
            row.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void ShowTicket()
        {
            KitchenTicket ticket = queue.Selected;
            lblSelectedTicket.Text = "ORDER #: " + (ticket?.Order.OrderNumber ?? "-");
            lblTicketType.Text = "Type: " + (ticket == null ? "-" : ticket.Order.Type.ToDisplay());
            txtTicketInstructions.Text = ticket?.Order.InstructionSummary.Replace("; ", Environment.NewLine);
            ShowItems(lstTicketItems, ticket);
            ShowElapsed();

            OrderStatus? status = ticket?.Order.Status;
            btnAcceptOrder.Enabled = status == OrderStatus.New;
            btnStartPreparing.Enabled = status == OrderStatus.Accepted;
            btnMarkReady.Enabled = status == OrderStatus.Preparing;
        }

        private void ShowElapsed()
        {
            KitchenTicket ticket = queue.Selected;
            lblTicketElapsed.Text = "Elapsed: " + (ticket == null ? "00:00" : ticket.GetElapsed(DateTime.Now).ToClock());
            lblTicketElapsed.ForeColor = ticket != null && ticket.IsLate(DateTime.Now, lateThresholdMinutes)
                ? Color.Firebrick
                : Color.Black;
        }

        private void ShowReadyOrder()
        {
            KitchenTicket ticket = readyOrders.Selected;
            lblReadyOrderNo.Text = "ORDER #: " + (ticket?.Order.OrderNumber ?? "-");
            lblReadyCustomer.Text = "Table / Name: " + (ticket?.Order.TableOrName ?? "-")
                + (ticket == null ? string.Empty : ticket.Order.IsPaid ? "  (Paid)" : "  (Unpaid)");
            ShowItems(lstReadyItems, ticket);
            btnMarkServed.Enabled = ticket != null && ticket.Order.Type == OrderType.DineIn;
            btnMarkPickedUp.Enabled = ticket != null && ticket.Order.Type != OrderType.DineIn;
        }

        private static void ShowItems(ListBox list, KitchenTicket ticket)
        {
            list.Items.Clear();
            if (ticket != null)
            {
                list.Items.AddRange(ticket.Order.Items.Select(item => item.ToString()).ToArray<object>());
            }
        }

        private void ShowTableAssignment()
        {
            Order order = lookupOrders.Selected;
            lblAssignOrderNo.Text = "Order #: " + (order?.OrderNumber ?? "-");
            bool canAssign = order != null && order.Type == OrderType.DineIn && OrderWorkflow.IsActive(order.Status);
            btnAssignTable.Enabled = canAssign;
            cboAssignTable.Enabled = canAssign;

            // Do not close the list while the user is choosing a table.
            if (!cboAssignTable.ContainsFocus)
            {
                Ui.SetValue(cboAssignTable, order?.TableId);
            }
        }

        private void ChangeStatus(Action<User, int> change)
        {
            Ui.Run(this, () =>
            {
                change(CurrentUser, queue.Selected.TicketId);
            });

            // Also after an error: another station may have changed the order.
            Ui.Run(this, AutoRefresh);
        }

        private void CompleteOrder()
        {
            Ui.Run(this, () => OrderActions.Complete(this, Services, CurrentUser, readyOrders.Selected.Order));
            Ui.Run(this, AutoRefresh);
        }

        private void btnAcceptOrder_Click(object sender, EventArgs e)
        {
            ChangeStatus(Services.KitchenQueue.AcceptOrder);
        }

        private void btnStartPreparing_Click(object sender, EventArgs e)
        {
            ChangeStatus(Services.KitchenQueue.StartPreparing);
        }

        private void btnMarkReady_Click(object sender, EventArgs e)
        {
            ChangeStatus(Services.KitchenQueue.MarkReady);
        }

        private void btnMarkServed_Click(object sender, EventArgs e)
        {
            CompleteOrder();
        }

        private void btnMarkPickedUp_Click(object sender, EventArgs e)
        {
            CompleteOrder();
        }

        private void btnAssignTable_Click(object sender, EventArgs e)
        {
            Ui.Run(this, () =>
            {
                Order order = lookupOrders.Selected;
                int? tableId = Ui.GetValue<int?>(cboAssignTable);
                if (tableId == null)
                {
                    throw new BusinessRuleException("Please choose a table.");
                }

                Table table = Services.Orders.GetTables().Single(t => t.TableId == tableId);
                if (tableId != order.TableId && table.IsOccupied
                    && !Ui.Confirm(this, "Table " + table.TableNumber + " already has an active order. Use it again?", "Table in use"))
                {
                    return;
                }
                Services.Orders.AssignTable(CurrentUser, order.OrderId, tableId.Value);
                btnAssignTable.Select();
                AutoRefresh();
                Ui.ShowInfo(this, "Order " + order.OrderNumber + " is now at table " + table.TableNumber + ".");
            });
        }

        private void btnLookupSearch_Click(object sender, EventArgs e)
        {
            Ui.Run(this, LoadLookup);
        }

        private void cboLookupStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Ui.Run(this, LoadLookup);
        }

        private void txtLookupSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Ui.Run(this, LoadLookup);
            }
        }

        private void btnKitchenHistory_Click(object sender, EventArgs e)
        {
            ShowHistory(!IsShowingHistory);
        }

        private void btnKitchenSignOut_Click(object sender, EventArgs e)
        {
            SignOut();
        }

        private void Clock_Tick(object sender, EventArgs e)
        {
            queue.RefreshRows();
            readyOrders.RefreshRows();
            ShowElapsed();
        }
    }
}
