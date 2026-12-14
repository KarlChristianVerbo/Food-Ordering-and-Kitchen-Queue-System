namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class MenuItem
    {
        public int MenuItemId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }

        /// <summary>A small JPEG picture, or null when the item has no picture.</summary>
        public byte[] Photo { get; set; }
    }
}
