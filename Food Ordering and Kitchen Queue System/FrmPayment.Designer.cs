namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class FrmPayment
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
            this.pnlPaymentHeader = new System.Windows.Forms.Panel();
            this.lblPaymentHeader = new System.Windows.Forms.Label();
            this.lblPayOrderNoCaption = new System.Windows.Forms.Label();
            this.lblPayOrderNo = new System.Windows.Forms.Label();
            this.lblAmountDueCaption = new System.Windows.Forms.Label();
            this.lblAmountDue = new System.Windows.Forms.Label();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.cboPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblAmountTendered = new System.Windows.Forms.Label();
            this.numAmountTendered = new System.Windows.Forms.NumericUpDown();
            this.lblReferenceNo = new System.Windows.Forms.Label();
            this.txtReferenceNo = new System.Windows.Forms.TextBox();
            this.lblChangeCaption = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.chkPrintReceipt = new System.Windows.Forms.CheckBox();
            this.btnConfirmPayment = new System.Windows.Forms.Button();
            this.btnCancelPayment = new System.Windows.Forms.Button();
            this.pnlPaymentHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountTendered)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPaymentHeader
            // 
            this.pnlPaymentHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pnlPaymentHeader.Controls.Add(this.lblPaymentHeader);
            this.pnlPaymentHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPaymentHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlPaymentHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlPaymentHeader.Name = "pnlPaymentHeader";
            this.pnlPaymentHeader.Size = new System.Drawing.Size(315, 49);
            this.pnlPaymentHeader.TabIndex = 0;
            // 
            // lblPaymentHeader
            // 
            this.lblPaymentHeader.AutoSize = true;
            this.lblPaymentHeader.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentHeader.ForeColor = System.Drawing.Color.White;
            this.lblPaymentHeader.Location = new System.Drawing.Point(15, 13);
            this.lblPaymentHeader.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPaymentHeader.Name = "lblPaymentHeader";
            this.lblPaymentHeader.Size = new System.Drawing.Size(172, 23);
            this.lblPaymentHeader.TabIndex = 0;
            this.lblPaymentHeader.Text = "Record Payment";
            // 
            // lblPayOrderNoCaption
            // 
            this.lblPayOrderNoCaption.AutoSize = true;
            this.lblPayOrderNoCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayOrderNoCaption.Location = new System.Drawing.Point(22, 65);
            this.lblPayOrderNoCaption.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPayOrderNoCaption.Name = "lblPayOrderNoCaption";
            this.lblPayOrderNoCaption.Size = new System.Drawing.Size(52, 15);
            this.lblPayOrderNoCaption.TabIndex = 1;
            this.lblPayOrderNoCaption.Text = "Order #";
            // 
            // lblPayOrderNo
            // 
            this.lblPayOrderNo.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayOrderNo.Location = new System.Drawing.Point(188, 65);
            this.lblPayOrderNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPayOrderNo.Name = "lblPayOrderNo";
            this.lblPayOrderNo.Size = new System.Drawing.Size(105, 18);
            this.lblPayOrderNo.TabIndex = 2;
            this.lblPayOrderNo.Text = "-";
            this.lblPayOrderNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAmountDueCaption
            // 
            this.lblAmountDueCaption.AutoSize = true;
            this.lblAmountDueCaption.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmountDueCaption.Location = new System.Drawing.Point(22, 93);
            this.lblAmountDueCaption.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAmountDueCaption.Name = "lblAmountDueCaption";
            this.lblAmountDueCaption.Size = new System.Drawing.Size(103, 18);
            this.lblAmountDueCaption.TabIndex = 3;
            this.lblAmountDueCaption.Text = "Amount Due";
            // 
            // lblAmountDue
            // 
            this.lblAmountDue.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmountDue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblAmountDue.Location = new System.Drawing.Point(142, 90);
            this.lblAmountDue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAmountDue.Name = "lblAmountDue";
            this.lblAmountDue.Size = new System.Drawing.Size(150, 23);
            this.lblAmountDue.TabIndex = 4;
            this.lblAmountDue.Text = "₱ 0.00";
            this.lblAmountDue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentMethod.Location = new System.Drawing.Point(21, 128);
            this.lblPaymentMethod.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(106, 15);
            this.lblPaymentMethod.TabIndex = 5;
            this.lblPaymentMethod.Text = "Payment Method";
            // 
            // cboPaymentMethod
            // 
            this.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaymentMethod.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPaymentMethod.FormattingEnabled = true;
            this.cboPaymentMethod.Items.AddRange(new object[] {
            "Cash",
            "GCash",
            "Maya",
            "Credit / Debit Card"});
            this.cboPaymentMethod.Location = new System.Drawing.Point(22, 145);
            this.cboPaymentMethod.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboPaymentMethod.Name = "cboPaymentMethod";
            this.cboPaymentMethod.Size = new System.Drawing.Size(271, 24);
            this.cboPaymentMethod.TabIndex = 6;
            this.cboPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.cboPaymentMethod_SelectedIndexChanged);
            // 
            // lblAmountTendered
            // 
            this.lblAmountTendered.AutoSize = true;
            this.lblAmountTendered.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmountTendered.Location = new System.Drawing.Point(21, 177);
            this.lblAmountTendered.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAmountTendered.Name = "lblAmountTendered";
            this.lblAmountTendered.Size = new System.Drawing.Size(112, 15);
            this.lblAmountTendered.TabIndex = 7;
            this.lblAmountTendered.Text = "Amount Tendered";
            // 
            // numAmountTendered
            // 
            this.numAmountTendered.DecimalPlaces = 2;
            this.numAmountTendered.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numAmountTendered.Location = new System.Drawing.Point(22, 193);
            this.numAmountTendered.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numAmountTendered.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numAmountTendered.Name = "numAmountTendered";
            this.numAmountTendered.Size = new System.Drawing.Size(270, 26);
            this.numAmountTendered.TabIndex = 8;
            this.numAmountTendered.ThousandsSeparator = true;
            this.numAmountTendered.ValueChanged += new System.EventHandler(this.numAmountTendered_ValueChanged);
            this.numAmountTendered.KeyUp += new System.Windows.Forms.KeyEventHandler(this.numAmountTendered_KeyUp);
            // 
            // lblReferenceNo
            // 
            this.lblReferenceNo.AutoSize = true;
            this.lblReferenceNo.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReferenceNo.Location = new System.Drawing.Point(21, 226);
            this.lblReferenceNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblReferenceNo.Name = "lblReferenceNo";
            this.lblReferenceNo.Size = new System.Drawing.Size(212, 15);
            this.lblReferenceNo.TabIndex = 9;
            this.lblReferenceNo.Text = "Reference No. (non-cash payments)";
            // 
            // txtReferenceNo
            // 
            this.txtReferenceNo.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReferenceNo.Location = new System.Drawing.Point(22, 242);
            this.txtReferenceNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtReferenceNo.Name = "txtReferenceNo";
            this.txtReferenceNo.Size = new System.Drawing.Size(271, 23);
            this.txtReferenceNo.TabIndex = 10;
            // 
            // lblChangeCaption
            // 
            this.lblChangeCaption.AutoSize = true;
            this.lblChangeCaption.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChangeCaption.Location = new System.Drawing.Point(22, 280);
            this.lblChangeCaption.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblChangeCaption.Name = "lblChangeCaption";
            this.lblChangeCaption.Size = new System.Drawing.Size(64, 18);
            this.lblChangeCaption.TabIndex = 11;
            this.lblChangeCaption.Text = "Change";
            // 
            // lblChange
            // 
            this.lblChange.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChange.Location = new System.Drawing.Point(142, 277);
            this.lblChange.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(150, 23);
            this.lblChange.TabIndex = 12;
            this.lblChange.Text = "₱ 0.00";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkPrintReceipt
            // 
            this.chkPrintReceipt.AutoSize = true;
            this.chkPrintReceipt.Checked = true;
            this.chkPrintReceipt.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPrintReceipt.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPrintReceipt.Location = new System.Drawing.Point(22, 309);
            this.chkPrintReceipt.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkPrintReceipt.Name = "chkPrintReceipt";
            this.chkPrintReceipt.Size = new System.Drawing.Size(187, 19);
            this.chkPrintReceipt.TabIndex = 13;
            this.chkPrintReceipt.Text = "Show receipt after payment";
            this.chkPrintReceipt.UseVisualStyleBackColor = true;
            // 
            // btnConfirmPayment
            // 
            this.btnConfirmPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConfirmPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmPayment.FlatAppearance.BorderSize = 0;
            this.btnConfirmPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmPayment.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmPayment.ForeColor = System.Drawing.Color.White;
            this.btnConfirmPayment.Location = new System.Drawing.Point(22, 337);
            this.btnConfirmPayment.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnConfirmPayment.Name = "btnConfirmPayment";
            this.btnConfirmPayment.Size = new System.Drawing.Size(131, 34);
            this.btnConfirmPayment.TabIndex = 14;
            this.btnConfirmPayment.Text = "Confirm (Enter)";
            this.btnConfirmPayment.UseVisualStyleBackColor = false;
            this.btnConfirmPayment.Click += new System.EventHandler(this.btnConfirmPayment_Click);
            // 
            // btnCancelPayment
            // 
            this.btnCancelPayment.BackColor = System.Drawing.Color.White;
            this.btnCancelPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelPayment.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelPayment.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCancelPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelPayment.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCancelPayment.Location = new System.Drawing.Point(161, 337);
            this.btnCancelPayment.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancelPayment.Name = "btnCancelPayment";
            this.btnCancelPayment.Size = new System.Drawing.Size(131, 34);
            this.btnCancelPayment.TabIndex = 15;
            this.btnCancelPayment.Text = "Cancel (Esc)";
            this.btnCancelPayment.UseVisualStyleBackColor = false;
            // 
            // FrmPayment
            // 
            this.AcceptButton = this.btnConfirmPayment;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.CancelButton = this.btnCancelPayment;
            this.ClientSize = new System.Drawing.Size(315, 386);
            this.Controls.Add(this.pnlPaymentHeader);
            this.Controls.Add(this.lblPayOrderNoCaption);
            this.Controls.Add(this.lblPayOrderNo);
            this.Controls.Add(this.lblAmountDueCaption);
            this.Controls.Add(this.lblAmountDue);
            this.Controls.Add(this.lblPaymentMethod);
            this.Controls.Add(this.cboPaymentMethod);
            this.Controls.Add(this.lblAmountTendered);
            this.Controls.Add(this.numAmountTendered);
            this.Controls.Add(this.lblReferenceNo);
            this.Controls.Add(this.txtReferenceNo);
            this.Controls.Add(this.lblChangeCaption);
            this.Controls.Add(this.lblChange);
            this.Controls.Add(this.chkPrintReceipt);
            this.Controls.Add(this.btnConfirmPayment);
            this.Controls.Add(this.btnCancelPayment);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPayment";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payment";
            this.pnlPaymentHeader.ResumeLayout(false);
            this.pnlPaymentHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountTendered)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlPaymentHeader;
        private System.Windows.Forms.Label lblPaymentHeader;
        private System.Windows.Forms.Label lblPayOrderNoCaption;
        private System.Windows.Forms.Label lblPayOrderNo;
        private System.Windows.Forms.Label lblAmountDueCaption;
        private System.Windows.Forms.Label lblAmountDue;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cboPaymentMethod;
        private System.Windows.Forms.Label lblAmountTendered;
        private System.Windows.Forms.NumericUpDown numAmountTendered;
        private System.Windows.Forms.Label lblReferenceNo;
        private System.Windows.Forms.TextBox txtReferenceNo;
        private System.Windows.Forms.Label lblChangeCaption;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.CheckBox chkPrintReceipt;
        private System.Windows.Forms.Button btnConfirmPayment;
        private System.Windows.Forms.Button btnCancelPayment;
    }
}
