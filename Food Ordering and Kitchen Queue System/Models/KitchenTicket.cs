using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    /// <summary>An order as the kitchen sees it: what to cook and how long it has been waiting.</summary>
    public class KitchenTicket
    {
        public KitchenTicket(Order order)
        {
            Order = order;
        }

        public Order Order { get; }
        public int TicketId => Order.OrderId;
        public DateTime ReceivedAt { get; set; }
        public DateTime? AcceptedAt { get; set; }
        public DateTime? PreparingAt { get; set; }
        public DateTime? ReadyAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        /// <summary>From the moment the order was received until it was ready.</summary>
        public TimeSpan? PreparationTime => ReadyAt - ReceivedAt;

        public TimeSpan GetElapsed(DateTime now)
        {
            return Clamp(now - ReceivedAt);
        }

        public TimeSpan GetTimeSinceReady(DateTime now)
        {
            return ReadyAt == null ? TimeSpan.Zero : Clamp(now - ReadyAt.Value);
        }

        public bool IsLate(DateTime now, int targetMinutes)
        {
            return ReadyAt == null && GetElapsed(now).TotalMinutes > targetMinutes;
        }

        private static TimeSpan Clamp(TimeSpan value)
        {
            return value < TimeSpan.Zero ? TimeSpan.Zero : value;
        }
    }
}
