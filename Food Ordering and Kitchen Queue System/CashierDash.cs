using System;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class CashierDash : DashboardBase
    {
        public CashierDash(AppServices services, User currentUser) : base(services, currentUser)
        {
            InitializeComponent();
            MinimumSize = Size;
        }

        protected override Panel PageHost => pnlContent;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ShowPage(new CashierOrderUC());
        }

        public void EditOrder(int orderId)
        {
            ShowPage(new CashierOrderUC(orderId));
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            ShowPage(new CashierOrderUC());
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            ShowPage(new CashierOrdersUC());
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            ShowPage(new CashierPaymentsUC());
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            SignOut();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F1: btnNewOrder.PerformClick(); return true;
                case Keys.F2: btnOrders.PerformClick(); return true;
                case Keys.F3: btnPayments.PerformClick(); return true;
                default: return base.ProcessCmdKey(ref msg, keyData);
            }
        }
    }
}
