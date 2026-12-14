using System;
using System.Collections.Generic;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;

namespace Food_Ordering_and_Kitchen_Queue_System.Models
{
    public class OrderItem
    {
        private readonly List<Modifier> modifiers;

        public OrderItem(MenuItem item, int quantity, IEnumerable<Modifier> modifiers, string specialInstructions)
            : this(0, item.MenuItemId, item.Name, item.Price, quantity, modifiers, specialInstructions, false)
        {
        }

        /// <summary>Used when the item is read back from the database.</summary>
        public OrderItem(int orderItemId, int menuItemId, string itemName, decimal unitPrice, int quantity,
            IEnumerable<Modifier> modifiers, string specialInstructions, bool isCancelled)
        {
            InputValidator.RequirePositive(quantity, "The quantity");
            InputValidator.RequireNotNegative(unitPrice, "The price");

            OrderItemId = orderItemId;
            MenuItemId = menuItemId;
            ItemName = itemName;
            UnitPrice = unitPrice;
            Quantity = quantity;
            this.modifiers = modifiers.ToList();
            SpecialInstructions = InputValidator.LimitText(specialInstructions, "Special instructions", 200);
            IsCancelled = isCancelled;
        }

        public int OrderItemId { get; }
        public int MenuItemId { get; }
        public string ItemName { get; }
        public decimal UnitPrice { get; }
        public int Quantity { get; private set; }
        public string SpecialInstructions { get; }
        public bool IsCancelled { get; private set; }
        public IReadOnlyList<Modifier> Modifiers => modifiers;

        /// <summary>A cancelled item is worth nothing, so it can never reach a total.</summary>
        public decimal LineTotal => IsCancelled
            ? 0m
            : (UnitPrice + modifiers.Sum(m => m.ExtraPrice)) * Quantity;

        public string ModifierText => string.Join(", ", modifiers.Select(m => m.Name));

        public string Details => string.Join(" | ",
            new[] { ModifierText, SpecialInstructions }.Where(text => text.Length > 0));

        internal void SetQuantity(int quantity, int maxQuantity)
        {
            if (quantity < 1 || quantity > maxQuantity)
            {
                throw new BusinessRuleException("The quantity of " + ItemName + " must be from 1 to " + maxQuantity + ".");
            }
            Quantity = quantity;
        }

        internal void Cancel()
        {
            IsCancelled = true;
        }

        /// <summary>True when both lines are the same dish prepared the same way.</summary>
        public bool IsSameAs(OrderItem other)
        {
            return MenuItemId == other.MenuItemId
                && UnitPrice == other.UnitPrice
                && string.Equals(SpecialInstructions, other.SpecialInstructions, StringComparison.CurrentCultureIgnoreCase)
                && modifiers.Select(m => m.ModifierId).OrderBy(id => id)
                    .SequenceEqual(other.modifiers.Select(m => m.ModifierId).OrderBy(id => id));
        }

        public override string ToString()
        {
            string text = Quantity + " x " + ItemName + (modifiers.Count > 0 ? " (" + ModifierText + ")" : string.Empty);
            return IsCancelled ? "CANCELLED: " + text : text;
        }
    }
}
