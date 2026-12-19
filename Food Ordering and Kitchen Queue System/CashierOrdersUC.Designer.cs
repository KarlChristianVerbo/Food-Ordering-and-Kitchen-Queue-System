namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class CashierOrdersUC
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlOrderFilters = new System.Windows.Forms.Panel();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblOrderTypeFilter = new System.Windows.Forms.Label();
            this.cboOrderTypeFilter = new System.Windows.Forms.ComboBox();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.lblOrderSearch = new System.Windows.Forms.Label();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.txtOrderSearch = new System.Windows.Forms.TextBox();
            this.btnRefreshOrders = new System.Windows.Forms.Button();
            this.pnlOrders = new System.Windows.Forms.Panel();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.colOrdersOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersTableName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrdersUpdatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEditItems = new System.Windows.Forms.Button();
            this.btnMarkServed = new System.Windows.Forms.Button();
            this.btnPayOrder = new System.Windows.Forms.Button();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.grpOrderDetails = new System.Windows.Forms.GroupBox();
            this.lblDetailOrderNo = new System.Windows.Forms.Label();
            this.lblDetailStatus = new System.Windows.Forms.Label();
            this.lblDetailCreatedBy = new System.Windows.Forms.Label();
            this.lblDetailUpdatedBy = new System.Windows.Forms.Label();
            this.lblDetailItemsCaption = new System.Windows.Forms.Label();
            this.lstDetailItems = new System.Windows.Forms.ListBox();
            this.lblStatusHistoryCaption = new System.Windows.Forms.Label();
            this.lstStatusHistory = new System.Windows.Forms.ListBox();
            this.lblEditRuleHint = new System.Windows.Forms.Label();
            this.pnlOrderFilters.SuspendLayout();
            this.pnlOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.grpOrderDetails.SuspendLayout();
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
            this.lblTitle.Size = new System.Drawing.Size(92, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Orders";
            // 
            // pnlOrderFilters
            // 
            this.pnlOrderFilters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOrderFilters.BackColor = System.Drawing.Color.White;
            this.pnlOrderFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderFilters.Controls.Add(this.lblStatusFilter);
            this.pnlOrderFilters.Controls.Add(this.cboStatusFilter);
            this.pnlOrderFilters.Controls.Add(this.lblOrderTypeFilter);
            this.pnlOrderFilters.Controls.Add(this.cboOrderTypeFilter);
            this.pnlOrderFilters.Controls.Add(this.lblOrderDate);
            this.pnlOrderFilters.Controls.Add(this.lblOrderSearch);
            this.pnlOrderFilters.Controls.Add(this.dtpOrderDate);
            this.pnlOrderFilters.Controls.Add(this.txtOrderSearch);
            this.pnlOrderFilters.Controls.Add(this.btnRefreshOrders);
            this.pnlOrderFilters.Location = new System.Drawing.Point(30, 85);
            this.pnlOrderFilters.Name = "pnlOrderFilters";
            this.pnlOrderFilters.Size = new System.Drawing.Size(945, 60);
            this.pnlOrderFilters.TabIndex = 2;
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusFilter.Location = new System.Drawing.Point(12, 20);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(57, 18);
            this.lblStatusFilter.TabIndex = 0;
            this.lblStatusFilter.Text = "Status";
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatusFilter.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Items.AddRange(new object[] {
            "All",
            "New",
            "Accepted",
            "Preparing",
            "Ready",
            "Served / Picked Up",
            "Cancelled"});
            this.cboStatusFilter.Location = new System.Drawing.Point(70, 15);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(180, 28);
            this.cboStatusFilter.TabIndex = 1;
            this.cboStatusFilter.SelectionChangeCommitted += new System.EventHandler(this.Filter_Changed);
            // 
            // lblOrderTypeFilter
            // 
            this.lblOrderTypeFilter.AutoSize = true;
            this.lblOrderTypeFilter.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderTypeFilter.Location = new System.Drawing.Point(270, 20);
            this.lblOrderTypeFilter.Name = "lblOrderTypeFilter";
            this.lblOrderTypeFilter.Size = new System.Drawing.Size(92, 18);
            this.lblOrderTypeFilter.TabIndex = 2;
            this.lblOrderTypeFilter.Text = "Order Type";
            // 
            // cboOrderTypeFilter
            // 
            this.cboOrderTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrderTypeFilter.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboOrderTypeFilter.FormattingEnabled = true;
            this.cboOrderTypeFilter.Items.AddRange(new object[] {
            "All",
            "Dine-in",
            "Takeout",
            "Pickup"});
            this.cboOrderTypeFilter.Location = new System.Drawing.Point(360, 15);
            this.cboOrderTypeFilter.Name = "cboOrderTypeFilter";
            this.cboOrderTypeFilter.Size = new System.Drawing.Size(120, 28);
            this.cboOrderTypeFilter.TabIndex = 3;
            this.cboOrderTypeFilter.SelectionChangeCommitted += new System.EventHandler(this.Filter_Changed);
            // 
            // lblOrderDate
            // 
            this.lblOrderDate.AutoSize = true;
            this.lblOrderDate.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderDate.Location = new System.Drawing.Point(500, 20);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(40, 18);
            this.lblOrderDate.TabIndex = 4;
            this.lblOrderDate.Text = "Date";
            // 
            // lblOrderSearch
            // 
            this.lblOrderSearch.AutoSize = true;
            this.lblOrderSearch.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderSearch.Location = new System.Drawing.Point(688, 20);
            this.lblOrderSearch.Name = "lblOrderSearch";
            this.lblOrderSearch.Size = new System.Drawing.Size(40, 18);
            this.lblOrderSearch.TabIndex = 4;
            this.lblOrderSearch.Text = "Find";
            // 
            // dtpOrderDate
            // 
            this.dtpOrderDate.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOrderDate.Location = new System.Drawing.Point(545, 16);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(130, 27);
            this.dtpOrderDate.TabIndex = 5;
            this.dtpOrderDate.CloseUp += new System.EventHandler(this.Filter_Changed);
            // 
            // txtOrderSearch
            // 
            this.txtOrderSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOrderSearch.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrderSearch.Location = new System.Drawing.Point(728, 16);
            this.txtOrderSearch.MaxLength = 100;
            this.txtOrderSearch.Name = "txtOrderSearch";
            this.txtOrderSearch.Size = new System.Drawing.Size(84, 27);
            this.txtOrderSearch.TabIndex = 6;
            this.txtOrderSearch.TextChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // btnRefreshOrders
            // 
            this.btnRefreshOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshOrders.BackColor = System.Drawing.Color.White;
            this.btnRefreshOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshOrders.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnRefreshOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshOrders.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnRefreshOrders.Location = new System.Drawing.Point(822, 13);
            this.btnRefreshOrders.Name = "btnRefreshOrders";
            this.btnRefreshOrders.Size = new System.Drawing.Size(110, 34);
            this.btnRefreshOrders.TabIndex = 6;
            this.btnRefreshOrders.Text = "Refresh";
            this.btnRefreshOrders.UseVisualStyleBackColor = false;
            this.btnRefreshOrders.Click += new System.EventHandler(this.Filter_Changed);
            // 
            // pnlOrders
            // 
            this.pnlOrders.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlOrders.BackColor = System.Drawing.Color.White;
            this.pnlOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrders.Controls.Add(this.dgvOrders);
            this.pnlOrders.Location = new System.Drawing.Point(30, 160);
            this.pnlOrders.Name = "pnlOrders";
            this.pnlOrders.Size = new System.Drawing.Size(620, 470);
            this.pnlOrders.TabIndex = 3;
            // 
            // dgvOrders
            // 
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.AllowUserToResizeRows = false;
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrders.ColumnHeadersHeight = 36;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrdersOrderNo,
            this.colOrdersType,
            this.colOrdersTableName,
            this.colOrdersTotal,
            this.colOrdersStatus,
            this.colOrdersCreatedBy,
            this.colOrdersUpdatedBy});
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvOrders.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvOrders.Location = new System.Drawing.Point(0, 0);
            this.dgvOrders.MultiSelect = false;
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.RowHeadersWidth = 51;
            this.dgvOrders.RowTemplate.Height = 28;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(618, 468);
            this.dgvOrders.TabIndex = 0;
            // 
            // colOrdersOrderNo
            // 
            this.colOrdersOrderNo.FillWeight = 55F;
            this.colOrdersOrderNo.HeaderText = "Order #";
            this.colOrdersOrderNo.MinimumWidth = 6;
            this.colOrdersOrderNo.Name = "colOrdersOrderNo";
            this.colOrdersOrderNo.ReadOnly = true;
            // 
            // colOrdersType
            // 
            this.colOrdersType.FillWeight = 65F;
            this.colOrdersType.HeaderText = "Type";
            this.colOrdersType.MinimumWidth = 6;
            this.colOrdersType.Name = "colOrdersType";
            this.colOrdersType.ReadOnly = true;
            // 
            // colOrdersTableName
            // 
            this.colOrdersTableName.FillWeight = 90F;
            this.colOrdersTableName.HeaderText = "Table / Name";
            this.colOrdersTableName.MinimumWidth = 6;
            this.colOrdersTableName.Name = "colOrdersTableName";
            this.colOrdersTableName.ReadOnly = true;
            // 
            // colOrdersTotal
            // 
            this.colOrdersTotal.FillWeight = 65F;
            this.colOrdersTotal.HeaderText = "Total";
            this.colOrdersTotal.MinimumWidth = 6;
            this.colOrdersTotal.Name = "colOrdersTotal";
            this.colOrdersTotal.ReadOnly = true;
            // 
            // colOrdersStatus
            // 
            this.colOrdersStatus.FillWeight = 75F;
            this.colOrdersStatus.HeaderText = "Status";
            this.colOrdersStatus.MinimumWidth = 6;
            this.colOrdersStatus.Name = "colOrdersStatus";
            this.colOrdersStatus.ReadOnly = true;
            // 
            // colOrdersCreatedBy
            // 
            this.colOrdersCreatedBy.FillWeight = 80F;
            this.colOrdersCreatedBy.HeaderText = "Created By";
            this.colOrdersCreatedBy.MinimumWidth = 6;
            this.colOrdersCreatedBy.Name = "colOrdersCreatedBy";
            this.colOrdersCreatedBy.ReadOnly = true;
            // 
            // colOrdersUpdatedBy
            // 
            this.colOrdersUpdatedBy.FillWeight = 90F;
            this.colOrdersUpdatedBy.HeaderText = "Last Changed By";
            this.colOrdersUpdatedBy.MinimumWidth = 6;
            this.colOrdersUpdatedBy.Name = "colOrdersUpdatedBy";
            this.colOrdersUpdatedBy.ReadOnly = true;
            // 
            // btnEditItems
            // 
            this.btnEditItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEditItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnEditItems.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditItems.FlatAppearance.BorderSize = 0;
            this.btnEditItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditItems.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditItems.ForeColor = System.Drawing.Color.White;
            this.btnEditItems.Location = new System.Drawing.Point(30, 588);
            this.btnEditItems.Name = "btnEditItems";
            this.btnEditItems.Size = new System.Drawing.Size(190, 40);
            this.btnEditItems.TabIndex = 4;
            this.btnEditItems.Text = "Add / Remove Items";
            this.btnEditItems.UseVisualStyleBackColor = false;
            this.btnEditItems.Visible = false;
            this.btnEditItems.Click += new System.EventHandler(this.btnEditItems_Click);
            // 
            // btnMarkServed
            // 
            this.btnMarkServed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMarkServed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnMarkServed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkServed.FlatAppearance.BorderSize = 0;
            this.btnMarkServed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkServed.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarkServed.ForeColor = System.Drawing.Color.White;
            this.btnMarkServed.Location = new System.Drawing.Point(290, 588);
            this.btnMarkServed.Name = "btnMarkServed";
            this.btnMarkServed.Size = new System.Drawing.Size(160, 40);
            this.btnMarkServed.TabIndex = 8;
            this.btnMarkServed.Text = "Mark Served";
            this.btnMarkServed.UseVisualStyleBackColor = false;
            this.btnMarkServed.Visible = false;
            this.btnMarkServed.Click += new System.EventHandler(this.btnMarkServed_Click);
            // 
            // btnPayOrder
            // 
            this.btnPayOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPayOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPayOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPayOrder.FlatAppearance.BorderSize = 0;
            this.btnPayOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayOrder.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayOrder.ForeColor = System.Drawing.Color.White;
            this.btnPayOrder.Location = new System.Drawing.Point(190, 588);
            this.btnPayOrder.Name = "btnPayOrder";
            this.btnPayOrder.Size = new System.Drawing.Size(90, 40);
            this.btnPayOrder.TabIndex = 7;
            this.btnPayOrder.Text = "Pay";
            this.btnPayOrder.UseVisualStyleBackColor = false;
            this.btnPayOrder.Visible = false;
            this.btnPayOrder.Click += new System.EventHandler(this.btnPayOrder_Click);
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancelOrder.BackColor = System.Drawing.Color.Firebrick;
            this.btnCancelOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelOrder.FlatAppearance.BorderSize = 0;
            this.btnCancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelOrder.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.Location = new System.Drawing.Point(30, 588);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(150, 40);
            this.btnCancelOrder.TabIndex = 5;
            this.btnCancelOrder.Text = "Cancel Order";
            this.btnCancelOrder.UseVisualStyleBackColor = false;
            this.btnCancelOrder.Visible = false;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // grpOrderDetails
            // 
            this.grpOrderDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpOrderDetails.Controls.Add(this.lblDetailOrderNo);
            this.grpOrderDetails.Controls.Add(this.lblDetailStatus);
            this.grpOrderDetails.Controls.Add(this.lblDetailCreatedBy);
            this.grpOrderDetails.Controls.Add(this.lblDetailUpdatedBy);
            this.grpOrderDetails.Controls.Add(this.lblDetailItemsCaption);
            this.grpOrderDetails.Controls.Add(this.lstDetailItems);
            this.grpOrderDetails.Controls.Add(this.lblStatusHistoryCaption);
            this.grpOrderDetails.Controls.Add(this.lstStatusHistory);
            this.grpOrderDetails.Controls.Add(this.lblEditRuleHint);
            this.grpOrderDetails.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpOrderDetails.Location = new System.Drawing.Point(665, 155);
            this.grpOrderDetails.Name = "grpOrderDetails";
            this.grpOrderDetails.Size = new System.Drawing.Size(310, 475);
            this.grpOrderDetails.TabIndex = 6;
            this.grpOrderDetails.TabStop = false;
            this.grpOrderDetails.Text = "Order Details";
            // 
            // lblDetailOrderNo
            // 
            this.lblDetailOrderNo.AutoSize = true;
            this.lblDetailOrderNo.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailOrderNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblDetailOrderNo.Location = new System.Drawing.Point(12, 28);
            this.lblDetailOrderNo.Name = "lblDetailOrderNo";
            this.lblDetailOrderNo.Size = new System.Drawing.Size(139, 28);
            this.lblDetailOrderNo.TabIndex = 0;
            this.lblDetailOrderNo.Text = "Order #: -";
            // 
            // lblDetailStatus
            // 
            this.lblDetailStatus.AutoSize = true;
            this.lblDetailStatus.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailStatus.Location = new System.Drawing.Point(14, 62);
            this.lblDetailStatus.Name = "lblDetailStatus";
            this.lblDetailStatus.Size = new System.Drawing.Size(83, 18);
            this.lblDetailStatus.TabIndex = 1;
            this.lblDetailStatus.Text = "Status: -";
            // 
            // lblDetailCreatedBy
            // 
            this.lblDetailCreatedBy.AutoSize = true;
            this.lblDetailCreatedBy.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailCreatedBy.Location = new System.Drawing.Point(14, 88);
            this.lblDetailCreatedBy.Name = "lblDetailCreatedBy";
            this.lblDetailCreatedBy.Size = new System.Drawing.Size(117, 18);
            this.lblDetailCreatedBy.TabIndex = 2;
            this.lblDetailCreatedBy.Text = "Created by: -";
            // 
            // lblDetailUpdatedBy
            // 
            this.lblDetailUpdatedBy.AutoSize = true;
            this.lblDetailUpdatedBy.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailUpdatedBy.Location = new System.Drawing.Point(14, 112);
            this.lblDetailUpdatedBy.Name = "lblDetailUpdatedBy";
            this.lblDetailUpdatedBy.Size = new System.Drawing.Size(160, 18);
            this.lblDetailUpdatedBy.TabIndex = 3;
            this.lblDetailUpdatedBy.Text = "Last changed by: -";
            // 
            // lblDetailItemsCaption
            // 
            this.lblDetailItemsCaption.AutoSize = true;
            this.lblDetailItemsCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailItemsCaption.Location = new System.Drawing.Point(14, 142);
            this.lblDetailItemsCaption.Name = "lblDetailItemsCaption";
            this.lblDetailItemsCaption.Size = new System.Drawing.Size(43, 16);
            this.lblDetailItemsCaption.TabIndex = 4;
            this.lblDetailItemsCaption.Text = "ITEMS";
            // 
            // lstDetailItems
            // 
            this.lstDetailItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstDetailItems.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstDetailItems.FormattingEnabled = true;
            this.lstDetailItems.IntegralHeight = false;
            this.lstDetailItems.Location = new System.Drawing.Point(15, 162);
            this.lstDetailItems.Name = "lstDetailItems";
            this.lstDetailItems.Size = new System.Drawing.Size(280, 120);
            this.lstDetailItems.TabIndex = 5;
            // 
            // lblStatusHistoryCaption
            // 
            this.lblStatusHistoryCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatusHistoryCaption.AutoSize = true;
            this.lblStatusHistoryCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusHistoryCaption.Location = new System.Drawing.Point(14, 292);
            this.lblStatusHistoryCaption.Name = "lblStatusHistoryCaption";
            this.lblStatusHistoryCaption.Size = new System.Drawing.Size(110, 16);
            this.lblStatusHistoryCaption.TabIndex = 6;
            this.lblStatusHistoryCaption.Text = "STATUS HISTORY";
            // 
            // lstStatusHistory
            // 
            this.lstStatusHistory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstStatusHistory.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstStatusHistory.FormattingEnabled = true;
            this.lstStatusHistory.IntegralHeight = false;
            this.lstStatusHistory.Location = new System.Drawing.Point(15, 312);
            this.lstStatusHistory.Name = "lstStatusHistory";
            this.lstStatusHistory.Size = new System.Drawing.Size(280, 110);
            this.lstStatusHistory.TabIndex = 7;
            // 
            // lblEditRuleHint
            // 
            this.lblEditRuleHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEditRuleHint.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditRuleHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblEditRuleHint.Location = new System.Drawing.Point(14, 428);
            this.lblEditRuleHint.Name = "lblEditRuleHint";
            this.lblEditRuleHint.Size = new System.Drawing.Size(280, 36);
            this.lblEditRuleHint.TabIndex = 8;
            this.lblEditRuleHint.Text = "Items can only be added or removed\nbefore the kitchen starts preparing.";
            this.lblEditRuleHint.Visible = false;
            // 
            // CashierOrdersUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlOrderFilters);
            this.Controls.Add(this.pnlOrders);
            this.Controls.Add(this.btnEditItems);
            this.Controls.Add(this.btnMarkServed);
            this.Controls.Add(this.btnPayOrder);
            this.Controls.Add(this.btnCancelOrder);
            this.Controls.Add(this.grpOrderDetails);
            this.Name = "CashierOrdersUC";
            this.Size = new System.Drawing.Size(1005, 653);
            this.pnlOrderFilters.ResumeLayout(false);
            this.pnlOrderFilters.PerformLayout();
            this.pnlOrders.ResumeLayout(false);
            this.pnlOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.grpOrderDetails.ResumeLayout(false);
            this.grpOrderDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlOrderFilters;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.Label lblOrderTypeFilter;
        private System.Windows.Forms.ComboBox cboOrderTypeFilter;
        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.Label lblOrderSearch;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.TextBox txtOrderSearch;
        private System.Windows.Forms.Button btnRefreshOrders;
        private System.Windows.Forms.Panel pnlOrders;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersTableName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersCreatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrdersUpdatedBy;
        private System.Windows.Forms.Button btnEditItems;
        private System.Windows.Forms.Button btnMarkServed;
        private System.Windows.Forms.Button btnPayOrder;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.GroupBox grpOrderDetails;
        private System.Windows.Forms.Label lblDetailOrderNo;
        private System.Windows.Forms.Label lblDetailStatus;
        private System.Windows.Forms.Label lblDetailCreatedBy;
        private System.Windows.Forms.Label lblDetailUpdatedBy;
        private System.Windows.Forms.Label lblDetailItemsCaption;
        private System.Windows.Forms.ListBox lstDetailItems;
        private System.Windows.Forms.Label lblStatusHistoryCaption;
        private System.Windows.Forms.ListBox lstStatusHistory;
        private System.Windows.Forms.Label lblEditRuleHint;
    }
}
