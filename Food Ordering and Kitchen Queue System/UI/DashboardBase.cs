using System;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>Base class of the Admin, Cashier and Kitchen windows.</summary>
    public class DashboardBase : Form
    {
        private const int RefreshMilliseconds = 5000;

        private readonly Timer refreshTimer = new Timer { Interval = RefreshMilliseconds };
        private string normalTitle;
        private PageBase currentPage;

        /// <summary>Needed by the Visual Studio designer.</summary>
        public DashboardBase()
        {
        }

        public DashboardBase(AppServices services, User currentUser)
        {
            Services = services;
            CurrentUser = currentUser;
            refreshTimer.Tick += RefreshTimer_Tick;
        }

        protected AppServices Services { get; }
        protected User CurrentUser { get; }

        /// <summary>The panel where the pages are shown.</summary>
        protected virtual Panel PageHost => null;

        protected virtual void AutoRefresh()
        {
            currentPage?.AutoRefresh();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            normalTitle = Text;
            refreshTimer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && currentPage != null && !currentPage.CanLeave())
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                refreshTimer.Dispose();
            }
            base.Dispose(disposing);
        }

        protected void ShowPage(PageBase page)
        {
            if (currentPage != null && !currentPage.CanLeave())
            {
                page.Dispose();
                return;
            }

            while (PageHost.Controls.Count > 0)
            {
                PageHost.Controls[0].Dispose();
            }

            currentPage = page;
            page.Initialize(Services, CurrentUser);
            page.Dock = DockStyle.Fill;
            PageHost.Controls.Add(page);
            Ui.Run(this, page.LoadPage);
        }

        protected void SignOut()
        {
            if (Ui.Confirm(this, "Are you sure you want to sign out?", "Sign Out"))
            {
                Close();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            return (currentPage != null && currentPage.HandleShortcut(keyData)) || base.ProcessCmdKey(ref msg, keyData);
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                AutoRefresh();
                Text = normalTitle;
            }
            catch (Exception)
            {
                // Do not show a message every few seconds. The next tick tries again.
                Text = normalTitle + " (database not available, trying again...)";
            }
        }
    }
}
