using System;
using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IPaymentManager
    {
        void RecordPayment(User user, int orderId, int paymentMethodId, decimal amountTendered, string referenceNumber);
        List<Payment> GetPayments(PaymentFilter filter);
        Receipt GetReceipt(int orderId);

        /// <summary>Sends a void or refund to the manager for approval.</summary>
        void RequestRefund(User requestedBy, Refund refund);

        /// <summary>
        /// Voids or refunds right away. The manager may only be null when the
        /// "Require manager approval" setting is off.
        /// </summary>
        void AuthorizeRefund(User requestedBy, User manager, Refund refund);

        void ApproveRequest(User manager, int refundId, string remarks);
        void RejectRequest(User manager, int refundId, string remarks);
        List<Refund> GetPendingRequests();
        List<Refund> GetDecidedRequests();
        List<Refund> GetRefunds(PaymentFilter filter);
    }
}
