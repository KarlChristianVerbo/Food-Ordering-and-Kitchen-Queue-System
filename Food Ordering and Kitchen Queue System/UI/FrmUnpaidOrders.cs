using System;
using System.Drawing;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>Lets the cashier pick the unpaid order that the customer is paying for.</summary>
    public class FrmUnpaidOrders : Form
    {
        private readonly AppServices services;
        private readonly GridBinder<Order> orders;

        public FrmUnpaidOrders(AppServices services)
        {
            this.services = services;

            Text = "Unpaid Orders";
            Font = new Font("Georgia", 9F);
            BackColor = Color.FloralWhite;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(560, 360);
            MinimumSize = new Size(480, 300);

            DataGridView grid = CreateGrid();
            orders = new GridBinder<Order>(grid, order => order.OrderId, order => new object[]
            {
                order.OrderNumber, order.Type.ToDisplay(), order.TableOrName, order.Status.ToDisplay(), Money.Format(order.Totals.Total)
            }) { SelectFirst = true };
            grid.CellDoubleClick += (sender, e) => Choose();

            var btnChoose = new Button
            {
                Text = "Pay This Order (Enter)",
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.FromArgb(0, 64, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Georgia", 9F, FontStyle.Bold)
            };
            btnChoose.Click += (sender, e) => Choose();

            Controls.Add(grid);
            Controls.Add(btnChoose);
            AcceptButton = btnChoose;
        }

        public Order SelectedOrder => orders.Selected;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Ui.Run(this, () => orders.Fill(services.Orders.GetOrders(new OrderFilter { UnpaidOnly = true })));
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter:
                    Choose();
                    return true;
                case Keys.Escape:
                    Close();
                    return true;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private void Choose()
        {
            if (orders.Selected == null)
            {
                Ui.ShowInfo(this, "There is no unpaid order to choose.");
                return;
            }
            DialogResult = DialogResult.OK;
        }

        private static DataGridView CreateGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.Gainsboro,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 34,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 64, 0);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 64, 0);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.Columns.Add("colOrderNo", "Order #");
            grid.Columns.Add("colType", "Type");
            grid.Columns.Add("colTableName", "Table / Name");
            grid.Columns.Add("colStatus", "Status");
            grid.Columns.Add("colTotal", "Total");
            return grid;
        }
    }
}
