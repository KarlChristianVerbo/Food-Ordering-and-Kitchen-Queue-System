namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class FrmReceiptPreview
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlReceiptPaper = new System.Windows.Forms.Panel();
            this.rtbReceipt = new System.Windows.Forms.RichTextBox();
            this.pnlReceiptButtons = new System.Windows.Forms.Panel();
            this.btnPrintReceipt = new System.Windows.Forms.Button();
            this.btnPrintPreview = new System.Windows.Forms.Button();
            this.btnCloseReceipt = new System.Windows.Forms.Button();
            this.pnlReceiptHeader = new System.Windows.Forms.Panel();
            this.lblReceiptHeader = new System.Windows.Forms.Label();
            this.printDocumentReceipt = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialogReceipt = new System.Windows.Forms.PrintPreviewDialog();
            this.printDialogReceipt = new System.Windows.Forms.PrintDialog();
            this.pnlReceiptPaper.SuspendLayout();
            this.pnlReceiptButtons.SuspendLayout();
            this.pnlReceiptHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlReceiptPaper
            // 
            this.pnlReceiptPaper.BackColor = System.Drawing.Color.White;
            this.pnlReceiptPaper.Controls.Add(this.rtbReceipt);
            this.pnlReceiptPaper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReceiptPaper.Location = new System.Drawing.Point(0, 60);
            this.pnlReceiptPaper.Name = "pnlReceiptPaper";
            this.pnlReceiptPaper.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.pnlReceiptPaper.Size = new System.Drawing.Size(420, 500);
            this.pnlReceiptPaper.TabIndex = 0;
            // 
            // rtbReceipt
            // 
            this.rtbReceipt.BackColor = System.Drawing.Color.White;
            this.rtbReceipt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbReceipt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbReceipt.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbReceipt.Location = new System.Drawing.Point(20, 15);
            this.rtbReceipt.Name = "rtbReceipt";
            this.rtbReceipt.ReadOnly = true;
            this.rtbReceipt.Size = new System.Drawing.Size(380, 470);
            this.rtbReceipt.TabIndex = 0;
            this.rtbReceipt.Text = "            ORDERNAMO\n   \"Feeding you like family.\"\n--------------------------------\nOrder #: ----        Dine-in\nTable  : --          Cashier: --\nDate   : --/--/----  --:-- --\n--------------------------------\nQty  Item                 Amount\n--------------------------------\n\n\n--------------------------------\nSubtotal                    0.00\nDiscount                    0.00\nTax                         0.00\nTOTAL                       0.00\n\nPayment (Cash)              0.00\nChange                      0.00\n--------------------------------\n     Thank you! Come again.";
            // 
            // pnlReceiptButtons
            // 
            this.pnlReceiptButtons.Controls.Add(this.btnPrintReceipt);
            this.pnlReceiptButtons.Controls.Add(this.btnPrintPreview);
            this.pnlReceiptButtons.Controls.Add(this.btnCloseReceipt);
            this.pnlReceiptButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlReceiptButtons.Location = new System.Drawing.Point(0, 560);
            this.pnlReceiptButtons.Name = "pnlReceiptButtons";
            this.pnlReceiptButtons.Size = new System.Drawing.Size(420, 60);
            this.pnlReceiptButtons.TabIndex = 1;
            // 
            // btnPrintReceipt
            // 
            this.btnPrintReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPrintReceipt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReceipt.FlatAppearance.BorderSize = 0;
            this.btnPrintReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReceipt.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReceipt.ForeColor = System.Drawing.Color.White;
            this.btnPrintReceipt.Location = new System.Drawing.Point(15, 12);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Size = new System.Drawing.Size(140, 36);
            this.btnPrintReceipt.TabIndex = 0;
            this.btnPrintReceipt.Text = "Print (Ctrl+P)";
            this.btnPrintReceipt.UseVisualStyleBackColor = false;
            this.btnPrintReceipt.Click += new System.EventHandler(this.btnPrintReceipt_Click);
            // 
            // btnPrintPreview
            // 
            this.btnPrintPreview.BackColor = System.Drawing.Color.White;
            this.btnPrintPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintPreview.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPrintPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintPreview.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPrintPreview.Location = new System.Drawing.Point(163, 12);
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new System.Drawing.Size(110, 36);
            this.btnPrintPreview.TabIndex = 1;
            this.btnPrintPreview.Text = "Preview";
            this.btnPrintPreview.UseVisualStyleBackColor = false;
            this.btnPrintPreview.Click += new System.EventHandler(this.btnPrintPreview_Click);
            // 
            // btnCloseReceipt
            // 
            this.btnCloseReceipt.BackColor = System.Drawing.Color.White;
            this.btnCloseReceipt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCloseReceipt.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCloseReceipt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCloseReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCloseReceipt.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseReceipt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCloseReceipt.Location = new System.Drawing.Point(281, 12);
            this.btnCloseReceipt.Name = "btnCloseReceipt";
            this.btnCloseReceipt.Size = new System.Drawing.Size(124, 36);
            this.btnCloseReceipt.TabIndex = 2;
            this.btnCloseReceipt.Text = "Close (Esc)";
            this.btnCloseReceipt.UseVisualStyleBackColor = false;
            // 
            // pnlReceiptHeader
            // 
            this.pnlReceiptHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pnlReceiptHeader.Controls.Add(this.lblReceiptHeader);
            this.pnlReceiptHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReceiptHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlReceiptHeader.Name = "pnlReceiptHeader";
            this.pnlReceiptHeader.Size = new System.Drawing.Size(420, 60);
            this.pnlReceiptHeader.TabIndex = 2;
            // 
            // lblReceiptHeader
            // 
            this.lblReceiptHeader.AutoSize = true;
            this.lblReceiptHeader.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiptHeader.ForeColor = System.Drawing.Color.White;
            this.lblReceiptHeader.Location = new System.Drawing.Point(20, 16);
            this.lblReceiptHeader.Name = "lblReceiptHeader";
            this.lblReceiptHeader.Size = new System.Drawing.Size(206, 28);
            this.lblReceiptHeader.TabIndex = 0;
            this.lblReceiptHeader.Text = "Receipt Preview";
            // 
            // printDocumentReceipt
            // 
            this.printDocumentReceipt.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocumentReceipt_PrintPage);
            // 
            // printPreviewDialogReceipt
            // 
            this.printPreviewDialogReceipt.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialogReceipt.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialogReceipt.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialogReceipt.Document = this.printDocumentReceipt;
            this.printPreviewDialogReceipt.Enabled = true;
            this.printPreviewDialogReceipt.Name = "printPreviewDialogReceipt";
            this.printPreviewDialogReceipt.Visible = false;
            // 
            // printDialogReceipt
            // 
            this.printDialogReceipt.Document = this.printDocumentReceipt;
            this.printDialogReceipt.UseEXDialog = true;
            // 
            // FrmReceiptPreview
            // 
            this.AcceptButton = this.btnPrintReceipt;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.CancelButton = this.btnCloseReceipt;
            this.ClientSize = new System.Drawing.Size(420, 620);
            this.Controls.Add(this.pnlReceiptPaper);
            this.Controls.Add(this.pnlReceiptButtons);
            this.Controls.Add(this.pnlReceiptHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmReceiptPreview";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Receipt Preview";
            this.pnlReceiptPaper.ResumeLayout(false);
            this.pnlReceiptPaper.PerformLayout();
            this.pnlReceiptButtons.ResumeLayout(false);
            this.pnlReceiptButtons.PerformLayout();
            this.pnlReceiptHeader.ResumeLayout(false);
            this.pnlReceiptHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlReceiptPaper;
        private System.Windows.Forms.RichTextBox rtbReceipt;
        private System.Windows.Forms.Panel pnlReceiptButtons;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.Button btnPrintPreview;
        private System.Windows.Forms.Button btnCloseReceipt;
        private System.Windows.Forms.Panel pnlReceiptHeader;
        private System.Windows.Forms.Label lblReceiptHeader;
        private System.Drawing.Printing.PrintDocument printDocumentReceipt;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialogReceipt;
        private System.Windows.Forms.PrintDialog printDialogReceipt;
    }
}
