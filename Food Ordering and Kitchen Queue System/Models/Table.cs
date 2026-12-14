namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Table
    {
        public int TableId { get; set; }
        public string TableNumber { get; set; }
        public int Capacity { get; set; }

        /// <summary>True when an unfinished dine-in order is using the table.</summary>
        public bool IsOccupied { get; set; }

        public override string ToString()
        {
            return TableNumber;
        }
    }
}
