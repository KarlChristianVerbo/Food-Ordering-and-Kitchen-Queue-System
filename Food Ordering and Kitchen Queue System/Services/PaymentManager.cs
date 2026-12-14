using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    public class PaymentManager : IPaymentManager
    {
        private const string SelectPayments =
            @"SELECT p.PaymentId, p.OrderId, o.OrderNumber, r.ReceiptNumber, m.Name AS MethodName, p.AmountDue,
                     p.AmountTendered, p.ChangeAmount, p.ReferenceNumber, u.FullName AS ReceivedByName, p.PaidAt
              FROM Payments p
              JOIN Orders o ON o.OrderId = p.OrderId
              JOIN Receipts r ON r.PaymentId = p.PaymentId
              JOIN PaymentMethods m ON m.PaymentMethodId = p.PaymentMethodId
              JOIN Users u ON u.UserId = p.ReceivedByUserId ";

        private const string SelectRefunds =
            @"SELECT r.RefundId, r.OrderId, o.OrderNumber, r.OrderItemId, r.RefundType, r.Amount, r.Reason, r.Status,
                     r.RequestedByUserId, requester.FullName AS RequestedByName, r.RequestedAt,
                     approver.FullName AS ApprovedByName, r.ApprovedAt, r.ManagerRemarks
              FROM Refunds r
              JOIN Orders o ON o.OrderId = r.OrderId
              JOIN Users requester ON requester.UserId = r.RequestedByUserId
              LEFT JOIN Users approver ON approver.UserId = r.ApprovedByUserId ";

        private readonly IDatabase database;
        private readonly IOrderRepository orders;
        private readonly IOrderStatusChanger statusChanger;
        private readonly IOrderCalculator calculator;
        private readonly ISettingsManager settingsManager;
        private readonly IActivityLogger logger;

        public PaymentManager(IDatabase database, IOrderRepository orders, IOrderStatusChanger statusChanger,
            IOrderCalculator calculator, ISettingsManager settingsManager, IActivityLogger logger)
        {
            this.database = database;
            this.orders = orders;
            this.statusChanger = statusChanger;
            this.calculator = calculator;
            this.settingsManager = settingsManager;
            this.logger = logger;
        }

        public void RecordPayment(User user, int orderId, int paymentMethodId, decimal amountTendered, string referenceNumber)
        {
            user.Demand(Permission.RecordPayments);
            string reference = InputValidator.LimitText(referenceNumber, "The reference number", 50);
            PaymentMethod method = settingsManager.GetPaymentMethods(true)
                .FirstOrDefault(m => m.PaymentMethodId == paymentMethodId);
            if (method == null)
            {
                throw new BusinessRuleException("Please choose a payment method.");
            }

            database.InTransaction(session =>
            {
                Order order = FindForUpdate(session, orderId);
                if (order.IsPaid)
                {
                    throw new BusinessRuleException("Order " + order.OrderNumber + " is already paid.");
                }
                if (order.Status == OrderStatus.Cancelled)
                {
                    throw new BusinessRuleException("Order " + order.OrderNumber + " is cancelled and cannot be paid.");
                }

                decimal amountDue = order.Totals.Total;
                method.Validate(amountDue, amountTendered, reference);

                int paymentId = session.Scalar<int>(
                    @"INSERT INTO Payments (OrderId, PaymentMethodId, AmountDue, AmountTendered, ReferenceNumber, ReceivedByUserId, PaidAt)
                      VALUES (@OrderId, @MethodId, @AmountDue, @AmountTendered, @Reference, @UserId, @Now);
                      SELECT LAST_INSERT_ID();",
                    new
                    {
                        OrderId = orderId,
                        MethodId = paymentMethodId,
                        AmountDue = amountDue,
                        AmountTendered = amountTendered,
                        Reference = reference.Length == 0 ? null : reference,
                        user.UserId,
                        DateTime.Now
                    });
                session.Execute(
                    @"INSERT INTO Receipts (PaymentId, IssuedAt) VALUES (@PaymentId, @Now);
                      UPDATE Receipts SET ReceiptNumber = CONCAT('RCP-', LPAD(ReceiptId, GREATEST(4, CHAR_LENGTH(ReceiptId)), '0'))
                      WHERE PaymentId = @PaymentId;",
                    new { PaymentId = paymentId, DateTime.Now });
                logger.Log(session, user, ActivityType.Payment, "Received " + Money.Format(amountDue) + " by "
                    + method.Name + " for order " + order.OrderNumber);
            });
        }

        public List<Payment> GetPayments(PaymentFilter filter)
        {
            return database.Query(
                SelectPayments +
                @"WHERE (@From IS NULL OR (p.PaidAt >= @From AND p.PaidAt < @To))
                    AND (@Search = '' OR LOCATE(@Search, o.OrderNumber) > 0)
                    AND (@MethodId IS NULL OR p.PaymentMethodId = @MethodId)
                  ORDER BY p.PaymentId DESC",
                MapPayment, CreateParameters(filter));
        }

        public Receipt GetReceipt(int orderId)
        {
            Payment payment = database.Query(SelectPayments + "WHERE p.OrderId = @OrderId", MapPayment,
                new { OrderId = orderId }).FirstOrDefault();
            if (payment == null)
            {
                throw new BusinessRuleException("This order is not paid yet, so it has no receipt.");
            }

            return new Receipt
            {
                ReceiptNumber = payment.ReceiptNumber,
                IssuedAt = payment.PaidAt,
                Payment = payment,
                Order = orders.Find(database, orderId, false),
                Refunds = database.Query(
                    SelectRefunds + "WHERE r.OrderId = @OrderId AND r.RefundType = 'Refund' AND r.Status = 'Approved' ORDER BY r.RefundId",
                    MapRefund, new { OrderId = orderId })
            };
        }

        public void RequestRefund(User requestedBy, Refund refund)
        {
            requestedBy.Demand(Permission.RequestRefunds);
            database.InTransaction(session =>
            {
                Order order = FindForUpdate(session, refund.OrderId);
                Validate(session, order, refund);
                refund.Status = RefundStatus.Pending;
                Insert(session, requestedBy, null, refund);
                logger.Log(session, requestedBy, ActivityType.VoidRefund, "Requested " + Describe(refund, order));
            });
        }

        public void AuthorizeRefund(User requestedBy, User manager, Refund refund)
        {
            requestedBy.Demand(Permission.RequestRefunds);
            if (manager != null)
            {
                manager.Demand(Permission.ApproveRefunds);
            }
            else if (settingsManager.GetSettings().RequireManagerApproval)
            {
                throw new BusinessRuleException("A manager must authorize voids and refunds.");
            }

            database.InTransaction(session =>
            {
                Order order = FindForUpdate(session, refund.OrderId);
                Validate(session, order, refund);
                refund.Status = RefundStatus.Approved;
                Insert(session, requestedBy, manager, refund);
                Apply(session, manager ?? requestedBy, order, refund);
            });
        }

        public void ApproveRequest(User manager, int refundId, string remarks)
        {
            manager.Demand(Permission.ApproveRefunds);
            string managerRemarks = InputValidator.LimitText(remarks, "The remarks", 300);
            database.InTransaction(session =>
            {
                Refund refund = FindPending(session, refundId);
                Order order = FindForUpdate(session, refund.OrderId);

                // The order may have changed since the request was made.
                Validate(session, order, refund);
                Decide(session, manager, refund, RefundStatus.Approved, managerRemarks);
                Apply(session, manager, order, refund);
            });
        }

        public void RejectRequest(User manager, int refundId, string remarks)
        {
            manager.Demand(Permission.ApproveRefunds);
            string managerRemarks = InputValidator.RequireText(remarks, "A remark explaining the rejection", 300);
            database.InTransaction(session =>
            {
                Refund refund = FindPending(session, refundId);
                Decide(session, manager, refund, RefundStatus.Rejected, managerRemarks);
                logger.Log(session, manager, ActivityType.VoidRefund, "Rejected " + refund.Type.ToDisplay()
                    + " request for order " + refund.OrderNumber + ": " + managerRemarks);
            });
        }

        public List<Refund> GetPendingRequests()
        {
            return database.Query(SelectRefunds + "WHERE r.Status = 'Pending' ORDER BY r.RefundId", MapRefund);
        }

        public List<Refund> GetDecidedRequests()
        {
            return database.Query(SelectRefunds + "WHERE r.Status <> 'Pending' ORDER BY r.RefundId DESC", MapRefund);
        }

        public List<Refund> GetRefunds(PaymentFilter filter)
        {
            return database.Query(
                SelectRefunds +
                @"WHERE (@From IS NULL OR (r.RequestedAt >= @From AND r.RequestedAt < @To))
                    AND (@Search = '' OR LOCATE(@Search, o.OrderNumber) > 0)
                  ORDER BY r.RefundId DESC",
                MapRefund, CreateParameters(filter));
        }

        /// <summary>Checks the request against the order and fills in the amount of a void.</summary>
        private void Validate(IDbSession session, Order order, Refund refund)
        {
            refund.Reason = InputValidator.RequireText(refund.Reason, "The reason", 300);
            refund.OrderNumber = order.OrderNumber;

            if (refund.Type == RefundType.Refund)
            {
                ValidateRefund(session, order, refund);
                return;
            }

            if (order.IsPaid)
            {
                throw new BusinessRuleException("Order " + order.OrderNumber + " is already paid. Please choose Refund instead.");
            }
            if (!OrderWorkflow.IsActive(order.Status))
            {
                throw new BusinessRuleException("Order " + order.OrderNumber + " is already " + order.Status.ToDisplay() + ".");
            }

            int pending = session.Scalar<int>(
                "SELECT COUNT(*) FROM Refunds WHERE OrderId = @OrderId AND Status = 'Pending' AND RefundId <> @RefundId",
                new { order.OrderId, refund.RefundId });
            if (pending > 0)
            {
                throw new BusinessRuleException("Order " + order.OrderNumber + " already has a request waiting for approval.");
            }

            if (refund.Type == RefundType.VoidOrder)
            {
                refund.OrderItemId = null;
                refund.Amount = order.Totals.Total;
            }
            else
            {
                refund.Amount = FindItemToVoid(order, refund).LineTotal;
            }
        }

        private static void ValidateRefund(IDbSession session, Order order, Refund refund)
        {
            if (!order.IsPaid)
            {
                throw new BusinessRuleException("Order " + order.OrderNumber + " is not paid yet. Please choose Void instead.");
            }

            refund.OrderItemId = null;
            InputValidator.RequirePositive(refund.Amount, "The refund amount");
            decimal alreadyTaken = session.Scalar<decimal>(
                @"SELECT IFNULL(SUM(Amount), 0) FROM Refunds
                  WHERE OrderId = @OrderId AND RefundType = 'Refund' AND Status <> 'Rejected' AND RefundId <> @RefundId",
                new { order.OrderId, refund.RefundId });
            decimal available = order.AmountPaid - alreadyTaken;
            if (refund.Amount > available)
            {
                throw new BusinessRuleException("Only " + Money.Format(available) + " of order " + order.OrderNumber
                    + " can still be refunded, including requests waiting for approval.");
            }
        }

        private static OrderItem FindItemToVoid(Order order, Refund refund)
        {
            OrderItem item = order.ActiveItems.FirstOrDefault(i => i.OrderItemId == refund.OrderItemId);
            if (item == null)
            {
                throw new BusinessRuleException("Please choose the item to void.");
            }
            if (order.ActiveItems.Count() == 1)
            {
                throw new BusinessRuleException("This is the only item of the order. Please choose Void Order instead.");
            }
            return item;
        }

        private void Apply(IDbSession session, User approvedBy, Order order, Refund refund)
        {
            string description = Describe(refund, order);
            switch (refund.Type)
            {
                case RefundType.VoidOrder:
                    statusChanger.Change(session, approvedBy, order, OrderStatus.Cancelled, refund.Reason);
                    break;

                case RefundType.VoidItem:
                    order.RemoveItem(FindItemToVoid(order, refund));
                    order.Recalculate(calculator);
                    orders.Update(session, approvedBy, order);
                    break;

                case RefundType.Refund:
                    // Nobody should keep cooking an order that was fully refunded.
                    bool fullyRefunded = order.AmountRefunded + refund.Amount >= order.AmountPaid;
                    if (fullyRefunded && OrderWorkflow.IsActive(order.Status))
                    {
                        statusChanger.Change(session, approvedBy, order, OrderStatus.Cancelled, "Refunded: " + refund.Reason);
                    }
                    break;
            }
            logger.Log(session, approvedBy, ActivityType.VoidRefund, "Approved " + description);
        }

        private static void Insert(IDbSession session, User requestedBy, User manager, Refund refund)
        {
            bool approved = refund.Status == RefundStatus.Approved;
            session.Execute(
                @"INSERT INTO Refunds (OrderId, OrderItemId, RefundType, Amount, Reason, Status,
                                       RequestedByUserId, RequestedAt, ApprovedByUserId, ApprovedAt)
                  VALUES (@OrderId, @OrderItemId, @Type, @Amount, @Reason, @Status, @RequestedBy, @Now, @ApprovedBy, @ApprovedAt)",
                new
                {
                    refund.OrderId,
                    refund.OrderItemId,
                    refund.Type,
                    refund.Amount,
                    refund.Reason,
                    refund.Status,
                    RequestedBy = requestedBy.UserId,
                    DateTime.Now,
                    ApprovedBy = approved ? manager?.UserId : null,
                    ApprovedAt = approved ? DateTime.Now : (DateTime?)null
                });
        }

        private static void Decide(IDbSession session, User manager, Refund refund, RefundStatus status, string remarks)
        {
            session.Execute(
                @"UPDATE Refunds
                  SET Status = @Status, Amount = @Amount, ApprovedByUserId = @UserId, ApprovedAt = @Now, ManagerRemarks = @Remarks
                  WHERE RefundId = @RefundId",
                new { Status = status, refund.Amount, manager.UserId, DateTime.Now, Remarks = remarks, refund.RefundId });
        }

        private static Refund FindPending(IDbSession session, int refundId)
        {
            // Lock the request first, so it cannot be approved twice.
            session.Scalar<int>("SELECT RefundId FROM Refunds WHERE RefundId = @RefundId FOR UPDATE", new { RefundId = refundId });
            Refund refund = session.Query(SelectRefunds + "WHERE r.RefundId = @RefundId AND r.Status = 'Pending'",
                MapRefund, new { RefundId = refundId }).FirstOrDefault();
            if (refund == null)
            {
                throw new BusinessRuleException("This request was already decided.");
            }
            return refund;
        }

        private Order FindForUpdate(IDbSession session, int orderId)
        {
            Order order = orders.Find(session, orderId, true);
            if (order == null)
            {
                throw new BusinessRuleException("The order was not found.");
            }
            return order;
        }

        private static string Describe(Refund refund, Order order)
        {
            OrderItem item = order.Items.FirstOrDefault(i => i.OrderItemId == refund.OrderItemId);
            return refund.Type.ToDisplay() + " of " + Money.Format(refund.Amount) + " for order " + order.OrderNumber
                + (item == null ? string.Empty : " (" + item + ")") + ": " + refund.Reason;
        }

        private static object CreateParameters(PaymentFilter filter)
        {
            return new
            {
                From = filter.Date?.Date,
                To = filter.Date?.Date.AddDays(1),
                Search = (filter.OrderNumber ?? string.Empty).Trim(),
                MethodId = filter.PaymentMethodId
            };
        }

        private static Payment MapPayment(IDataRecord row)
        {
            return new Payment
            {
                PaymentId = row.Get<int>("PaymentId"),
                OrderId = row.Get<int>("OrderId"),
                OrderNumber = row.Get<string>("OrderNumber"),
                ReceiptNumber = row.Get<string>("ReceiptNumber"),
                MethodName = row.Get<string>("MethodName"),
                AmountDue = row.Get<decimal>("AmountDue"),
                AmountTendered = row.Get<decimal>("AmountTendered"),
                Change = row.Get<decimal>("ChangeAmount"),
                ReferenceNumber = row.Get<string>("ReferenceNumber"),
                ReceivedByName = row.Get<string>("ReceivedByName"),
                PaidAt = row.Get<DateTime>("PaidAt")
            };
        }

        private static Refund MapRefund(IDataRecord row)
        {
            return new Refund
            {
                RefundId = row.Get<int>("RefundId"),
                OrderId = row.Get<int>("OrderId"),
                OrderNumber = row.Get<string>("OrderNumber"),
                OrderItemId = row.Get<int?>("OrderItemId"),
                Type = row.Get<RefundType>("RefundType"),
                Amount = row.Get<decimal>("Amount"),
                Reason = row.Get<string>("Reason"),
                Status = row.Get<RefundStatus>("Status"),
                RequestedByUserId = row.Get<int>("RequestedByUserId"),
                RequestedByName = row.Get<string>("RequestedByName"),
                RequestedAt = row.Get<DateTime>("RequestedAt"),
                ApprovedByName = row.Get<string>("ApprovedByName"),
                ApprovedAt = row.Get<DateTime?>("ApprovedAt"),
                ManagerRemarks = row.Get<string>("ManagerRemarks")
            };
        }
    }
}
