namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class CashierDash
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
            this.components = new System.ComponentModel.Container();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.cashierOrderUC1 = new Food_Ordering_and_Kitchen_Queue_System.CashierOrderUC();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.btnNewOrder = new Food_Ordering_and_Kitchen_Queue_System.UI.NavButton();
            this.btnOrders = new Food_Ordering_and_Kitchen_Queue_System.UI.NavButton();
            this.btnPayments = new Food_Ordering_and_Kitchen_Queue_System.UI.NavButton();
            this.lblShortcutHint = new System.Windows.Forms.Label();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
            this.pnlContent.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FloralWhite;
            this.pnlContent.Controls.Add(this.cashierOrderUC1);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(177, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1005, 653);
            this.pnlContent.TabIndex = 0;
            // 
            // cashierOrderUC1
            // 
            this.cashierOrderUC1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cashierOrderUC1.Location = new System.Drawing.Point(0, 0);
            this.cashierOrderUC1.Name = "cashierOrderUC1";
            this.cashierOrderUC1.Size = new System.Drawing.Size(1005, 653);
            this.cashierOrderUC1.TabIndex = 0;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Controls.Add(this.btnNewOrder);
            this.pnlSidebar.Controls.Add(this.btnOrders);
            this.pnlSidebar.Controls.Add(this.btnPayments);
            this.pnlSidebar.Controls.Add(this.lblShortcutHint);
            this.pnlSidebar.Controls.Add(this.btnSignOut);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(177, 653);
            this.pnlSidebar.TabIndex = 1;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblRole.Location = new System.Drawing.Point(20, 25);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(98, 28);
            this.lblRole.TabIndex = 0;
            this.lblRole.Text = "Cashier";
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblAppName.Location = new System.Drawing.Point(22, 55);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(117, 18);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "OrderNamo POS";
            // 
            // btnNewOrder
            // 
            this.btnNewOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewOrder.FlatAppearance.BorderSize = 0;
            this.btnNewOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.btnNewOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewOrder.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewOrder.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnNewOrder.Location = new System.Drawing.Point(0, 110);
            this.btnNewOrder.Name = "btnNewOrder";
            this.btnNewOrder.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNewOrder.Size = new System.Drawing.Size(177, 50);
            this.btnNewOrder.TabIndex = 2;
            this.btnNewOrder.Text = "New Order (F1)";
            this.btnNewOrder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNewOrder.UseVisualStyleBackColor = true;
            this.toolTipMain.SetToolTip(this.btnNewOrder, "F1");
            this.btnNewOrder.Click += new System.EventHandler(this.btnNewOrder_Click);
            // 
            // btnOrders
            // 
            this.btnOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOrders.FlatAppearance.BorderSize = 0;
            this.btnOrders.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.btnOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrders.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrders.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnOrders.Location = new System.Drawing.Point(0, 160);
            this.btnOrders.Name = "btnOrders";
            this.btnOrders.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnOrders.Size = new System.Drawing.Size(177, 50);
            this.btnOrders.TabIndex = 3;
            this.btnOrders.Text = "Orders (F2)";
            this.btnOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOrders.UseVisualStyleBackColor = true;
            this.toolTipMain.SetToolTip(this.btnOrders, "F2");
            this.btnOrders.Click += new System.EventHandler(this.btnOrders_Click);
            // 
            // btnPayments
            // 
            this.btnPayments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPayments.FlatAppearance.BorderSize = 0;
            this.btnPayments.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayments.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayments.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnPayments.Location = new System.Drawing.Point(0, 210);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnPayments.Size = new System.Drawing.Size(177, 60);
            this.btnPayments.TabIndex = 4;
            this.btnPayments.Text = "Payments &&\r\nReceipts (F3)";
            this.btnPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPayments.UseVisualStyleBackColor = true;
            this.toolTipMain.SetToolTip(this.btnPayments, "F3");
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // lblShortcutHint
            // 
            this.lblShortcutHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblShortcutHint.AutoSize = true;
            this.lblShortcutHint.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShortcutHint.ForeColor = System.Drawing.Color.Silver;
            this.lblShortcutHint.Location = new System.Drawing.Point(20, 545);
            this.lblShortcutHint.Name = "lblShortcutHint";
            this.lblShortcutHint.Size = new System.Drawing.Size(139, 16);
            this.lblShortcutHint.TabIndex = 5;
            this.lblShortcutHint.Text = "Shortcuts: F1 - F3";
            // 
            // btnSignOut
            // 
            this.btnSignOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnSignOut.Location = new System.Drawing.Point(20, 580);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(137, 36);
            this.btnSignOut.TabIndex = 6;
            this.btnSignOut.Text = "Sign Out";
            this.btnSignOut.UseVisualStyleBackColor = true;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // CashierDash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 653);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "CashierDash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OrderNamo - Cashier";
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private Food_Ordering_and_Kitchen_Queue_System.CashierOrderUC cashierOrderUC1;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblAppName;
        private Food_Ordering_and_Kitchen_Queue_System.UI.NavButton btnNewOrder;
        private Food_Ordering_and_Kitchen_Queue_System.UI.NavButton btnOrders;
        private Food_Ordering_and_Kitchen_Queue_System.UI.NavButton btnPayments;
        private System.Windows.Forms.Label lblShortcutHint;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.ToolTip toolTipMain;
    }
}
