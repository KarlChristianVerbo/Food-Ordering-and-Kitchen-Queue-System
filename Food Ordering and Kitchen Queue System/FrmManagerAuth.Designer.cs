namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class FrmManagerAuth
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
            this.pnlAuthHeader = new System.Windows.Forms.Panel();
            this.lblAuthHeader = new System.Windows.Forms.Label();
            this.lblAuthAction = new System.Windows.Forms.Label();
            this.lblAuthItem = new System.Windows.Forms.Label();
            this.cboAuthAction = new System.Windows.Forms.ComboBox();
            this.cboAuthItem = new System.Windows.Forms.ComboBox();
            this.lblAuthOrderNo = new System.Windows.Forms.Label();
            this.txtAuthOrderNo = new System.Windows.Forms.TextBox();
            this.lblAuthAmount = new System.Windows.Forms.Label();
            this.numAuthAmount = new System.Windows.Forms.NumericUpDown();
            this.lblAuthReason = new System.Windows.Forms.Label();
            this.cboAuthReason = new System.Windows.Forms.ComboBox();
            this.lblAuthNotes = new System.Windows.Forms.Label();
            this.txtAuthNotes = new System.Windows.Forms.TextBox();
            this.lblManagerCredentials = new System.Windows.Forms.Label();
            this.lblManagerUsername = new System.Windows.Forms.Label();
            this.txtManagerUsername = new System.Windows.Forms.TextBox();
            this.lblManagerPassword = new System.Windows.Forms.Label();
            this.txtManagerPassword = new System.Windows.Forms.TextBox();
            this.lblAuthError = new System.Windows.Forms.Label();
            this.btnAuthorize = new System.Windows.Forms.Button();
            this.btnCancelAuth = new System.Windows.Forms.Button();
            this.pnlAuthHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAuthAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAuthHeader
            // 
            this.pnlAuthHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pnlAuthHeader.Controls.Add(this.lblAuthHeader);
            this.pnlAuthHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAuthHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlAuthHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlAuthHeader.Name = "pnlAuthHeader";
            this.pnlAuthHeader.Size = new System.Drawing.Size(315, 49);
            this.pnlAuthHeader.TabIndex = 0;
            // 
            // lblAuthHeader
            // 
            this.lblAuthHeader.AutoSize = true;
            this.lblAuthHeader.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthHeader.ForeColor = System.Drawing.Color.White;
            this.lblAuthHeader.Location = new System.Drawing.Point(15, 13);
            this.lblAuthHeader.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAuthHeader.Name = "lblAuthHeader";
            this.lblAuthHeader.Size = new System.Drawing.Size(239, 23);
            this.lblAuthHeader.TabIndex = 0;
            this.lblAuthHeader.Text = "Manager Authorization";
            // 
            // lblAuthAction
            // 
            this.lblAuthAction.AutoSize = true;
            this.lblAuthAction.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthAction.Location = new System.Drawing.Point(21, 61);
            this.lblAuthAction.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAuthAction.Name = "lblAuthAction";
            this.lblAuthAction.Size = new System.Drawing.Size(45, 15);
            this.lblAuthAction.TabIndex = 1;
            this.lblAuthAction.Text = "Action";
            // 
            // lblAuthItem
            // 
            this.lblAuthItem.AutoSize = true;
            this.lblAuthItem.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthItem.Location = new System.Drawing.Point(21, 158);
            this.lblAuthItem.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAuthItem.Name = "lblAuthItem";
            this.lblAuthItem.Size = new System.Drawing.Size(45, 15);
            this.lblAuthItem.TabIndex = 1;
            this.lblAuthItem.Text = "Item (Void Item only)";
            // 
            // cboAuthAction
            // 
            this.cboAuthAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAuthAction.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAuthAction.FormattingEnabled = true;
            this.cboAuthAction.Items.AddRange(new object[] {
            "Void Order",
            "Void Item",
            "Refund"});
            this.cboAuthAction.Location = new System.Drawing.Point(22, 77);
            this.cboAuthAction.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboAuthAction.Name = "cboAuthAction";
            this.cboAuthAction.Size = new System.Drawing.Size(271, 24);
            this.cboAuthAction.TabIndex = 2;
            this.cboAuthAction.SelectionChangeCommitted += new System.EventHandler(this.cboAuthAction_SelectionChangeCommitted);
            // 
            // cboAuthItem
            // 
            this.cboAuthItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAuthItem.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAuthItem.FormattingEnabled = true;
            this.cboAuthItem.Location = new System.Drawing.Point(22, 174);
            this.cboAuthItem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboAuthItem.Name = "cboAuthItem";
            this.cboAuthItem.Size = new System.Drawing.Size(271, 24);
            this.cboAuthItem.TabIndex = 2;
            this.cboAuthItem.SelectedIndexChanged += new System.EventHandler(this.cboAuthItem_SelectedIndexChanged);
            // 
            // lblAuthOrderNo
            // 
            this.lblAuthOrderNo.AutoSize = true;
            this.lblAuthOrderNo.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthOrderNo.Location = new System.Drawing.Point(21, 110);
            this.lblAuthOrderNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAuthOrderNo.Name = "lblAuthOrderNo";
            this.lblAuthOrderNo.Size = new System.Drawing.Size(52, 15);
            this.lblAuthOrderNo.TabIndex = 3;
            this.lblAuthOrderNo.Text = "Order #";
            // 
            // txtAuthOrderNo
            // 
            this.txtAuthOrderNo.BackColor = System.Drawing.Color.White;
            this.txtAuthOrderNo.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAuthOrderNo.Location = new System.Drawing.Point(22, 126);
            this.txtAuthOrderNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAuthOrderNo.Name = "txtAuthOrderNo";
            this.txtAuthOrderNo.ReadOnly = true;
            this.txtAuthOrderNo.Size = new System.Drawing.Size(128, 23);
            this.txtAuthOrderNo.TabIndex = 4;
            this.txtAuthOrderNo.TextChanged += new System.EventHandler(this.txtAuthOrderNo_TextChanged);
            this.txtAuthOrderNo.Leave += new System.EventHandler(this.txtAuthOrderNo_Leave);
            // 
            // lblAuthAmount
            // 
            this.lblAuthAmount.AutoSize = true;
            this.lblAuthAmount.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthAmount.Location = new System.Drawing.Point(164, 110);
            this.lblAuthAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAuthAmount.Name = "lblAuthAmount";
            this.lblAuthAmount.Size = new System.Drawing.Size(76, 15);
            this.lblAuthAmount.TabIndex = 5;
            this.lblAuthAmount.Text = "Amount (₱)";
            // 
            // numAuthAmount
            // 
            this.numAuthAmount.DecimalPlaces = 2;
            this.numAuthAmount.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numAuthAmount.Location = new System.Drawing.Point(165, 126);
            this.numAuthAmount.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numAuthAmount.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numAuthAmount.Name = "numAuthAmount";
            this.numAuthAmount.Size = new System.Drawing.Size(128, 23);
            this.numAuthAmount.TabIndex = 6;
            this.numAuthAmount.ThousandsSeparator = true;
            // 
            // lblAuthReason
            // 
            this.lblAuthReason.AutoSize = true;
            this.lblAuthReason.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthReason.Location = new System.Drawing.Point(21, 206);
            this.lblAuthReason.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAuthReason.Name = "lblAuthReason";
            this.lblAuthReason.Size = new System.Drawing.Size(47, 15);
            this.lblAuthReason.TabIndex = 7;
            this.lblAuthReason.Text = "Reason";
            // 
            // cboAuthReason
            // 
            this.cboAuthReason.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAuthReason.FormattingEnabled = true;
            this.cboAuthReason.Items.AddRange(new object[] {
            "Customer request",
            "Wrong order",
            "Item unavailable",
            "Quality issue",
            "Other"});
            this.cboAuthReason.Location = new System.Drawing.Point(22, 223);
            this.cboAuthReason.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cboAuthReason.Name = "cboAuthReason";
            this.cboAuthReason.Size = new System.Drawing.Size(271, 24);
            this.cboAuthReason.TabIndex = 8;
            // 
            // lblAuthNotes
            // 
            this.lblAuthNotes.AutoSize = true;
            this.lblAuthNotes.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthNotes.Location = new System.Drawing.Point(21, 255);
            this.lblAuthNotes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAuthNotes.Name = "lblAuthNotes";
            this.lblAuthNotes.Size = new System.Drawing.Size(39, 15);
            this.lblAuthNotes.TabIndex = 9;
            this.lblAuthNotes.Text = "Notes";
            // 
            // txtAuthNotes
            // 
            this.txtAuthNotes.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAuthNotes.Location = new System.Drawing.Point(22, 271);
            this.txtAuthNotes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAuthNotes.Multiline = true;
            this.txtAuthNotes.Name = "txtAuthNotes";
            this.txtAuthNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAuthNotes.Size = new System.Drawing.Size(271, 45);
            this.txtAuthNotes.TabIndex = 10;
            // 
            // lblManagerCredentials
            // 
            this.lblManagerCredentials.AutoSize = true;
            this.lblManagerCredentials.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManagerCredentials.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblManagerCredentials.Location = new System.Drawing.Point(21, 328);
            this.lblManagerCredentials.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblManagerCredentials.Name = "lblManagerCredentials";
            this.lblManagerCredentials.Size = new System.Drawing.Size(168, 14);
            this.lblManagerCredentials.TabIndex = 11;
            this.lblManagerCredentials.Text = "MANAGER CREDENTIALS";
            // 
            // lblManagerUsername
            // 
            this.lblManagerUsername.AutoSize = true;
            this.lblManagerUsername.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManagerUsername.Location = new System.Drawing.Point(21, 347);
            this.lblManagerUsername.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblManagerUsername.Name = "lblManagerUsername";
            this.lblManagerUsername.Size = new System.Drawing.Size(66, 15);
            this.lblManagerUsername.TabIndex = 12;
            this.lblManagerUsername.Text = "Username";
            // 
            // txtManagerUsername
            // 
            this.txtManagerUsername.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtManagerUsername.Location = new System.Drawing.Point(22, 363);
            this.txtManagerUsername.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtManagerUsername.Name = "txtManagerUsername";
            this.txtManagerUsername.Size = new System.Drawing.Size(128, 23);
            this.txtManagerUsername.TabIndex = 13;
            // 
            // lblManagerPassword
            // 
            this.lblManagerPassword.AutoSize = true;
            this.lblManagerPassword.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManagerPassword.Location = new System.Drawing.Point(164, 347);
            this.lblManagerPassword.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblManagerPassword.Name = "lblManagerPassword";
            this.lblManagerPassword.Size = new System.Drawing.Size(60, 15);
            this.lblManagerPassword.TabIndex = 14;
            this.lblManagerPassword.Text = "Password";
            // 
            // txtManagerPassword
            // 
            this.txtManagerPassword.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtManagerPassword.Location = new System.Drawing.Point(165, 363);
            this.txtManagerPassword.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtManagerPassword.Name = "txtManagerPassword";
            this.txtManagerPassword.Size = new System.Drawing.Size(128, 23);
            this.txtManagerPassword.TabIndex = 15;
            this.txtManagerPassword.UseSystemPasswordChar = true;
            // 
            // lblAuthError
            // 
            this.lblAuthError.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthError.ForeColor = System.Drawing.Color.Firebrick;
            this.lblAuthError.Location = new System.Drawing.Point(21, 393);
            this.lblAuthError.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAuthError.Name = "lblAuthError";
            this.lblAuthError.Size = new System.Drawing.Size(270, 18);
            this.lblAuthError.TabIndex = 16;
            // 
            // btnAuthorize
            // 
            this.btnAuthorize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAuthorize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAuthorize.FlatAppearance.BorderSize = 0;
            this.btnAuthorize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAuthorize.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAuthorize.ForeColor = System.Drawing.Color.White;
            this.btnAuthorize.Location = new System.Drawing.Point(22, 426);
            this.btnAuthorize.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAuthorize.Name = "btnAuthorize";
            this.btnAuthorize.Size = new System.Drawing.Size(131, 34);
            this.btnAuthorize.TabIndex = 17;
            this.btnAuthorize.Text = "Authorize (Enter)";
            this.btnAuthorize.UseVisualStyleBackColor = false;
            this.btnAuthorize.Click += new System.EventHandler(this.btnAuthorize_Click);
            // 
            // btnCancelAuth
            // 
            this.btnCancelAuth.BackColor = System.Drawing.Color.White;
            this.btnCancelAuth.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelAuth.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelAuth.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCancelAuth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelAuth.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelAuth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCancelAuth.Location = new System.Drawing.Point(161, 426);
            this.btnCancelAuth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancelAuth.Name = "btnCancelAuth";
            this.btnCancelAuth.Size = new System.Drawing.Size(131, 34);
            this.btnCancelAuth.TabIndex = 18;
            this.btnCancelAuth.Text = "Cancel (Esc)";
            this.btnCancelAuth.UseVisualStyleBackColor = false;
            // 
            // FrmManagerAuth
            // 
            this.AcceptButton = this.btnAuthorize;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.CancelButton = this.btnCancelAuth;
            this.ClientSize = new System.Drawing.Size(315, 479);
            this.Controls.Add(this.pnlAuthHeader);
            this.Controls.Add(this.lblAuthAction);
            this.Controls.Add(this.lblAuthItem);
            this.Controls.Add(this.cboAuthAction);
            this.Controls.Add(this.cboAuthItem);
            this.Controls.Add(this.lblAuthOrderNo);
            this.Controls.Add(this.txtAuthOrderNo);
            this.Controls.Add(this.lblAuthAmount);
            this.Controls.Add(this.numAuthAmount);
            this.Controls.Add(this.lblAuthReason);
            this.Controls.Add(this.cboAuthReason);
            this.Controls.Add(this.lblAuthNotes);
            this.Controls.Add(this.txtAuthNotes);
            this.Controls.Add(this.lblManagerCredentials);
            this.Controls.Add(this.lblManagerUsername);
            this.Controls.Add(this.txtManagerUsername);
            this.Controls.Add(this.lblManagerPassword);
            this.Controls.Add(this.txtManagerPassword);
            this.Controls.Add(this.lblAuthError);
            this.Controls.Add(this.btnAuthorize);
            this.Controls.Add(this.btnCancelAuth);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmManagerAuth";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manager Authorization";
            this.pnlAuthHeader.ResumeLayout(false);
            this.pnlAuthHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAuthAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlAuthHeader;
        private System.Windows.Forms.Label lblAuthHeader;
        private System.Windows.Forms.Label lblAuthAction;
        private System.Windows.Forms.Label lblAuthItem;
        private System.Windows.Forms.ComboBox cboAuthAction;
        private System.Windows.Forms.ComboBox cboAuthItem;
        private System.Windows.Forms.Label lblAuthOrderNo;
        private System.Windows.Forms.TextBox txtAuthOrderNo;
        private System.Windows.Forms.Label lblAuthAmount;
        private System.Windows.Forms.NumericUpDown numAuthAmount;
        private System.Windows.Forms.Label lblAuthReason;
        private System.Windows.Forms.ComboBox cboAuthReason;
        private System.Windows.Forms.Label lblAuthNotes;
        private System.Windows.Forms.TextBox txtAuthNotes;
        private System.Windows.Forms.Label lblManagerCredentials;
        private System.Windows.Forms.Label lblManagerUsername;
        private System.Windows.Forms.TextBox txtManagerUsername;
        private System.Windows.Forms.Label lblManagerPassword;
        private System.Windows.Forms.TextBox txtManagerPassword;
        private System.Windows.Forms.Label lblAuthError;
        private System.Windows.Forms.Button btnAuthorize;
        private System.Windows.Forms.Button btnCancelAuth;
    }
}
