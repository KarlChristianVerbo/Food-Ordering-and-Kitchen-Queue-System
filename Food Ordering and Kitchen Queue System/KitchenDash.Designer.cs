namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class KitchenDash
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.splitLeft = new System.Windows.Forms.SplitContainer();
            this.splitRight = new System.Windows.Forms.SplitContainer();
            this.lblQueueSection = new System.Windows.Forms.Label();
            this.lblReadySection = new System.Windows.Forms.Label();
            this.lblLookupSection = new System.Windows.Forms.Label();
            this.lblHistorySection = new System.Windows.Forms.Label();
            this.dgvKitchenQueue = new System.Windows.Forms.DataGridView();
            this.colKitchenQueueOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenQueueType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenQueueElapsed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenQueueItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenQueueQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenQueueInstructions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenQueueStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTicketActions = new System.Windows.Forms.Panel();
            this.lblSelectedTicket = new System.Windows.Forms.Label();
            this.lblTicketType = new System.Windows.Forms.Label();
            this.lblTicketElapsed = new System.Windows.Forms.Label();
            this.lblTicketItemsCaption = new System.Windows.Forms.Label();
            this.lstTicketItems = new System.Windows.Forms.ListBox();
            this.lblTicketInstructionsCaption = new System.Windows.Forms.Label();
            this.txtTicketInstructions = new System.Windows.Forms.TextBox();
            this.btnAcceptOrder = new System.Windows.Forms.Button();
            this.btnStartPreparing = new System.Windows.Forms.Button();
            this.btnMarkReady = new System.Windows.Forms.Button();
            this.dgvReadyOrders = new System.Windows.Forms.DataGridView();
            this.colReadyOrdersOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReadyOrdersType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReadyOrdersTableName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReadyOrdersItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReadyOrdersReadySince = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReadyOrdersWaiting = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlReadyActions = new System.Windows.Forms.Panel();
            this.lblReadyOrderNo = new System.Windows.Forms.Label();
            this.lblReadyCustomer = new System.Windows.Forms.Label();
            this.lblReadyItemsCaption = new System.Windows.Forms.Label();
            this.lstReadyItems = new System.Windows.Forms.ListBox();
            this.btnMarkServed = new System.Windows.Forms.Button();
            this.btnMarkPickedUp = new System.Windows.Forms.Button();
            this.lblServedHint = new System.Windows.Forms.Label();
            this.dgvOrderLookup = new System.Windows.Forms.DataGridView();
            this.colOrderLookupOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderLookupType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderLookupTable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderLookupCustomer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderLookupStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderLookupReceived = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTableAssignment = new System.Windows.Forms.Panel();
            this.lblTableAssignTitle = new System.Windows.Forms.Label();
            this.lblAssignOrderNo = new System.Windows.Forms.Label();
            this.lblAssignTable = new System.Windows.Forms.Label();
            this.cboAssignTable = new System.Windows.Forms.ComboBox();
            this.btnAssignTable = new System.Windows.Forms.Button();
            this.pnlLookupFilter = new System.Windows.Forms.Panel();
            this.lblLookupSearch = new System.Windows.Forms.Label();
            this.txtLookupSearch = new System.Windows.Forms.TextBox();
            this.btnLookupSearch = new System.Windows.Forms.Button();
            this.lblLookupStatus = new System.Windows.Forms.Label();
            this.cboLookupStatus = new System.Windows.Forms.ComboBox();
            this.dgvKitchenHistory = new System.Windows.Forms.DataGridView();
            this.colKitchenHistoryOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenHistoryType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenHistoryItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenHistoryStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenHistoryReceived = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenHistoryAccepted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenHistoryReady = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenHistoryCompleted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKitchenHistoryPrepTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHistoryFilter = new System.Windows.Forms.Panel();
            this.lblHistoryDate = new System.Windows.Forms.Label();
            this.dtpHistoryDate = new System.Windows.Forms.DateTimePicker();
            this.lblHistoryStatus = new System.Windows.Forms.Label();
            this.cboHistoryStatus = new System.Windows.Forms.ComboBox();
            this.btnRefreshHistory = new System.Windows.Forms.Button();
            this.pnlKitchenHeader = new System.Windows.Forms.Panel();
            this.lblKitchenTitle = new System.Windows.Forms.Label();
            this.lblKitchenSubtitle = new System.Windows.Forms.Label();
            this.lblLateLegend = new System.Windows.Forms.Label();
            this.btnKitchenSignOut = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitLeft)).BeginInit();
            this.splitLeft.Panel1.SuspendLayout();
            this.splitLeft.Panel2.SuspendLayout();
            this.splitLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
            this.splitRight.Panel1.SuspendLayout();
            this.splitRight.Panel2.SuspendLayout();
            this.splitRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitchenQueue)).BeginInit();
            this.pnlTicketActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReadyOrders)).BeginInit();
            this.pnlReadyActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderLookup)).BeginInit();
            this.pnlTableAssignment.SuspendLayout();
            this.pnlLookupFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitchenHistory)).BeginInit();
            this.pnlHistoryFilter.SuspendLayout();
            this.pnlKitchenHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // splitMain  (left = Kitchen Queue + Ready Orders, right = Order Lookup + History)
            //
            this.splitMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 70);
            this.splitMain.Name = "splitMain";
            //
            // splitMain.Panel1
            //
            this.splitMain.Panel1.BackColor = System.Drawing.Color.FloralWhite;
            this.splitMain.Panel1.Controls.Add(this.splitLeft);
            //
            // splitMain.Panel2
            //
            this.splitMain.Panel2.BackColor = System.Drawing.Color.FloralWhite;
            this.splitMain.Panel2.Controls.Add(this.splitRight);
            this.splitMain.Size = new System.Drawing.Size(1400, 750);
            this.splitMain.SplitterDistance = 760;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            //
            // splitLeft  (top = Kitchen Queue, bottom = Ready Orders)
            //
            this.splitLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.splitLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitLeft.Location = new System.Drawing.Point(0, 0);
            this.splitLeft.Name = "splitLeft";
            this.splitLeft.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitLeft.Panel1
            //
            this.splitLeft.Panel1.BackColor = System.Drawing.Color.FloralWhite;
            this.splitLeft.Panel1.Controls.Add(this.dgvKitchenQueue);
            this.splitLeft.Panel1.Controls.Add(this.pnlTicketActions);
            this.splitLeft.Panel1.Controls.Add(this.lblQueueSection);
            //
            // splitLeft.Panel2
            //
            this.splitLeft.Panel2.BackColor = System.Drawing.Color.FloralWhite;
            this.splitLeft.Panel2.Controls.Add(this.dgvReadyOrders);
            this.splitLeft.Panel2.Controls.Add(this.pnlReadyActions);
            this.splitLeft.Panel2.Controls.Add(this.lblReadySection);
            this.splitLeft.Size = new System.Drawing.Size(760, 750);
            this.splitLeft.SplitterDistance = 400;
            this.splitLeft.SplitterWidth = 6;
            this.splitLeft.TabIndex = 0;
            //
            // splitRight  (top = Order Lookup & Tables, bottom = History)
            //
            this.splitRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRight.Location = new System.Drawing.Point(0, 0);
            this.splitRight.Name = "splitRight";
            this.splitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitRight.Panel1
            //
            this.splitRight.Panel1.BackColor = System.Drawing.Color.FloralWhite;
            this.splitRight.Panel1.Controls.Add(this.dgvOrderLookup);
            this.splitRight.Panel1.Controls.Add(this.pnlTableAssignment);
            this.splitRight.Panel1.Controls.Add(this.pnlLookupFilter);
            this.splitRight.Panel1.Controls.Add(this.lblLookupSection);
            //
            // splitRight.Panel2
            //
            this.splitRight.Panel2.BackColor = System.Drawing.Color.FloralWhite;
            this.splitRight.Panel2.Controls.Add(this.dgvKitchenHistory);
            this.splitRight.Panel2.Controls.Add(this.pnlHistoryFilter);
            this.splitRight.Panel2.Controls.Add(this.lblHistorySection);
            this.splitRight.Size = new System.Drawing.Size(634, 750);
            this.splitRight.SplitterDistance = 400;
            this.splitRight.SplitterWidth = 6;
            this.splitRight.TabIndex = 0;
            //
            // lblQueueSection
            //
            this.lblQueueSection.BackColor = System.Drawing.Color.FloralWhite;
            this.lblQueueSection.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQueueSection.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQueueSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblQueueSection.Location = new System.Drawing.Point(0, 0);
            this.lblQueueSection.Name = "lblQueueSection";
            this.lblQueueSection.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblQueueSection.Size = new System.Drawing.Size(697, 30);
            this.lblQueueSection.TabIndex = 0;
            this.lblQueueSection.Text = "KITCHEN QUEUE";
            this.lblQueueSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblReadySection
            //
            this.lblReadySection.BackColor = System.Drawing.Color.FloralWhite;
            this.lblReadySection.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReadySection.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadySection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblReadySection.Location = new System.Drawing.Point(0, 0);
            this.lblReadySection.Name = "lblReadySection";
            this.lblReadySection.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblReadySection.Size = new System.Drawing.Size(697, 30);
            this.lblReadySection.TabIndex = 0;
            this.lblReadySection.Text = "READY ORDERS";
            this.lblReadySection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLookupSection
            //
            this.lblLookupSection.BackColor = System.Drawing.Color.FloralWhite;
            this.lblLookupSection.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLookupSection.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLookupSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblLookupSection.Location = new System.Drawing.Point(0, 0);
            this.lblLookupSection.Name = "lblLookupSection";
            this.lblLookupSection.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblLookupSection.Size = new System.Drawing.Size(697, 30);
            this.lblLookupSection.TabIndex = 0;
            this.lblLookupSection.Text = "ORDER LOOKUP && TABLES";
            this.lblLookupSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHistorySection
            //
            this.lblHistorySection.BackColor = System.Drawing.Color.FloralWhite;
            this.lblHistorySection.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistorySection.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistorySection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblHistorySection.Location = new System.Drawing.Point(0, 0);
            this.lblHistorySection.Name = "lblHistorySection";
            this.lblHistorySection.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblHistorySection.Size = new System.Drawing.Size(697, 30);
            this.lblHistorySection.TabIndex = 0;
            this.lblHistorySection.Text = "HISTORY (INCL. CANCELLED)";
            this.lblHistorySection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dgvKitchenQueue
            //
            this.dgvKitchenQueue.AllowUserToAddRows = false;
            this.dgvKitchenQueue.AllowUserToDeleteRows = false;
            this.dgvKitchenQueue.AllowUserToResizeRows = false;
            this.dgvKitchenQueue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKitchenQueue.BackgroundColor = System.Drawing.Color.White;
            this.dgvKitchenQueue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvKitchenQueue.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvKitchenQueue.ColumnHeadersHeight = 44;
            this.dgvKitchenQueue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvKitchenQueue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colKitchenQueueOrderNo,
            this.colKitchenQueueType,
            this.colKitchenQueueElapsed,
            this.colKitchenQueueItems,
            this.colKitchenQueueQty,
            this.colKitchenQueueInstructions,
            this.colKitchenQueueStatus});
            this.dgvKitchenQueue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKitchenQueue.EnableHeadersVisualStyles = false;
            this.dgvKitchenQueue.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvKitchenQueue.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvKitchenQueue.Location = new System.Drawing.Point(0, 30);
            this.dgvKitchenQueue.MultiSelect = false;
            this.dgvKitchenQueue.Name = "dgvKitchenQueue";
            this.dgvKitchenQueue.ReadOnly = true;
            this.dgvKitchenQueue.RowHeadersVisible = false;
            this.dgvKitchenQueue.RowHeadersWidth = 51;
            this.dgvKitchenQueue.RowTemplate.Height = 36;
            this.dgvKitchenQueue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKitchenQueue.Size = new System.Drawing.Size(417, 370);
            this.dgvKitchenQueue.TabIndex = 1;
            //
            // colKitchenQueueOrderNo
            //
            this.colKitchenQueueOrderNo.FillWeight = 55F;
            this.colKitchenQueueOrderNo.HeaderText = "Order #";
            this.colKitchenQueueOrderNo.MinimumWidth = 70;
            this.colKitchenQueueOrderNo.Name = "colKitchenQueueOrderNo";
            this.colKitchenQueueOrderNo.ReadOnly = true;
            //
            // colKitchenQueueType
            //
            this.colKitchenQueueType.FillWeight = 65F;
            this.colKitchenQueueType.HeaderText = "Type";
            this.colKitchenQueueType.MinimumWidth = 55;
            this.colKitchenQueueType.Name = "colKitchenQueueType";
            this.colKitchenQueueType.ReadOnly = true;
            //
            // colKitchenQueueElapsed
            //
            this.colKitchenQueueElapsed.FillWeight = 70F;
            this.colKitchenQueueElapsed.HeaderText = "Elapsed";
            this.colKitchenQueueElapsed.MinimumWidth = 70;
            this.colKitchenQueueElapsed.Name = "colKitchenQueueElapsed";
            this.colKitchenQueueElapsed.ReadOnly = true;
            //
            // colKitchenQueueItems
            //
            this.colKitchenQueueItems.FillWeight = 150F;
            this.colKitchenQueueItems.HeaderText = "Items";
            this.colKitchenQueueItems.MinimumWidth = 80;
            this.colKitchenQueueItems.Name = "colKitchenQueueItems";
            this.colKitchenQueueItems.ReadOnly = true;
            //
            // colKitchenQueueQty
            //
            this.colKitchenQueueQty.FillWeight = 35F;
            this.colKitchenQueueQty.HeaderText = "Qty";
            this.colKitchenQueueQty.MinimumWidth = 45;
            this.colKitchenQueueQty.Name = "colKitchenQueueQty";
            this.colKitchenQueueQty.ReadOnly = true;
            //
            // colKitchenQueueInstructions
            //
            this.colKitchenQueueInstructions.FillWeight = 150F;
            this.colKitchenQueueInstructions.HeaderText = "Special Instructions";
            this.colKitchenQueueInstructions.MinimumWidth = 100;
            this.colKitchenQueueInstructions.Name = "colKitchenQueueInstructions";
            this.colKitchenQueueInstructions.ReadOnly = true;
            //
            // colKitchenQueueStatus
            //
            this.colKitchenQueueStatus.FillWeight = 70F;
            this.colKitchenQueueStatus.HeaderText = "Status";
            this.colKitchenQueueStatus.MinimumWidth = 65;
            this.colKitchenQueueStatus.Name = "colKitchenQueueStatus";
            this.colKitchenQueueStatus.ReadOnly = true;
            //
            // pnlTicketActions
            //
            this.pnlTicketActions.AutoScroll = true;
            this.pnlTicketActions.AutoScrollMinSize = new System.Drawing.Size(0, 330);
            this.pnlTicketActions.BackColor = System.Drawing.Color.White;
            this.pnlTicketActions.Controls.Add(this.lblSelectedTicket);
            this.pnlTicketActions.Controls.Add(this.lblTicketType);
            this.pnlTicketActions.Controls.Add(this.lblTicketElapsed);
            this.pnlTicketActions.Controls.Add(this.lblTicketItemsCaption);
            this.pnlTicketActions.Controls.Add(this.lstTicketItems);
            this.pnlTicketActions.Controls.Add(this.lblTicketInstructionsCaption);
            this.pnlTicketActions.Controls.Add(this.txtTicketInstructions);
            this.pnlTicketActions.Controls.Add(this.btnAcceptOrder);
            this.pnlTicketActions.Controls.Add(this.btnStartPreparing);
            this.pnlTicketActions.Controls.Add(this.btnMarkReady);
            this.pnlTicketActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlTicketActions.Location = new System.Drawing.Point(417, 30);
            this.pnlTicketActions.Name = "pnlTicketActions";
            this.pnlTicketActions.Size = new System.Drawing.Size(280, 370);
            this.pnlTicketActions.TabIndex = 2;
            //
            // lblSelectedTicket
            //
            this.lblSelectedTicket.AutoSize = true;
            this.lblSelectedTicket.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedTicket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblSelectedTicket.Location = new System.Drawing.Point(10, 6);
            this.lblSelectedTicket.Name = "lblSelectedTicket";
            this.lblSelectedTicket.Size = new System.Drawing.Size(138, 28);
            this.lblSelectedTicket.TabIndex = 0;
            this.lblSelectedTicket.Text = "ORDER #: -";
            //
            // lblTicketType
            //
            this.lblTicketType.AutoSize = true;
            this.lblTicketType.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTicketType.Location = new System.Drawing.Point(12, 38);
            this.lblTicketType.Name = "lblTicketType";
            this.lblTicketType.Size = new System.Drawing.Size(66, 18);
            this.lblTicketType.TabIndex = 1;
            this.lblTicketType.Text = "Type: -";
            //
            // lblTicketElapsed
            //
            this.lblTicketElapsed.AutoSize = true;
            this.lblTicketElapsed.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTicketElapsed.Location = new System.Drawing.Point(130, 38);
            this.lblTicketElapsed.Name = "lblTicketElapsed";
            this.lblTicketElapsed.Size = new System.Drawing.Size(126, 18);
            this.lblTicketElapsed.TabIndex = 2;
            this.lblTicketElapsed.Text = "Elapsed: 00:00";
            //
            // lblTicketItemsCaption
            //
            this.lblTicketItemsCaption.AutoSize = true;
            this.lblTicketItemsCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTicketItemsCaption.Location = new System.Drawing.Point(12, 62);
            this.lblTicketItemsCaption.Name = "lblTicketItemsCaption";
            this.lblTicketItemsCaption.Size = new System.Drawing.Size(43, 16);
            this.lblTicketItemsCaption.TabIndex = 3;
            this.lblTicketItemsCaption.Text = "ITEMS";
            //
            // lstTicketItems
            //
            this.lstTicketItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstTicketItems.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstTicketItems.FormattingEnabled = true;
            this.lstTicketItems.IntegralHeight = false;
            this.lstTicketItems.Location = new System.Drawing.Point(10, 80);
            this.lstTicketItems.Name = "lstTicketItems";
            this.lstTicketItems.Size = new System.Drawing.Size(256, 75);
            this.lstTicketItems.TabIndex = 4;
            //
            // lblTicketInstructionsCaption
            //
            this.lblTicketInstructionsCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTicketInstructionsCaption.AutoSize = true;
            this.lblTicketInstructionsCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTicketInstructionsCaption.Location = new System.Drawing.Point(12, 160);
            this.lblTicketInstructionsCaption.Name = "lblTicketInstructionsCaption";
            this.lblTicketInstructionsCaption.Size = new System.Drawing.Size(154, 16);
            this.lblTicketInstructionsCaption.TabIndex = 5;
            this.lblTicketInstructionsCaption.Text = "SPECIAL INSTRUCTIONS";
            //
            // txtTicketInstructions
            //
            this.txtTicketInstructions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTicketInstructions.BackColor = System.Drawing.Color.White;
            this.txtTicketInstructions.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTicketInstructions.Location = new System.Drawing.Point(10, 178);
            this.txtTicketInstructions.Multiline = true;
            this.txtTicketInstructions.Name = "txtTicketInstructions";
            this.txtTicketInstructions.ReadOnly = true;
            this.txtTicketInstructions.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTicketInstructions.Size = new System.Drawing.Size(256, 42);
            this.txtTicketInstructions.TabIndex = 6;
            //
            // btnAcceptOrder
            //
            this.btnAcceptOrder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAcceptOrder.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAcceptOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAcceptOrder.FlatAppearance.BorderSize = 0;
            this.btnAcceptOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcceptOrder.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAcceptOrder.ForeColor = System.Drawing.Color.White;
            this.btnAcceptOrder.Location = new System.Drawing.Point(10, 228);
            this.btnAcceptOrder.Name = "btnAcceptOrder";
            this.btnAcceptOrder.Size = new System.Drawing.Size(256, 40);
            this.btnAcceptOrder.TabIndex = 7;
            this.btnAcceptOrder.Text = "Accept (F5)";
            this.btnAcceptOrder.UseVisualStyleBackColor = false;
            this.btnAcceptOrder.Click += new System.EventHandler(this.btnAcceptOrder_Click);
            //
            // btnStartPreparing
            //
            this.btnStartPreparing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStartPreparing.BackColor = System.Drawing.Color.DarkOrange;
            this.btnStartPreparing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartPreparing.FlatAppearance.BorderSize = 0;
            this.btnStartPreparing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartPreparing.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartPreparing.ForeColor = System.Drawing.Color.White;
            this.btnStartPreparing.Location = new System.Drawing.Point(10, 273);
            this.btnStartPreparing.Name = "btnStartPreparing";
            this.btnStartPreparing.Size = new System.Drawing.Size(256, 40);
            this.btnStartPreparing.TabIndex = 8;
            this.btnStartPreparing.Text = "Preparing (F6)";
            this.btnStartPreparing.UseVisualStyleBackColor = false;
            this.btnStartPreparing.Click += new System.EventHandler(this.btnStartPreparing_Click);
            //
            // btnMarkReady
            //
            this.btnMarkReady.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMarkReady.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnMarkReady.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkReady.FlatAppearance.BorderSize = 0;
            this.btnMarkReady.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkReady.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarkReady.ForeColor = System.Drawing.Color.White;
            this.btnMarkReady.Location = new System.Drawing.Point(10, 318);
            this.btnMarkReady.Name = "btnMarkReady";
            this.btnMarkReady.Size = new System.Drawing.Size(256, 40);
            this.btnMarkReady.TabIndex = 9;
            this.btnMarkReady.Text = "Ready (F7)";
            this.btnMarkReady.UseVisualStyleBackColor = false;
            this.btnMarkReady.Click += new System.EventHandler(this.btnMarkReady_Click);
            //
            // dgvReadyOrders
            //
            this.dgvReadyOrders.AllowUserToAddRows = false;
            this.dgvReadyOrders.AllowUserToDeleteRows = false;
            this.dgvReadyOrders.AllowUserToResizeRows = false;
            this.dgvReadyOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReadyOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvReadyOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReadyOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReadyOrders.ColumnHeadersHeight = 44;
            this.dgvReadyOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReadyOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReadyOrdersOrderNo,
            this.colReadyOrdersType,
            this.colReadyOrdersTableName,
            this.colReadyOrdersItems,
            this.colReadyOrdersReadySince,
            this.colReadyOrdersWaiting});
            this.dgvReadyOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReadyOrders.EnableHeadersVisualStyles = false;
            this.dgvReadyOrders.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReadyOrders.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvReadyOrders.Location = new System.Drawing.Point(0, 30);
            this.dgvReadyOrders.MultiSelect = false;
            this.dgvReadyOrders.Name = "dgvReadyOrders";
            this.dgvReadyOrders.ReadOnly = true;
            this.dgvReadyOrders.RowHeadersVisible = false;
            this.dgvReadyOrders.RowHeadersWidth = 51;
            this.dgvReadyOrders.RowTemplate.Height = 36;
            this.dgvReadyOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReadyOrders.Size = new System.Drawing.Size(417, 314);
            this.dgvReadyOrders.TabIndex = 1;
            //
            // colReadyOrdersOrderNo
            //
            this.colReadyOrdersOrderNo.FillWeight = 55F;
            this.colReadyOrdersOrderNo.HeaderText = "Order #";
            this.colReadyOrdersOrderNo.MinimumWidth = 70;
            this.colReadyOrdersOrderNo.Name = "colReadyOrdersOrderNo";
            this.colReadyOrdersOrderNo.ReadOnly = true;
            //
            // colReadyOrdersType
            //
            this.colReadyOrdersType.FillWeight = 65F;
            this.colReadyOrdersType.HeaderText = "Type";
            this.colReadyOrdersType.MinimumWidth = 55;
            this.colReadyOrdersType.Name = "colReadyOrdersType";
            this.colReadyOrdersType.ReadOnly = true;
            //
            // colReadyOrdersTableName
            //
            this.colReadyOrdersTableName.FillWeight = 100F;
            this.colReadyOrdersTableName.HeaderText = "Table / Name";
            this.colReadyOrdersTableName.MinimumWidth = 90;
            this.colReadyOrdersTableName.Name = "colReadyOrdersTableName";
            this.colReadyOrdersTableName.ReadOnly = true;
            //
            // colReadyOrdersItems
            //
            this.colReadyOrdersItems.FillWeight = 150F;
            this.colReadyOrdersItems.HeaderText = "Items";
            this.colReadyOrdersItems.MinimumWidth = 80;
            this.colReadyOrdersItems.Name = "colReadyOrdersItems";
            this.colReadyOrdersItems.ReadOnly = true;
            //
            // colReadyOrdersReadySince
            //
            this.colReadyOrdersReadySince.FillWeight = 80F;
            this.colReadyOrdersReadySince.HeaderText = "Ready Since";
            this.colReadyOrdersReadySince.MinimumWidth = 80;
            this.colReadyOrdersReadySince.Name = "colReadyOrdersReadySince";
            this.colReadyOrdersReadySince.ReadOnly = true;
            //
            // colReadyOrdersWaiting
            //
            this.colReadyOrdersWaiting.FillWeight = 60F;
            this.colReadyOrdersWaiting.HeaderText = "Waiting";
            this.colReadyOrdersWaiting.MinimumWidth = 70;
            this.colReadyOrdersWaiting.Name = "colReadyOrdersWaiting";
            this.colReadyOrdersWaiting.ReadOnly = true;
            //
            // pnlReadyActions
            //
            this.pnlReadyActions.AutoScroll = true;
            this.pnlReadyActions.BackColor = System.Drawing.Color.White;
            this.pnlReadyActions.Controls.Add(this.lblReadyOrderNo);
            this.pnlReadyActions.Controls.Add(this.lblReadyCustomer);
            this.pnlReadyActions.Controls.Add(this.lblReadyItemsCaption);
            this.pnlReadyActions.Controls.Add(this.lstReadyItems);
            this.pnlReadyActions.Controls.Add(this.btnMarkServed);
            this.pnlReadyActions.Controls.Add(this.btnMarkPickedUp);
            this.pnlReadyActions.Controls.Add(this.lblServedHint);
            this.pnlReadyActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlReadyActions.Location = new System.Drawing.Point(417, 30);
            this.pnlReadyActions.Name = "pnlReadyActions";
            this.pnlReadyActions.Size = new System.Drawing.Size(280, 314);
            this.pnlReadyActions.TabIndex = 2;
            //
            // lblReadyOrderNo
            //
            this.lblReadyOrderNo.AutoSize = true;
            this.lblReadyOrderNo.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadyOrderNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblReadyOrderNo.Location = new System.Drawing.Point(10, 6);
            this.lblReadyOrderNo.Name = "lblReadyOrderNo";
            this.lblReadyOrderNo.Size = new System.Drawing.Size(138, 28);
            this.lblReadyOrderNo.TabIndex = 0;
            this.lblReadyOrderNo.Text = "ORDER #: -";
            //
            // lblReadyCustomer
            //
            this.lblReadyCustomer.AutoSize = true;
            this.lblReadyCustomer.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadyCustomer.Location = new System.Drawing.Point(12, 38);
            this.lblReadyCustomer.Name = "lblReadyCustomer";
            this.lblReadyCustomer.Size = new System.Drawing.Size(134, 18);
            this.lblReadyCustomer.TabIndex = 1;
            this.lblReadyCustomer.Text = "Table / Name: -";
            //
            // lblReadyItemsCaption
            //
            this.lblReadyItemsCaption.AutoSize = true;
            this.lblReadyItemsCaption.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadyItemsCaption.Location = new System.Drawing.Point(12, 62);
            this.lblReadyItemsCaption.Name = "lblReadyItemsCaption";
            this.lblReadyItemsCaption.Size = new System.Drawing.Size(43, 16);
            this.lblReadyItemsCaption.TabIndex = 2;
            this.lblReadyItemsCaption.Text = "ITEMS";
            //
            // lstReadyItems
            //
            this.lstReadyItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstReadyItems.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstReadyItems.FormattingEnabled = true;
            this.lstReadyItems.IntegralHeight = false;
            this.lstReadyItems.Location = new System.Drawing.Point(10, 80);
            this.lstReadyItems.Name = "lstReadyItems";
            this.lstReadyItems.Size = new System.Drawing.Size(256, 105);
            this.lstReadyItems.TabIndex = 3;
            //
            // btnMarkServed
            //
            this.btnMarkServed.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMarkServed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnMarkServed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkServed.FlatAppearance.BorderSize = 0;
            this.btnMarkServed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkServed.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarkServed.ForeColor = System.Drawing.Color.White;
            this.btnMarkServed.Location = new System.Drawing.Point(10, 193);
            this.btnMarkServed.Name = "btnMarkServed";
            this.btnMarkServed.Size = new System.Drawing.Size(256, 40);
            this.btnMarkServed.TabIndex = 4;
            this.btnMarkServed.Text = "Mark as Served";
            this.btnMarkServed.UseVisualStyleBackColor = false;
            this.btnMarkServed.Click += new System.EventHandler(this.btnMarkServed_Click);
            //
            // btnMarkPickedUp
            //
            this.btnMarkPickedUp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMarkPickedUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnMarkPickedUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkPickedUp.FlatAppearance.BorderSize = 0;
            this.btnMarkPickedUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkPickedUp.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarkPickedUp.ForeColor = System.Drawing.Color.White;
            this.btnMarkPickedUp.Location = new System.Drawing.Point(10, 238);
            this.btnMarkPickedUp.Name = "btnMarkPickedUp";
            this.btnMarkPickedUp.Size = new System.Drawing.Size(256, 40);
            this.btnMarkPickedUp.TabIndex = 5;
            this.btnMarkPickedUp.Text = "Mark as Picked Up";
            this.btnMarkPickedUp.UseVisualStyleBackColor = false;
            this.btnMarkPickedUp.Click += new System.EventHandler(this.btnMarkPickedUp_Click);
            //
            // lblServedHint
            //
            this.lblServedHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblServedHint.AutoSize = true;
            this.lblServedHint.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServedHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblServedHint.Location = new System.Drawing.Point(12, 286);
            this.lblServedHint.Name = "lblServedHint";
            this.lblServedHint.Size = new System.Drawing.Size(250, 16);
            this.lblServedHint.TabIndex = 6;
            this.lblServedHint.Text = "The time served or collected is recorded.";
            //
            // dgvOrderLookup
            //
            this.dgvOrderLookup.AllowUserToAddRows = false;
            this.dgvOrderLookup.AllowUserToDeleteRows = false;
            this.dgvOrderLookup.AllowUserToResizeRows = false;
            this.dgvOrderLookup.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderLookup.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderLookup.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrderLookup.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOrderLookup.ColumnHeadersHeight = 36;
            this.dgvOrderLookup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrderLookup.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrderLookupOrderNo,
            this.colOrderLookupType,
            this.colOrderLookupTable,
            this.colOrderLookupCustomer,
            this.colOrderLookupStatus,
            this.colOrderLookupReceived});
            this.dgvOrderLookup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderLookup.EnableHeadersVisualStyles = false;
            this.dgvOrderLookup.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvOrderLookup.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvOrderLookup.Location = new System.Drawing.Point(0, 76);
            this.dgvOrderLookup.MultiSelect = false;
            this.dgvOrderLookup.Name = "dgvOrderLookup";
            this.dgvOrderLookup.ReadOnly = true;
            this.dgvOrderLookup.RowHeadersVisible = false;
            this.dgvOrderLookup.RowHeadersWidth = 51;
            this.dgvOrderLookup.RowTemplate.Height = 28;
            this.dgvOrderLookup.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderLookup.Size = new System.Drawing.Size(477, 324);
            this.dgvOrderLookup.TabIndex = 1;
            //
            // colOrderLookupOrderNo
            //
            this.colOrderLookupOrderNo.FillWeight = 55F;
            this.colOrderLookupOrderNo.HeaderText = "Order #";
            this.colOrderLookupOrderNo.MinimumWidth = 70;
            this.colOrderLookupOrderNo.Name = "colOrderLookupOrderNo";
            this.colOrderLookupOrderNo.ReadOnly = true;
            //
            // colOrderLookupType
            //
            this.colOrderLookupType.FillWeight = 65F;
            this.colOrderLookupType.HeaderText = "Type";
            this.colOrderLookupType.MinimumWidth = 55;
            this.colOrderLookupType.Name = "colOrderLookupType";
            this.colOrderLookupType.ReadOnly = true;
            //
            // colOrderLookupTable
            //
            this.colOrderLookupTable.FillWeight = 55F;
            this.colOrderLookupTable.HeaderText = "Table #";
            this.colOrderLookupTable.MinimumWidth = 65;
            this.colOrderLookupTable.Name = "colOrderLookupTable";
            this.colOrderLookupTable.ReadOnly = true;
            //
            // colOrderLookupCustomer
            //
            this.colOrderLookupCustomer.FillWeight = 110F;
            this.colOrderLookupCustomer.HeaderText = "Customer Name";
            this.colOrderLookupCustomer.MinimumWidth = 100;
            this.colOrderLookupCustomer.Name = "colOrderLookupCustomer";
            this.colOrderLookupCustomer.ReadOnly = true;
            //
            // colOrderLookupStatus
            //
            this.colOrderLookupStatus.FillWeight = 80F;
            this.colOrderLookupStatus.HeaderText = "Status";
            this.colOrderLookupStatus.MinimumWidth = 65;
            this.colOrderLookupStatus.Name = "colOrderLookupStatus";
            this.colOrderLookupStatus.ReadOnly = true;
            //
            // colOrderLookupReceived
            //
            this.colOrderLookupReceived.FillWeight = 70F;
            this.colOrderLookupReceived.HeaderText = "Received";
            this.colOrderLookupReceived.MinimumWidth = 75;
            this.colOrderLookupReceived.Name = "colOrderLookupReceived";
            this.colOrderLookupReceived.ReadOnly = true;
            //
            // pnlTableAssignment
            //
            this.pnlTableAssignment.BackColor = System.Drawing.Color.White;
            this.pnlTableAssignment.Controls.Add(this.lblTableAssignTitle);
            this.pnlTableAssignment.Controls.Add(this.lblAssignOrderNo);
            this.pnlTableAssignment.Controls.Add(this.lblAssignTable);
            this.pnlTableAssignment.Controls.Add(this.cboAssignTable);
            this.pnlTableAssignment.Controls.Add(this.btnAssignTable);
            this.pnlTableAssignment.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlTableAssignment.Location = new System.Drawing.Point(477, 76);
            this.pnlTableAssignment.Name = "pnlTableAssignment";
            this.pnlTableAssignment.Size = new System.Drawing.Size(200, 324);
            this.pnlTableAssignment.TabIndex = 2;
            //
            // lblTableAssignTitle
            //
            this.lblTableAssignTitle.AutoSize = true;
            this.lblTableAssignTitle.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTableAssignTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTableAssignTitle.Name = "lblTableAssignTitle";
            this.lblTableAssignTitle.Size = new System.Drawing.Size(125, 16);
            this.lblTableAssignTitle.TabIndex = 0;
            this.lblTableAssignTitle.Text = "TABLE ASSIGNMENT";
            //
            // lblAssignOrderNo
            //
            this.lblAssignOrderNo.AutoSize = true;
            this.lblAssignOrderNo.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignOrderNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblAssignOrderNo.Location = new System.Drawing.Point(12, 35);
            this.lblAssignOrderNo.Name = "lblAssignOrderNo";
            this.lblAssignOrderNo.Size = new System.Drawing.Size(120, 24);
            this.lblAssignOrderNo.TabIndex = 1;
            this.lblAssignOrderNo.Text = "Order #: -";
            //
            // lblAssignTable
            //
            this.lblAssignTable.AutoSize = true;
            this.lblAssignTable.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignTable.Location = new System.Drawing.Point(12, 72);
            this.lblAssignTable.Name = "lblAssignTable";
            this.lblAssignTable.Size = new System.Drawing.Size(66, 18);
            this.lblAssignTable.TabIndex = 2;
            this.lblAssignTable.Text = "Table #";
            //
            // cboAssignTable
            //
            this.cboAssignTable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssignTable.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAssignTable.FormattingEnabled = true;
            this.cboAssignTable.Items.AddRange(new object[] {
            "T1",
            "T2",
            "T3",
            "T4",
            "T5",
            "T6",
            "T7",
            "T8"});
            this.cboAssignTable.Location = new System.Drawing.Point(12, 92);
            this.cboAssignTable.Name = "cboAssignTable";
            this.cboAssignTable.Size = new System.Drawing.Size(176, 28);
            this.cboAssignTable.TabIndex = 3;
            //
            // btnAssignTable
            //
            this.btnAssignTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAssignTable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignTable.FlatAppearance.BorderSize = 0;
            this.btnAssignTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignTable.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssignTable.ForeColor = System.Drawing.Color.White;
            this.btnAssignTable.Location = new System.Drawing.Point(12, 130);
            this.btnAssignTable.Name = "btnAssignTable";
            this.btnAssignTable.Size = new System.Drawing.Size(176, 38);
            this.btnAssignTable.TabIndex = 4;
            this.btnAssignTable.Text = "Assign Table";
            this.btnAssignTable.UseVisualStyleBackColor = false;
            this.btnAssignTable.Click += new System.EventHandler(this.btnAssignTable_Click);
            //
            // pnlLookupFilter
            //
            this.pnlLookupFilter.Controls.Add(this.lblLookupSearch);
            this.pnlLookupFilter.Controls.Add(this.txtLookupSearch);
            this.pnlLookupFilter.Controls.Add(this.btnLookupSearch);
            this.pnlLookupFilter.Controls.Add(this.lblLookupStatus);
            this.pnlLookupFilter.Controls.Add(this.cboLookupStatus);
            this.pnlLookupFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLookupFilter.Location = new System.Drawing.Point(0, 30);
            this.pnlLookupFilter.Name = "pnlLookupFilter";
            this.pnlLookupFilter.Size = new System.Drawing.Size(697, 46);
            this.pnlLookupFilter.TabIndex = 3;
            //
            // lblLookupSearch
            //
            this.lblLookupSearch.AutoSize = true;
            this.lblLookupSearch.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLookupSearch.Location = new System.Drawing.Point(8, 14);
            this.lblLookupSearch.Name = "lblLookupSearch";
            this.lblLookupSearch.Size = new System.Drawing.Size(118, 18);
            this.lblLookupSearch.TabIndex = 0;
            this.lblLookupSearch.Text = "Order # / Name";
            //
            // txtLookupSearch
            //
            this.txtLookupSearch.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLookupSearch.Location = new System.Drawing.Point(124, 10);
            this.txtLookupSearch.Name = "txtLookupSearch";
            this.txtLookupSearch.Size = new System.Drawing.Size(150, 27);
            this.txtLookupSearch.TabIndex = 1;
            this.txtLookupSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtLookupSearch_KeyDown);
            //
            // btnLookupSearch
            //
            this.btnLookupSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnLookupSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLookupSearch.FlatAppearance.BorderSize = 0;
            this.btnLookupSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLookupSearch.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLookupSearch.ForeColor = System.Drawing.Color.White;
            this.btnLookupSearch.Location = new System.Drawing.Point(282, 8);
            this.btnLookupSearch.Name = "btnLookupSearch";
            this.btnLookupSearch.Size = new System.Drawing.Size(85, 31);
            this.btnLookupSearch.TabIndex = 2;
            this.btnLookupSearch.Text = "Search";
            this.btnLookupSearch.UseVisualStyleBackColor = false;
            this.btnLookupSearch.Click += new System.EventHandler(this.btnLookupSearch_Click);
            //
            // lblLookupStatus
            //
            this.lblLookupStatus.AutoSize = true;
            this.lblLookupStatus.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLookupStatus.Location = new System.Drawing.Point(378, 14);
            this.lblLookupStatus.Name = "lblLookupStatus";
            this.lblLookupStatus.Size = new System.Drawing.Size(57, 18);
            this.lblLookupStatus.TabIndex = 3;
            this.lblLookupStatus.Text = "Status";
            //
            // cboLookupStatus
            //
            this.cboLookupStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLookupStatus.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboLookupStatus.FormattingEnabled = true;
            this.cboLookupStatus.Items.AddRange(new object[] {
            "All",
            "New",
            "Accepted",
            "Preparing",
            "Ready",
            "Served / Picked Up",
            "Cancelled"});
            this.cboLookupStatus.Location = new System.Drawing.Point(432, 10);
            this.cboLookupStatus.Name = "cboLookupStatus";
            this.cboLookupStatus.Size = new System.Drawing.Size(180, 28);
            this.cboLookupStatus.TabIndex = 4;
            this.cboLookupStatus.SelectionChangeCommitted += new System.EventHandler(this.cboLookupStatus_SelectionChangeCommitted);
            //
            // dgvKitchenHistory
            //
            this.dgvKitchenHistory.AllowUserToAddRows = false;
            this.dgvKitchenHistory.AllowUserToDeleteRows = false;
            this.dgvKitchenHistory.AllowUserToResizeRows = false;
            this.dgvKitchenHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKitchenHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvKitchenHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvKitchenHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvKitchenHistory.ColumnHeadersHeight = 36;
            this.dgvKitchenHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvKitchenHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colKitchenHistoryOrderNo,
            this.colKitchenHistoryType,
            this.colKitchenHistoryItems,
            this.colKitchenHistoryStatus,
            this.colKitchenHistoryReceived,
            this.colKitchenHistoryAccepted,
            this.colKitchenHistoryReady,
            this.colKitchenHistoryCompleted,
            this.colKitchenHistoryPrepTime});
            this.dgvKitchenHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKitchenHistory.EnableHeadersVisualStyles = false;
            this.dgvKitchenHistory.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvKitchenHistory.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvKitchenHistory.Location = new System.Drawing.Point(0, 76);
            this.dgvKitchenHistory.MultiSelect = false;
            this.dgvKitchenHistory.Name = "dgvKitchenHistory";
            this.dgvKitchenHistory.ReadOnly = true;
            this.dgvKitchenHistory.RowHeadersVisible = false;
            this.dgvKitchenHistory.RowHeadersWidth = 51;
            this.dgvKitchenHistory.RowTemplate.Height = 28;
            this.dgvKitchenHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKitchenHistory.Size = new System.Drawing.Size(697, 268);
            this.dgvKitchenHistory.TabIndex = 1;
            //
            // colKitchenHistoryOrderNo
            //
            this.colKitchenHistoryOrderNo.FillWeight = 55F;
            this.colKitchenHistoryOrderNo.HeaderText = "Order #";
            this.colKitchenHistoryOrderNo.MinimumWidth = 70;
            this.colKitchenHistoryOrderNo.Name = "colKitchenHistoryOrderNo";
            this.colKitchenHistoryOrderNo.ReadOnly = true;
            //
            // colKitchenHistoryType
            //
            this.colKitchenHistoryType.FillWeight = 65F;
            this.colKitchenHistoryType.HeaderText = "Type";
            this.colKitchenHistoryType.MinimumWidth = 55;
            this.colKitchenHistoryType.Name = "colKitchenHistoryType";
            this.colKitchenHistoryType.ReadOnly = true;
            //
            // colKitchenHistoryItems
            //
            this.colKitchenHistoryItems.FillWeight = 150F;
            this.colKitchenHistoryItems.HeaderText = "Items";
            this.colKitchenHistoryItems.MinimumWidth = 75;
            this.colKitchenHistoryItems.Name = "colKitchenHistoryItems";
            this.colKitchenHistoryItems.ReadOnly = true;
            //
            // colKitchenHistoryStatus
            //
            this.colKitchenHistoryStatus.FillWeight = 75F;
            this.colKitchenHistoryStatus.HeaderText = "Status";
            this.colKitchenHistoryStatus.MinimumWidth = 65;
            this.colKitchenHistoryStatus.Name = "colKitchenHistoryStatus";
            this.colKitchenHistoryStatus.ReadOnly = true;
            //
            // colKitchenHistoryReceived
            //
            this.colKitchenHistoryReceived.FillWeight = 70F;
            this.colKitchenHistoryReceived.HeaderText = "Received";
            this.colKitchenHistoryReceived.MinimumWidth = 75;
            this.colKitchenHistoryReceived.Name = "colKitchenHistoryReceived";
            this.colKitchenHistoryReceived.ReadOnly = true;
            //
            // colKitchenHistoryAccepted
            //
            this.colKitchenHistoryAccepted.FillWeight = 70F;
            this.colKitchenHistoryAccepted.HeaderText = "Accepted";
            this.colKitchenHistoryAccepted.MinimumWidth = 75;
            this.colKitchenHistoryAccepted.Name = "colKitchenHistoryAccepted";
            this.colKitchenHistoryAccepted.ReadOnly = true;
            //
            // colKitchenHistoryReady
            //
            this.colKitchenHistoryReady.FillWeight = 70F;
            this.colKitchenHistoryReady.HeaderText = "Ready";
            this.colKitchenHistoryReady.MinimumWidth = 60;
            this.colKitchenHistoryReady.Name = "colKitchenHistoryReady";
            this.colKitchenHistoryReady.ReadOnly = true;
            //
            // colKitchenHistoryCompleted
            //
            this.colKitchenHistoryCompleted.FillWeight = 70F;
            this.colKitchenHistoryCompleted.HeaderText = "Completed";
            this.colKitchenHistoryCompleted.MinimumWidth = 85;
            this.colKitchenHistoryCompleted.Name = "colKitchenHistoryCompleted";
            this.colKitchenHistoryCompleted.ReadOnly = true;
            //
            // colKitchenHistoryPrepTime
            //
            this.colKitchenHistoryPrepTime.FillWeight = 60F;
            this.colKitchenHistoryPrepTime.HeaderText = "Prep Time";
            this.colKitchenHistoryPrepTime.MinimumWidth = 70;
            this.colKitchenHistoryPrepTime.Name = "colKitchenHistoryPrepTime";
            this.colKitchenHistoryPrepTime.ReadOnly = true;
            //
            // pnlHistoryFilter
            //
            this.pnlHistoryFilter.Controls.Add(this.lblHistoryDate);
            this.pnlHistoryFilter.Controls.Add(this.dtpHistoryDate);
            this.pnlHistoryFilter.Controls.Add(this.lblHistoryStatus);
            this.pnlHistoryFilter.Controls.Add(this.cboHistoryStatus);
            this.pnlHistoryFilter.Controls.Add(this.btnRefreshHistory);
            this.pnlHistoryFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHistoryFilter.Location = new System.Drawing.Point(0, 30);
            this.pnlHistoryFilter.Name = "pnlHistoryFilter";
            this.pnlHistoryFilter.Size = new System.Drawing.Size(697, 46);
            this.pnlHistoryFilter.TabIndex = 2;
            //
            // lblHistoryDate
            //
            this.lblHistoryDate.AutoSize = true;
            this.lblHistoryDate.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoryDate.Location = new System.Drawing.Point(8, 14);
            this.lblHistoryDate.Name = "lblHistoryDate";
            this.lblHistoryDate.Size = new System.Drawing.Size(40, 18);
            this.lblHistoryDate.TabIndex = 0;
            this.lblHistoryDate.Text = "Date";
            //
            // dtpHistoryDate
            //
            this.dtpHistoryDate.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpHistoryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHistoryDate.Location = new System.Drawing.Point(55, 10);
            this.dtpHistoryDate.Name = "dtpHistoryDate";
            this.dtpHistoryDate.Size = new System.Drawing.Size(150, 27);
            this.dtpHistoryDate.TabIndex = 1;
            this.dtpHistoryDate.CloseUp += new System.EventHandler(this.HistoryFilter_Changed);
            //
            // lblHistoryStatus
            //
            this.lblHistoryStatus.AutoSize = true;
            this.lblHistoryStatus.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoryStatus.Location = new System.Drawing.Point(225, 14);
            this.lblHistoryStatus.Name = "lblHistoryStatus";
            this.lblHistoryStatus.Size = new System.Drawing.Size(57, 18);
            this.lblHistoryStatus.TabIndex = 2;
            this.lblHistoryStatus.Text = "Status";
            //
            // cboHistoryStatus
            //
            this.cboHistoryStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHistoryStatus.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboHistoryStatus.FormattingEnabled = true;
            this.cboHistoryStatus.Items.AddRange(new object[] {
            "All",
            "Served / Picked Up",
            "Cancelled"});
            this.cboHistoryStatus.Location = new System.Drawing.Point(285, 10);
            this.cboHistoryStatus.Name = "cboHistoryStatus";
            this.cboHistoryStatus.Size = new System.Drawing.Size(180, 28);
            this.cboHistoryStatus.TabIndex = 3;
            this.cboHistoryStatus.SelectionChangeCommitted += new System.EventHandler(this.HistoryFilter_Changed);
            //
            // btnRefreshHistory
            //
            this.btnRefreshHistory.BackColor = System.Drawing.Color.White;
            this.btnRefreshHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshHistory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnRefreshHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshHistory.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnRefreshHistory.Location = new System.Drawing.Point(480, 8);
            this.btnRefreshHistory.Name = "btnRefreshHistory";
            this.btnRefreshHistory.Size = new System.Drawing.Size(100, 31);
            this.btnRefreshHistory.TabIndex = 4;
            this.btnRefreshHistory.Text = "Refresh";
            this.btnRefreshHistory.UseVisualStyleBackColor = false;
            this.btnRefreshHistory.Click += new System.EventHandler(this.HistoryFilter_Changed);
            //
            // pnlKitchenHeader
            //
            this.pnlKitchenHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pnlKitchenHeader.Controls.Add(this.lblKitchenTitle);
            this.pnlKitchenHeader.Controls.Add(this.lblKitchenSubtitle);
            this.pnlKitchenHeader.Controls.Add(this.lblLateLegend);
            this.pnlKitchenHeader.Controls.Add(this.btnKitchenSignOut);
            this.pnlKitchenHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKitchenHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlKitchenHeader.Name = "pnlKitchenHeader";
            this.pnlKitchenHeader.Size = new System.Drawing.Size(1400, 70);
            this.pnlKitchenHeader.TabIndex = 1;
            //
            // lblKitchenTitle
            //
            this.lblKitchenTitle.AutoSize = true;
            this.lblKitchenTitle.Font = new System.Drawing.Font("Georgia", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKitchenTitle.ForeColor = System.Drawing.Color.White;
            this.lblKitchenTitle.Location = new System.Drawing.Point(20, 10);
            this.lblKitchenTitle.Name = "lblKitchenTitle";
            this.lblKitchenTitle.Size = new System.Drawing.Size(280, 32);
            this.lblKitchenTitle.TabIndex = 0;
            this.lblKitchenTitle.Text = "Kitchen && Service";
            //
            // lblKitchenSubtitle
            //
            this.lblKitchenSubtitle.AutoSize = true;
            this.lblKitchenSubtitle.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKitchenSubtitle.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblKitchenSubtitle.Location = new System.Drawing.Point(22, 42);
            this.lblKitchenSubtitle.Name = "lblKitchenSubtitle";
            this.lblKitchenSubtitle.Size = new System.Drawing.Size(203, 18);
            this.lblKitchenSubtitle.TabIndex = 1;
            this.lblKitchenSubtitle.Text = "OrderNamo Kitchen Staff";
            //
            // lblLateLegend
            //
            this.lblLateLegend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLateLegend.AutoSize = true;
            this.lblLateLegend.Font = new System.Drawing.Font("Georgia", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLateLegend.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblLateLegend.Location = new System.Drawing.Point(840, 27);
            this.lblLateLegend.Name = "lblLateLegend";
            this.lblLateLegend.Size = new System.Drawing.Size(394, 16);
            this.lblLateLegend.TabIndex = 2;
            this.lblLateLegend.Text = "Orders past the target time are highlighted in red.";
            //
            // btnKitchenSignOut
            //
            this.btnKitchenSignOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKitchenSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKitchenSignOut.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnKitchenSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKitchenSignOut.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKitchenSignOut.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnKitchenSignOut.Location = new System.Drawing.Point(1258, 18);
            this.btnKitchenSignOut.Name = "btnKitchenSignOut";
            this.btnKitchenSignOut.Size = new System.Drawing.Size(120, 36);
            this.btnKitchenSignOut.TabIndex = 3;
            this.btnKitchenSignOut.Text = "Sign Out";
            this.btnKitchenSignOut.UseVisualStyleBackColor = true;
            this.btnKitchenSignOut.Click += new System.EventHandler(this.btnKitchenSignOut_Click);
            //
            // KitchenDash
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(1400, 820);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlKitchenHeader);
            this.Name = "KitchenDash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OrderNamo - Kitchen";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitLeft.Panel1.ResumeLayout(false);
            this.splitLeft.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitLeft)).EndInit();
            this.splitLeft.ResumeLayout(false);
            this.splitRight.Panel1.ResumeLayout(false);
            this.splitRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
            this.splitRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitchenQueue)).EndInit();
            this.pnlTicketActions.ResumeLayout(false);
            this.pnlTicketActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReadyOrders)).EndInit();
            this.pnlReadyActions.ResumeLayout(false);
            this.pnlReadyActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderLookup)).EndInit();
            this.pnlTableAssignment.ResumeLayout(false);
            this.pnlTableAssignment.PerformLayout();
            this.pnlLookupFilter.ResumeLayout(false);
            this.pnlLookupFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitchenHistory)).EndInit();
            this.pnlHistoryFilter.ResumeLayout(false);
            this.pnlHistoryFilter.PerformLayout();
            this.pnlKitchenHeader.ResumeLayout(false);
            this.pnlKitchenHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.SplitContainer splitLeft;
        private System.Windows.Forms.SplitContainer splitRight;
        private System.Windows.Forms.Label lblQueueSection;
        private System.Windows.Forms.Label lblReadySection;
        private System.Windows.Forms.Label lblLookupSection;
        private System.Windows.Forms.Label lblHistorySection;
        private System.Windows.Forms.DataGridView dgvKitchenQueue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenQueueOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenQueueType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenQueueElapsed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenQueueItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenQueueQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenQueueInstructions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenQueueStatus;
        private System.Windows.Forms.Panel pnlTicketActions;
        private System.Windows.Forms.Label lblSelectedTicket;
        private System.Windows.Forms.Label lblTicketType;
        private System.Windows.Forms.Label lblTicketElapsed;
        private System.Windows.Forms.Label lblTicketItemsCaption;
        private System.Windows.Forms.ListBox lstTicketItems;
        private System.Windows.Forms.Label lblTicketInstructionsCaption;
        private System.Windows.Forms.TextBox txtTicketInstructions;
        private System.Windows.Forms.Button btnAcceptOrder;
        private System.Windows.Forms.Button btnStartPreparing;
        private System.Windows.Forms.Button btnMarkReady;
        private System.Windows.Forms.DataGridView dgvReadyOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReadyOrdersOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReadyOrdersType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReadyOrdersTableName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReadyOrdersItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReadyOrdersReadySince;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReadyOrdersWaiting;
        private System.Windows.Forms.Panel pnlReadyActions;
        private System.Windows.Forms.Label lblReadyOrderNo;
        private System.Windows.Forms.Label lblReadyCustomer;
        private System.Windows.Forms.Label lblReadyItemsCaption;
        private System.Windows.Forms.ListBox lstReadyItems;
        private System.Windows.Forms.Button btnMarkServed;
        private System.Windows.Forms.Button btnMarkPickedUp;
        private System.Windows.Forms.Label lblServedHint;
        private System.Windows.Forms.DataGridView dgvOrderLookup;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderLookupOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderLookupType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderLookupTable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderLookupCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderLookupStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderLookupReceived;
        private System.Windows.Forms.Panel pnlTableAssignment;
        private System.Windows.Forms.Label lblTableAssignTitle;
        private System.Windows.Forms.Label lblAssignOrderNo;
        private System.Windows.Forms.Label lblAssignTable;
        private System.Windows.Forms.ComboBox cboAssignTable;
        private System.Windows.Forms.Button btnAssignTable;
        private System.Windows.Forms.Panel pnlLookupFilter;
        private System.Windows.Forms.Label lblLookupSearch;
        private System.Windows.Forms.TextBox txtLookupSearch;
        private System.Windows.Forms.Button btnLookupSearch;
        private System.Windows.Forms.Label lblLookupStatus;
        private System.Windows.Forms.ComboBox cboLookupStatus;
        private System.Windows.Forms.DataGridView dgvKitchenHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenHistoryOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenHistoryType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenHistoryItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenHistoryStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenHistoryReceived;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenHistoryAccepted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenHistoryReady;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenHistoryCompleted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKitchenHistoryPrepTime;
        private System.Windows.Forms.Panel pnlHistoryFilter;
        private System.Windows.Forms.Label lblHistoryDate;
        private System.Windows.Forms.DateTimePicker dtpHistoryDate;
        private System.Windows.Forms.Label lblHistoryStatus;
        private System.Windows.Forms.ComboBox cboHistoryStatus;
        private System.Windows.Forms.Button btnRefreshHistory;
        private System.Windows.Forms.Panel pnlKitchenHeader;
        private System.Windows.Forms.Label lblKitchenTitle;
        private System.Windows.Forms.Label lblKitchenSubtitle;
        private System.Windows.Forms.Label lblLateLegend;
        private System.Windows.Forms.Button btnKitchenSignOut;
    }
}
