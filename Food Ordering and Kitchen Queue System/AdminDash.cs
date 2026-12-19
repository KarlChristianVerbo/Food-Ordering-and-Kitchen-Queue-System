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
            SetNavButtons(btnDashboard, btnMenu, btnServiceSettings, btnReports, btnUsers);
        }

        protected override Panel PageHost => pnlContent;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ShowPage(new AdashboardUC(), btnDashboard);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(new AdashboardUC(), btnDashboard);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            ShowPage(new AdminUsersUC(), btnUsers);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            ShowPage(new AdminMenuUC(), btnMenu);
        }

        private void btnServiceSettings_Click(object sender, EventArgs e)
        {
            ShowPage(new AdminSettingsUC(), btnServiceSettings);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ShowPage(new AdminReportsUC(), btnReports);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            SignOut();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F1: btnDashboard.Press(); return true;
                case Keys.F2: btnMenu.Press(); return true;
                case Keys.F3: btnServiceSettings.Press(); return true;
                case Keys.F4: btnReports.Press(); return true;
                case Keys.F5: btnUsers.Press(); return true;
                default: return base.ProcessCmdKey(ref msg, keyData);
            }
        }
    }
}
