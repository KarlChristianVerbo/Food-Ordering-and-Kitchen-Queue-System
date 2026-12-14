namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class AdashboardUC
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
            this.lblToday = new System.Windows.Forms.Label();
            this.pnlOpenOrdersCard = new System.Windows.Forms.Panel();
            this.lblOpenOrdersCaption = new System.Windows.Forms.Label();
            this.lblOpenOrdersValue = new System.Windows.Forms.Label();
            this.pnlKitchenQueueCard = new System.Windows.Forms.Panel();
            this.lblKitchenQueueCaption = new System.Windows.Forms.Label();
            this.lblKitchenQueueValue = new System.Windows.Forms.Label();
            this.pnlReadyOrdersCard = new System.Windows.Forms.Panel();
            this.lblReadyOrdersCaption = new System.Windows.Forms.Label();
            this.lblReadyOrdersValue = new System.Windows.Forms.Label();
            this.pnlSalesTodayCard = new System.Windows.Forms.Panel();
            this.lblSalesTodayCaption = new System.Windows.Forms.Label();
            this.lblSalesTodayValue = new System.Windows.Forms.Label();
            this.pnlOrderQueue = new System.Windows.Forms.Panel();
            this.lblOrderQueueTitle = new System.Windows.Forms.Label();
            this.lblOrderQueueHint = new System.Windows.Forms.Label();
            this.dgvOrderQueue = new System.Windows.Forms.DataGridView();
            this.colOrderQueueOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderQueueType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderQueueTableName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderQueueItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderQueueStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderQueueElapsed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSalesSummary = new System.Windows.Forms.Panel();
            this.lblSalesSummaryTitle = new System.Windows.Forms.Label();
            this.lblOrdersCompletedCaption = new System.Windows.Forms.Label();
            this.lblOrdersCompleted = new System.Windows.Forms.Label();
            this.lblAvgPrepTimeCaption = new System.Windows.Forms.Label();
            this.lblAvgPrepTime = new System.Windows.Forms.Label();
            this.lblDineInCountCaption = new System.Windows.Forms.Label();
            this.lblDineInCount = new System.Windows.Forms.Label();
            this.lblTakeoutCountCaption = new System.Windows.Forms.Label();
            this.lblTakeoutCount = new System.Windows.Forms.Label();
            this.lblPickupCountCaption = new System.Windows.Forms.Label();
            this.lblPickupCount = new System.Windows.Forms.Label();
            this.lblCancelledCountCaption = new System.Windows.Forms.Label();
            this.lblCancelledCount = new System.Windows.Forms.Label();
            this.lblRefundedAmountCaption = new System.Windows.Forms.Label();
            this.lblRefundedAmount = new System.Windows.Forms.Label();
            this.lblTopItemTitle = new System.Windows.Forms.Label();
            this.lblTopItem = new System.Windows.Forms.Label();
            this.pnlOpenOrdersCard.SuspendLayout();
            this.pnlKitchenQueueCard.SuspendLayout();
            this.pnlReadyOrdersCard.SuspendLayout();
            this.pnlSalesTodayCard.SuspendLayout();
            this.pnlOrderQueue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderQueue)).BeginInit();
            this.pnlSalesSummary.SuspendLayout();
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
            this.lblTitle.Size = new System.Drawing.Size(134, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Dashboard";
            // 
            // lblToday
            // 
            this.lblToday.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblToday.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToday.ForeColor = System.Drawing.Color.DimGray;
            this.lblToday.Location = new System.Drawing.Point(820, 45);
            this.lblToday.Name = "lblToday";
            this.lblToday.Size = new System.Drawing.Size(155, 22);
            this.lblToday.TabIndex = 2;
            this.lblToday.Text = "Today: --/--/----";
            this.lblToday.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlOpenOrdersCard
            // 
            this.pnlOpenOrdersCard.BackColor = System.Drawing.Color.White;
            this.pnlOpenOrdersCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOpenOrdersCard.Controls.Add(this.lblOpenOrdersCaption);
            this.pnlOpenOrdersCard.Controls.Add(this.lblOpenOrdersValue);
            this.pnlOpenOrdersCard.Location = new System.Drawing.Point(30, 95);
            this.pnlOpenOrdersCard.Name = "pnlOpenOrdersCard";
            this.pnlOpenOrdersCard.Size = new System.Drawing.Size(220, 100);
            this.pnlOpenOrdersCard.TabIndex = 3;
            // 
            // lblOpenOrdersCaption
            // 
            this.lblOpenOrdersCaption.AutoSize = true;
            this.lblOpenOrdersCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpenOrdersCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblOpenOrdersCaption.Location = new System.Drawing.Point(12, 12);
            this.lblOpenOrdersCaption.Name = "lblOpenOrdersCaption";
            this.lblOpenOrdersCaption.Size = new System.Drawing.Size(88, 16);
            this.lblOpenOrdersCaption.TabIndex = 0;
            this.lblOpenOrdersCaption.Text = "OPEN ORDERS";
            // 
            // lblOpenOrdersValue
            // 
            this.lblOpenOrdersValue.AutoSize = true;
            this.lblOpenOrdersValue.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpenOrdersValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblOpenOrdersValue.Location = new System.Drawing.Point(10, 40);
            this.lblOpenOrdersValue.Name = "lblOpenOrdersValue";
            this.lblOpenOrdersValue.Size = new System.Drawing.Size(25, 40);
            this.lblOpenOrdersValue.TabIndex = 1;
            this.lblOpenOrdersValue.Text = "0";
            // 
            // pnlKitchenQueueCard
            // 
            this.pnlKitchenQueueCard.BackColor = System.Drawing.Color.White;
            this.pnlKitchenQueueCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKitchenQueueCard.Controls.Add(this.lblKitchenQueueCaption);
            this.pnlKitchenQueueCard.Controls.Add(this.lblKitchenQueueValue);
            this.pnlKitchenQueueCard.Location = new System.Drawing.Point(270, 95);
            this.pnlKitchenQueueCard.Name = "pnlKitchenQueueCard";
            this.pnlKitchenQueueCard.Size = new System.Drawing.Size(220, 100);
            this.pnlKitchenQueueCard.TabIndex = 4;
            // 
            // lblKitchenQueueCaption
            // 
            this.lblKitchenQueueCaption.AutoSize = true;
            this.lblKitchenQueueCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKitchenQueueCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblKitchenQueueCaption.Location = new System.Drawing.Point(12, 12);
            this.lblKitchenQueueCaption.Name = "lblKitchenQueueCaption";
            this.lblKitchenQueueCaption.Size = new System.Drawing.Size(102, 16);
            this.lblKitchenQueueCaption.TabIndex = 0;
            this.lblKitchenQueueCaption.Text = "KITCHEN QUEUE";
            // 
            // lblKitchenQueueValue
            // 
            this.lblKitchenQueueValue.AutoSize = true;
            this.lblKitchenQueueValue.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKitchenQueueValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblKitchenQueueValue.Location = new System.Drawing.Point(10, 40);
            this.lblKitchenQueueValue.Name = "lblKitchenQueueValue";
            this.lblKitchenQueueValue.Size = new System.Drawing.Size(25, 40);
            this.lblKitchenQueueValue.TabIndex = 1;
            this.lblKitchenQueueValue.Text = "0";
            // 
            // pnlReadyOrdersCard
            // 
            this.pnlReadyOrdersCard.BackColor = System.Drawing.Color.White;
            this.pnlReadyOrdersCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReadyOrdersCard.Controls.Add(this.lblReadyOrdersCaption);
            this.pnlReadyOrdersCard.Controls.Add(this.lblReadyOrdersValue);
            this.pnlReadyOrdersCard.Location = new System.Drawing.Point(510, 95);
            this.pnlReadyOrdersCard.Name = "pnlReadyOrdersCard";
            this.pnlReadyOrdersCard.Size = new System.Drawing.Size(220, 100);
            this.pnlReadyOrdersCard.TabIndex = 5;
            // 
            // lblReadyOrdersCaption
            // 
            this.lblReadyOrdersCaption.AutoSize = true;
            this.lblReadyOrdersCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadyOrdersCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblReadyOrdersCaption.Location = new System.Drawing.Point(12, 12);
            this.lblReadyOrdersCaption.Name = "lblReadyOrdersCaption";
            this.lblReadyOrdersCaption.Size = new System.Drawing.Size(95, 16);
            this.lblReadyOrdersCaption.TabIndex = 0;
            this.lblReadyOrdersCaption.Text = "READY ORDERS";
            // 
            // lblReadyOrdersValue
            // 
            this.lblReadyOrdersValue.AutoSize = true;
            this.lblReadyOrdersValue.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadyOrdersValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblReadyOrdersValue.Location = new System.Drawing.Point(10, 40);
            this.lblReadyOrdersValue.Name = "lblReadyOrdersValue";
            this.lblReadyOrdersValue.Size = new System.Drawing.Size(25, 40);
            this.lblReadyOrdersValue.TabIndex = 1;
            this.lblReadyOrdersValue.Text = "0";
            // 
            // pnlSalesTodayCard
            // 
            this.pnlSalesTodayCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pnlSalesTodayCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSalesTodayCard.Controls.Add(this.lblSalesTodayCaption);
            this.pnlSalesTodayCard.Controls.Add(this.lblSalesTodayValue);
            this.pnlSalesTodayCard.Location = new System.Drawing.Point(750, 95);
            this.pnlSalesTodayCard.Name = "pnlSalesTodayCard";
            this.pnlSalesTodayCard.Size = new System.Drawing.Size(225, 100);
            this.pnlSalesTodayCard.TabIndex = 6;
            // 
            // lblSalesTodayCaption
            // 
            this.lblSalesTodayCaption.AutoSize = true;
            this.lblSalesTodayCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesTodayCaption.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblSalesTodayCaption.Location = new System.Drawing.Point(12, 12);
            this.lblSalesTodayCaption.Name = "lblSalesTodayCaption";
            this.lblSalesTodayCaption.Size = new System.Drawing.Size(88, 16);
            this.lblSalesTodayCaption.TabIndex = 0;
            this.lblSalesTodayCaption.Text = "SALES TODAY";
            // 
            // lblSalesTodayValue
            // 
            this.lblSalesTodayValue.AutoSize = true;
            this.lblSalesTodayValue.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesTodayValue.ForeColor = System.Drawing.Color.White;
            this.lblSalesTodayValue.Location = new System.Drawing.Point(10, 40);
            this.lblSalesTodayValue.Name = "lblSalesTodayValue";
            this.lblSalesTodayValue.Size = new System.Drawing.Size(120, 40);
            this.lblSalesTodayValue.TabIndex = 1;
            this.lblSalesTodayValue.Text = "₱ 0.00";
            // 
            // pnlOrderQueue
            // 
            this.pnlOrderQueue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlOrderQueue.BackColor = System.Drawing.Color.White;
            this.pnlOrderQueue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderQueue.Controls.Add(this.lblOrderQueueTitle);
            this.pnlOrderQueue.Controls.Add(this.lblOrderQueueHint);
            this.pnlOrderQueue.Controls.Add(this.dgvOrderQueue);
            this.pnlOrderQueue.Location = new System.Drawing.Point(30, 215);
            this.pnlOrderQueue.Name = "pnlOrderQueue";
            this.pnlOrderQueue.Size = new System.Drawing.Size(700, 410);
            this.pnlOrderQueue.TabIndex = 7;
            // 
            // lblOrderQueueTitle
            // 
            this.lblOrderQueueTitle.AutoSize = true;
            this.lblOrderQueueTitle.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderQueueTitle.Location = new System.Drawing.Point(15, 14);
            this.lblOrderQueueTitle.Name = "lblOrderQueueTitle";
            this.lblOrderQueueTitle.Size = new System.Drawing.Size(88, 16);
            this.lblOrderQueueTitle.TabIndex = 0;
            this.lblOrderQueueTitle.Text = "ORDER QUEUE";
            // 
            // lblOrderQueueHint
            // 
            this.lblOrderQueueHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOrderQueueHint.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderQueueHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblOrderQueueHint.Location = new System.Drawing.Point(560, 14);
            this.lblOrderQueueHint.Name = "lblOrderQueueHint";
            this.lblOrderQueueHint.Size = new System.Drawing.Size(125, 22);
            this.lblOrderQueueHint.TabIndex = 1;
            this.lblOrderQueueHint.Text = "Oldest orders first";
            this.lblOrderQueueHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvOrderQueue
            // 
            this.dgvOrderQueue.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOrderQueue.AllowUserToAddRows = false;
            this.dgvOrderQueue.AllowUserToDeleteRows = false;
            this.dgvOrderQueue.AllowUserToResizeRows = false;
            this.dgvOrderQueue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderQueue.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderQueue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrderQueue.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrderQueue.ColumnHeadersHeight = 36;
            this.dgvOrderQueue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrderQueue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrderQueueOrderNo,
            this.colOrderQueueType,
            this.colOrderQueueTableName,
            this.colOrderQueueItems,
            this.colOrderQueueStatus,
            this.colOrderQueueElapsed});
            this.dgvOrderQueue.EnableHeadersVisualStyles = false;
            this.dgvOrderQueue.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvOrderQueue.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvOrderQueue.Location = new System.Drawing.Point(0, 45);
            this.dgvOrderQueue.MultiSelect = false;
            this.dgvOrderQueue.Name = "dgvOrderQueue";
            this.dgvOrderQueue.ReadOnly = true;
            this.dgvOrderQueue.RowHeadersVisible = false;
            this.dgvOrderQueue.RowHeadersWidth = 51;
            this.dgvOrderQueue.RowTemplate.Height = 28;
            this.dgvOrderQueue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderQueue.Size = new System.Drawing.Size(698, 363);
            this.dgvOrderQueue.TabIndex = 2;
            // 
            // colOrderQueueOrderNo
            // 
            this.colOrderQueueOrderNo.FillWeight = 60F;
            this.colOrderQueueOrderNo.HeaderText = "Order #";
            this.colOrderQueueOrderNo.MinimumWidth = 6;
            this.colOrderQueueOrderNo.Name = "colOrderQueueOrderNo";
            this.colOrderQueueOrderNo.ReadOnly = true;
            // 
            // colOrderQueueType
            // 
            this.colOrderQueueType.FillWeight = 70F;
            this.colOrderQueueType.HeaderText = "Type";
            this.colOrderQueueType.MinimumWidth = 6;
            this.colOrderQueueType.Name = "colOrderQueueType";
            this.colOrderQueueType.ReadOnly = true;
            // 
            // colOrderQueueTableName
            // 
            this.colOrderQueueTableName.FillWeight = 100F;
            this.colOrderQueueTableName.HeaderText = "Table / Name";
            this.colOrderQueueTableName.MinimumWidth = 6;
            this.colOrderQueueTableName.Name = "colOrderQueueTableName";
            this.colOrderQueueTableName.ReadOnly = true;
            // 
            // colOrderQueueItems
            // 
            this.colOrderQueueItems.FillWeight = 50F;
            this.colOrderQueueItems.HeaderText = "Items";
            this.colOrderQueueItems.MinimumWidth = 6;
            this.colOrderQueueItems.Name = "colOrderQueueItems";
            this.colOrderQueueItems.ReadOnly = true;
            // 
            // colOrderQueueStatus
            // 
            this.colOrderQueueStatus.FillWeight = 80F;
            this.colOrderQueueStatus.HeaderText = "Status";
            this.colOrderQueueStatus.MinimumWidth = 6;
            this.colOrderQueueStatus.Name = "colOrderQueueStatus";
            this.colOrderQueueStatus.ReadOnly = true;
            // 
            // colOrderQueueElapsed
            // 
            this.colOrderQueueElapsed.FillWeight = 60F;
            this.colOrderQueueElapsed.HeaderText = "Elapsed";
            this.colOrderQueueElapsed.MinimumWidth = 6;
            this.colOrderQueueElapsed.Name = "colOrderQueueElapsed";
            this.colOrderQueueElapsed.ReadOnly = true;
            // 
            // pnlSalesSummary
            // 
            this.pnlSalesSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlSalesSummary.BackColor = System.Drawing.Color.White;
            this.pnlSalesSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSalesSummary.Controls.Add(this.lblSalesSummaryTitle);
            this.pnlSalesSummary.Controls.Add(this.lblOrdersCompletedCaption);
            this.pnlSalesSummary.Controls.Add(this.lblOrdersCompleted);
            this.pnlSalesSummary.Controls.Add(this.lblAvgPrepTimeCaption);
            this.pnlSalesSummary.Controls.Add(this.lblAvgPrepTime);
            this.pnlSalesSummary.Controls.Add(this.lblDineInCountCaption);
            this.pnlSalesSummary.Controls.Add(this.lblDineInCount);
            this.pnlSalesSummary.Controls.Add(this.lblTakeoutCountCaption);
            this.pnlSalesSummary.Controls.Add(this.lblTakeoutCount);
            this.pnlSalesSummary.Controls.Add(this.lblPickupCountCaption);
            this.pnlSalesSummary.Controls.Add(this.lblPickupCount);
            this.pnlSalesSummary.Controls.Add(this.lblCancelledCountCaption);
            this.pnlSalesSummary.Controls.Add(this.lblCancelledCount);
            this.pnlSalesSummary.Controls.Add(this.lblRefundedAmountCaption);
            this.pnlSalesSummary.Controls.Add(this.lblRefundedAmount);
            this.pnlSalesSummary.Controls.Add(this.lblTopItemTitle);
            this.pnlSalesSummary.Controls.Add(this.lblTopItem);
            this.pnlSalesSummary.Location = new System.Drawing.Point(750, 215);
            this.pnlSalesSummary.Name = "pnlSalesSummary";
            this.pnlSalesSummary.Size = new System.Drawing.Size(225, 410);
            this.pnlSalesSummary.TabIndex = 8;
            // 
            // lblSalesSummaryTitle
            // 
            this.lblSalesSummaryTitle.AutoSize = true;
            this.lblSalesSummaryTitle.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesSummaryTitle.Location = new System.Drawing.Point(15, 14);
            this.lblSalesSummaryTitle.Name = "lblSalesSummaryTitle";
            this.lblSalesSummaryTitle.Size = new System.Drawing.Size(117, 16);
            this.lblSalesSummaryTitle.TabIndex = 0;
            this.lblSalesSummaryTitle.Text = "TODAY'S SUMMARY";
            // 
            // lblOrdersCompletedCaption
            // 
            this.lblOrdersCompletedCaption.AutoSize = true;
            this.lblOrdersCompletedCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrdersCompletedCaption.Location = new System.Drawing.Point(15, 55);
            this.lblOrdersCompletedCaption.Name = "lblOrdersCompletedCaption";
            this.lblOrdersCompletedCaption.Size = new System.Drawing.Size(143, 18);
            this.lblOrdersCompletedCaption.TabIndex = 1;
            this.lblOrdersCompletedCaption.Text = "Orders Completed";
            // 
            // lblOrdersCompleted
            // 
            this.lblOrdersCompleted.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOrdersCompleted.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrdersCompleted.Location = new System.Drawing.Point(160, 55);
            this.lblOrdersCompleted.Name = "lblOrdersCompleted";
            this.lblOrdersCompleted.Size = new System.Drawing.Size(50, 22);
            this.lblOrdersCompleted.TabIndex = 2;
            this.lblOrdersCompleted.Text = "0";
            this.lblOrdersCompleted.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAvgPrepTimeCaption
            // 
            this.lblAvgPrepTimeCaption.AutoSize = true;
            this.lblAvgPrepTimeCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgPrepTimeCaption.Location = new System.Drawing.Point(15, 90);
            this.lblAvgPrepTimeCaption.Name = "lblAvgPrepTimeCaption";
            this.lblAvgPrepTimeCaption.Size = new System.Drawing.Size(126, 18);
            this.lblAvgPrepTimeCaption.TabIndex = 3;
            this.lblAvgPrepTimeCaption.Text = "Avg. Prep Time";
            // 
            // lblAvgPrepTime
            // 
            this.lblAvgPrepTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAvgPrepTime.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgPrepTime.Location = new System.Drawing.Point(130, 90);
            this.lblAvgPrepTime.Name = "lblAvgPrepTime";
            this.lblAvgPrepTime.Size = new System.Drawing.Size(80, 22);
            this.lblAvgPrepTime.TabIndex = 4;
            this.lblAvgPrepTime.Text = "0 min";
            this.lblAvgPrepTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDineInCountCaption
            // 
            this.lblDineInCountCaption.AutoSize = true;
            this.lblDineInCountCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDineInCountCaption.Location = new System.Drawing.Point(15, 125);
            this.lblDineInCountCaption.Name = "lblDineInCountCaption";
            this.lblDineInCountCaption.Size = new System.Drawing.Size(66, 18);
            this.lblDineInCountCaption.TabIndex = 5;
            this.lblDineInCountCaption.Text = "Dine-in";
            // 
            // lblDineInCount
            // 
            this.lblDineInCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDineInCount.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDineInCount.Location = new System.Drawing.Point(160, 125);
            this.lblDineInCount.Name = "lblDineInCount";
            this.lblDineInCount.Size = new System.Drawing.Size(50, 22);
            this.lblDineInCount.TabIndex = 6;
            this.lblDineInCount.Text = "0";
            this.lblDineInCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTakeoutCountCaption
            // 
            this.lblTakeoutCountCaption.AutoSize = true;
            this.lblTakeoutCountCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTakeoutCountCaption.Location = new System.Drawing.Point(15, 160);
            this.lblTakeoutCountCaption.Name = "lblTakeoutCountCaption";
            this.lblTakeoutCountCaption.Size = new System.Drawing.Size(66, 18);
            this.lblTakeoutCountCaption.TabIndex = 7;
            this.lblTakeoutCountCaption.Text = "Takeout";
            // 
            // lblTakeoutCount
            // 
            this.lblTakeoutCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTakeoutCount.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTakeoutCount.Location = new System.Drawing.Point(160, 160);
            this.lblTakeoutCount.Name = "lblTakeoutCount";
            this.lblTakeoutCount.Size = new System.Drawing.Size(50, 22);
            this.lblTakeoutCount.TabIndex = 8;
            this.lblTakeoutCount.Text = "0";
            this.lblTakeoutCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPickupCountCaption
            // 
            this.lblPickupCountCaption.AutoSize = true;
            this.lblPickupCountCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPickupCountCaption.Location = new System.Drawing.Point(15, 195);
            this.lblPickupCountCaption.Name = "lblPickupCountCaption";
            this.lblPickupCountCaption.Size = new System.Drawing.Size(57, 18);
            this.lblPickupCountCaption.TabIndex = 9;
            this.lblPickupCountCaption.Text = "Pickup";
            // 
            // lblPickupCount
            // 
            this.lblPickupCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPickupCount.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPickupCount.Location = new System.Drawing.Point(160, 195);
            this.lblPickupCount.Name = "lblPickupCount";
            this.lblPickupCount.Size = new System.Drawing.Size(50, 22);
            this.lblPickupCount.TabIndex = 10;
            this.lblPickupCount.Text = "0";
            this.lblPickupCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCancelledCountCaption
            // 
            this.lblCancelledCountCaption.AutoSize = true;
            this.lblCancelledCountCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelledCountCaption.Location = new System.Drawing.Point(15, 230);
            this.lblCancelledCountCaption.Name = "lblCancelledCountCaption";
            this.lblCancelledCountCaption.Size = new System.Drawing.Size(83, 18);
            this.lblCancelledCountCaption.TabIndex = 11;
            this.lblCancelledCountCaption.Text = "Cancelled";
            // 
            // lblCancelledCount
            // 
            this.lblCancelledCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCancelledCount.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelledCount.ForeColor = System.Drawing.Color.Firebrick;
            this.lblCancelledCount.Location = new System.Drawing.Point(160, 230);
            this.lblCancelledCount.Name = "lblCancelledCount";
            this.lblCancelledCount.Size = new System.Drawing.Size(50, 22);
            this.lblCancelledCount.TabIndex = 12;
            this.lblCancelledCount.Text = "0";
            this.lblCancelledCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRefundedAmountCaption
            // 
            this.lblRefundedAmountCaption.AutoSize = true;
            this.lblRefundedAmountCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRefundedAmountCaption.Location = new System.Drawing.Point(15, 265);
            this.lblRefundedAmountCaption.Name = "lblRefundedAmountCaption";
            this.lblRefundedAmountCaption.Size = new System.Drawing.Size(74, 18);
            this.lblRefundedAmountCaption.TabIndex = 13;
            this.lblRefundedAmountCaption.Text = "Refunded";
            // 
            // lblRefundedAmount
            // 
            this.lblRefundedAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRefundedAmount.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRefundedAmount.ForeColor = System.Drawing.Color.Firebrick;
            this.lblRefundedAmount.Location = new System.Drawing.Point(110, 265);
            this.lblRefundedAmount.Name = "lblRefundedAmount";
            this.lblRefundedAmount.Size = new System.Drawing.Size(100, 22);
            this.lblRefundedAmount.TabIndex = 14;
            this.lblRefundedAmount.Text = "₱ 0.00";
            this.lblRefundedAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTopItemTitle
            // 
            this.lblTopItemTitle.AutoSize = true;
            this.lblTopItemTitle.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopItemTitle.Location = new System.Drawing.Point(15, 315);
            this.lblTopItemTitle.Name = "lblTopItemTitle";
            this.lblTopItemTitle.Size = new System.Drawing.Size(80, 16);
            this.lblTopItemTitle.TabIndex = 15;
            this.lblTopItemTitle.Text = "TOP SELLER";
            // 
            // lblTopItem
            // 
            this.lblTopItem.AutoSize = true;
            this.lblTopItem.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTopItem.Location = new System.Drawing.Point(15, 337);
            this.lblTopItem.Name = "lblTopItem";
            this.lblTopItem.Size = new System.Drawing.Size(16, 22);
            this.lblTopItem.TabIndex = 16;
            this.lblTopItem.Text = "-";
            // 
            // AdashboardUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblToday);
            this.Controls.Add(this.pnlOpenOrdersCard);
            this.Controls.Add(this.pnlKitchenQueueCard);
            this.Controls.Add(this.pnlReadyOrdersCard);
            this.Controls.Add(this.pnlSalesTodayCard);
            this.Controls.Add(this.pnlOrderQueue);
            this.Controls.Add(this.pnlSalesSummary);
            this.Name = "AdashboardUC";
            this.Size = new System.Drawing.Size(1005, 653);
            this.pnlOpenOrdersCard.ResumeLayout(false);
            this.pnlOpenOrdersCard.PerformLayout();
            this.pnlKitchenQueueCard.ResumeLayout(false);
            this.pnlKitchenQueueCard.PerformLayout();
            this.pnlReadyOrdersCard.ResumeLayout(false);
            this.pnlReadyOrdersCard.PerformLayout();
            this.pnlSalesTodayCard.ResumeLayout(false);
            this.pnlSalesTodayCard.PerformLayout();
            this.pnlOrderQueue.ResumeLayout(false);
            this.pnlOrderQueue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderQueue)).EndInit();
            this.pnlSalesSummary.ResumeLayout(false);
            this.pnlSalesSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblToday;
        private System.Windows.Forms.Panel pnlOpenOrdersCard;
        private System.Windows.Forms.Label lblOpenOrdersCaption;
        private System.Windows.Forms.Label lblOpenOrdersValue;
        private System.Windows.Forms.Panel pnlKitchenQueueCard;
        private System.Windows.Forms.Label lblKitchenQueueCaption;
        private System.Windows.Forms.Label lblKitchenQueueValue;
        private System.Windows.Forms.Panel pnlReadyOrdersCard;
        private System.Windows.Forms.Label lblReadyOrdersCaption;
        private System.Windows.Forms.Label lblReadyOrdersValue;
        private System.Windows.Forms.Panel pnlSalesTodayCard;
        private System.Windows.Forms.Label lblSalesTodayCaption;
        private System.Windows.Forms.Label lblSalesTodayValue;
        private System.Windows.Forms.Panel pnlOrderQueue;
        private System.Windows.Forms.Label lblOrderQueueTitle;
        private System.Windows.Forms.Label lblOrderQueueHint;
        private System.Windows.Forms.DataGridView dgvOrderQueue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderQueueOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderQueueType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderQueueTableName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderQueueItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderQueueStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderQueueElapsed;
        private System.Windows.Forms.Panel pnlSalesSummary;
        private System.Windows.Forms.Label lblSalesSummaryTitle;
        private System.Windows.Forms.Label lblOrdersCompletedCaption;
        private System.Windows.Forms.Label lblOrdersCompleted;
        private System.Windows.Forms.Label lblAvgPrepTimeCaption;
        private System.Windows.Forms.Label lblAvgPrepTime;
        private System.Windows.Forms.Label lblDineInCountCaption;
        private System.Windows.Forms.Label lblDineInCount;
        private System.Windows.Forms.Label lblTakeoutCountCaption;
        private System.Windows.Forms.Label lblTakeoutCount;
        private System.Windows.Forms.Label lblPickupCountCaption;
        private System.Windows.Forms.Label lblPickupCount;
        private System.Windows.Forms.Label lblCancelledCountCaption;
        private System.Windows.Forms.Label lblCancelledCount;
        private System.Windows.Forms.Label lblRefundedAmountCaption;
        private System.Windows.Forms.Label lblRefundedAmount;
        private System.Windows.Forms.Label lblTopItemTitle;
        private System.Windows.Forms.Label lblTopItem;
    }
}
