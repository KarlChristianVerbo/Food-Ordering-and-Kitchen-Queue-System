namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class KitchenHistoryUC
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
            this.lblHistorySection = new System.Windows.Forms.Label();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitchenHistory)).BeginInit();
            this.pnlHistoryFilter.SuspendLayout();
            this.SuspendLayout();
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
            // dgvKitchenHistory
            //
            this.dgvKitchenHistory.AllowUserToAddRows = false;
            this.dgvKitchenHistory.AllowUserToDeleteRows = false;
            this.dgvKitchenHistory.AllowUserToResizeRows = false;
            this.dgvKitchenHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKitchenHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvKitchenHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvKitchenHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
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
            // KitchenHistoryUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.Controls.Add(this.dgvKitchenHistory);
            this.Controls.Add(this.pnlHistoryFilter);
            this.Controls.Add(this.lblHistorySection);
            this.Name = "KitchenHistoryUC";
            this.Size = new System.Drawing.Size(1000, 600);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitchenHistory)).EndInit();
            this.pnlHistoryFilter.ResumeLayout(false);
            this.pnlHistoryFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblHistorySection;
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
    }
}
