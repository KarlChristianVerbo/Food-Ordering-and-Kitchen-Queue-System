using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class AdminDash : Form
    {
        public AdminDash()
        {
            InitializeComponent();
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
            if (MessageBox.Show("Are you sure you want to sign out?", "Sign Out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }

        private void ShowPage(UserControl page)
        {
            while (pnlContent.Controls.Count > 0)
            {
                pnlContent.Controls[0].Dispose();
            }

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }
    }
}
