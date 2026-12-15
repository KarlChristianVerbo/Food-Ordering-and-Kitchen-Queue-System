using System;
using System.Drawing;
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
        private Button[] navButtons = new Button[0];

        private static readonly Color ActiveNavBackColor = Color.FromArgb(0, 128, 0);
        private static readonly Color NavHoverBackColor = Color.FromArgb(0, 96, 0);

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

        /// <summary>The sidebar buttons that switch pages. The one for the page shown is highlighted.</summary>
        protected void SetNavButtons(params Button[] buttons)
        {
            navButtons = buttons ?? new Button[0];
        }

        /// <summary>Shows the page and highlights its sidebar button.</summary>
        protected void ShowPage(PageBase page, Button navButton)
        {
            if (ShowPage(page))
            {
                SetActiveNav(navButton);
            }
        }

        private void SetActiveNav(Button active)
        {
            foreach (Button button in navButtons)
            {
                bool isActive = button == active;
                Color backColor = isActive ? ActiveNavBackColor : button.Parent.BackColor;
                button.BackColor = backColor;
                button.ForeColor = isActive ? Color.White : Color.Gainsboro;
                button.FlatAppearance.MouseOverBackColor = isActive ? ActiveNavBackColor : NavHoverBackColor;
                button.FlatAppearance.MouseDownBackColor = isActive ? ActiveNavBackColor : NavHoverBackColor;
                // A flat button that has focus draws a border; make it invisible so
                // only the highlighted page button stands out.
                button.FlatAppearance.BorderColor = backColor;
            }
        }

        /// <summary>Shows the page. Returns false if the current page did not allow leaving.</summary>
        protected bool ShowPage(PageBase page)
        {
            if (currentPage != null && !currentPage.CanLeave())
            {
                page.Dispose();
                return false;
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
            return true;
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
