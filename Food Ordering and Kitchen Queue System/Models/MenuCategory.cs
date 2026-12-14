namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class MenuCategory
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public int ItemCount { get; set; }
    }
}
