using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IOrderManager
    {
        Order StartOrder();
        /// <summary>Stops when the order is not complete (no items, table or pickup name).</summary>
        void Validate(Order order);
        void CreateOrder(User user, Order order);
        void UpdateOrder(User user, Order order);
        void CancelOrder(User user, int orderId, string reason);
        void CompleteOrder(User user, int orderId);
        void AssignTable(User user, int orderId, int tableId);

        Order GetOrder(int orderId);
        Order FindByNumber(string orderNumber);
        List<Order> GetOrders(OrderFilter filter);
        List<OrderStatusHistory> GetStatusHistory(int orderId);
        List<Table> GetTables();
    }
}
