using System;
using System.Collections.Generic;
using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    public class MenuManager : IMenuManager
    {
        private readonly IDatabase database;
        private readonly IActivityLogger logger;

        public MenuManager(IDatabase database, IActivityLogger logger)
        {
            this.database = database;
            this.logger = logger;
        }

        public List<MenuCategory> GetCategories(bool activeOnly)
        {
            return database.Query(
                @"SELECT c.CategoryId, c.Name, c.Description, c.IsActive,
                         (SELECT COUNT(*) FROM MenuItems i WHERE i.CategoryId = c.CategoryId AND i.IsDeleted = 0) AS ItemCount
                  FROM MenuCategories c
                  WHERE c.IsActive = 1 OR @ActiveOnly = 0
                  ORDER BY c.CategoryId",
                row => new MenuCategory
                {
                    CategoryId = row.Get<int>("CategoryId"),
                    Name = row.Get<string>("Name"),
                    Description = row.Get<string>("Description"),
                    IsActive = row.Get<bool>("IsActive"),
                    ItemCount = row.Get<int>("ItemCount")
                },
                new { ActiveOnly = activeOnly });
        }

        public void AddCategory(User user, MenuCategory category)
        {
            user.Demand(Permission.ManageMenu);
            Validate(category);
            database.InTransaction(session =>
            {
                session.Execute(
                    "INSERT INTO MenuCategories (Name, Description, IsActive) VALUES (@Name, @Description, @IsActive)",
                    new { category.Name, category.Description, category.IsActive });
                logger.Log(session, user, ActivityType.Menu, "Added category " + category.Name);
            });
        }

        public void UpdateCategory(User user, MenuCategory category)
        {
            user.Demand(Permission.ManageMenu);
            Validate(category);
            database.InTransaction(session =>
            {
                session.Execute(
                    @"UPDATE MenuCategories SET Name = @Name, Description = @Description, IsActive = @IsActive
                      WHERE CategoryId = @CategoryId",
                    new { category.Name, category.Description, category.IsActive, category.CategoryId });
                logger.Log(session, user, ActivityType.Menu, "Updated category " + category.Name);
            });
        }

        public void DeleteCategory(User user, MenuCategory category)
        {
            user.Demand(Permission.ManageMenu);

            // Deleted items still point to the category, so it must stay for the old orders.
            int references = database.Scalar<int>(
                @"SELECT (SELECT COUNT(*) FROM MenuItems WHERE CategoryId = @CategoryId)
                       + (SELECT COUNT(*) FROM Modifiers WHERE CategoryId = @CategoryId)",
                new { category.CategoryId });
            if (references > 0)
            {
                throw new BusinessRuleException("The category " + category.Name
                    + " has menu items or modifiers, so it cannot be deleted. Uncheck 'Active' to hide it instead.");
            }

            database.InTransaction(session =>
            {
                session.Execute("DELETE FROM MenuCategories WHERE CategoryId = @CategoryId", new { category.CategoryId });
                logger.Log(session, user, ActivityType.Menu, "Deleted category " + category.Name);
            });
        }

        public List<MenuItem> GetItems(string search, int? categoryId, bool orderableOnly)
        {
            return database.Query(
                @"SELECT i.MenuItemId, i.CategoryId, c.Name AS CategoryName, i.Name, i.Description, i.Price, i.IsAvailable, i.Photo
                  FROM MenuItems i
                  JOIN MenuCategories c ON c.CategoryId = i.CategoryId
                  WHERE i.IsDeleted = 0
                    AND (@Search = '' OR LOCATE(@Search, i.Name) > 0 OR LOCATE(@Search, c.Name) > 0)
                    AND (@CategoryId IS NULL OR i.CategoryId = @CategoryId)
                    AND (@OrderableOnly = 0 OR (i.IsAvailable = 1 AND c.IsActive = 1))
                  ORDER BY c.CategoryId, i.Name",
                row => new MenuItem
                {
                    MenuItemId = row.Get<int>("MenuItemId"),
                    CategoryId = row.Get<int>("CategoryId"),
                    CategoryName = row.Get<string>("CategoryName"),
                    Name = row.Get<string>("Name"),
                    Description = row.Get<string>("Description"),
                    Price = row.Get<decimal>("Price"),
                    IsAvailable = row.Get<bool>("IsAvailable"),
                    Photo = row.Get<byte[]>("Photo")
                },
                new { Search = (search ?? string.Empty).Trim(), CategoryId = categoryId, OrderableOnly = orderableOnly });
        }

        public void AddItem(User user, MenuItem item)
        {
            user.Demand(Permission.ManageMenu);
            Validate(item);
            database.InTransaction(session =>
            {
                session.Execute(
                    @"INSERT INTO MenuItems (CategoryId, Name, Description, Price, IsAvailable, Photo)
                      VALUES (@CategoryId, @Name, @Description, @Price, @IsAvailable, @Photo)",
                    new { item.CategoryId, item.Name, item.Description, item.Price, item.IsAvailable, item.Photo });
                logger.Log(session, user, ActivityType.Menu, "Added " + item.Name + " at " + Money.Format(item.Price));
            });
        }

        public void UpdateItem(User user, MenuItem item)
        {
            user.Demand(Permission.ManageMenu);
            Validate(item);
            database.InTransaction(session =>
            {
                decimal oldPrice = session.Scalar<decimal>(
                    "SELECT Price FROM MenuItems WHERE MenuItemId = @MenuItemId FOR UPDATE", new { item.MenuItemId });

                session.Execute(
                    @"UPDATE MenuItems
                      SET CategoryId = @CategoryId, Name = @Name, Description = @Description,
                          Price = @Price, IsAvailable = @IsAvailable, Photo = @Photo
                      WHERE MenuItemId = @MenuItemId",
                    new { item.CategoryId, item.Name, item.Description, item.Price, item.IsAvailable, item.Photo, item.MenuItemId });

                string details = "Updated " + item.Name;
                if (oldPrice != item.Price)
                {
                    session.Execute(
                        @"INSERT INTO PriceHistory (MenuItemId, OldPrice, NewPrice, ChangedByUserId, ChangedAt)
                          VALUES (@MenuItemId, @OldPrice, @NewPrice, @UserId, @Now)",
                        new { item.MenuItemId, OldPrice = oldPrice, NewPrice = item.Price, user.UserId, DateTime.Now });
                    details += ", price from " + Money.Format(oldPrice) + " to " + Money.Format(item.Price);
                }
                logger.Log(session, user, ActivityType.Menu, details);
            });
        }

        public void SetAvailability(User user, MenuItem item, bool isAvailable)
        {
            user.Demand(Permission.ManageMenu);
            database.InTransaction(session =>
            {
                session.Execute("UPDATE MenuItems SET IsAvailable = @IsAvailable WHERE MenuItemId = @MenuItemId",
                    new { IsAvailable = isAvailable, item.MenuItemId });
                logger.Log(session, user, ActivityType.Menu,
                    "Set " + item.Name + " as " + (isAvailable ? "available" : "unavailable"));
            });
        }

        public void DeleteItem(User user, MenuItem item)
        {
            user.Demand(Permission.ManageMenu);
            database.InTransaction(session =>
            {
                session.Execute("UPDATE MenuItems SET IsDeleted = 1, IsAvailable = 0 WHERE MenuItemId = @MenuItemId",
                    new { item.MenuItemId });
                logger.Log(session, user, ActivityType.Menu, "Deleted " + item.Name);
            });
        }

        public List<Modifier> GetModifiers()
        {
            return database.Query(
                @"SELECT m.ModifierId, m.Name, m.Type, m.ExtraPrice, m.CategoryId, c.Name AS CategoryName
                  FROM Modifiers m
                  LEFT JOIN MenuCategories c ON c.CategoryId = m.CategoryId
                  WHERE m.IsDeleted = 0
                  ORDER BY m.ModifierId",
                row => new Modifier
                {
                    ModifierId = row.Get<int>("ModifierId"),
                    Name = row.Get<string>("Name"),
                    Type = row.Get<ModifierType>("Type"),
                    ExtraPrice = row.Get<decimal>("ExtraPrice"),
                    CategoryId = row.Get<int?>("CategoryId"),
                    CategoryName = row.Get<string>("CategoryName")
                });
        }

        public void AddModifier(User user, Modifier modifier)
        {
            user.Demand(Permission.ManageMenu);
            Validate(modifier);
            database.InTransaction(session =>
            {
                session.Execute(
                    "INSERT INTO Modifiers (Name, Type, ExtraPrice, CategoryId) VALUES (@Name, @Type, @ExtraPrice, @CategoryId)",
                    new { modifier.Name, modifier.Type, modifier.ExtraPrice, modifier.CategoryId });
                logger.Log(session, user, ActivityType.Menu, "Added modifier " + modifier.Name);
            });
        }

        public void UpdateModifier(User user, Modifier modifier)
        {
            user.Demand(Permission.ManageMenu);
            Validate(modifier);
            database.InTransaction(session =>
            {
                session.Execute(
                    @"UPDATE Modifiers SET Name = @Name, Type = @Type, ExtraPrice = @ExtraPrice, CategoryId = @CategoryId
                      WHERE ModifierId = @ModifierId",
                    new { modifier.Name, modifier.Type, modifier.ExtraPrice, modifier.CategoryId, modifier.ModifierId });
                logger.Log(session, user, ActivityType.Menu,
                    "Updated modifier " + modifier.Name + " (" + Money.Format(modifier.ExtraPrice) + ")");
            });
        }

        public void DeleteModifier(User user, Modifier modifier)
        {
            user.Demand(Permission.ManageMenu);
            database.InTransaction(session =>
            {
                session.Execute("UPDATE Modifiers SET IsDeleted = 1 WHERE ModifierId = @ModifierId", new { modifier.ModifierId });
                logger.Log(session, user, ActivityType.Menu, "Deleted modifier " + modifier.Name);
            });
        }

        public List<PriceChange> GetPriceHistory(int? menuItemId)
        {
            return database.Query(
                @"SELECT h.PriceHistoryId, i.Name, h.OldPrice, h.NewPrice, u.FullName, h.ChangedAt
                  FROM PriceHistory h
                  JOIN MenuItems i ON i.MenuItemId = h.MenuItemId
                  JOIN Users u ON u.UserId = h.ChangedByUserId
                  WHERE @MenuItemId IS NULL OR h.MenuItemId = @MenuItemId
                  ORDER BY h.PriceHistoryId DESC",
                row => new PriceChange
                {
                    PriceHistoryId = row.Get<int>("PriceHistoryId"),
                    ItemName = row.Get<string>("Name"),
                    OldPrice = row.Get<decimal>("OldPrice"),
                    NewPrice = row.Get<decimal>("NewPrice"),
                    ChangedByName = row.Get<string>("FullName"),
                    ChangedAt = row.Get<DateTime>("ChangedAt")
                },
                new { MenuItemId = menuItemId });
        }

        private void Validate(MenuCategory category)
        {
            category.Name = InputValidator.RequireText(category.Name, "The category name", 50);
            category.Description = InputValidator.LimitText(category.Description, "The description", 200);
            RequireUnique(
                "SELECT COUNT(*) FROM MenuCategories WHERE Name = @Name AND CategoryId <> @Id",
                category.Name, category.CategoryId);
        }

        private void Validate(MenuItem item)
        {
            item.Name = InputValidator.RequireText(item.Name, "The item name", 100);
            item.Description = InputValidator.LimitText(item.Description, "The description", 300);
            InputValidator.RequirePositive(item.Price, "The price");
            if (item.CategoryId == 0)
            {
                throw new BusinessRuleException("Please choose a category.");
            }
            RequireUnique(
                "SELECT COUNT(*) FROM MenuItems WHERE Name = @Name AND MenuItemId <> @Id AND IsDeleted = 0",
                item.Name, item.MenuItemId);
        }

        private static void Validate(Modifier modifier)
        {
            modifier.Name = InputValidator.RequireText(modifier.Name, "The modifier name", 50);
            InputValidator.RequireNotNegative(modifier.ExtraPrice, "The extra price");
        }

        private void RequireUnique(string countSql, string name, int id)
        {
            if (database.Scalar<int>(countSql, new { Name = name, Id = id }) > 0)
            {
                throw new BusinessRuleException("'" + name + "' already exists.");
            }
        }
    }
}
