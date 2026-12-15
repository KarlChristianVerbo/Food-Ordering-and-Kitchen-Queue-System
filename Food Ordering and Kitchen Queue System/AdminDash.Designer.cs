namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class AdminDash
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
            this.adashboardUC1 = new Food_Ordering_and_Kitchen_Queue_System.AdashboardUC();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.btnDashboard = new Food_Ordering_and_Kitchen_Queue_System.UI.NavButton();
            this.btnMenu = new Food_Ordering_and_Kitchen_Queue_System.UI.NavButton();
            this.btnServiceSettings = new Food_Ordering_and_Kitchen_Queue_System.UI.NavButton();
            this.btnReports = new Food_Ordering_and_Kitchen_Queue_System.UI.NavButton();
            this.btnUsers = new Food_Ordering_and_Kitchen_Queue_System.UI.NavButton();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
            this.pnlContent.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FloralWhite;
            this.pnlContent.Controls.Add(this.adashboardUC1);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(180, 0);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(753, 531);
            this.pnlContent.TabIndex = 0;
            // 
            // adashboardUC1
            // 
            this.adashboardUC1.BackColor = System.Drawing.Color.FloralWhite;
            this.adashboardUC1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adashboardUC1.Location = new System.Drawing.Point(0, 0);
            this.adashboardUC1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.adashboardUC1.Name = "adashboardUC1";
            this.adashboardUC1.Size = new System.Drawing.Size(753, 531);
            this.adashboardUC1.TabIndex = 0;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnMenu);
            this.pnlSidebar.Controls.Add(this.btnServiceSettings);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnUsers);
            this.pnlSidebar.Controls.Add(this.btnSignOut);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(180, 531);
            this.pnlSidebar.TabIndex = 1;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Georgia", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblRole.Location = new System.Drawing.Point(15, 20);
            this.lblRole.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(68, 23);
            this.lblRole.TabIndex = 0;
            this.lblRole.Text = "Admin";
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblAppName.Location = new System.Drawing.Point(16, 45);
            this.lblAppName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(119, 15);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "OrderNamo Admin";
            // 
            // btnDashboard
            // 
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnDashboard.Location = new System.Drawing.Point(0, 89);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(180, 41);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "Dashboard (F1)";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTipMain.SetToolTip(this.btnDashboard, "F1");
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenu.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnMenu.Location = new System.Drawing.Point(0, 130);
            this.btnMenu.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnMenu.Size = new System.Drawing.Size(180, 41);
            this.btnMenu.TabIndex = 3;
            this.btnMenu.Text = "Menu (F2)";
            this.btnMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTipMain.SetToolTip(this.btnMenu, "F2");
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnServiceSettings
            // 
            this.btnServiceSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnServiceSettings.FlatAppearance.BorderSize = 0;
            this.btnServiceSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.btnServiceSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServiceSettings.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServiceSettings.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnServiceSettings.Location = new System.Drawing.Point(0, 171);
            this.btnServiceSettings.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnServiceSettings.Name = "btnServiceSettings";
            this.btnServiceSettings.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnServiceSettings.Size = new System.Drawing.Size(180, 41);
            this.btnServiceSettings.TabIndex = 4;
            this.btnServiceSettings.Text = "Service Settings (F3)";
            this.btnServiceSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTipMain.SetToolTip(this.btnServiceSettings, "F3");
            this.btnServiceSettings.UseVisualStyleBackColor = true;
            this.btnServiceSettings.Click += new System.EventHandler(this.btnServiceSettings_Click);
            // 
            // btnReports
            // 
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnReports.Location = new System.Drawing.Point(0, 212);
            this.btnReports.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(180, 41);
            this.btnReports.TabIndex = 5;
            this.btnReports.Text = "Reports (F4)";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTipMain.SetToolTip(this.btnReports, "F4");
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(0)))));
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsers.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnUsers.Location = new System.Drawing.Point(0, 253);
            this.btnUsers.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnUsers.Size = new System.Drawing.Size(180, 41);
            this.btnUsers.TabIndex = 6;
            this.btnUsers.Text = "Manage Users (F5)";
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTipMain.SetToolTip(this.btnUsers, "F5");
            this.btnUsers.UseVisualStyleBackColor = true;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnSignOut
            // 
            this.btnSignOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnSignOut.Location = new System.Drawing.Point(38, 471);
            this.btnSignOut.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(103, 29);
            this.btnSignOut.TabIndex = 8;
            this.btnSignOut.Text = "Sign Out";
            this.btnSignOut.UseVisualStyleBackColor = true;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // AdminDash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(933, 531);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AdminDash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OrderNamo - Admin";
            this.pnlContent.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private Food_Ordering_and_Kitchen_Queue_System.AdashboardUC adashboardUC1;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblAppName;
        private Food_Ordering_and_Kitchen_Queue_System.UI.NavButton btnDashboard;
        private Food_Ordering_and_Kitchen_Queue_System.UI.NavButton btnUsers;
        private Food_Ordering_and_Kitchen_Queue_System.UI.NavButton btnMenu;
        private Food_Ordering_and_Kitchen_Queue_System.UI.NavButton btnServiceSettings;
        private Food_Ordering_and_Kitchen_Queue_System.UI.NavButton btnReports;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.ToolTip toolTipMain;
    }
}
