using System;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;
using Food_Ordering_and_Kitchen_Queue_System.UI;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class AdminDash : DashboardBase
    {
        public AdminDash(AppServices services, User currentUser) : base(services, currentUser)
        {
            InitializeComponent();
            MinimumSize = Size;
        }

        protected override Panel PageHost => pnlContent;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ShowPage(new AdashboardUC());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(new AdashboardUC());
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            ShowPage(new AdminUsersUC());
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            ShowPage(new AdminMenuUC());
        }

        private void btnServiceSettings_Click(object sender, EventArgs e)
        {
            ShowPage(new AdminSettingsUC());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ShowPage(new AdminReportsUC());
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            SignOut();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F1: btnDashboard.PerformClick(); return true;
                case Keys.F2: btnMenu.PerformClick(); return true;
                case Keys.F3: btnServiceSettings.PerformClick(); return true;
                case Keys.F4: btnReports.PerformClick(); return true;
                case Keys.F5: btnUsers.PerformClick(); return true;
                default: return base.ProcessCmdKey(ref msg, keyData);
            }
        }
    }
}
