using System;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>
    /// Sidebar button that never takes keyboard focus, so Windows does not draw a
    /// focus border on it. The current page is shown by DashboardBase's highlight instead.
    /// </summary>
    public class NavButton : Button
    {
        public NavButton()
        {
            SetStyle(ControlStyles.Selectable, false);
        }

        public override void NotifyDefault(bool value)
        {
            base.NotifyDefault(false);
        }

        /// <summary>
        /// Clicks the button from code. Use this instead of PerformClick, which does
        /// nothing on a button that cannot take focus.
        /// </summary>
        public void Press()
        {
            if (Enabled && Visible)
            {
                OnClick(EventArgs.Empty);
            }
        }
    }
}
