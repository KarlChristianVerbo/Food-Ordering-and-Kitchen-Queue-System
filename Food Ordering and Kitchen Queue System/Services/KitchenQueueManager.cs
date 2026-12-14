using System;
using System.Collections.Generic;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    public class KitchenQueueManager : IKitchenQueueManager
    {
        private readonly IDatabase database;
        private readonly IOrderRepository orders;
        private readonly IOrderStatusChanger statusChanger;

        public KitchenQueueManager(IDatabase database, IOrderRepository orders, IOrderStatusChanger statusChanger)
        {
            this.database = database;
            this.orders = orders;
            this.statusChanger = statusChanger;
        }

        /// <summary>Orders the kitchen still has to finish, in the order they were received.</summary>
        public List<KitchenTicket> GetQueue()
        {
            return CreateTickets(orders.Search(database, new OrderFilter { ActiveOnly = true })
                .Where(order => order.Status != OrderStatus.Ready));
        }

        public List<KitchenTicket> GetReadyOrders()
        {
            return CreateTickets(orders.Search(database, new OrderFilter { Status = OrderStatus.Ready }))
                .OrderBy(ticket => ticket.ReadyAt)
                .ToList();
        }

        /// <summary>Finished orders of one day, including the cancelled ones. Newest first.</summary>
        public List<KitchenTicket> GetHistory(DateTime date, OrderStatus? status)
        {
            return CreateTickets(orders.Search(database, new OrderFilter { Date = date, Status = status })
                .Where(order => !OrderWorkflow.IsActive(order.Status))
                .OrderByDescending(order => order.OrderId));
        }

        public void AcceptOrder(User user, int orderId)
        {
            ChangeStatus(user, orderId, OrderStatus.Accepted);
        }

        public void StartPreparing(User user, int orderId)
        {
            ChangeStatus(user, orderId, OrderStatus.Preparing);
        }

        public void MarkReady(User user, int orderId)
        {
            ChangeStatus(user, orderId, OrderStatus.Ready);
        }

        private void ChangeStatus(User user, int orderId, OrderStatus newStatus)
        {
            user.Demand(Permission.UpdatePreparation);
            database.InTransaction(session =>
            {
                Order order = orders.Find(session, orderId, true);
                statusChanger.Change(session, user, order, newStatus, null);
            });
        }

        private List<KitchenTicket> CreateTickets(IEnumerable<Order> source)
        {
            List<KitchenTicket> tickets = source.Select(order => new KitchenTicket(order)).ToList();
            if (tickets.Count == 0)
            {
                return tickets;
            }

            Dictionary<int, KitchenTicket> ticketsById = tickets.ToDictionary(ticket => ticket.TicketId);
            database.Query(
                @"SELECT OrderId, ReceivedAt, AcceptedAt, PreparingAt, ReadyAt, CompletedAt
                  FROM OrderTimeline
                  WHERE OrderId IN (" + string.Join(",", ticketsById.Keys) + ")",
                row =>
                {
                    KitchenTicket ticket = ticketsById[row.Get<int>("OrderId")];
                    ticket.ReceivedAt = row.Get<DateTime>("ReceivedAt");
                    ticket.AcceptedAt = row.Get<DateTime?>("AcceptedAt");
                    ticket.PreparingAt = row.Get<DateTime?>("PreparingAt");
                    ticket.ReadyAt = row.Get<DateTime?>("ReadyAt");
                    ticket.CompletedAt = row.Get<DateTime?>("CompletedAt");
                    return ticket;
                });
            return tickets;
        }
    }
}
