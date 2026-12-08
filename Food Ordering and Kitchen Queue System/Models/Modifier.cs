using System;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Modifier
    {
        public int ModifierId { get; set; }
        public string Name { get; set; }
        public ModifierType Type { get; set; }
        public decimal ExtraPrice { get; set; }
        public int? CategoryId { get; set; }
    }
}
