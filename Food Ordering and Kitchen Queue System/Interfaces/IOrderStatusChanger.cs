using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    /// <summary>
    /// The single way to change the status of an order. The cashier, the kitchen and the
    /// payment screens all go through it, so they always agree on the status and the time
    /// of every change is recorded.
    /// </summary>
    public interface IOrderStatusChanger
    {
        void RecordNew(IDbSession session, User user, Order order);

        /// <summary>The order must be read with a lock inside the same transaction.</summary>
        void Change(IDbSession session, User user, Order order, OrderStatus newStatus, string remarks);
    }
}
