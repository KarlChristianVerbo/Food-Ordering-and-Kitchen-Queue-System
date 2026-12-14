using System;
using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IKitchenQueueManager
    {
        List<KitchenTicket> GetQueue();
        List<KitchenTicket> GetReadyOrders();
        List<KitchenTicket> GetHistory(DateTime date, OrderStatus? status);
        void AcceptOrder(User user, int orderId);
        void StartPreparing(User user, int orderId);
        void MarkReady(User user, int orderId);
    }
}
