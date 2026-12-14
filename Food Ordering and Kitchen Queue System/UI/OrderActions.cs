using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.Services;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>Actions that work the same on more than one screen.</summary>
    public static class OrderActions
    {
        /// <summary>Returns true when the order was cancelled.</summary>
        public static bool Cancel(IWin32Window owner, AppServices services, User user, Order order)
        {
            string reason = "Cancelled by the cashier";
            if (services.Settings.GetSettings().ConfirmBeforeCancel)
            {
                reason = FrmPrompt.AskText(owner, "Cancel Order " + order.OrderNumber, "Why is this order being cancelled?");
                if (reason == null)
                {
                    return false;
                }
            }

            services.Orders.CancelOrder(user, order.OrderId, reason);
            Ui.ShowInfo(owner, "Order " + order.OrderNumber + " was cancelled.");
            return true;
        }

        /// <summary>Marks a ready order as served or picked up. Returns true when it was done.</summary>
        public static bool Complete(IWin32Window owner, AppServices services, User user, Order order)
        {
            if (!order.IsPaid && !Ui.Confirm(owner, "Order " + order.OrderNumber + " is not paid yet. Continue?", "Unpaid order"))
            {
                return false;
            }
            services.Orders.CompleteOrder(user, order.OrderId);
            return true;
        }
    }
}
