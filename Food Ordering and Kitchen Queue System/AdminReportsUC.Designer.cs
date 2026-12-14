namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class AdminReportsUC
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlReportFilters = new System.Windows.Forms.Panel();
            this.lblDateFrom = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.lblDateTo = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.lblReportOrderType = new System.Windows.Forms.Label();
            this.cboReportOrderType = new System.Windows.Forms.ComboBox();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.pnlTotalSalesCard = new System.Windows.Forms.Panel();
            this.lblTotalSalesCaption = new System.Windows.Forms.Label();
            this.lblTotalSalesValue = new System.Windows.Forms.Label();
            this.pnlOrdersCompletedCard = new System.Windows.Forms.Panel();
            this.lblOrdersCompletedCaption = new System.Windows.Forms.Label();
            this.lblOrdersCompletedValue = new System.Windows.Forms.Label();
            this.pnlAvgPrepTimeCard = new System.Windows.Forms.Panel();
            this.lblAvgPrepTimeCaption = new System.Windows.Forms.Label();
            this.lblAvgPrepTimeValue = new System.Windows.Forms.Label();
            this.pnlCancelledRefundedCard = new System.Windows.Forms.Panel();
            this.lblCancelledRefundedCaption = new System.Windows.Forms.Label();
            this.lblCancelledRefundedValue = new System.Windows.Forms.Label();
            this.tabReports = new System.Windows.Forms.TabControl();
            this.tabSalesByDate = new System.Windows.Forms.TabPage();
            this.dgvSalesByDate = new System.Windows.Forms.DataGridView();
            this.colSalesByDateDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesByDateOrderType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesByDateOrders = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesByDateGrossSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesByDateDiscounts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesByDateTax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesByDateNetSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabTopItems = new System.Windows.Forms.TabPage();
            this.dgvTopItems = new System.Windows.Forms.DataGridView();
            this.colTopItemsRank = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopItemsItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopItemsCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopItemsQtySold = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTopItemsSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabCategoryTotals = new System.Windows.Forms.TabPage();
            this.dgvCategoryTotals = new System.Windows.Forms.DataGridView();
            this.colCategoryTotalsCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoryTotalsQtySold = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoryTotalsSales = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoryTotalsShare = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPrepTime = new System.Windows.Forms.TabPage();
            this.dgvPrepTime = new System.Windows.Forms.DataGridView();
            this.colPrepTimeOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrepTimeOrderType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrepTimeReceived = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrepTimeReady = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrepTimePrepMinutes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrepTimeStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabCancelledRefunded = new System.Windows.Forms.TabPage();
            this.dgvCancelledRefunded = new System.Windows.Forms.DataGridView();
            this.colCancelledRefundedOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCancelledRefundedType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCancelledRefundedAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCancelledRefundedReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCancelledRefundedAuthorizedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCancelledRefundedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlReportFilters.SuspendLayout();
            this.pnlTotalSalesCard.SuspendLayout();
            this.pnlOrdersCompletedCard.SuspendLayout();
            this.pnlAvgPrepTimeCard.SuspendLayout();
            this.pnlCancelledRefundedCard.SuspendLayout();
            this.tabReports.SuspendLayout();
            this.tabSalesByDate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesByDate)).BeginInit();
            this.tabTopItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopItems)).BeginInit();
            this.tabCategoryTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategoryTotals)).BeginInit();
            this.tabPrepTime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrepTime)).BeginInit();
            this.tabCancelledRefunded.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCancelledRefunded)).BeginInit();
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
            this.lblTitle.Size = new System.Drawing.Size(106, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Reports";
            // 
            // pnlReportFilters
            // 
            this.pnlReportFilters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlReportFilters.BackColor = System.Drawing.Color.White;
            this.pnlReportFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReportFilters.Controls.Add(this.lblDateFrom);
            this.pnlReportFilters.Controls.Add(this.dtpDateFrom);
            this.pnlReportFilters.Controls.Add(this.lblDateTo);
            this.pnlReportFilters.Controls.Add(this.dtpDateTo);
            this.pnlReportFilters.Controls.Add(this.lblReportOrderType);
            this.pnlReportFilters.Controls.Add(this.cboReportOrderType);
            this.pnlReportFilters.Controls.Add(this.btnGenerateReport);
            this.pnlReportFilters.Controls.Add(this.btnExportCsv);
            this.pnlReportFilters.Controls.Add(this.btnPrintReport);
            this.pnlReportFilters.Location = new System.Drawing.Point(30, 85);
            this.pnlReportFilters.Name = "pnlReportFilters";
            this.pnlReportFilters.Size = new System.Drawing.Size(945, 60);
            this.pnlReportFilters.TabIndex = 2;
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateFrom.Location = new System.Drawing.Point(12, 20);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(40, 18);
            this.lblDateFrom.TabIndex = 0;
            this.lblDateFrom.Text = "From";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Location = new System.Drawing.Point(65, 16);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(130, 27);
            this.dtpDateFrom.TabIndex = 1;
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTo.Location = new System.Drawing.Point(210, 20);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(23, 18);
            this.lblDateTo.TabIndex = 2;
            this.lblDateTo.Text = "To";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Location = new System.Drawing.Point(245, 16);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(130, 27);
            this.dtpDateTo.TabIndex = 3;
            // 
            // lblReportOrderType
            // 
            this.lblReportOrderType.AutoSize = true;
            this.lblReportOrderType.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportOrderType.Location = new System.Drawing.Point(390, 20);
            this.lblReportOrderType.Name = "lblReportOrderType";
            this.lblReportOrderType.Size = new System.Drawing.Size(92, 18);
            this.lblReportOrderType.TabIndex = 4;
            this.lblReportOrderType.Text = "Order Type";
            // 
            // cboReportOrderType
            // 
            this.cboReportOrderType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReportOrderType.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboReportOrderType.FormattingEnabled = true;
            this.cboReportOrderType.Items.AddRange(new object[] {
            "All",
            "Dine-in",
            "Takeout",
            "Pickup"});
            this.cboReportOrderType.Location = new System.Drawing.Point(490, 15);
            this.cboReportOrderType.Name = "cboReportOrderType";
            this.cboReportOrderType.Size = new System.Drawing.Size(105, 28);
            this.cboReportOrderType.TabIndex = 5;
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerateReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnGenerateReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateReport.FlatAppearance.BorderSize = 0;
            this.btnGenerateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateReport.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(605, 13);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(100, 34);
            this.btnGenerateReport.TabIndex = 6;
            this.btnGenerateReport.Text = "Generate";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportCsv.BackColor = System.Drawing.Color.White;
            this.btnExportCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportCsv.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCsv.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportCsv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnExportCsv.Location = new System.Drawing.Point(711, 13);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(122, 34);
            this.btnExportCsv.TabIndex = 7;
            this.btnExportCsv.Text = "Export CSV";
            this.btnExportCsv.UseVisualStyleBackColor = false;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrintReport.BackColor = System.Drawing.Color.White;
            this.btnPrintReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPrintReport.Location = new System.Drawing.Point(839, 13);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(92, 34);
            this.btnPrintReport.TabIndex = 8;
            this.btnPrintReport.Text = "Print";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // pnlTotalSalesCard
            // 
            this.pnlTotalSalesCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pnlTotalSalesCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalSalesCard.Controls.Add(this.lblTotalSalesCaption);
            this.pnlTotalSalesCard.Controls.Add(this.lblTotalSalesValue);
            this.pnlTotalSalesCard.Location = new System.Drawing.Point(30, 160);
            this.pnlTotalSalesCard.Name = "pnlTotalSalesCard";
            this.pnlTotalSalesCard.Size = new System.Drawing.Size(225, 70);
            this.pnlTotalSalesCard.TabIndex = 3;
            // 
            // lblTotalSalesCaption
            // 
            this.lblTotalSalesCaption.AutoSize = true;
            this.lblTotalSalesCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSalesCaption.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblTotalSalesCaption.Location = new System.Drawing.Point(12, 12);
            this.lblTotalSalesCaption.Name = "lblTotalSalesCaption";
            this.lblTotalSalesCaption.Size = new System.Drawing.Size(88, 16);
            this.lblTotalSalesCaption.TabIndex = 0;
            this.lblTotalSalesCaption.Text = "TOTAL SALES";
            // 
            // lblTotalSalesValue
            // 
            this.lblTotalSalesValue.AutoSize = true;
            this.lblTotalSalesValue.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSalesValue.ForeColor = System.Drawing.Color.White;
            this.lblTotalSalesValue.Location = new System.Drawing.Point(10, 32);
            this.lblTotalSalesValue.Name = "lblTotalSalesValue";
            this.lblTotalSalesValue.Size = new System.Drawing.Size(86, 28);
            this.lblTotalSalesValue.TabIndex = 1;
            this.lblTotalSalesValue.Text = "₱ 0.00";
            // 
            // pnlOrdersCompletedCard
            // 
            this.pnlOrdersCompletedCard.BackColor = System.Drawing.Color.White;
            this.pnlOrdersCompletedCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrdersCompletedCard.Controls.Add(this.lblOrdersCompletedCaption);
            this.pnlOrdersCompletedCard.Controls.Add(this.lblOrdersCompletedValue);
            this.pnlOrdersCompletedCard.Location = new System.Drawing.Point(270, 160);
            this.pnlOrdersCompletedCard.Name = "pnlOrdersCompletedCard";
            this.pnlOrdersCompletedCard.Size = new System.Drawing.Size(225, 70);
            this.pnlOrdersCompletedCard.TabIndex = 4;
            // 
            // lblOrdersCompletedCaption
            // 
            this.lblOrdersCompletedCaption.AutoSize = true;
            this.lblOrdersCompletedCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrdersCompletedCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblOrdersCompletedCaption.Location = new System.Drawing.Point(12, 12);
            this.lblOrdersCompletedCaption.Name = "lblOrdersCompletedCaption";
            this.lblOrdersCompletedCaption.Size = new System.Drawing.Size(125, 16);
            this.lblOrdersCompletedCaption.TabIndex = 0;
            this.lblOrdersCompletedCaption.Text = "ORDERS COMPLETED";
            // 
            // lblOrdersCompletedValue
            // 
            this.lblOrdersCompletedValue.AutoSize = true;
            this.lblOrdersCompletedValue.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrdersCompletedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblOrdersCompletedValue.Location = new System.Drawing.Point(10, 32);
            this.lblOrdersCompletedValue.Name = "lblOrdersCompletedValue";
            this.lblOrdersCompletedValue.Size = new System.Drawing.Size(19, 28);
            this.lblOrdersCompletedValue.TabIndex = 1;
            this.lblOrdersCompletedValue.Text = "0";
            // 
            // pnlAvgPrepTimeCard
            // 
            this.pnlAvgPrepTimeCard.BackColor = System.Drawing.Color.White;
            this.pnlAvgPrepTimeCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAvgPrepTimeCard.Controls.Add(this.lblAvgPrepTimeCaption);
            this.pnlAvgPrepTimeCard.Controls.Add(this.lblAvgPrepTimeValue);
            this.pnlAvgPrepTimeCard.Location = new System.Drawing.Point(510, 160);
            this.pnlAvgPrepTimeCard.Name = "pnlAvgPrepTimeCard";
            this.pnlAvgPrepTimeCard.Size = new System.Drawing.Size(225, 70);
            this.pnlAvgPrepTimeCard.TabIndex = 5;
            // 
            // lblAvgPrepTimeCaption
            // 
            this.lblAvgPrepTimeCaption.AutoSize = true;
            this.lblAvgPrepTimeCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgPrepTimeCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblAvgPrepTimeCaption.Location = new System.Drawing.Point(12, 12);
            this.lblAvgPrepTimeCaption.Name = "lblAvgPrepTimeCaption";
            this.lblAvgPrepTimeCaption.Size = new System.Drawing.Size(162, 16);
            this.lblAvgPrepTimeCaption.TabIndex = 0;
            this.lblAvgPrepTimeCaption.Text = "AVG. PREPARATION TIME";
            // 
            // lblAvgPrepTimeValue
            // 
            this.lblAvgPrepTimeValue.AutoSize = true;
            this.lblAvgPrepTimeValue.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgPrepTimeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblAvgPrepTimeValue.Location = new System.Drawing.Point(10, 32);
            this.lblAvgPrepTimeValue.Name = "lblAvgPrepTimeValue";
            this.lblAvgPrepTimeValue.Size = new System.Drawing.Size(73, 28);
            this.lblAvgPrepTimeValue.TabIndex = 1;
            this.lblAvgPrepTimeValue.Text = "0 min";
            // 
            // pnlCancelledRefundedCard
            // 
            this.pnlCancelledRefundedCard.BackColor = System.Drawing.Color.White;
            this.pnlCancelledRefundedCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCancelledRefundedCard.Controls.Add(this.lblCancelledRefundedCaption);
            this.pnlCancelledRefundedCard.Controls.Add(this.lblCancelledRefundedValue);
            this.pnlCancelledRefundedCard.Location = new System.Drawing.Point(750, 160);
            this.pnlCancelledRefundedCard.Name = "pnlCancelledRefundedCard";
            this.pnlCancelledRefundedCard.Size = new System.Drawing.Size(225, 70);
            this.pnlCancelledRefundedCard.TabIndex = 6;
            // 
            // lblCancelledRefundedCaption
            // 
            this.lblCancelledRefundedCaption.AutoSize = true;
            this.lblCancelledRefundedCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelledRefundedCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblCancelledRefundedCaption.Location = new System.Drawing.Point(12, 12);
            this.lblCancelledRefundedCaption.Name = "lblCancelledRefundedCaption";
            this.lblCancelledRefundedCaption.Size = new System.Drawing.Size(154, 16);
            this.lblCancelledRefundedCaption.TabIndex = 0;
            this.lblCancelledRefundedCaption.Text = "CANCELLED / REFUNDED";
            // 
            // lblCancelledRefundedValue
            // 
            this.lblCancelledRefundedValue.AutoSize = true;
            this.lblCancelledRefundedValue.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelledRefundedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblCancelledRefundedValue.Location = new System.Drawing.Point(10, 32);
            this.lblCancelledRefundedValue.Name = "lblCancelledRefundedValue";
            this.lblCancelledRefundedValue.Size = new System.Drawing.Size(19, 28);
            this.lblCancelledRefundedValue.TabIndex = 1;
            this.lblCancelledRefundedValue.Text = "0";
            // 
            // tabReports
            // 
            this.tabReports.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabReports.Controls.Add(this.tabSalesByDate);
            this.tabReports.Controls.Add(this.tabTopItems);
            this.tabReports.Controls.Add(this.tabCategoryTotals);
            this.tabReports.Controls.Add(this.tabPrepTime);
            this.tabReports.Controls.Add(this.tabCancelledRefunded);
            this.tabReports.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabReports.Location = new System.Drawing.Point(30, 245);
            this.tabReports.Name = "tabReports";
            this.tabReports.SelectedIndex = 0;
            this.tabReports.Size = new System.Drawing.Size(945, 385);
            this.tabReports.TabIndex = 7;
            // 
            // tabSalesByDate
            // 
            this.tabSalesByDate.BackColor = System.Drawing.Color.FloralWhite;
            this.tabSalesByDate.Controls.Add(this.dgvSalesByDate);
            this.tabSalesByDate.Location = new System.Drawing.Point(4, 25);
            this.tabSalesByDate.Name = "tabSalesByDate";
            this.tabSalesByDate.Padding = new System.Windows.Forms.Padding(3);
            this.tabSalesByDate.Size = new System.Drawing.Size(937, 356);
            this.tabSalesByDate.TabIndex = 0;
            this.tabSalesByDate.Text = "Sales by Date";
            this.tabSalesByDate.UseVisualStyleBackColor = false;
            // 
            // dgvSalesByDate
            // 
            this.dgvSalesByDate.AllowUserToAddRows = false;
            this.dgvSalesByDate.AllowUserToDeleteRows = false;
            this.dgvSalesByDate.AllowUserToResizeRows = false;
            this.dgvSalesByDate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSalesByDate.BackgroundColor = System.Drawing.Color.White;
            this.dgvSalesByDate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSalesByDate.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSalesByDate.ColumnHeadersHeight = 36;
            this.dgvSalesByDate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSalesByDate.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSalesByDateDate,
            this.colSalesByDateOrderType,
            this.colSalesByDateOrders,
            this.colSalesByDateGrossSales,
            this.colSalesByDateDiscounts,
            this.colSalesByDateTax,
            this.colSalesByDateNetSales});
            this.dgvSalesByDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalesByDate.EnableHeadersVisualStyles = false;
            this.dgvSalesByDate.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvSalesByDate.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvSalesByDate.Location = new System.Drawing.Point(0, 0);
            this.dgvSalesByDate.MultiSelect = false;
            this.dgvSalesByDate.Name = "dgvSalesByDate";
            this.dgvSalesByDate.ReadOnly = true;
            this.dgvSalesByDate.RowHeadersVisible = false;
            this.dgvSalesByDate.RowHeadersWidth = 51;
            this.dgvSalesByDate.RowTemplate.Height = 28;
            this.dgvSalesByDate.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSalesByDate.Size = new System.Drawing.Size(937, 356);
            this.dgvSalesByDate.TabIndex = 0;
            // 
            // colSalesByDateDate
            // 
            this.colSalesByDateDate.FillWeight = 80F;
            this.colSalesByDateDate.HeaderText = "Date";
            this.colSalesByDateDate.MinimumWidth = 6;
            this.colSalesByDateDate.Name = "colSalesByDateDate";
            this.colSalesByDateDate.ReadOnly = true;
            // 
            // colSalesByDateOrderType
            // 
            this.colSalesByDateOrderType.FillWeight = 80F;
            this.colSalesByDateOrderType.HeaderText = "Order Type";
            this.colSalesByDateOrderType.MinimumWidth = 6;
            this.colSalesByDateOrderType.Name = "colSalesByDateOrderType";
            this.colSalesByDateOrderType.ReadOnly = true;
            // 
            // colSalesByDateOrders
            // 
            this.colSalesByDateOrders.FillWeight = 60F;
            this.colSalesByDateOrders.HeaderText = "Orders";
            this.colSalesByDateOrders.MinimumWidth = 6;
            this.colSalesByDateOrders.Name = "colSalesByDateOrders";
            this.colSalesByDateOrders.ReadOnly = true;
            // 
            // colSalesByDateGrossSales
            // 
            this.colSalesByDateGrossSales.FillWeight = 80F;
            this.colSalesByDateGrossSales.HeaderText = "Gross Sales";
            this.colSalesByDateGrossSales.MinimumWidth = 6;
            this.colSalesByDateGrossSales.Name = "colSalesByDateGrossSales";
            this.colSalesByDateGrossSales.ReadOnly = true;
            // 
            // colSalesByDateDiscounts
            // 
            this.colSalesByDateDiscounts.FillWeight = 70F;
            this.colSalesByDateDiscounts.HeaderText = "Discounts";
            this.colSalesByDateDiscounts.MinimumWidth = 6;
            this.colSalesByDateDiscounts.Name = "colSalesByDateDiscounts";
            this.colSalesByDateDiscounts.ReadOnly = true;
            // 
            // colSalesByDateTax
            // 
            this.colSalesByDateTax.FillWeight = 60F;
            this.colSalesByDateTax.HeaderText = "Tax";
            this.colSalesByDateTax.MinimumWidth = 6;
            this.colSalesByDateTax.Name = "colSalesByDateTax";
            this.colSalesByDateTax.ReadOnly = true;
            // 
            // colSalesByDateNetSales
            // 
            this.colSalesByDateNetSales.FillWeight = 80F;
            this.colSalesByDateNetSales.HeaderText = "Net Sales";
            this.colSalesByDateNetSales.MinimumWidth = 6;
            this.colSalesByDateNetSales.Name = "colSalesByDateNetSales";
            this.colSalesByDateNetSales.ReadOnly = true;
            // 
            // tabTopItems
            // 
            this.tabTopItems.BackColor = System.Drawing.Color.FloralWhite;
            this.tabTopItems.Controls.Add(this.dgvTopItems);
            this.tabTopItems.Location = new System.Drawing.Point(4, 25);
            this.tabTopItems.Name = "tabTopItems";
            this.tabTopItems.Padding = new System.Windows.Forms.Padding(3);
            this.tabTopItems.Size = new System.Drawing.Size(937, 356);
            this.tabTopItems.TabIndex = 1;
            this.tabTopItems.Text = "Top-Selling Items";
            this.tabTopItems.UseVisualStyleBackColor = false;
            // 
            // dgvTopItems
            // 
            this.dgvTopItems.AllowUserToAddRows = false;
            this.dgvTopItems.AllowUserToDeleteRows = false;
            this.dgvTopItems.AllowUserToResizeRows = false;
            this.dgvTopItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTopItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTopItems.ColumnHeadersHeight = 36;
            this.dgvTopItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTopItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTopItemsRank,
            this.colTopItemsItem,
            this.colTopItemsCategory,
            this.colTopItemsQtySold,
            this.colTopItemsSales});
            this.dgvTopItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopItems.EnableHeadersVisualStyles = false;
            this.dgvTopItems.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvTopItems.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvTopItems.Location = new System.Drawing.Point(0, 0);
            this.dgvTopItems.MultiSelect = false;
            this.dgvTopItems.Name = "dgvTopItems";
            this.dgvTopItems.ReadOnly = true;
            this.dgvTopItems.RowHeadersVisible = false;
            this.dgvTopItems.RowHeadersWidth = 51;
            this.dgvTopItems.RowTemplate.Height = 28;
            this.dgvTopItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopItems.Size = new System.Drawing.Size(937, 356);
            this.dgvTopItems.TabIndex = 0;
            // 
            // colTopItemsRank
            // 
            this.colTopItemsRank.FillWeight = 40F;
            this.colTopItemsRank.HeaderText = "Rank";
            this.colTopItemsRank.MinimumWidth = 6;
            this.colTopItemsRank.Name = "colTopItemsRank";
            this.colTopItemsRank.ReadOnly = true;
            // 
            // colTopItemsItem
            // 
            this.colTopItemsItem.FillWeight = 150F;
            this.colTopItemsItem.HeaderText = "Menu Item";
            this.colTopItemsItem.MinimumWidth = 6;
            this.colTopItemsItem.Name = "colTopItemsItem";
            this.colTopItemsItem.ReadOnly = true;
            // 
            // colTopItemsCategory
            // 
            this.colTopItemsCategory.FillWeight = 90F;
            this.colTopItemsCategory.HeaderText = "Category";
            this.colTopItemsCategory.MinimumWidth = 6;
            this.colTopItemsCategory.Name = "colTopItemsCategory";
            this.colTopItemsCategory.ReadOnly = true;
            // 
            // colTopItemsQtySold
            // 
            this.colTopItemsQtySold.FillWeight = 60F;
            this.colTopItemsQtySold.HeaderText = "Qty Sold";
            this.colTopItemsQtySold.MinimumWidth = 6;
            this.colTopItemsQtySold.Name = "colTopItemsQtySold";
            this.colTopItemsQtySold.ReadOnly = true;
            // 
            // colTopItemsSales
            // 
            this.colTopItemsSales.FillWeight = 80F;
            this.colTopItemsSales.HeaderText = "Sales";
            this.colTopItemsSales.MinimumWidth = 6;
            this.colTopItemsSales.Name = "colTopItemsSales";
            this.colTopItemsSales.ReadOnly = true;
            // 
            // tabCategoryTotals
            // 
            this.tabCategoryTotals.BackColor = System.Drawing.Color.FloralWhite;
            this.tabCategoryTotals.Controls.Add(this.dgvCategoryTotals);
            this.tabCategoryTotals.Location = new System.Drawing.Point(4, 25);
            this.tabCategoryTotals.Name = "tabCategoryTotals";
            this.tabCategoryTotals.Padding = new System.Windows.Forms.Padding(3);
            this.tabCategoryTotals.Size = new System.Drawing.Size(937, 356);
            this.tabCategoryTotals.TabIndex = 2;
            this.tabCategoryTotals.Text = "Category Totals";
            this.tabCategoryTotals.UseVisualStyleBackColor = false;
            // 
            // dgvCategoryTotals
            // 
            this.dgvCategoryTotals.AllowUserToAddRows = false;
            this.dgvCategoryTotals.AllowUserToDeleteRows = false;
            this.dgvCategoryTotals.AllowUserToResizeRows = false;
            this.dgvCategoryTotals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategoryTotals.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategoryTotals.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCategoryTotals.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCategoryTotals.ColumnHeadersHeight = 36;
            this.dgvCategoryTotals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCategoryTotals.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCategoryTotalsCategory,
            this.colCategoryTotalsQtySold,
            this.colCategoryTotalsSales,
            this.colCategoryTotalsShare});
            this.dgvCategoryTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCategoryTotals.EnableHeadersVisualStyles = false;
            this.dgvCategoryTotals.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvCategoryTotals.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvCategoryTotals.Location = new System.Drawing.Point(0, 0);
            this.dgvCategoryTotals.MultiSelect = false;
            this.dgvCategoryTotals.Name = "dgvCategoryTotals";
            this.dgvCategoryTotals.ReadOnly = true;
            this.dgvCategoryTotals.RowHeadersVisible = false;
            this.dgvCategoryTotals.RowHeadersWidth = 51;
            this.dgvCategoryTotals.RowTemplate.Height = 28;
            this.dgvCategoryTotals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategoryTotals.Size = new System.Drawing.Size(937, 356);
            this.dgvCategoryTotals.TabIndex = 0;
            // 
            // colCategoryTotalsCategory
            // 
            this.colCategoryTotalsCategory.FillWeight = 140F;
            this.colCategoryTotalsCategory.HeaderText = "Category";
            this.colCategoryTotalsCategory.MinimumWidth = 6;
            this.colCategoryTotalsCategory.Name = "colCategoryTotalsCategory";
            this.colCategoryTotalsCategory.ReadOnly = true;
            // 
            // colCategoryTotalsQtySold
            // 
            this.colCategoryTotalsQtySold.FillWeight = 70F;
            this.colCategoryTotalsQtySold.HeaderText = "Qty Sold";
            this.colCategoryTotalsQtySold.MinimumWidth = 6;
            this.colCategoryTotalsQtySold.Name = "colCategoryTotalsQtySold";
            this.colCategoryTotalsQtySold.ReadOnly = true;
            // 
            // colCategoryTotalsSales
            // 
            this.colCategoryTotalsSales.FillWeight = 90F;
            this.colCategoryTotalsSales.HeaderText = "Sales";
            this.colCategoryTotalsSales.MinimumWidth = 6;
            this.colCategoryTotalsSales.Name = "colCategoryTotalsSales";
            this.colCategoryTotalsSales.ReadOnly = true;
            // 
            // colCategoryTotalsShare
            // 
            this.colCategoryTotalsShare.FillWeight = 70F;
            this.colCategoryTotalsShare.HeaderText = "% of Sales";
            this.colCategoryTotalsShare.MinimumWidth = 6;
            this.colCategoryTotalsShare.Name = "colCategoryTotalsShare";
            this.colCategoryTotalsShare.ReadOnly = true;
            // 
            // tabPrepTime
            // 
            this.tabPrepTime.BackColor = System.Drawing.Color.FloralWhite;
            this.tabPrepTime.Controls.Add(this.dgvPrepTime);
            this.tabPrepTime.Location = new System.Drawing.Point(4, 25);
            this.tabPrepTime.Name = "tabPrepTime";
            this.tabPrepTime.Padding = new System.Windows.Forms.Padding(3);
            this.tabPrepTime.Size = new System.Drawing.Size(937, 356);
            this.tabPrepTime.TabIndex = 3;
            this.tabPrepTime.Text = "Preparation Time";
            this.tabPrepTime.UseVisualStyleBackColor = false;
            // 
            // dgvPrepTime
            // 
            this.dgvPrepTime.AllowUserToAddRows = false;
            this.dgvPrepTime.AllowUserToDeleteRows = false;
            this.dgvPrepTime.AllowUserToResizeRows = false;
            this.dgvPrepTime.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrepTime.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrepTime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPrepTime.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvPrepTime.ColumnHeadersHeight = 36;
            this.dgvPrepTime.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPrepTime.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPrepTimeOrderNo,
            this.colPrepTimeOrderType,
            this.colPrepTimeReceived,
            this.colPrepTimeReady,
            this.colPrepTimePrepMinutes,
            this.colPrepTimeStatus});
            this.dgvPrepTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPrepTime.EnableHeadersVisualStyles = false;
            this.dgvPrepTime.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPrepTime.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvPrepTime.Location = new System.Drawing.Point(0, 0);
            this.dgvPrepTime.MultiSelect = false;
            this.dgvPrepTime.Name = "dgvPrepTime";
            this.dgvPrepTime.ReadOnly = true;
            this.dgvPrepTime.RowHeadersVisible = false;
            this.dgvPrepTime.RowHeadersWidth = 51;
            this.dgvPrepTime.RowTemplate.Height = 28;
            this.dgvPrepTime.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrepTime.Size = new System.Drawing.Size(937, 356);
            this.dgvPrepTime.TabIndex = 0;
            // 
            // colPrepTimeOrderNo
            // 
            this.colPrepTimeOrderNo.FillWeight = 60F;
            this.colPrepTimeOrderNo.HeaderText = "Order #";
            this.colPrepTimeOrderNo.MinimumWidth = 6;
            this.colPrepTimeOrderNo.Name = "colPrepTimeOrderNo";
            this.colPrepTimeOrderNo.ReadOnly = true;
            // 
            // colPrepTimeOrderType
            // 
            this.colPrepTimeOrderType.FillWeight = 80F;
            this.colPrepTimeOrderType.HeaderText = "Order Type";
            this.colPrepTimeOrderType.MinimumWidth = 6;
            this.colPrepTimeOrderType.Name = "colPrepTimeOrderType";
            this.colPrepTimeOrderType.ReadOnly = true;
            // 
            // colPrepTimeReceived
            // 
            this.colPrepTimeReceived.FillWeight = 90F;
            this.colPrepTimeReceived.HeaderText = "Received";
            this.colPrepTimeReceived.MinimumWidth = 6;
            this.colPrepTimeReceived.Name = "colPrepTimeReceived";
            this.colPrepTimeReceived.ReadOnly = true;
            // 
            // colPrepTimeReady
            // 
            this.colPrepTimeReady.FillWeight = 90F;
            this.colPrepTimeReady.HeaderText = "Ready";
            this.colPrepTimeReady.MinimumWidth = 6;
            this.colPrepTimeReady.Name = "colPrepTimeReady";
            this.colPrepTimeReady.ReadOnly = true;
            // 
            // colPrepTimePrepMinutes
            // 
            this.colPrepTimePrepMinutes.FillWeight = 80F;
            this.colPrepTimePrepMinutes.HeaderText = "Prep Time (min)";
            this.colPrepTimePrepMinutes.MinimumWidth = 6;
            this.colPrepTimePrepMinutes.Name = "colPrepTimePrepMinutes";
            this.colPrepTimePrepMinutes.ReadOnly = true;
            // 
            // colPrepTimeStatus
            // 
            this.colPrepTimeStatus.FillWeight = 80F;
            this.colPrepTimeStatus.HeaderText = "Status";
            this.colPrepTimeStatus.MinimumWidth = 6;
            this.colPrepTimeStatus.Name = "colPrepTimeStatus";
            this.colPrepTimeStatus.ReadOnly = true;
            // 
            // tabCancelledRefunded
            // 
            this.tabCancelledRefunded.BackColor = System.Drawing.Color.FloralWhite;
            this.tabCancelledRefunded.Controls.Add(this.dgvCancelledRefunded);
            this.tabCancelledRefunded.Location = new System.Drawing.Point(4, 25);
            this.tabCancelledRefunded.Name = "tabCancelledRefunded";
            this.tabCancelledRefunded.Padding = new System.Windows.Forms.Padding(3);
            this.tabCancelledRefunded.Size = new System.Drawing.Size(937, 356);
            this.tabCancelledRefunded.TabIndex = 4;
            this.tabCancelledRefunded.Text = "Cancelled & Refunded";
            this.tabCancelledRefunded.UseVisualStyleBackColor = false;
            // 
            // dgvCancelledRefunded
            // 
            this.dgvCancelledRefunded.AllowUserToAddRows = false;
            this.dgvCancelledRefunded.AllowUserToDeleteRows = false;
            this.dgvCancelledRefunded.AllowUserToResizeRows = false;
            this.dgvCancelledRefunded.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCancelledRefunded.BackgroundColor = System.Drawing.Color.White;
            this.dgvCancelledRefunded.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCancelledRefunded.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvCancelledRefunded.ColumnHeadersHeight = 36;
            this.dgvCancelledRefunded.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCancelledRefunded.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCancelledRefundedOrderNo,
            this.colCancelledRefundedType,
            this.colCancelledRefundedAmount,
            this.colCancelledRefundedReason,
            this.colCancelledRefundedAuthorizedBy,
            this.colCancelledRefundedDate});
            this.dgvCancelledRefunded.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCancelledRefunded.EnableHeadersVisualStyles = false;
            this.dgvCancelledRefunded.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvCancelledRefunded.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvCancelledRefunded.Location = new System.Drawing.Point(0, 0);
            this.dgvCancelledRefunded.MultiSelect = false;
            this.dgvCancelledRefunded.Name = "dgvCancelledRefunded";
            this.dgvCancelledRefunded.ReadOnly = true;
            this.dgvCancelledRefunded.RowHeadersVisible = false;
            this.dgvCancelledRefunded.RowHeadersWidth = 51;
            this.dgvCancelledRefunded.RowTemplate.Height = 28;
            this.dgvCancelledRefunded.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCancelledRefunded.Size = new System.Drawing.Size(937, 356);
            this.dgvCancelledRefunded.TabIndex = 0;
            // 
            // colCancelledRefundedOrderNo
            // 
            this.colCancelledRefundedOrderNo.FillWeight = 60F;
            this.colCancelledRefundedOrderNo.HeaderText = "Order #";
            this.colCancelledRefundedOrderNo.MinimumWidth = 6;
            this.colCancelledRefundedOrderNo.Name = "colCancelledRefundedOrderNo";
            this.colCancelledRefundedOrderNo.ReadOnly = true;
            // 
            // colCancelledRefundedType
            // 
            this.colCancelledRefundedType.FillWeight = 100F;
            this.colCancelledRefundedType.HeaderText = "Cancelled / Refunded";
            this.colCancelledRefundedType.MinimumWidth = 6;
            this.colCancelledRefundedType.Name = "colCancelledRefundedType";
            this.colCancelledRefundedType.ReadOnly = true;
            // 
            // colCancelledRefundedAmount
            // 
            this.colCancelledRefundedAmount.FillWeight = 70F;
            this.colCancelledRefundedAmount.HeaderText = "Amount";
            this.colCancelledRefundedAmount.MinimumWidth = 6;
            this.colCancelledRefundedAmount.Name = "colCancelledRefundedAmount";
            this.colCancelledRefundedAmount.ReadOnly = true;
            // 
            // colCancelledRefundedReason
            // 
            this.colCancelledRefundedReason.FillWeight = 150F;
            this.colCancelledRefundedReason.HeaderText = "Reason";
            this.colCancelledRefundedReason.MinimumWidth = 6;
            this.colCancelledRefundedReason.Name = "colCancelledRefundedReason";
            this.colCancelledRefundedReason.ReadOnly = true;
            // 
            // colCancelledRefundedAuthorizedBy
            // 
            this.colCancelledRefundedAuthorizedBy.FillWeight = 90F;
            this.colCancelledRefundedAuthorizedBy.HeaderText = "Authorized By";
            this.colCancelledRefundedAuthorizedBy.MinimumWidth = 6;
            this.colCancelledRefundedAuthorizedBy.Name = "colCancelledRefundedAuthorizedBy";
            this.colCancelledRefundedAuthorizedBy.ReadOnly = true;
            // 
            // colCancelledRefundedDate
            // 
            this.colCancelledRefundedDate.FillWeight = 90F;
            this.colCancelledRefundedDate.HeaderText = "Date";
            this.colCancelledRefundedDate.MinimumWidth = 6;
            this.colCancelledRefundedDate.Name = "colCancelledRefundedDate";
            this.colCancelledRefundedDate.ReadOnly = true;
            // 
            // AdminReportsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlReportFilters);
            this.Controls.Add(this.pnlTotalSalesCard);
            this.Controls.Add(this.pnlOrdersCompletedCard);
            this.Controls.Add(this.pnlAvgPrepTimeCard);
            this.Controls.Add(this.pnlCancelledRefundedCard);
            this.Controls.Add(this.tabReports);
            this.Name = "AdminReportsUC";
            this.Size = new System.Drawing.Size(1005, 653);
            this.pnlReportFilters.ResumeLayout(false);
            this.pnlReportFilters.PerformLayout();
            this.pnlTotalSalesCard.ResumeLayout(false);
            this.pnlTotalSalesCard.PerformLayout();
            this.pnlOrdersCompletedCard.ResumeLayout(false);
            this.pnlOrdersCompletedCard.PerformLayout();
            this.pnlAvgPrepTimeCard.ResumeLayout(false);
            this.pnlAvgPrepTimeCard.PerformLayout();
            this.pnlCancelledRefundedCard.ResumeLayout(false);
            this.pnlCancelledRefundedCard.PerformLayout();
            this.tabReports.ResumeLayout(false);
            this.tabSalesByDate.ResumeLayout(false);
            this.tabSalesByDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesByDate)).EndInit();
            this.tabTopItems.ResumeLayout(false);
            this.tabTopItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopItems)).EndInit();
            this.tabCategoryTotals.ResumeLayout(false);
            this.tabCategoryTotals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategoryTotals)).EndInit();
            this.tabPrepTime.ResumeLayout(false);
            this.tabPrepTime.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrepTime)).EndInit();
            this.tabCancelledRefunded.ResumeLayout(false);
            this.tabCancelledRefunded.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCancelledRefunded)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlReportFilters;
        private System.Windows.Forms.Label lblDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label lblDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.Label lblReportOrderType;
        private System.Windows.Forms.ComboBox cboReportOrderType;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Panel pnlTotalSalesCard;
        private System.Windows.Forms.Label lblTotalSalesCaption;
        private System.Windows.Forms.Label lblTotalSalesValue;
        private System.Windows.Forms.Panel pnlOrdersCompletedCard;
        private System.Windows.Forms.Label lblOrdersCompletedCaption;
        private System.Windows.Forms.Label lblOrdersCompletedValue;
        private System.Windows.Forms.Panel pnlAvgPrepTimeCard;
        private System.Windows.Forms.Label lblAvgPrepTimeCaption;
        private System.Windows.Forms.Label lblAvgPrepTimeValue;
        private System.Windows.Forms.Panel pnlCancelledRefundedCard;
        private System.Windows.Forms.Label lblCancelledRefundedCaption;
        private System.Windows.Forms.Label lblCancelledRefundedValue;
        private System.Windows.Forms.TabControl tabReports;
        private System.Windows.Forms.TabPage tabSalesByDate;
        private System.Windows.Forms.DataGridView dgvSalesByDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesByDateDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesByDateOrderType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesByDateOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesByDateGrossSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesByDateDiscounts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesByDateTax;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesByDateNetSales;
        private System.Windows.Forms.TabPage tabTopItems;
        private System.Windows.Forms.DataGridView dgvTopItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopItemsRank;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopItemsItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopItemsCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopItemsQtySold;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTopItemsSales;
        private System.Windows.Forms.TabPage tabCategoryTotals;
        private System.Windows.Forms.DataGridView dgvCategoryTotals;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryTotalsCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryTotalsQtySold;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryTotalsSales;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryTotalsShare;
        private System.Windows.Forms.TabPage tabPrepTime;
        private System.Windows.Forms.DataGridView dgvPrepTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrepTimeOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrepTimeOrderType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrepTimeReceived;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrepTimeReady;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrepTimePrepMinutes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrepTimeStatus;
        private System.Windows.Forms.TabPage tabCancelledRefunded;
        private System.Windows.Forms.DataGridView dgvCancelledRefunded;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancelledRefundedOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancelledRefundedType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancelledRefundedAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancelledRefundedReason;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancelledRefundedAuthorizedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancelledRefundedDate;
    }
}
