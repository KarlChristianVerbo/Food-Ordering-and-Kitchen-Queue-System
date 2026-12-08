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
    public partial class FrmReceiptPreview : Form
    {
        public FrmReceiptPreview()
        {
            InitializeComponent();
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            try
            {
                printPreviewDialogReceipt.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open the print preview.\n" + ex.Message, "Print",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Printing is not available yet.", "Print",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void printDocumentReceipt_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(rtbReceipt.Text, rtbReceipt.Font, Brushes.Black, e.MarginBounds);
        }
    }
}
