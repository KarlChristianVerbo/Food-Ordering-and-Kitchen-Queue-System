using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class CashierDash : Form
    {
        public CashierDash()
        {
            InitializeComponent();
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            ShowNewOrderPage();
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
            if (MessageBox.Show("Are you sure you want to sign out?", "Sign Out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        public void ShowNewOrderPage()
        {
            ShowPage(new CashierOrderUC());
        }

        private void ShowPage(UserControl page)
        {
            while (pnlContent.Controls.Count > 0)
            {
                pnlContent.Controls[0].Dispose();
            }

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }
    }
}
