using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class FrmReceiptPreview : Form
    {
        private string[] linesToPrint;
        private int nextLine;

        public FrmReceiptPreview(string receiptText)
        {
            InitializeComponent();
            rtbReceipt.Text = receiptText;
            rtbReceipt.ReadOnly = true;
            printDocumentReceipt.BeginPrint += printDocumentReceipt_BeginPrint;
        }

        public static void ShowReceipt(IWin32Window owner, AppServices services, int orderId)
        {
            Receipt receipt = services.Payments.GetReceipt(orderId);
            using (var form = new FrmReceiptPreview(services.ReceiptFormatter.Format(receipt, services.Settings.GetSettings())))
            {
                form.ShowDialog(owner);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.P))
            {
                btnPrintReceipt.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            Ui.Run(this, () => printPreviewDialogReceipt.ShowDialog(this));
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            Ui.Run(this, () =>
            {
                if (printDialogReceipt.ShowDialog(this) == DialogResult.OK)
                {
                    printDocumentReceipt.Print();
                }
            });
        }

        private void printDocumentReceipt_BeginPrint(object sender, PrintEventArgs e)
        {
            linesToPrint = rtbReceipt.Lines;
            nextLine = 0;
        }

        private void printDocumentReceipt_PrintPage(object sender, PrintPageEventArgs e)
        {
            float lineHeight = rtbReceipt.Font.GetHeight(e.Graphics);
            float y = e.MarginBounds.Top;
            while (nextLine < linesToPrint.Length && y + lineHeight <= e.MarginBounds.Bottom)
            {
                e.Graphics.DrawString(linesToPrint[nextLine], rtbReceipt.Font, Brushes.Black, e.MarginBounds.Left, y);
                y += lineHeight;
                nextLine++;
            }
            e.HasMorePages = nextLine < linesToPrint.Length;
        }
    }
}
