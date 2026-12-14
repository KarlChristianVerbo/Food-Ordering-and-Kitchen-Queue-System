using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>
    /// Base class of the pages inside a dashboard. A page overrides only what it needs.
    /// </summary>
    public class PageBase : UserControl
    {
        protected AppServices Services { get; private set; }
        protected User CurrentUser { get; private set; }

        public void Initialize(AppServices services, User currentUser)
        {
            Services = services;
            CurrentUser = currentUser;
            VisualStyle.GrayDisabledButtons(this);

            Control welcome = Controls["lblWelcome"];
            if (welcome != null)
            {
                welcome.Text = "Welcome, " + currentUser.FullName;
            }
        }

        /// <summary>Loads the data when the page is opened.</summary>
        public virtual void LoadPage()
        {
        }

        /// <summary>Called every few seconds, so the page shows what other stations changed.</summary>
        public virtual void AutoRefresh()
        {
        }

        /// <summary>Returns true when the page used the shortcut.</summary>
        public virtual bool HandleShortcut(Keys keys)
        {
            return false;
        }

        /// <summary>Returns false to stay on the page, for example when an order is not saved yet.</summary>
        public virtual bool CanLeave()
        {
            return true;
        }

        protected bool Run(System.Action action)
        {
            return Ui.Run(FindForm(), action);
        }
    }
}
