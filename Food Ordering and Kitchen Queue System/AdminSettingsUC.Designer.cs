namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class AdminSettingsUC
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabServiceSettings = new System.Windows.Forms.TabControl();
            this.tabApprovals = new System.Windows.Forms.TabPage();
            this.lblPendingTitle = new System.Windows.Forms.Label();
            this.pnlPendingRequests = new System.Windows.Forms.Panel();
            this.dgvPendingRequests = new System.Windows.Forms.DataGridView();
            this.colPendingRequestsRequestNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendingRequestsOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendingRequestsType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendingRequestsAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendingRequestsReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendingRequestsRequestedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPendingRequestsRequestedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpDecision = new System.Windows.Forms.GroupBox();
            this.lblSelectedRequest = new System.Windows.Forms.Label();
            this.lblManagerRemarks = new System.Windows.Forms.Label();
            this.txtManagerRemarks = new System.Windows.Forms.TextBox();
            this.btnApproveRequest = new System.Windows.Forms.Button();
            this.btnRejectRequest = new System.Windows.Forms.Button();
            this.grpRequestHistory = new System.Windows.Forms.GroupBox();
            this.dgvRequestHistory = new System.Windows.Forms.DataGridView();
            this.colRequestHistoryRequestNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRequestHistoryOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRequestHistoryType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRequestHistoryAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRequestHistoryStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRequestHistoryApprovedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabActivityRecords = new System.Windows.Forms.TabPage();
            this.pnlActivityFilters = new System.Windows.Forms.Panel();
            this.lblActivityFrom = new System.Windows.Forms.Label();
            this.dtpActivityFrom = new System.Windows.Forms.DateTimePicker();
            this.lblActivityTo = new System.Windows.Forms.Label();
            this.dtpActivityTo = new System.Windows.Forms.DateTimePicker();
            this.lblActivityUser = new System.Windows.Forms.Label();
            this.cboActivityUser = new System.Windows.Forms.ComboBox();
            this.lblActivityAction = new System.Windows.Forms.Label();
            this.cboActivityAction = new System.Windows.Forms.ComboBox();
            this.btnLoadActivity = new System.Windows.Forms.Button();
            this.pnlActivityRecords = new System.Windows.Forms.Panel();
            this.dgvActivityRecords = new System.Windows.Forms.DataGridView();
            this.colActivityRecordsDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityRecordsUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityRecordsRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityRecordsAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityRecordsDetails = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabGeneralSettings = new System.Windows.Forms.TabPage();
            this.grpPricing = new System.Windows.Forms.GroupBox();
            this.lblTaxRate = new System.Windows.Forms.Label();
            this.numTaxRate = new System.Windows.Forms.NumericUpDown();
            this.lblServiceCharge = new System.Windows.Forms.Label();
            this.numServiceCharge = new System.Windows.Forms.NumericUpDown();
            this.lblSeniorDiscount = new System.Windows.Forms.Label();
            this.numSeniorDiscount = new System.Windows.Forms.NumericUpDown();
            this.lblMaxDiscount = new System.Windows.Forms.Label();
            this.numMaxDiscount = new System.Windows.Forms.NumericUpDown();
            this.chkTaxInclusive = new System.Windows.Forms.CheckBox();
            this.grpKitchenRules = new System.Windows.Forms.GroupBox();
            this.lblLateThreshold = new System.Windows.Forms.Label();
            this.numLateThreshold = new System.Windows.Forms.NumericUpDown();
            this.lblEditRule = new System.Windows.Forms.Label();
            this.cboEditRule = new System.Windows.Forms.ComboBox();
            this.lblMaxQuantity = new System.Windows.Forms.Label();
            this.numMaxQuantity = new System.Windows.Forms.NumericUpDown();
            this.chkConfirmCancel = new System.Windows.Forms.CheckBox();
            this.chkManagerForVoid = new System.Windows.Forms.CheckBox();
            this.grpPaymentMethods = new System.Windows.Forms.GroupBox();
            this.lblPaymentMethodsHint = new System.Windows.Forms.Label();
            this.clbPaymentMethods = new System.Windows.Forms.CheckedListBox();
            this.txtNewPaymentMethod = new System.Windows.Forms.TextBox();
            this.btnAddPaymentMethod = new System.Windows.Forms.Button();
            this.grpReceipt = new System.Windows.Forms.GroupBox();
            this.lblStoreName = new System.Windows.Forms.Label();
            this.txtStoreName = new System.Windows.Forms.TextBox();
            this.lblStoreAddress = new System.Windows.Forms.Label();
            this.txtStoreAddress = new System.Windows.Forms.TextBox();
            this.lblReceiptFooter = new System.Windows.Forms.Label();
            this.txtReceiptFooter = new System.Windows.Forms.TextBox();
            this.btnResetSettings = new System.Windows.Forms.Button();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.tabServiceSettings.SuspendLayout();
            this.tabApprovals.SuspendLayout();
            this.pnlPendingRequests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingRequests)).BeginInit();
            this.grpDecision.SuspendLayout();
            this.grpRequestHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequestHistory)).BeginInit();
            this.tabActivityRecords.SuspendLayout();
            this.pnlActivityFilters.SuspendLayout();
            this.pnlActivityRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivityRecords)).BeginInit();
            this.tabGeneralSettings.SuspendLayout();
            this.grpPricing.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTaxRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numServiceCharge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeniorDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxDiscount)).BeginInit();
            this.grpKitchenRules.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLateThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxQuantity)).BeginInit();
            this.grpPaymentMethods.SuspendLayout();
            this.grpReceipt.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.DimGray;
            this.lblWelcome.Location = new System.Drawing.Point(32, 18);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(126, 18);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Admin";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(28, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(234, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Service Settings";
            // 
            // tabServiceSettings
            // 
            this.tabServiceSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabServiceSettings.Controls.Add(this.tabApprovals);
            this.tabServiceSettings.Controls.Add(this.tabActivityRecords);
            this.tabServiceSettings.Controls.Add(this.tabGeneralSettings);
            this.tabServiceSettings.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabServiceSettings.Location = new System.Drawing.Point(30, 85);
            this.tabServiceSettings.Name = "tabServiceSettings";
            this.tabServiceSettings.SelectedIndex = 0;
            this.tabServiceSettings.Size = new System.Drawing.Size(945, 545);
            this.tabServiceSettings.TabIndex = 2;
            // 
            // tabApprovals
            // 
            this.tabApprovals.BackColor = System.Drawing.Color.FloralWhite;
            this.tabApprovals.Controls.Add(this.lblPendingTitle);
            this.tabApprovals.Controls.Add(this.pnlPendingRequests);
            this.tabApprovals.Controls.Add(this.grpDecision);
            this.tabApprovals.Controls.Add(this.grpRequestHistory);
            this.tabApprovals.Location = new System.Drawing.Point(4, 25);
            this.tabApprovals.Name = "tabApprovals";
            this.tabApprovals.Padding = new System.Windows.Forms.Padding(3);
            this.tabApprovals.Size = new System.Drawing.Size(937, 516);
            this.tabApprovals.TabIndex = 0;
            this.tabApprovals.Text = "Voids & Refunds Approval";
            this.tabApprovals.UseVisualStyleBackColor = false;
            // 
            // lblPendingTitle
            // 
            this.lblPendingTitle.AutoSize = true;
            this.lblPendingTitle.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingTitle.Location = new System.Drawing.Point(8, 8);
            this.lblPendingTitle.Name = "lblPendingTitle";
            this.lblPendingTitle.Size = new System.Drawing.Size(228, 16);
            this.lblPendingTitle.TabIndex = 0;
            this.lblPendingTitle.Text = "PENDING VOID / REFUND REQUESTS";
            // 
            // pnlPendingRequests
            // 
            this.pnlPendingRequests.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPendingRequests.BackColor = System.Drawing.Color.White;
            this.pnlPendingRequests.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPendingRequests.Controls.Add(this.dgvPendingRequests);
            this.pnlPendingRequests.Location = new System.Drawing.Point(8, 28);
            this.pnlPendingRequests.Name = "pnlPendingRequests";
            this.pnlPendingRequests.Size = new System.Drawing.Size(921, 215);
            this.pnlPendingRequests.TabIndex = 1;
            // 
            // dgvPendingRequests
            // 
            this.dgvPendingRequests.AllowUserToAddRows = false;
            this.dgvPendingRequests.AllowUserToDeleteRows = false;
            this.dgvPendingRequests.AllowUserToResizeRows = false;
            this.dgvPendingRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPendingRequests.BackgroundColor = System.Drawing.Color.White;
            this.dgvPendingRequests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPendingRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPendingRequests.ColumnHeadersHeight = 36;
            this.dgvPendingRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPendingRequests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPendingRequestsRequestNo,
            this.colPendingRequestsOrderNo,
            this.colPendingRequestsType,
            this.colPendingRequestsAmount,
            this.colPendingRequestsReason,
            this.colPendingRequestsRequestedBy,
            this.colPendingRequestsRequestedAt});
            this.dgvPendingRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPendingRequests.EnableHeadersVisualStyles = false;
            this.dgvPendingRequests.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPendingRequests.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvPendingRequests.Location = new System.Drawing.Point(0, 0);
            this.dgvPendingRequests.MultiSelect = false;
            this.dgvPendingRequests.Name = "dgvPendingRequests";
            this.dgvPendingRequests.ReadOnly = true;
            this.dgvPendingRequests.RowHeadersVisible = false;
            this.dgvPendingRequests.RowHeadersWidth = 51;
            this.dgvPendingRequests.RowTemplate.Height = 28;
            this.dgvPendingRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPendingRequests.Size = new System.Drawing.Size(919, 213);
            this.dgvPendingRequests.TabIndex = 0;
            // 
            // colPendingRequestsRequestNo
            // 
            this.colPendingRequestsRequestNo.FillWeight = 60F;
            this.colPendingRequestsRequestNo.HeaderText = "Request #";
            this.colPendingRequestsRequestNo.MinimumWidth = 6;
            this.colPendingRequestsRequestNo.Name = "colPendingRequestsRequestNo";
            this.colPendingRequestsRequestNo.ReadOnly = true;
            // 
            // colPendingRequestsOrderNo
            // 
            this.colPendingRequestsOrderNo.FillWeight = 60F;
            this.colPendingRequestsOrderNo.HeaderText = "Order #";
            this.colPendingRequestsOrderNo.MinimumWidth = 6;
            this.colPendingRequestsOrderNo.Name = "colPendingRequestsOrderNo";
            this.colPendingRequestsOrderNo.ReadOnly = true;
            // 
            // colPendingRequestsType
            // 
            this.colPendingRequestsType.FillWeight = 60F;
            this.colPendingRequestsType.HeaderText = "Type";
            this.colPendingRequestsType.MinimumWidth = 6;
            this.colPendingRequestsType.Name = "colPendingRequestsType";
            this.colPendingRequestsType.ReadOnly = true;
            // 
            // colPendingRequestsAmount
            // 
            this.colPendingRequestsAmount.FillWeight = 70F;
            this.colPendingRequestsAmount.HeaderText = "Amount";
            this.colPendingRequestsAmount.MinimumWidth = 6;
            this.colPendingRequestsAmount.Name = "colPendingRequestsAmount";
            this.colPendingRequestsAmount.ReadOnly = true;
            // 
            // colPendingRequestsReason
            // 
            this.colPendingRequestsReason.FillWeight = 160F;
            this.colPendingRequestsReason.HeaderText = "Reason";
            this.colPendingRequestsReason.MinimumWidth = 6;
            this.colPendingRequestsReason.Name = "colPendingRequestsReason";
            this.colPendingRequestsReason.ReadOnly = true;
            // 
            // colPendingRequestsRequestedBy
            // 
            this.colPendingRequestsRequestedBy.FillWeight = 100F;
            this.colPendingRequestsRequestedBy.HeaderText = "Requested By";
            this.colPendingRequestsRequestedBy.MinimumWidth = 6;
            this.colPendingRequestsRequestedBy.Name = "colPendingRequestsRequestedBy";
            this.colPendingRequestsRequestedBy.ReadOnly = true;
            // 
            // colPendingRequestsRequestedAt
            // 
            this.colPendingRequestsRequestedAt.FillWeight = 100F;
            this.colPendingRequestsRequestedAt.HeaderText = "Requested At";
            this.colPendingRequestsRequestedAt.MinimumWidth = 6;
            this.colPendingRequestsRequestedAt.Name = "colPendingRequestsRequestedAt";
            this.colPendingRequestsRequestedAt.ReadOnly = true;
            // 
            // grpDecision
            // 
            this.grpDecision.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.grpDecision.Controls.Add(this.lblSelectedRequest);
            this.grpDecision.Controls.Add(this.lblManagerRemarks);
            this.grpDecision.Controls.Add(this.txtManagerRemarks);
            this.grpDecision.Controls.Add(this.btnApproveRequest);
            this.grpDecision.Controls.Add(this.btnRejectRequest);
            this.grpDecision.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDecision.Location = new System.Drawing.Point(8, 250);
            this.grpDecision.Name = "grpDecision";
            this.grpDecision.Size = new System.Drawing.Size(390, 258);
            this.grpDecision.TabIndex = 2;
            this.grpDecision.TabStop = false;
            this.grpDecision.Text = "Manager Decision";
            // 
            // lblSelectedRequest
            // 
            this.lblSelectedRequest.AutoSize = true;
            this.lblSelectedRequest.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedRequest.Location = new System.Drawing.Point(12, 28);
            this.lblSelectedRequest.Name = "lblSelectedRequest";
            this.lblSelectedRequest.Size = new System.Drawing.Size(194, 18);
            this.lblSelectedRequest.TabIndex = 0;
            this.lblSelectedRequest.Text = "Selected request: none";
            // 
            // lblManagerRemarks
            // 
            this.lblManagerRemarks.AutoSize = true;
            this.lblManagerRemarks.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManagerRemarks.Location = new System.Drawing.Point(12, 58);
            this.lblManagerRemarks.Name = "lblManagerRemarks";
            this.lblManagerRemarks.Size = new System.Drawing.Size(66, 18);
            this.lblManagerRemarks.TabIndex = 1;
            this.lblManagerRemarks.Text = "Remarks";
            // 
            // txtManagerRemarks
            // 
            this.txtManagerRemarks.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtManagerRemarks.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtManagerRemarks.Location = new System.Drawing.Point(15, 78);
            this.txtManagerRemarks.Multiline = true;
            this.txtManagerRemarks.Name = "txtManagerRemarks";
            this.txtManagerRemarks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtManagerRemarks.Size = new System.Drawing.Size(360, 100);
            this.txtManagerRemarks.TabIndex = 2;
            // 
            // btnApproveRequest
            // 
            this.btnApproveRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnApproveRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApproveRequest.FlatAppearance.BorderSize = 0;
            this.btnApproveRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveRequest.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApproveRequest.ForeColor = System.Drawing.Color.White;
            this.btnApproveRequest.Location = new System.Drawing.Point(15, 195);
            this.btnApproveRequest.Name = "btnApproveRequest";
            this.btnApproveRequest.Size = new System.Drawing.Size(175, 40);
            this.btnApproveRequest.TabIndex = 3;
            this.btnApproveRequest.Text = "Approve";
            this.btnApproveRequest.UseVisualStyleBackColor = false;
            this.btnApproveRequest.Click += new System.EventHandler(this.btnApproveRequest_Click);
            // 
            // btnRejectRequest
            // 
            this.btnRejectRequest.BackColor = System.Drawing.Color.Firebrick;
            this.btnRejectRequest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRejectRequest.FlatAppearance.BorderSize = 0;
            this.btnRejectRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectRequest.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRejectRequest.ForeColor = System.Drawing.Color.White;
            this.btnRejectRequest.Location = new System.Drawing.Point(200, 195);
            this.btnRejectRequest.Name = "btnRejectRequest";
            this.btnRejectRequest.Size = new System.Drawing.Size(175, 40);
            this.btnRejectRequest.TabIndex = 4;
            this.btnRejectRequest.Text = "Reject";
            this.btnRejectRequest.UseVisualStyleBackColor = false;
            this.btnRejectRequest.Click += new System.EventHandler(this.btnRejectRequest_Click);
            // 
            // grpRequestHistory
            // 
            this.grpRequestHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.grpRequestHistory.Controls.Add(this.dgvRequestHistory);
            this.grpRequestHistory.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRequestHistory.Location = new System.Drawing.Point(408, 250);
            this.grpRequestHistory.Name = "grpRequestHistory";
            this.grpRequestHistory.Size = new System.Drawing.Size(521, 258);
            this.grpRequestHistory.TabIndex = 3;
            this.grpRequestHistory.TabStop = false;
            this.grpRequestHistory.Text = "Void / Refund History";
            // 
            // dgvRequestHistory
            // 
            this.dgvRequestHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRequestHistory.AllowUserToAddRows = false;
            this.dgvRequestHistory.AllowUserToDeleteRows = false;
            this.dgvRequestHistory.AllowUserToResizeRows = false;
            this.dgvRequestHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequestHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvRequestHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRequestHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRequestHistory.ColumnHeadersHeight = 36;
            this.dgvRequestHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRequestHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRequestHistoryRequestNo,
            this.colRequestHistoryOrderNo,
            this.colRequestHistoryType,
            this.colRequestHistoryAmount,
            this.colRequestHistoryStatus,
            this.colRequestHistoryApprovedBy});
            this.dgvRequestHistory.EnableHeadersVisualStyles = false;
            this.dgvRequestHistory.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRequestHistory.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvRequestHistory.Location = new System.Drawing.Point(10, 25);
            this.dgvRequestHistory.MultiSelect = false;
            this.dgvRequestHistory.Name = "dgvRequestHistory";
            this.dgvRequestHistory.ReadOnly = true;
            this.dgvRequestHistory.RowHeadersVisible = false;
            this.dgvRequestHistory.RowHeadersWidth = 51;
            this.dgvRequestHistory.RowTemplate.Height = 28;
            this.dgvRequestHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequestHistory.Size = new System.Drawing.Size(501, 223);
            this.dgvRequestHistory.TabIndex = 0;
            // 
            // colRequestHistoryRequestNo
            // 
            this.colRequestHistoryRequestNo.FillWeight = 60F;
            this.colRequestHistoryRequestNo.HeaderText = "Request #";
            this.colRequestHistoryRequestNo.MinimumWidth = 6;
            this.colRequestHistoryRequestNo.Name = "colRequestHistoryRequestNo";
            this.colRequestHistoryRequestNo.ReadOnly = true;
            // 
            // colRequestHistoryOrderNo
            // 
            this.colRequestHistoryOrderNo.FillWeight = 60F;
            this.colRequestHistoryOrderNo.HeaderText = "Order #";
            this.colRequestHistoryOrderNo.MinimumWidth = 6;
            this.colRequestHistoryOrderNo.Name = "colRequestHistoryOrderNo";
            this.colRequestHistoryOrderNo.ReadOnly = true;
            // 
            // colRequestHistoryType
            // 
            this.colRequestHistoryType.FillWeight = 60F;
            this.colRequestHistoryType.HeaderText = "Type";
            this.colRequestHistoryType.MinimumWidth = 6;
            this.colRequestHistoryType.Name = "colRequestHistoryType";
            this.colRequestHistoryType.ReadOnly = true;
            // 
            // colRequestHistoryAmount
            // 
            this.colRequestHistoryAmount.FillWeight = 70F;
            this.colRequestHistoryAmount.HeaderText = "Amount";
            this.colRequestHistoryAmount.MinimumWidth = 6;
            this.colRequestHistoryAmount.Name = "colRequestHistoryAmount";
            this.colRequestHistoryAmount.ReadOnly = true;
            // 
            // colRequestHistoryStatus
            // 
            this.colRequestHistoryStatus.FillWeight = 70F;
            this.colRequestHistoryStatus.HeaderText = "Status";
            this.colRequestHistoryStatus.MinimumWidth = 6;
            this.colRequestHistoryStatus.Name = "colRequestHistoryStatus";
            this.colRequestHistoryStatus.ReadOnly = true;
            // 
            // colRequestHistoryApprovedBy
            // 
            this.colRequestHistoryApprovedBy.FillWeight = 90F;
            this.colRequestHistoryApprovedBy.HeaderText = "Approved By";
            this.colRequestHistoryApprovedBy.MinimumWidth = 6;
            this.colRequestHistoryApprovedBy.Name = "colRequestHistoryApprovedBy";
            this.colRequestHistoryApprovedBy.ReadOnly = true;
            // 
            // tabActivityRecords
            // 
            this.tabActivityRecords.BackColor = System.Drawing.Color.FloralWhite;
            this.tabActivityRecords.Controls.Add(this.pnlActivityFilters);
            this.tabActivityRecords.Controls.Add(this.pnlActivityRecords);
            this.tabActivityRecords.Location = new System.Drawing.Point(4, 25);
            this.tabActivityRecords.Name = "tabActivityRecords";
            this.tabActivityRecords.Padding = new System.Windows.Forms.Padding(3);
            this.tabActivityRecords.Size = new System.Drawing.Size(937, 516);
            this.tabActivityRecords.TabIndex = 1;
            this.tabActivityRecords.Text = "Activity Records";
            this.tabActivityRecords.UseVisualStyleBackColor = false;
            // 
            // pnlActivityFilters
            // 
            this.pnlActivityFilters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlActivityFilters.BackColor = System.Drawing.Color.White;
            this.pnlActivityFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActivityFilters.Controls.Add(this.lblActivityFrom);
            this.pnlActivityFilters.Controls.Add(this.dtpActivityFrom);
            this.pnlActivityFilters.Controls.Add(this.lblActivityTo);
            this.pnlActivityFilters.Controls.Add(this.dtpActivityTo);
            this.pnlActivityFilters.Controls.Add(this.lblActivityUser);
            this.pnlActivityFilters.Controls.Add(this.cboActivityUser);
            this.pnlActivityFilters.Controls.Add(this.lblActivityAction);
            this.pnlActivityFilters.Controls.Add(this.cboActivityAction);
            this.pnlActivityFilters.Controls.Add(this.btnLoadActivity);
            this.pnlActivityFilters.Location = new System.Drawing.Point(8, 8);
            this.pnlActivityFilters.Name = "pnlActivityFilters";
            this.pnlActivityFilters.Size = new System.Drawing.Size(921, 56);
            this.pnlActivityFilters.TabIndex = 0;
            // 
            // lblActivityFrom
            // 
            this.lblActivityFrom.AutoSize = true;
            this.lblActivityFrom.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActivityFrom.Location = new System.Drawing.Point(12, 18);
            this.lblActivityFrom.Name = "lblActivityFrom";
            this.lblActivityFrom.Size = new System.Drawing.Size(40, 18);
            this.lblActivityFrom.TabIndex = 0;
            this.lblActivityFrom.Text = "From";
            // 
            // dtpActivityFrom
            // 
            this.dtpActivityFrom.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpActivityFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpActivityFrom.Location = new System.Drawing.Point(65, 14);
            this.dtpActivityFrom.Name = "dtpActivityFrom";
            this.dtpActivityFrom.Size = new System.Drawing.Size(130, 27);
            this.dtpActivityFrom.TabIndex = 1;
            // 
            // lblActivityTo
            // 
            this.lblActivityTo.AutoSize = true;
            this.lblActivityTo.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActivityTo.Location = new System.Drawing.Point(210, 18);
            this.lblActivityTo.Name = "lblActivityTo";
            this.lblActivityTo.Size = new System.Drawing.Size(23, 18);
            this.lblActivityTo.TabIndex = 2;
            this.lblActivityTo.Text = "To";
            // 
            // dtpActivityTo
            // 
            this.dtpActivityTo.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpActivityTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpActivityTo.Location = new System.Drawing.Point(245, 14);
            this.dtpActivityTo.Name = "dtpActivityTo";
            this.dtpActivityTo.Size = new System.Drawing.Size(130, 27);
            this.dtpActivityTo.TabIndex = 3;
            // 
            // lblActivityUser
            // 
            this.lblActivityUser.AutoSize = true;
            this.lblActivityUser.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActivityUser.Location = new System.Drawing.Point(390, 18);
            this.lblActivityUser.Name = "lblActivityUser";
            this.lblActivityUser.Size = new System.Drawing.Size(40, 18);
            this.lblActivityUser.TabIndex = 4;
            this.lblActivityUser.Text = "User";
            // 
            // cboActivityUser
            // 
            this.cboActivityUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboActivityUser.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboActivityUser.FormattingEnabled = true;
            this.cboActivityUser.Items.AddRange(new object[] {
            "All Users"});
            this.cboActivityUser.Location = new System.Drawing.Point(440, 13);
            this.cboActivityUser.Name = "cboActivityUser";
            this.cboActivityUser.Size = new System.Drawing.Size(170, 28);
            this.cboActivityUser.TabIndex = 5;
            // 
            // lblActivityAction
            // 
            this.lblActivityAction.AutoSize = true;
            this.lblActivityAction.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActivityAction.Location = new System.Drawing.Point(625, 18);
            this.lblActivityAction.Name = "lblActivityAction";
            this.lblActivityAction.Size = new System.Drawing.Size(57, 18);
            this.lblActivityAction.TabIndex = 6;
            this.lblActivityAction.Text = "Action";
            // 
            // cboActivityAction
            // 
            this.cboActivityAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboActivityAction.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboActivityAction.FormattingEnabled = true;
            this.cboActivityAction.Items.AddRange(new object[] {
            "All",
            "Login",
            "Order",
            "Payment",
            "Void / Refund",
            "Menu",
            "Settings"});
            this.cboActivityAction.Location = new System.Drawing.Point(690, 13);
            this.cboActivityAction.Name = "cboActivityAction";
            this.cboActivityAction.Size = new System.Drawing.Size(120, 28);
            this.cboActivityAction.TabIndex = 7;
            // 
            // btnLoadActivity
            // 
            this.btnLoadActivity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnLoadActivity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadActivity.FlatAppearance.BorderSize = 0;
            this.btnLoadActivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadActivity.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadActivity.ForeColor = System.Drawing.Color.White;
            this.btnLoadActivity.Location = new System.Drawing.Point(820, 11);
            this.btnLoadActivity.Name = "btnLoadActivity";
            this.btnLoadActivity.Size = new System.Drawing.Size(90, 34);
            this.btnLoadActivity.TabIndex = 8;
            this.btnLoadActivity.Text = "Load";
            this.btnLoadActivity.UseVisualStyleBackColor = false;
            this.btnLoadActivity.Click += new System.EventHandler(this.btnLoadActivity_Click);
            // 
            // pnlActivityRecords
            // 
            this.pnlActivityRecords.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlActivityRecords.BackColor = System.Drawing.Color.White;
            this.pnlActivityRecords.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActivityRecords.Controls.Add(this.dgvActivityRecords);
            this.pnlActivityRecords.Location = new System.Drawing.Point(8, 72);
            this.pnlActivityRecords.Name = "pnlActivityRecords";
            this.pnlActivityRecords.Size = new System.Drawing.Size(921, 436);
            this.pnlActivityRecords.TabIndex = 1;
            // 
            // dgvActivityRecords
            // 
            this.dgvActivityRecords.AllowUserToAddRows = false;
            this.dgvActivityRecords.AllowUserToDeleteRows = false;
            this.dgvActivityRecords.AllowUserToResizeRows = false;
            this.dgvActivityRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActivityRecords.BackgroundColor = System.Drawing.Color.White;
            this.dgvActivityRecords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvActivityRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvActivityRecords.ColumnHeadersHeight = 36;
            this.dgvActivityRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvActivityRecords.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colActivityRecordsDateTime,
            this.colActivityRecordsUser,
            this.colActivityRecordsRole,
            this.colActivityRecordsAction,
            this.colActivityRecordsDetails});
            this.dgvActivityRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvActivityRecords.EnableHeadersVisualStyles = false;
            this.dgvActivityRecords.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvActivityRecords.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvActivityRecords.Location = new System.Drawing.Point(0, 0);
            this.dgvActivityRecords.MultiSelect = false;
            this.dgvActivityRecords.Name = "dgvActivityRecords";
            this.dgvActivityRecords.ReadOnly = true;
            this.dgvActivityRecords.RowHeadersVisible = false;
            this.dgvActivityRecords.RowHeadersWidth = 51;
            this.dgvActivityRecords.RowTemplate.Height = 28;
            this.dgvActivityRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActivityRecords.Size = new System.Drawing.Size(919, 434);
            this.dgvActivityRecords.TabIndex = 0;
            // 
            // colActivityRecordsDateTime
            // 
            this.colActivityRecordsDateTime.FillWeight = 100F;
            this.colActivityRecordsDateTime.HeaderText = "Date / Time";
            this.colActivityRecordsDateTime.MinimumWidth = 6;
            this.colActivityRecordsDateTime.Name = "colActivityRecordsDateTime";
            this.colActivityRecordsDateTime.ReadOnly = true;
            // 
            // colActivityRecordsUser
            // 
            this.colActivityRecordsUser.FillWeight = 90F;
            this.colActivityRecordsUser.HeaderText = "User";
            this.colActivityRecordsUser.MinimumWidth = 6;
            this.colActivityRecordsUser.Name = "colActivityRecordsUser";
            this.colActivityRecordsUser.ReadOnly = true;
            // 
            // colActivityRecordsRole
            // 
            this.colActivityRecordsRole.FillWeight = 80F;
            this.colActivityRecordsRole.HeaderText = "Role";
            this.colActivityRecordsRole.MinimumWidth = 6;
            this.colActivityRecordsRole.Name = "colActivityRecordsRole";
            this.colActivityRecordsRole.ReadOnly = true;
            // 
            // colActivityRecordsAction
            // 
            this.colActivityRecordsAction.FillWeight = 100F;
            this.colActivityRecordsAction.HeaderText = "Action";
            this.colActivityRecordsAction.MinimumWidth = 6;
            this.colActivityRecordsAction.Name = "colActivityRecordsAction";
            this.colActivityRecordsAction.ReadOnly = true;
            // 
            // colActivityRecordsDetails
            // 
            this.colActivityRecordsDetails.FillWeight = 220F;
            this.colActivityRecordsDetails.HeaderText = "Details";
            this.colActivityRecordsDetails.MinimumWidth = 6;
            this.colActivityRecordsDetails.Name = "colActivityRecordsDetails";
            this.colActivityRecordsDetails.ReadOnly = true;
            // 
            // tabGeneralSettings
            // 
            this.tabGeneralSettings.BackColor = System.Drawing.Color.FloralWhite;
            this.tabGeneralSettings.Controls.Add(this.grpPricing);
            this.tabGeneralSettings.Controls.Add(this.grpKitchenRules);
            this.tabGeneralSettings.Controls.Add(this.grpPaymentMethods);
            this.tabGeneralSettings.Controls.Add(this.grpReceipt);
            this.tabGeneralSettings.Controls.Add(this.btnResetSettings);
            this.tabGeneralSettings.Controls.Add(this.btnSaveSettings);
            this.tabGeneralSettings.Location = new System.Drawing.Point(4, 25);
            this.tabGeneralSettings.Name = "tabGeneralSettings";
            this.tabGeneralSettings.Padding = new System.Windows.Forms.Padding(3);
            this.tabGeneralSettings.Size = new System.Drawing.Size(937, 516);
            this.tabGeneralSettings.TabIndex = 2;
            this.tabGeneralSettings.Text = "Order & Payment Settings";
            this.tabGeneralSettings.UseVisualStyleBackColor = false;
            // 
            // grpPricing
            // 
            this.grpPricing.Controls.Add(this.lblTaxRate);
            this.grpPricing.Controls.Add(this.numTaxRate);
            this.grpPricing.Controls.Add(this.lblServiceCharge);
            this.grpPricing.Controls.Add(this.numServiceCharge);
            this.grpPricing.Controls.Add(this.lblSeniorDiscount);
            this.grpPricing.Controls.Add(this.numSeniorDiscount);
            this.grpPricing.Controls.Add(this.lblMaxDiscount);
            this.grpPricing.Controls.Add(this.numMaxDiscount);
            this.grpPricing.Controls.Add(this.chkTaxInclusive);
            this.grpPricing.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPricing.Location = new System.Drawing.Point(8, 8);
            this.grpPricing.Name = "grpPricing";
            this.grpPricing.Size = new System.Drawing.Size(455, 225);
            this.grpPricing.TabIndex = 0;
            this.grpPricing.TabStop = false;
            this.grpPricing.Text = "Pricing, Tax && Discounts";
            // 
            // lblTaxRate
            // 
            this.lblTaxRate.AutoSize = true;
            this.lblTaxRate.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTaxRate.Location = new System.Drawing.Point(15, 35);
            this.lblTaxRate.Name = "lblTaxRate";
            this.lblTaxRate.Size = new System.Drawing.Size(109, 18);
            this.lblTaxRate.TabIndex = 0;
            this.lblTaxRate.Text = "Tax Rate (%)";
            // 
            // numTaxRate
            // 
            this.numTaxRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numTaxRate.DecimalPlaces = 2;
            this.numTaxRate.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numTaxRate.Location = new System.Drawing.Point(295, 31);
            this.numTaxRate.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numTaxRate.Name = "numTaxRate";
            this.numTaxRate.Size = new System.Drawing.Size(140, 27);
            this.numTaxRate.TabIndex = 1;
            this.numTaxRate.ThousandsSeparator = true;
            this.numTaxRate.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // lblServiceCharge
            // 
            this.lblServiceCharge.AutoSize = true;
            this.lblServiceCharge.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServiceCharge.Location = new System.Drawing.Point(15, 72);
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Size = new System.Drawing.Size(160, 18);
            this.lblServiceCharge.TabIndex = 2;
            this.lblServiceCharge.Text = "Service Charge (%)";
            // 
            // numServiceCharge
            // 
            this.numServiceCharge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numServiceCharge.DecimalPlaces = 2;
            this.numServiceCharge.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numServiceCharge.Location = new System.Drawing.Point(295, 68);
            this.numServiceCharge.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numServiceCharge.Name = "numServiceCharge";
            this.numServiceCharge.Size = new System.Drawing.Size(140, 27);
            this.numServiceCharge.TabIndex = 3;
            this.numServiceCharge.ThousandsSeparator = true;
            // 
            // lblSeniorDiscount
            // 
            this.lblSeniorDiscount.AutoSize = true;
            this.lblSeniorDiscount.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeniorDiscount.Location = new System.Drawing.Point(15, 109);
            this.lblSeniorDiscount.Name = "lblSeniorDiscount";
            this.lblSeniorDiscount.Size = new System.Drawing.Size(288, 18);
            this.lblSeniorDiscount.TabIndex = 4;
            this.lblSeniorDiscount.Text = "Senior Citizen / PWD Discount (%)";
            // 
            // numSeniorDiscount
            // 
            this.numSeniorDiscount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numSeniorDiscount.DecimalPlaces = 2;
            this.numSeniorDiscount.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numSeniorDiscount.Location = new System.Drawing.Point(295, 105);
            this.numSeniorDiscount.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numSeniorDiscount.Name = "numSeniorDiscount";
            this.numSeniorDiscount.Size = new System.Drawing.Size(140, 27);
            this.numSeniorDiscount.TabIndex = 5;
            this.numSeniorDiscount.ThousandsSeparator = true;
            this.numSeniorDiscount.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // lblMaxDiscount
            // 
            this.lblMaxDiscount.AutoSize = true;
            this.lblMaxDiscount.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaxDiscount.Location = new System.Drawing.Point(15, 146);
            this.lblMaxDiscount.Name = "lblMaxDiscount";
            this.lblMaxDiscount.Size = new System.Drawing.Size(203, 18);
            this.lblMaxDiscount.TabIndex = 6;
            this.lblMaxDiscount.Text = "Max Manual Discount (%)";
            // 
            // numMaxDiscount
            // 
            this.numMaxDiscount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numMaxDiscount.DecimalPlaces = 2;
            this.numMaxDiscount.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numMaxDiscount.Location = new System.Drawing.Point(295, 142);
            this.numMaxDiscount.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numMaxDiscount.Name = "numMaxDiscount";
            this.numMaxDiscount.Size = new System.Drawing.Size(140, 27);
            this.numMaxDiscount.TabIndex = 7;
            this.numMaxDiscount.ThousandsSeparator = true;
            this.numMaxDiscount.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // chkTaxInclusive
            // 
            this.chkTaxInclusive.AutoSize = true;
            this.chkTaxInclusive.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTaxInclusive.Location = new System.Drawing.Point(18, 185);
            this.chkTaxInclusive.Name = "chkTaxInclusive";
            this.chkTaxInclusive.Size = new System.Drawing.Size(271, 22);
            this.chkTaxInclusive.TabIndex = 8;
            this.chkTaxInclusive.Text = "Menu prices are tax-inclusive";
            this.chkTaxInclusive.UseVisualStyleBackColor = true;
            // 
            // grpKitchenRules
            // 
            this.grpKitchenRules.Controls.Add(this.lblLateThreshold);
            this.grpKitchenRules.Controls.Add(this.numLateThreshold);
            this.grpKitchenRules.Controls.Add(this.lblEditRule);
            this.grpKitchenRules.Controls.Add(this.cboEditRule);
            this.grpKitchenRules.Controls.Add(this.lblMaxQuantity);
            this.grpKitchenRules.Controls.Add(this.numMaxQuantity);
            this.grpKitchenRules.Controls.Add(this.chkConfirmCancel);
            this.grpKitchenRules.Controls.Add(this.chkManagerForVoid);
            this.grpKitchenRules.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpKitchenRules.Location = new System.Drawing.Point(474, 8);
            this.grpKitchenRules.Name = "grpKitchenRules";
            this.grpKitchenRules.Size = new System.Drawing.Size(455, 225);
            this.grpKitchenRules.TabIndex = 1;
            this.grpKitchenRules.TabStop = false;
            this.grpKitchenRules.Text = "Kitchen && Order Rules";
            // 
            // lblLateThreshold
            // 
            this.lblLateThreshold.AutoSize = true;
            this.lblLateThreshold.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLateThreshold.Location = new System.Drawing.Point(15, 35);
            this.lblLateThreshold.Name = "lblLateThreshold";
            this.lblLateThreshold.Size = new System.Drawing.Size(237, 18);
            this.lblLateThreshold.TabIndex = 0;
            this.lblLateThreshold.Text = "Late order target (minutes)";
            // 
            // numLateThreshold
            // 
            this.numLateThreshold.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numLateThreshold.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numLateThreshold.Location = new System.Drawing.Point(295, 31);
            this.numLateThreshold.Maximum = new decimal(new int[] {
            240,
            0,
            0,
            0});
            this.numLateThreshold.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLateThreshold.Name = "numLateThreshold";
            this.numLateThreshold.Size = new System.Drawing.Size(140, 27);
            this.numLateThreshold.TabIndex = 1;
            this.numLateThreshold.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // lblEditRule
            // 
            this.lblEditRule.AutoSize = true;
            this.lblEditRule.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditRule.Location = new System.Drawing.Point(15, 72);
            this.lblEditRule.Name = "lblEditRule";
            this.lblEditRule.Size = new System.Drawing.Size(211, 18);
            this.lblEditRule.TabIndex = 2;
            this.lblEditRule.Text = "Allow item changes until";
            // 
            // cboEditRule
            // 
            this.cboEditRule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboEditRule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEditRule.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEditRule.FormattingEnabled = true;
            this.cboEditRule.Items.AddRange(new object[] {
            "New",
            "Accepted"});
            this.cboEditRule.Location = new System.Drawing.Point(295, 68);
            this.cboEditRule.Name = "cboEditRule";
            this.cboEditRule.Size = new System.Drawing.Size(140, 28);
            this.cboEditRule.TabIndex = 3;
            // 
            // lblMaxQuantity
            // 
            this.lblMaxQuantity.AutoSize = true;
            this.lblMaxQuantity.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaxQuantity.Location = new System.Drawing.Point(15, 109);
            this.lblMaxQuantity.Name = "lblMaxQuantity";
            this.lblMaxQuantity.Size = new System.Drawing.Size(186, 18);
            this.lblMaxQuantity.TabIndex = 4;
            this.lblMaxQuantity.Text = "Max quantity per item";
            // 
            // numMaxQuantity
            // 
            this.numMaxQuantity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numMaxQuantity.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numMaxQuantity.Location = new System.Drawing.Point(295, 105);
            this.numMaxQuantity.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.numMaxQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMaxQuantity.Name = "numMaxQuantity";
            this.numMaxQuantity.Size = new System.Drawing.Size(140, 27);
            this.numMaxQuantity.TabIndex = 5;
            this.numMaxQuantity.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // chkConfirmCancel
            // 
            this.chkConfirmCancel.AutoSize = true;
            this.chkConfirmCancel.Checked = true;
            this.chkConfirmCancel.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConfirmCancel.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkConfirmCancel.Location = new System.Drawing.Point(18, 150);
            this.chkConfirmCancel.Name = "chkConfirmCancel";
            this.chkConfirmCancel.Size = new System.Drawing.Size(407, 22);
            this.chkConfirmCancel.TabIndex = 6;
            this.chkConfirmCancel.Text = "Ask for confirmation before cancelling orders";
            this.chkConfirmCancel.UseVisualStyleBackColor = true;
            // 
            // chkManagerForVoid
            // 
            this.chkManagerForVoid.AutoSize = true;
            this.chkManagerForVoid.Checked = true;
            this.chkManagerForVoid.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkManagerForVoid.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkManagerForVoid.Location = new System.Drawing.Point(18, 185);
            this.chkManagerForVoid.Name = "chkManagerForVoid";
            this.chkManagerForVoid.Size = new System.Drawing.Size(415, 22);
            this.chkManagerForVoid.TabIndex = 7;
            this.chkManagerForVoid.Text = "Require manager approval for voids and refunds";
            this.chkManagerForVoid.UseVisualStyleBackColor = true;
            // 
            // grpPaymentMethods
            // 
            this.grpPaymentMethods.Controls.Add(this.lblPaymentMethodsHint);
            this.grpPaymentMethods.Controls.Add(this.clbPaymentMethods);
            this.grpPaymentMethods.Controls.Add(this.txtNewPaymentMethod);
            this.grpPaymentMethods.Controls.Add(this.btnAddPaymentMethod);
            this.grpPaymentMethods.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPaymentMethods.Location = new System.Drawing.Point(8, 240);
            this.grpPaymentMethods.Name = "grpPaymentMethods";
            this.grpPaymentMethods.Size = new System.Drawing.Size(455, 230);
            this.grpPaymentMethods.TabIndex = 2;
            this.grpPaymentMethods.TabStop = false;
            this.grpPaymentMethods.Text = "Payment Methods";
            // 
            // lblPaymentMethodsHint
            // 
            this.lblPaymentMethodsHint.AutoSize = true;
            this.lblPaymentMethodsHint.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentMethodsHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblPaymentMethodsHint.Location = new System.Drawing.Point(15, 28);
            this.lblPaymentMethodsHint.Name = "lblPaymentMethodsHint";
            this.lblPaymentMethodsHint.Size = new System.Drawing.Size(434, 18);
            this.lblPaymentMethodsHint.TabIndex = 0;
            this.lblPaymentMethodsHint.Text = "Check the payment methods accepted by the cashier.";
            // 
            // clbPaymentMethods
            // 
            this.clbPaymentMethods.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.clbPaymentMethods.CheckOnClick = true;
            this.clbPaymentMethods.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbPaymentMethods.FormattingEnabled = true;
            this.clbPaymentMethods.Items.AddRange(new object[] {
            "Cash",
            "GCash",
            "Maya",
            "Credit / Debit Card"});
            this.clbPaymentMethods.Location = new System.Drawing.Point(18, 52);
            this.clbPaymentMethods.Name = "clbPaymentMethods";
            this.clbPaymentMethods.Size = new System.Drawing.Size(420, 120);
            this.clbPaymentMethods.TabIndex = 1;
            // 
            // txtNewPaymentMethod
            // 
            this.txtNewPaymentMethod.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewPaymentMethod.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewPaymentMethod.Location = new System.Drawing.Point(18, 182);
            this.txtNewPaymentMethod.Name = "txtNewPaymentMethod";
            this.txtNewPaymentMethod.Size = new System.Drawing.Size(265, 27);
            this.txtNewPaymentMethod.TabIndex = 2;
            // 
            // btnAddPaymentMethod
            // 
            this.btnAddPaymentMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddPaymentMethod.BackColor = System.Drawing.Color.White;
            this.btnAddPaymentMethod.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddPaymentMethod.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddPaymentMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPaymentMethod.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddPaymentMethod.Location = new System.Drawing.Point(290, 180);
            this.btnAddPaymentMethod.Name = "btnAddPaymentMethod";
            this.btnAddPaymentMethod.Size = new System.Drawing.Size(148, 31);
            this.btnAddPaymentMethod.TabIndex = 3;
            this.btnAddPaymentMethod.Text = "Add Method";
            this.btnAddPaymentMethod.UseVisualStyleBackColor = false;
            this.btnAddPaymentMethod.Click += new System.EventHandler(this.btnAddPaymentMethod_Click);
            // 
            // grpReceipt
            // 
            this.grpReceipt.Controls.Add(this.lblStoreName);
            this.grpReceipt.Controls.Add(this.txtStoreName);
            this.grpReceipt.Controls.Add(this.lblStoreAddress);
            this.grpReceipt.Controls.Add(this.txtStoreAddress);
            this.grpReceipt.Controls.Add(this.lblReceiptFooter);
            this.grpReceipt.Controls.Add(this.txtReceiptFooter);
            this.grpReceipt.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpReceipt.Location = new System.Drawing.Point(474, 240);
            this.grpReceipt.Name = "grpReceipt";
            this.grpReceipt.Size = new System.Drawing.Size(455, 230);
            this.grpReceipt.TabIndex = 3;
            this.grpReceipt.TabStop = false;
            this.grpReceipt.Text = "Receipt";
            // 
            // lblStoreName
            // 
            this.lblStoreName.AutoSize = true;
            this.lblStoreName.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStoreName.Location = new System.Drawing.Point(15, 30);
            this.lblStoreName.Name = "lblStoreName";
            this.lblStoreName.Size = new System.Drawing.Size(92, 18);
            this.lblStoreName.TabIndex = 0;
            this.lblStoreName.Text = "Store Name";
            // 
            // txtStoreName
            // 
            this.txtStoreName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStoreName.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStoreName.Location = new System.Drawing.Point(140, 26);
            this.txtStoreName.Name = "txtStoreName";
            this.txtStoreName.Size = new System.Drawing.Size(295, 27);
            this.txtStoreName.TabIndex = 1;
            this.txtStoreName.Text = "OrderNamo";
            // 
            // lblStoreAddress
            // 
            this.lblStoreAddress.AutoSize = true;
            this.lblStoreAddress.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStoreAddress.Location = new System.Drawing.Point(15, 70);
            this.lblStoreAddress.Name = "lblStoreAddress";
            this.lblStoreAddress.Size = new System.Drawing.Size(66, 18);
            this.lblStoreAddress.TabIndex = 2;
            this.lblStoreAddress.Text = "Address";
            // 
            // txtStoreAddress
            // 
            this.txtStoreAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStoreAddress.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStoreAddress.Location = new System.Drawing.Point(140, 66);
            this.txtStoreAddress.Name = "txtStoreAddress";
            this.txtStoreAddress.Size = new System.Drawing.Size(295, 27);
            this.txtStoreAddress.TabIndex = 3;
            // 
            // lblReceiptFooter
            // 
            this.lblReceiptFooter.AutoSize = true;
            this.lblReceiptFooter.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiptFooter.Location = new System.Drawing.Point(15, 110);
            this.lblReceiptFooter.Name = "lblReceiptFooter";
            this.lblReceiptFooter.Size = new System.Drawing.Size(126, 18);
            this.lblReceiptFooter.TabIndex = 4;
            this.lblReceiptFooter.Text = "Receipt Footer";
            // 
            // txtReceiptFooter
            // 
            this.txtReceiptFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReceiptFooter.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReceiptFooter.Location = new System.Drawing.Point(140, 106);
            this.txtReceiptFooter.Multiline = true;
            this.txtReceiptFooter.Name = "txtReceiptFooter";
            this.txtReceiptFooter.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceiptFooter.Size = new System.Drawing.Size(295, 60);
            this.txtReceiptFooter.TabIndex = 5;
            this.txtReceiptFooter.Text = "Thank you! Feeding you like family.";
            // 
            // btnResetSettings
            // 
            this.btnResetSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetSettings.BackColor = System.Drawing.Color.White;
            this.btnResetSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetSettings.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnResetSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetSettings.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnResetSettings.Location = new System.Drawing.Point(523, 478);
            this.btnResetSettings.Name = "btnResetSettings";
            this.btnResetSettings.Size = new System.Drawing.Size(200, 32);
            this.btnResetSettings.TabIndex = 4;
            this.btnResetSettings.Text = "Reset";
            this.btnResetSettings.UseVisualStyleBackColor = false;
            this.btnResetSettings.Click += new System.EventHandler(this.btnResetSettings_Click);
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnSaveSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveSettings.FlatAppearance.BorderSize = 0;
            this.btnSaveSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSettings.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveSettings.ForeColor = System.Drawing.Color.White;
            this.btnSaveSettings.Location = new System.Drawing.Point(729, 478);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(200, 32);
            this.btnSaveSettings.TabIndex = 5;
            this.btnSaveSettings.Text = "Save Settings";
            this.btnSaveSettings.UseVisualStyleBackColor = false;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // AdminSettingsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tabServiceSettings);
            this.Name = "AdminSettingsUC";
            this.Size = new System.Drawing.Size(1005, 653);
            this.tabServiceSettings.ResumeLayout(false);
            this.tabApprovals.ResumeLayout(false);
            this.tabApprovals.PerformLayout();
            this.pnlPendingRequests.ResumeLayout(false);
            this.pnlPendingRequests.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingRequests)).EndInit();
            this.grpDecision.ResumeLayout(false);
            this.grpDecision.PerformLayout();
            this.grpRequestHistory.ResumeLayout(false);
            this.grpRequestHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequestHistory)).EndInit();
            this.tabActivityRecords.ResumeLayout(false);
            this.tabActivityRecords.PerformLayout();
            this.pnlActivityFilters.ResumeLayout(false);
            this.pnlActivityFilters.PerformLayout();
            this.pnlActivityRecords.ResumeLayout(false);
            this.pnlActivityRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivityRecords)).EndInit();
            this.tabGeneralSettings.ResumeLayout(false);
            this.tabGeneralSettings.PerformLayout();
            this.grpPricing.ResumeLayout(false);
            this.grpPricing.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTaxRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numServiceCharge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSeniorDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxDiscount)).EndInit();
            this.grpKitchenRules.ResumeLayout(false);
            this.grpKitchenRules.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLateThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxQuantity)).EndInit();
            this.grpPaymentMethods.ResumeLayout(false);
            this.grpPaymentMethods.PerformLayout();
            this.grpReceipt.ResumeLayout(false);
            this.grpReceipt.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabServiceSettings;
        private System.Windows.Forms.TabPage tabApprovals;
        private System.Windows.Forms.Label lblPendingTitle;
        private System.Windows.Forms.Panel pnlPendingRequests;
        private System.Windows.Forms.DataGridView dgvPendingRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendingRequestsRequestNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendingRequestsOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendingRequestsType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendingRequestsAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendingRequestsReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendingRequestsRequestedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPendingRequestsRequestedAt;
        private System.Windows.Forms.GroupBox grpDecision;
        private System.Windows.Forms.Label lblSelectedRequest;
        private System.Windows.Forms.Label lblManagerRemarks;
        private System.Windows.Forms.TextBox txtManagerRemarks;
        private System.Windows.Forms.Button btnApproveRequest;
        private System.Windows.Forms.Button btnRejectRequest;
        private System.Windows.Forms.GroupBox grpRequestHistory;
        private System.Windows.Forms.DataGridView dgvRequestHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestHistoryRequestNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestHistoryOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestHistoryType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestHistoryAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestHistoryStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRequestHistoryApprovedBy;
        private System.Windows.Forms.TabPage tabActivityRecords;
        private System.Windows.Forms.Panel pnlActivityFilters;
        private System.Windows.Forms.Label lblActivityFrom;
        private System.Windows.Forms.DateTimePicker dtpActivityFrom;
        private System.Windows.Forms.Label lblActivityTo;
        private System.Windows.Forms.DateTimePicker dtpActivityTo;
        private System.Windows.Forms.Label lblActivityUser;
        private System.Windows.Forms.ComboBox cboActivityUser;
        private System.Windows.Forms.Label lblActivityAction;
        private System.Windows.Forms.ComboBox cboActivityAction;
        private System.Windows.Forms.Button btnLoadActivity;
        private System.Windows.Forms.Panel pnlActivityRecords;
        private System.Windows.Forms.DataGridView dgvActivityRecords;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityRecordsDateTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityRecordsUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityRecordsRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityRecordsAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityRecordsDetails;
        private System.Windows.Forms.TabPage tabGeneralSettings;
        private System.Windows.Forms.GroupBox grpPricing;
        private System.Windows.Forms.Label lblTaxRate;
        private System.Windows.Forms.NumericUpDown numTaxRate;
        private System.Windows.Forms.Label lblServiceCharge;
        private System.Windows.Forms.NumericUpDown numServiceCharge;
        private System.Windows.Forms.Label lblSeniorDiscount;
        private System.Windows.Forms.NumericUpDown numSeniorDiscount;
        private System.Windows.Forms.Label lblMaxDiscount;
        private System.Windows.Forms.NumericUpDown numMaxDiscount;
        private System.Windows.Forms.CheckBox chkTaxInclusive;
        private System.Windows.Forms.GroupBox grpKitchenRules;
        private System.Windows.Forms.Label lblLateThreshold;
        private System.Windows.Forms.NumericUpDown numLateThreshold;
        private System.Windows.Forms.Label lblEditRule;
        private System.Windows.Forms.ComboBox cboEditRule;
        private System.Windows.Forms.Label lblMaxQuantity;
        private System.Windows.Forms.NumericUpDown numMaxQuantity;
        private System.Windows.Forms.CheckBox chkConfirmCancel;
        private System.Windows.Forms.CheckBox chkManagerForVoid;
        private System.Windows.Forms.GroupBox grpPaymentMethods;
        private System.Windows.Forms.Label lblPaymentMethodsHint;
        private System.Windows.Forms.CheckedListBox clbPaymentMethods;
        private System.Windows.Forms.TextBox txtNewPaymentMethod;
        private System.Windows.Forms.Button btnAddPaymentMethod;
        private System.Windows.Forms.GroupBox grpReceipt;
        private System.Windows.Forms.Label lblStoreName;
        private System.Windows.Forms.TextBox txtStoreName;
        private System.Windows.Forms.Label lblStoreAddress;
        private System.Windows.Forms.TextBox txtStoreAddress;
        private System.Windows.Forms.Label lblReceiptFooter;
        private System.Windows.Forms.TextBox txtReceiptFooter;
        private System.Windows.Forms.Button btnResetSettings;
        private System.Windows.Forms.Button btnSaveSettings;
    }
}
