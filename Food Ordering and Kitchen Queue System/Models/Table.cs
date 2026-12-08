using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Table
    {
        public int TableId { get; set; }
        public string TableNumber { get; set; }
        public int Capacity { get; set; }
        public bool IsOccupied { get; set; }
    }
}
