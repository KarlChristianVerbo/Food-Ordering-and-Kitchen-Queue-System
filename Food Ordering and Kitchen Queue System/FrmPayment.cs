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
    public partial class FrmPayment : Form
    {
        public FrmPayment()
        {
            InitializeComponent();
        }

        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (chkPrintReceipt.Checked)
            {
                using (FrmReceiptPreview receiptForm = new FrmReceiptPreview())
                {
                    receiptForm.ShowDialog(this);
                }
            }

            DialogResult = DialogResult.OK;
        }
    }
}
