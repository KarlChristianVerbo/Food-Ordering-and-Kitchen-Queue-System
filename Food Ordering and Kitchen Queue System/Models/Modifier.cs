using Food_Ordering_and_Kitchen_Queue_System.Helpers;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class Modifier
    {
        public int ModifierId { get; set; }
        public string Name { get; set; }
        public ModifierType Type { get; set; }
        public decimal ExtraPrice { get; set; }

        /// <summary>Null means the modifier applies to every item.</summary>
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }

        public bool AppliesTo(MenuItem item)
        {
            return CategoryId == null || CategoryId == item.CategoryId;
        }

        public override string ToString()
        {
            return ExtraPrice > 0 ? Name + " (+" + Money.Format(ExtraPrice) + ")" : Name;
        }
    }
}
