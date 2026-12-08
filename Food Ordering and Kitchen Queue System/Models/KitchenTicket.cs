using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class KitchenTicket
    {
        public int TicketId { get; set; }
        public int OrderId { get; set; }
        public DateTime ReceivedAt { get; set; }
        public DateTime? AcceptedAt { get; set; }
        public DateTime? ReadyAt { get; set; }
    }
}
