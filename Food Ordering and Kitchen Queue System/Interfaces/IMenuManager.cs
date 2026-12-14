using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Interfaces
{
    public interface IMenuManager
    {
        List<MenuCategory> GetCategories(bool activeOnly);
        void AddCategory(User user, MenuCategory category);
        void UpdateCategory(User user, MenuCategory category);
        void DeleteCategory(User user, MenuCategory category);

        List<MenuItem> GetItems(string search, int? categoryId, bool orderableOnly);
        void AddItem(User user, MenuItem item);
        void UpdateItem(User user, MenuItem item);
        void SetAvailability(User user, MenuItem item, bool isAvailable);
        void DeleteItem(User user, MenuItem item);

        List<Modifier> GetModifiers();
        void AddModifier(User user, Modifier modifier);
        void UpdateModifier(User user, Modifier modifier);
        void DeleteModifier(User user, Modifier modifier);

        List<PriceChange> GetPriceHistory(int? menuItemId);
    }
}
