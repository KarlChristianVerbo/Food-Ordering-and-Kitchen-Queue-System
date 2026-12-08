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
    public partial class CashierOrderUC : UserControl
    {
        public CashierOrderUC()
        {
            InitializeComponent();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            using (FrmPayment paymentForm = new FrmPayment())
            {
                paymentForm.ShowDialog(FindForm());
            }
        }
    }
}
