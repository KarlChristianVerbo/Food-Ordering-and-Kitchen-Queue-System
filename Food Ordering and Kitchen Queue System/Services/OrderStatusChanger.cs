using System;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    public class OrderStatusChanger : IOrderStatusChanger
    {
        private readonly IActivityLogger logger;

        public OrderStatusChanger(IActivityLogger logger)
        {
            this.logger = logger;
        }

        public void RecordNew(IDbSession session, User user, Order order)
        {
            AddHistory(session, user, order, order.CreatedAt, null);
        }

        public void Change(IDbSession session, User user, Order order, OrderStatus newStatus, string remarks)
        {
            DateTime now = DateTime.Now;
            order.ChangeStatus(newStatus);

            session.Execute(
                "UPDATE Orders SET Status = @Status, UpdatedByUserId = @UserId, UpdatedAt = @Now WHERE OrderId = @OrderId",
                new { order.Status, user.UserId, Now = now, order.OrderId });
            AddHistory(session, user, order, now, remarks);
            logger.Log(session, user, ActivityType.Order, "Order " + order.OrderNumber + " changed to "
                + newStatus.ToDisplay() + (string.IsNullOrEmpty(remarks) ? string.Empty : ": " + remarks));
        }

        private static void AddHistory(IDbSession session, User user, Order order, DateTime changedAt, string remarks)
        {
            session.Execute(
                @"INSERT INTO OrderStatusHistory (OrderId, Status, ChangedByUserId, ChangedAt, Remarks)
                  VALUES (@OrderId, @Status, @UserId, @ChangedAt, @Remarks)",
                new { order.OrderId, order.Status, user.UserId, ChangedAt = changedAt, Remarks = remarks });
        }
    }
}
