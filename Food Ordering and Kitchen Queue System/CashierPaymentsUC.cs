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
    public partial class CashierPaymentsUC : UserControl
    {
        public CashierPaymentsUC()
        {
            InitializeComponent();
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            using (FrmPayment paymentForm = new FrmPayment())
            {
                paymentForm.ShowDialog(FindForm());
            }
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            using (FrmReceiptPreview receiptForm = new FrmReceiptPreview())
            {
                receiptForm.ShowDialog(FindForm());
            }
        }

        private void btnRequestVoidRefund_Click(object sender, EventArgs e)
        {
            using (FrmManagerAuth authForm = new FrmManagerAuth())
            {
                authForm.ShowDialog(FindForm());
            }
        }
    }
}
