using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using Food_Ordering_and_Kitchen_Queue_System.UI;
using MenuItem = Food_Ordering_and_Kitchen_Queue_System.Models.MenuItem;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class AdminMenuUC : PageBase
    {
        private readonly GridBinder<MenuItem> items;
        private readonly GridBinder<MenuCategory> categories;
        private readonly GridBinder<Modifier> modifiers;
        private readonly GridBinder<PriceChange> priceChanges;
        private byte[] itemPhoto;

        public AdminMenuUC()
        {
            InitializeComponent();

            items = new GridBinder<MenuItem>(dgvMenuItems, item => item.MenuItemId,
                item => new object[]
                {
                    MenuPhoto.ToThumbnail(item.Photo), item.Name, item.Description, item.CategoryName,
                    Money.Format(item.Price), item.IsAvailable
                })
            {
                StyleRow = (row, item) => row.DefaultCellStyle.ForeColor = item.IsAvailable ? Color.Black : Color.Gray
            };
            items.SelectedChanged += (sender, e) => ShowItem();

            categories = new GridBinder<MenuCategory>(dgvCategories, category => category.CategoryId,
                category => new object[] { category.Name, category.Description, category.ItemCount, category.IsActive });
            categories.SelectedChanged += (sender, e) => ShowCategory();

            modifiers = new GridBinder<Modifier>(dgvModifiers, modifier => modifier.ModifierId, modifier => new object[]
            {
                modifier.Name, modifier.Type.ToDisplay(), Money.Format(modifier.ExtraPrice), modifier.CategoryName ?? "All Items"
            });
            modifiers.SelectedChanged += (sender, e) => ShowModifier();

            priceChanges = new GridBinder<PriceChange>(dgvPriceHistory, change => change.PriceHistoryId, change => new object[]
            {
                change.ItemName, Money.Format(change.OldPrice), Money.Format(change.NewPrice), change.ChangedByName,
                change.ChangedAt.ToDateTimeText()
            });
        }

        public override void LoadPage()
        {
            Ui.SetEnumOptions<ModifierType>(cboModifierType);
            LoadCategories();
            LoadItems();
            LoadModifiers();
            LoadPriceHistory();
        }

        private void LoadCategories()
        {
            List<MenuCategory> list = Services.Menu.GetCategories(false);
            categories.Fill(list);

            int? filter = Ui.GetValue<int?>(cboFilterCategory);
            Ui.SetOptions(cboItemCategory, list.Select(c => new Option<int>(c.Name, c.CategoryId)));
            Ui.SetOptions(cboFilterCategory, CreateCategoryFilter("All Categories", list));
            Ui.SetOptions(cboModifierAppliesTo, CreateCategoryFilter("All Items", list));
            Ui.SetValue(cboFilterCategory, filter);
            ShowItem();
            ShowModifier();
        }

        private static IEnumerable<Option<int?>> CreateCategoryFilter(string allText, IEnumerable<MenuCategory> list)
        {
            return new[] { new Option<int?>(allText, null) }.Concat(list.Select(c => new Option<int?>(c.Name, c.CategoryId)));
        }

        private void LoadItems()
        {
            items.Fill(Services.Menu.GetItems(txtSearchItem.Text, Ui.GetValue<int?>(cboFilterCategory), false));
        }

        private void LoadModifiers()
        {
            modifiers.Fill(Services.Menu.GetModifiers());
        }

        private void LoadPriceHistory()
        {
            int? selectedItem = Ui.GetValue<int?>(cboPriceHistoryItem);
            Ui.SetOptions(cboPriceHistoryItem, new[] { new Option<int?>("All Items", null) }.Concat(
                Services.Menu.GetItems(null, null, false).Select(item => new Option<int?>(item.Name, item.MenuItemId))));
            Ui.SetValue(cboPriceHistoryItem, selectedItem);
            if (cboPriceHistoryItem.SelectedItem == null)
            {
                // The chosen item was deleted.
                cboPriceHistoryItem.SelectedIndex = 0;
            }
            priceChanges.Fill(Services.Menu.GetPriceHistory(Ui.GetValue<int?>(cboPriceHistoryItem)));
        }

        // ---------- Menu items ----------

        private void ShowItem()
        {
            MenuItem item = items.Selected;
            txtItemName.Text = item?.Name;
            txtItemDescription.Text = item?.Description;
            numItemPrice.Value = item?.Price ?? 0;
            chkItemAvailable.Checked = item == null || item.IsAvailable;
            if (item != null)
            {
                Ui.SetValue(cboItemCategory, item.CategoryId);
            }

            ShowPhoto(item?.Photo);

            btnAddItem.Enabled = item == null;
            btnUpdateItem.Enabled = item != null;
            btnDeleteItem.Enabled = item != null;
            btnToggleAvailability.Enabled = item != null;
        }

        private void ShowPhoto(byte[] photo)
        {
            itemPhoto = photo;
            picItemPhoto.Image?.Dispose();
            picItemPhoto.Image = MenuPhoto.ToImage(photo);
            btnRemovePhoto.Enabled = photo != null;
        }

        private MenuItem ReadItem()
        {
            return new MenuItem
            {
                MenuItemId = items.Selected?.MenuItemId ?? 0,
                Name = txtItemName.Text,
                Description = txtItemDescription.Text,
                Price = numItemPrice.Value,
                CategoryId = Ui.GetValue<int>(cboItemCategory),
                IsAvailable = chkItemAvailable.Checked,
                Photo = itemPhoto
            };
        }

        private void FinishItemChange(string message)
        {
            items.ClearSelection();
            LoadItems();
            LoadCategories();
            LoadPriceHistory();
            Ui.ShowInfo(FindForm(), message);
        }

        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = "Choose a picture of the menu item",
                Filter = "Pictures|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            })
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    Run(() => ShowPhoto(MenuPhoto.FromFile(dialog.FileName)));
                }
            }
        }

        private void btnRemovePhoto_Click(object sender, EventArgs e)
        {
            ShowPhoto(null);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                MenuItem item = ReadItem();
                Services.Menu.AddItem(CurrentUser, item);
                FinishItemChange(item.Name + " was added to the menu.");
            });
        }

        private void btnUpdateItem_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                MenuItem item = ReadItem();
                Services.Menu.UpdateItem(CurrentUser, item);
                FinishItemChange(item.Name + " was updated.");
            });
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                MenuItem item = items.Selected;
                if (Ui.Confirm(FindForm(), "Delete " + item.Name + " from the menu?\nOld orders and reports will keep it.", "Delete Item"))
                {
                    Services.Menu.DeleteItem(CurrentUser, item);
                    FinishItemChange(item.Name + " was deleted.");
                }
            });
        }

        private void btnClearItem_Click(object sender, EventArgs e)
        {
            items.ClearSelection();
            ShowItem();
            txtItemName.Focus();
        }

        private void btnToggleAvailability_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                Services.Menu.SetAvailability(CurrentUser, items.Selected, !items.Selected.IsAvailable);
                LoadItems();
            });
        }

        private void ItemFilter_Changed(object sender, EventArgs e)
        {
            Run(LoadItems);
        }

        // ---------- Categories ----------

        private void ShowCategory()
        {
            MenuCategory category = categories.Selected;
            txtCategoryName.Text = category?.Name;
            txtCategoryDescription.Text = category?.Description;
            chkCategoryActive.Checked = category == null || category.IsActive;
            btnUpdateCategory.Enabled = category != null;
            btnDeleteCategory.Enabled = category != null;
        }

        private MenuCategory ReadCategory(int categoryId)
        {
            return new MenuCategory
            {
                CategoryId = categoryId,
                Name = txtCategoryName.Text,
                Description = txtCategoryDescription.Text,
                IsActive = chkCategoryActive.Checked
            };
        }

        private void FinishCategoryChange(string message)
        {
            categories.ClearSelection();
            LoadCategories();
            LoadItems();
            LoadModifiers();
            Ui.ShowInfo(FindForm(), message);
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                MenuCategory category = ReadCategory(0);
                Services.Menu.AddCategory(CurrentUser, category);
                FinishCategoryChange("The category " + category.Name + " was added.");
            });
        }

        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                MenuCategory category = ReadCategory(categories.Selected.CategoryId);
                Services.Menu.UpdateCategory(CurrentUser, category);
                FinishCategoryChange("The category " + category.Name + " was updated.");
            });
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                MenuCategory category = categories.Selected;
                if (Ui.Confirm(FindForm(), "Delete the category " + category.Name + "?", "Delete Category"))
                {
                    Services.Menu.DeleteCategory(CurrentUser, category);
                    FinishCategoryChange("The category " + category.Name + " was deleted.");
                }
            });
        }

        // ---------- Add-ons, sizes and modifiers ----------

        private void ShowModifier()
        {
            Modifier modifier = modifiers.Selected;
            txtModifierName.Text = modifier?.Name;
            numModifierPrice.Value = modifier?.ExtraPrice ?? 0;
            if (modifier != null)
            {
                Ui.SetValue(cboModifierType, modifier.Type);
                Ui.SetValue(cboModifierAppliesTo, modifier.CategoryId);
            }
            btnUpdateModifier.Enabled = modifier != null;
            btnDeleteModifier.Enabled = modifier != null;
        }

        private Modifier ReadModifier(int modifierId)
        {
            return new Modifier
            {
                ModifierId = modifierId,
                Name = txtModifierName.Text,
                Type = Ui.GetValue<ModifierType>(cboModifierType),
                ExtraPrice = numModifierPrice.Value,
                CategoryId = Ui.GetValue<int?>(cboModifierAppliesTo)
            };
        }

        private void FinishModifierChange(string message)
        {
            modifiers.ClearSelection();
            LoadModifiers();
            Ui.ShowInfo(FindForm(), message);
        }

        private void btnAddModifier_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                Modifier modifier = ReadModifier(0);
                Services.Menu.AddModifier(CurrentUser, modifier);
                FinishModifierChange(modifier.Name + " was added.");
            });
        }

        private void btnUpdateModifier_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                Modifier modifier = ReadModifier(modifiers.Selected.ModifierId);
                Services.Menu.UpdateModifier(CurrentUser, modifier);
                FinishModifierChange(modifier.Name + " was updated.");
            });
        }

        private void btnDeleteModifier_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                Modifier modifier = modifiers.Selected;
                if (Ui.Confirm(FindForm(), "Delete " + modifier.Name + "?", "Delete Modifier"))
                {
                    Services.Menu.DeleteModifier(CurrentUser, modifier);
                    FinishModifierChange(modifier.Name + " was deleted.");
                }
            });
        }

        // ---------- Price history ----------

        private void cboPriceHistoryItem_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Run(LoadPriceHistory);
        }
    }
}
