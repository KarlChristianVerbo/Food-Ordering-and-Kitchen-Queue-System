namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class CashierPaymentsUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlPaymentFilters = new System.Windows.Forms.Panel();
            this.lblPaymentSearch = new System.Windows.Forms.Label();
            this.txtPaymentSearch = new System.Windows.Forms.TextBox();
            this.lblPaymentDate = new System.Windows.Forms.Label();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.lblPaymentMethodFilter = new System.Windows.Forms.Label();
            this.cboPaymentMethodFilter = new System.Windows.Forms.ComboBox();
            this.btnSearchPayments = new System.Windows.Forms.Button();
            this.btnRefreshPayments = new System.Windows.Forms.Button();
            this.lblPaymentsTitle = new System.Windows.Forms.Label();
            this.pnlPayments = new System.Windows.Forms.Panel();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.colPaymentsOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaymentsReceiptNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaymentsMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaymentsAmountDue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaymentsTendered = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaymentsChange = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaymentsReceivedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaymentsPaidAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRefundsTitle = new System.Windows.Forms.Label();
            this.pnlRefunds = new System.Windows.Forms.Panel();
            this.dgvRefunds = new System.Windows.Forms.DataGridView();
            this.colRefundsOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRefundsType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRefundsAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRefundsReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRefundsAuthorizedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRefundsStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRefundsDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRecordPayment = new System.Windows.Forms.Button();
            this.btnPrintReceipt = new System.Windows.Forms.Button();
            this.btnRequestVoidRefund = new System.Windows.Forms.Button();
            this.pnlPaymentFilters.SuspendLayout();
            this.pnlPayments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.pnlRefunds.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRefunds)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.DimGray;
            this.lblWelcome.Location = new System.Drawing.Point(32, 18);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(143, 18);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Cashier";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(28, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(291, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Payments && Receipts";
            // 
            // pnlPaymentFilters
            // 
            this.pnlPaymentFilters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPaymentFilters.BackColor = System.Drawing.Color.White;
            this.pnlPaymentFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPaymentFilters.Controls.Add(this.lblPaymentSearch);
            this.pnlPaymentFilters.Controls.Add(this.txtPaymentSearch);
            this.pnlPaymentFilters.Controls.Add(this.lblPaymentDate);
            this.pnlPaymentFilters.Controls.Add(this.dtpPaymentDate);
            this.pnlPaymentFilters.Controls.Add(this.lblPaymentMethodFilter);
            this.pnlPaymentFilters.Controls.Add(this.cboPaymentMethodFilter);
            this.pnlPaymentFilters.Controls.Add(this.btnSearchPayments);
            this.pnlPaymentFilters.Controls.Add(this.btnRefreshPayments);
            this.pnlPaymentFilters.Location = new System.Drawing.Point(30, 85);
            this.pnlPaymentFilters.Name = "pnlPaymentFilters";
            this.pnlPaymentFilters.Size = new System.Drawing.Size(945, 60);
            this.pnlPaymentFilters.TabIndex = 2;
            // 
            // lblPaymentSearch
            // 
            this.lblPaymentSearch.AutoSize = true;
            this.lblPaymentSearch.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentSearch.Location = new System.Drawing.Point(12, 20);
            this.lblPaymentSearch.Name = "lblPaymentSearch";
            this.lblPaymentSearch.Size = new System.Drawing.Size(66, 18);
            this.lblPaymentSearch.TabIndex = 0;
            this.lblPaymentSearch.Text = "Order #";
            // 
            // txtPaymentSearch
            // 
            this.txtPaymentSearch.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaymentSearch.Location = new System.Drawing.Point(80, 16);
            this.txtPaymentSearch.Name = "txtPaymentSearch";
            this.txtPaymentSearch.Size = new System.Drawing.Size(180, 27);
            this.txtPaymentSearch.TabIndex = 1;
            this.txtPaymentSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPaymentSearch_KeyDown);
            // 
            // lblPaymentDate
            // 
            this.lblPaymentDate.AutoSize = true;
            this.lblPaymentDate.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentDate.Location = new System.Drawing.Point(280, 20);
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.Size = new System.Drawing.Size(40, 18);
            this.lblPaymentDate.TabIndex = 2;
            this.lblPaymentDate.Text = "Date";
            // 
            // dtpPaymentDate
            // 
            this.dtpPaymentDate.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPaymentDate.Location = new System.Drawing.Point(325, 16);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.Size = new System.Drawing.Size(130, 27);
            this.dtpPaymentDate.TabIndex = 3;
            this.dtpPaymentDate.CloseUp += new System.EventHandler(this.Filter_Changed);
            // 
            // lblPaymentMethodFilter
            // 
            this.lblPaymentMethodFilter.AutoSize = true;
            this.lblPaymentMethodFilter.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentMethodFilter.Location = new System.Drawing.Point(475, 20);
            this.lblPaymentMethodFilter.Name = "lblPaymentMethodFilter";
            this.lblPaymentMethodFilter.Size = new System.Drawing.Size(57, 18);
            this.lblPaymentMethodFilter.TabIndex = 4;
            this.lblPaymentMethodFilter.Text = "Method";
            // 
            // cboPaymentMethodFilter
            // 
            this.cboPaymentMethodFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaymentMethodFilter.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPaymentMethodFilter.FormattingEnabled = true;
            this.cboPaymentMethodFilter.Items.AddRange(new object[] {
            "All Methods",
            "Cash",
            "GCash",
            "Maya",
            "Credit / Debit Card"});
            this.cboPaymentMethodFilter.Location = new System.Drawing.Point(540, 15);
            this.cboPaymentMethodFilter.Name = "cboPaymentMethodFilter";
            this.cboPaymentMethodFilter.Size = new System.Drawing.Size(170, 28);
            this.cboPaymentMethodFilter.TabIndex = 5;
            this.cboPaymentMethodFilter.SelectionChangeCommitted += new System.EventHandler(this.Filter_Changed);
            // 
            // btnSearchPayments
            // 
            this.btnSearchPayments.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnSearchPayments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchPayments.FlatAppearance.BorderSize = 0;
            this.btnSearchPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchPayments.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchPayments.ForeColor = System.Drawing.Color.White;
            this.btnSearchPayments.Location = new System.Drawing.Point(725, 13);
            this.btnSearchPayments.Name = "btnSearchPayments";
            this.btnSearchPayments.Size = new System.Drawing.Size(100, 34);
            this.btnSearchPayments.TabIndex = 6;
            this.btnSearchPayments.Text = "Search";
            this.btnSearchPayments.UseVisualStyleBackColor = false;
            this.btnSearchPayments.Click += new System.EventHandler(this.Filter_Changed);
            // 
            // btnRefreshPayments
            // 
            this.btnRefreshPayments.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshPayments.BackColor = System.Drawing.Color.White;
            this.btnRefreshPayments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshPayments.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnRefreshPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshPayments.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshPayments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnRefreshPayments.Location = new System.Drawing.Point(832, 13);
            this.btnRefreshPayments.Name = "btnRefreshPayments";
            this.btnRefreshPayments.Size = new System.Drawing.Size(100, 34);
            this.btnRefreshPayments.TabIndex = 7;
            this.btnRefreshPayments.Text = "Refresh";
            this.btnRefreshPayments.UseVisualStyleBackColor = false;
            this.btnRefreshPayments.Click += new System.EventHandler(this.btnRefreshPayments_Click);
            // 
            // lblPaymentsTitle
            // 
            this.lblPaymentsTitle.AutoSize = true;
            this.lblPaymentsTitle.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentsTitle.Location = new System.Drawing.Point(30, 155);
            this.lblPaymentsTitle.Name = "lblPaymentsTitle";
            this.lblPaymentsTitle.Size = new System.Drawing.Size(117, 16);
            this.lblPaymentsTitle.TabIndex = 3;
            this.lblPaymentsTitle.Text = "PAYMENT HISTORY";
            // 
            // pnlPayments
            // 
            this.pnlPayments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPayments.BackColor = System.Drawing.Color.White;
            this.pnlPayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPayments.Controls.Add(this.dgvPayments);
            this.pnlPayments.Location = new System.Drawing.Point(30, 175);
            this.pnlPayments.Name = "pnlPayments";
            this.pnlPayments.Size = new System.Drawing.Size(945, 210);
            this.pnlPayments.TabIndex = 4;
            // 
            // dgvPayments
            // 
            this.dgvPayments.AllowUserToAddRows = false;
            this.dgvPayments.AllowUserToDeleteRows = false;
            this.dgvPayments.AllowUserToResizeRows = false;
            this.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayments.BackgroundColor = System.Drawing.Color.White;
            this.dgvPayments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPayments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPayments.ColumnHeadersHeight = 36;
            this.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPayments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPaymentsOrderNo,
            this.colPaymentsReceiptNo,
            this.colPaymentsMethod,
            this.colPaymentsAmountDue,
            this.colPaymentsTendered,
            this.colPaymentsChange,
            this.colPaymentsReceivedBy,
            this.colPaymentsPaidAt});
            this.dgvPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPayments.EnableHeadersVisualStyles = false;
            this.dgvPayments.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPayments.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvPayments.Location = new System.Drawing.Point(0, 0);
            this.dgvPayments.MultiSelect = false;
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.ReadOnly = true;
            this.dgvPayments.RowHeadersVisible = false;
            this.dgvPayments.RowHeadersWidth = 51;
            this.dgvPayments.RowTemplate.Height = 28;
            this.dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayments.Size = new System.Drawing.Size(943, 208);
            this.dgvPayments.TabIndex = 0;
            // 
            // colPaymentsOrderNo
            // 
            this.colPaymentsOrderNo.FillWeight = 55F;
            this.colPaymentsOrderNo.HeaderText = "Order #";
            this.colPaymentsOrderNo.MinimumWidth = 6;
            this.colPaymentsOrderNo.Name = "colPaymentsOrderNo";
            this.colPaymentsOrderNo.ReadOnly = true;
            // 
            // colPaymentsReceiptNo
            // 
            this.colPaymentsReceiptNo.FillWeight = 65F;
            this.colPaymentsReceiptNo.HeaderText = "Receipt #";
            this.colPaymentsReceiptNo.MinimumWidth = 6;
            this.colPaymentsReceiptNo.Name = "colPaymentsReceiptNo";
            this.colPaymentsReceiptNo.ReadOnly = true;
            // 
            // colPaymentsMethod
            // 
            this.colPaymentsMethod.FillWeight = 80F;
            this.colPaymentsMethod.HeaderText = "Method";
            this.colPaymentsMethod.MinimumWidth = 6;
            this.colPaymentsMethod.Name = "colPaymentsMethod";
            this.colPaymentsMethod.ReadOnly = true;
            // 
            // colPaymentsAmountDue
            // 
            this.colPaymentsAmountDue.FillWeight = 75F;
            this.colPaymentsAmountDue.HeaderText = "Amount Due";
            this.colPaymentsAmountDue.MinimumWidth = 6;
            this.colPaymentsAmountDue.Name = "colPaymentsAmountDue";
            this.colPaymentsAmountDue.ReadOnly = true;
            // 
            // colPaymentsTendered
            // 
            this.colPaymentsTendered.FillWeight = 70F;
            this.colPaymentsTendered.HeaderText = "Tendered";
            this.colPaymentsTendered.MinimumWidth = 6;
            this.colPaymentsTendered.Name = "colPaymentsTendered";
            this.colPaymentsTendered.ReadOnly = true;
            // 
            // colPaymentsChange
            // 
            this.colPaymentsChange.FillWeight = 65F;
            this.colPaymentsChange.HeaderText = "Change";
            this.colPaymentsChange.MinimumWidth = 6;
            this.colPaymentsChange.Name = "colPaymentsChange";
            this.colPaymentsChange.ReadOnly = true;
            // 
            // colPaymentsReceivedBy
            // 
            this.colPaymentsReceivedBy.FillWeight = 90F;
            this.colPaymentsReceivedBy.HeaderText = "Received By";
            this.colPaymentsReceivedBy.MinimumWidth = 6;
            this.colPaymentsReceivedBy.Name = "colPaymentsReceivedBy";
            this.colPaymentsReceivedBy.ReadOnly = true;
            // 
            // colPaymentsPaidAt
            // 
            this.colPaymentsPaidAt.FillWeight = 100F;
            this.colPaymentsPaidAt.HeaderText = "Date / Time";
            this.colPaymentsPaidAt.MinimumWidth = 6;
            this.colPaymentsPaidAt.Name = "colPaymentsPaidAt";
            this.colPaymentsPaidAt.ReadOnly = true;
            // 
            // lblRefundsTitle
            // 
            this.lblRefundsTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRefundsTitle.AutoSize = true;
            this.lblRefundsTitle.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRefundsTitle.Location = new System.Drawing.Point(30, 397);
            this.lblRefundsTitle.Name = "lblRefundsTitle";
            this.lblRefundsTitle.Size = new System.Drawing.Size(125, 16);
            this.lblRefundsTitle.TabIndex = 5;
            this.lblRefundsTitle.Text = "VOIDS && REFUNDS";
            // 
            // pnlRefunds
            // 
            this.pnlRefunds.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRefunds.BackColor = System.Drawing.Color.White;
            this.pnlRefunds.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRefunds.Controls.Add(this.dgvRefunds);
            this.pnlRefunds.Location = new System.Drawing.Point(30, 417);
            this.pnlRefunds.Name = "pnlRefunds";
            this.pnlRefunds.Size = new System.Drawing.Size(945, 160);
            this.pnlRefunds.TabIndex = 6;
            // 
            // dgvRefunds
            // 
            this.dgvRefunds.AllowUserToAddRows = false;
            this.dgvRefunds.AllowUserToDeleteRows = false;
            this.dgvRefunds.AllowUserToResizeRows = false;
            this.dgvRefunds.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRefunds.BackgroundColor = System.Drawing.Color.White;
            this.dgvRefunds.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRefunds.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRefunds.ColumnHeadersHeight = 36;
            this.dgvRefunds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRefunds.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRefundsOrderNo,
            this.colRefundsType,
            this.colRefundsAmount,
            this.colRefundsReason,
            this.colRefundsAuthorizedBy,
            this.colRefundsStatus,
            this.colRefundsDateTime});
            this.dgvRefunds.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRefunds.EnableHeadersVisualStyles = false;
            this.dgvRefunds.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRefunds.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvRefunds.Location = new System.Drawing.Point(0, 0);
            this.dgvRefunds.MultiSelect = false;
            this.dgvRefunds.Name = "dgvRefunds";
            this.dgvRefunds.ReadOnly = true;
            this.dgvRefunds.RowHeadersVisible = false;
            this.dgvRefunds.RowHeadersWidth = 51;
            this.dgvRefunds.RowTemplate.Height = 28;
            this.dgvRefunds.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRefunds.Size = new System.Drawing.Size(943, 158);
            this.dgvRefunds.TabIndex = 0;
            // 
            // colRefundsOrderNo
            // 
            this.colRefundsOrderNo.FillWeight = 55F;
            this.colRefundsOrderNo.HeaderText = "Order #";
            this.colRefundsOrderNo.MinimumWidth = 6;
            this.colRefundsOrderNo.Name = "colRefundsOrderNo";
            this.colRefundsOrderNo.ReadOnly = true;
            // 
            // colRefundsType
            // 
            this.colRefundsType.FillWeight = 60F;
            this.colRefundsType.HeaderText = "Type";
            this.colRefundsType.MinimumWidth = 6;
            this.colRefundsType.Name = "colRefundsType";
            this.colRefundsType.ReadOnly = true;
            // 
            // colRefundsAmount
            // 
            this.colRefundsAmount.FillWeight = 70F;
            this.colRefundsAmount.HeaderText = "Amount";
            this.colRefundsAmount.MinimumWidth = 6;
            this.colRefundsAmount.Name = "colRefundsAmount";
            this.colRefundsAmount.ReadOnly = true;
            // 
            // colRefundsReason
            // 
            this.colRefundsReason.FillWeight = 160F;
            this.colRefundsReason.HeaderText = "Reason";
            this.colRefundsReason.MinimumWidth = 6;
            this.colRefundsReason.Name = "colRefundsReason";
            this.colRefundsReason.ReadOnly = true;
            // 
            // colRefundsAuthorizedBy
            // 
            this.colRefundsAuthorizedBy.FillWeight = 90F;
            this.colRefundsAuthorizedBy.HeaderText = "Authorized By";
            this.colRefundsAuthorizedBy.MinimumWidth = 6;
            this.colRefundsAuthorizedBy.Name = "colRefundsAuthorizedBy";
            this.colRefundsAuthorizedBy.ReadOnly = true;
            // 
            // colRefundsStatus
            // 
            this.colRefundsStatus.FillWeight = 70F;
            this.colRefundsStatus.HeaderText = "Status";
            this.colRefundsStatus.MinimumWidth = 6;
            this.colRefundsStatus.Name = "colRefundsStatus";
            this.colRefundsStatus.ReadOnly = true;
            // 
            // colRefundsDateTime
            // 
            this.colRefundsDateTime.FillWeight = 100F;
            this.colRefundsDateTime.HeaderText = "Date / Time";
            this.colRefundsDateTime.MinimumWidth = 6;
            this.colRefundsDateTime.Name = "colRefundsDateTime";
            this.colRefundsDateTime.ReadOnly = true;
            // 
            // btnRecordPayment
            // 
            this.btnRecordPayment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRecordPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnRecordPayment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecordPayment.FlatAppearance.BorderSize = 0;
            this.btnRecordPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordPayment.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecordPayment.ForeColor = System.Drawing.Color.White;
            this.btnRecordPayment.Location = new System.Drawing.Point(30, 590);
            this.btnRecordPayment.Name = "btnRecordPayment";
            this.btnRecordPayment.Size = new System.Drawing.Size(170, 40);
            this.btnRecordPayment.TabIndex = 7;
            this.btnRecordPayment.Text = "Record Payment";
            this.btnRecordPayment.UseVisualStyleBackColor = false;
            this.btnRecordPayment.Click += new System.EventHandler(this.btnRecordPayment_Click);
            // 
            // btnPrintReceipt
            // 
            this.btnPrintReceipt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintReceipt.BackColor = System.Drawing.Color.White;
            this.btnPrintReceipt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReceipt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPrintReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReceipt.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReceipt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPrintReceipt.Location = new System.Drawing.Point(210, 590);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Size = new System.Drawing.Size(170, 40);
            this.btnPrintReceipt.TabIndex = 8;
            this.btnPrintReceipt.Text = "Print Receipt";
            this.btnPrintReceipt.UseVisualStyleBackColor = false;
            this.btnPrintReceipt.Click += new System.EventHandler(this.btnPrintReceipt_Click);
            // 
            // btnRequestVoidRefund
            // 
            this.btnRequestVoidRefund.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRequestVoidRefund.BackColor = System.Drawing.Color.Firebrick;
            this.btnRequestVoidRefund.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRequestVoidRefund.FlatAppearance.BorderSize = 0;
            this.btnRequestVoidRefund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequestVoidRefund.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRequestVoidRefund.ForeColor = System.Drawing.Color.White;
            this.btnRequestVoidRefund.Location = new System.Drawing.Point(805, 590);
            this.btnRequestVoidRefund.Name = "btnRequestVoidRefund";
            this.btnRequestVoidRefund.Size = new System.Drawing.Size(170, 40);
            this.btnRequestVoidRefund.TabIndex = 9;
            this.btnRequestVoidRefund.Text = "Void / Refund";
            this.btnRequestVoidRefund.UseVisualStyleBackColor = false;
            this.btnRequestVoidRefund.Click += new System.EventHandler(this.btnRequestVoidRefund_Click);
            // 
            // CashierPaymentsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlPaymentFilters);
            this.Controls.Add(this.lblPaymentsTitle);
            this.Controls.Add(this.pnlPayments);
            this.Controls.Add(this.lblRefundsTitle);
            this.Controls.Add(this.pnlRefunds);
            this.Controls.Add(this.btnRecordPayment);
            this.Controls.Add(this.btnPrintReceipt);
            this.Controls.Add(this.btnRequestVoidRefund);
            this.Name = "CashierPaymentsUC";
            this.Size = new System.Drawing.Size(1005, 653);
            this.pnlPaymentFilters.ResumeLayout(false);
            this.pnlPaymentFilters.PerformLayout();
            this.pnlPayments.ResumeLayout(false);
            this.pnlPayments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.pnlRefunds.ResumeLayout(false);
            this.pnlRefunds.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRefunds)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlPaymentFilters;
        private System.Windows.Forms.Label lblPaymentSearch;
        private System.Windows.Forms.TextBox txtPaymentSearch;
        private System.Windows.Forms.Label lblPaymentDate;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.Label lblPaymentMethodFilter;
        private System.Windows.Forms.ComboBox cboPaymentMethodFilter;
        private System.Windows.Forms.Button btnSearchPayments;
        private System.Windows.Forms.Button btnRefreshPayments;
        private System.Windows.Forms.Label lblPaymentsTitle;
        private System.Windows.Forms.Panel pnlPayments;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentsOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentsReceiptNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentsMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentsAmountDue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentsTendered;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentsChange;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentsReceivedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentsPaidAt;
        private System.Windows.Forms.Label lblRefundsTitle;
        private System.Windows.Forms.Panel pnlRefunds;
        private System.Windows.Forms.DataGridView dgvRefunds;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefundsOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefundsType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefundsAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefundsReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefundsAuthorizedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefundsStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefundsDateTime;
        private System.Windows.Forms.Button btnRecordPayment;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.Button btnRequestVoidRefund;
    }
}
