using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    /// <summary>Reads and writes orders. It holds no business rules.</summary>
    public interface IOrderRepository
    {
        Order Find(IDbSession session, int orderId, bool lockForUpdate);
        List<Order> Search(IDbSession session, OrderFilter filter);
        void Insert(IDbSession session, User user, Order order);
        void Update(IDbSession session, User user, Order order);
    }
}
