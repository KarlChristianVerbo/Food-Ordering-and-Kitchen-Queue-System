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
    public partial class CashierOrderUC : PageBase
    {
        private static readonly Color DarkGreen = Color.FromArgb(0, 64, 0);

        private readonly GridBinder<MenuItem> menuItems;
        private readonly GridBinder<OrderItem> cartItems;
        private readonly int? orderIdToEdit;
        private int? categoryId;
        private SystemSettings settings;
        private List<Modifier> modifiers;
        private Order order;
        private bool hasUnsavedChanges;
        private bool isShowingOrder;

        public CashierOrderUC()
        {
            InitializeComponent();
            ResponsiveLayout.ShareWidth(this, grpOrderType, lblSearchMenu, txtSearchMenu, flpCategories, pnlMenuItems,
                grpItemOptions, pnlCart);
            ResponsiveLayout.ShareWidth(pnlCart, btnCancelOrder, btnClearOrder);
            GrowPictureWithWindow();

            menuItems = new GridBinder<MenuItem>(dgvMenuItems, item => item.MenuItemId,
                item => new object[] { MenuPhoto.ToThumbnail(item.Photo), item.Name, Money.Format(item.Price) }) { SelectFirst = true };
            menuItems.SelectedChanged += (sender, e) => ShowItemOptions();

            cartItems = new GridBinder<OrderItem>(dgvCart, item => item,
                item => new object[] { item.ItemName, item.Quantity, item.Details, Money.Format(item.LineTotal) });
        }

        /// <summary>Opens an order that was already sent, to add or remove items.</summary>
        public CashierOrderUC(int orderId) : this()
        {
            orderIdToEdit = orderId;
        }

        /// <summary>On a bigger window, half of the extra height goes to the picture and half to the modifiers.</summary>
        private void GrowPictureWithWindow()
        {
            int groupHeight = grpItemOptions.Height;
            int pictureHeight = picSelectedItem.Height;
            int modifiersHeight = clbModifiers.Height;
            var below = new Control[] { lblSize, cboSize, lblModifiers, clbModifiers }
                .Select(control => new { Control = control, control.Top }).ToList();

            grpItemOptions.SizeChanged += (sender, e) =>
            {
                int extra = Math.Max(0, grpItemOptions.Height - groupHeight);
                picSelectedItem.Height = pictureHeight + extra / 2;
                below.ForEach(place => place.Control.Top = place.Top + extra / 2);
                clbModifiers.Height = modifiersHeight + extra - extra / 2;
            };
        }

        public override void LoadPage()
        {
            settings = Services.Settings.GetSettings();
            modifiers = Services.Menu.GetModifiers();
            numQuantity.Maximum = settings.MaxQuantityPerItem;
            Ui.SetEnumOptions<DiscountKind>(cboDiscount);
            CreateCategoryButtons();

            // Show an empty order first, so the page still works when the order cannot be opened.
            ShowOrder(Services.Orders.StartOrder());
            LoadMenuItems();
            if (orderIdToEdit != null)
            {
                ShowOrder(Services.Orders.GetOrder(orderIdToEdit.Value));
            }
            txtSearchMenu.Select();
        }

        public override bool CanLeave()
        {
            return !hasUnsavedChanges || !order.ActiveItems.Any()
                || Ui.Confirm(FindForm(), "The order on the screen is not sent yet. Discard the changes?", "Order not sent");
        }

        public override bool HandleShortcut(Keys keys)
        {
            switch (keys)
            {
                case Keys.Control | Keys.F: txtSearchMenu.Focus(); txtSearchMenu.SelectAll(); return true;
                case Keys.Control | Keys.N: btnClearOrder.PerformClick(); return true;
                case Keys.F8: btnAddToCart.PerformClick(); return true;
                case Keys.F9: btnSendToKitchen.PerformClick(); return true;
                case Keys.F10: btnPay.PerformClick(); return true;
                default: return false;
            }
        }

        private void CreateCategoryButtons()
        {
            while (flpCategories.Controls.Count > 0)
            {
                flpCategories.Controls[0].Dispose();
            }

            AddCategoryButton("All", null);
            foreach (MenuCategory category in Services.Menu.GetCategories(true))
            {
                AddCategoryButton(category.Name, category.CategoryId);
            }
            HighlightCategory();
        }

        private void AddCategoryButton(string text, int? id)
        {
            var button = new Button
            {
                Text = text,
                Tag = id,
                AutoSize = true,
                MinimumSize = new Size(72, 26),
                Margin = new Padding(2),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseMnemonic = false,
                Font = new Font("Georgia", 9F, FontStyle.Bold)
            };
            button.FlatAppearance.BorderColor = DarkGreen;
            button.Click += (sender, e) =>
            {
                categoryId = id;
                HighlightCategory();
                Run(LoadMenuItems);
            };
            flpCategories.Controls.Add(button);
        }

        private void HighlightCategory()
        {
            foreach (Button button in flpCategories.Controls)
            {
                bool isSelected = (int?)button.Tag == categoryId;
                button.BackColor = isSelected ? DarkGreen : Color.White;
                button.ForeColor = isSelected ? Color.White : DarkGreen;
            }
        }

        private void LoadMenuItems()
        {
            menuItems.Fill(Services.Menu.GetItems(txtSearchMenu.Text, categoryId, true));
        }

        private void ShowItemOptions()
        {
            MenuItem item = menuItems.Selected;
            lblSelectedItem.Text = item == null ? "Select an item from the list" : item.Name;
            picSelectedItem.Image?.Dispose();
            picSelectedItem.Image = MenuPhoto.ToImage(item?.Photo);
            numQuantity.Value = 1;
            txtInstructions.Clear();
            btnAddToCart.Enabled = item != null;

            List<Modifier> choices = item == null ? new List<Modifier>() : modifiers.Where(m => m.AppliesTo(item)).ToList();
            List<Modifier> sizes = choices.Where(m => m.Type == ModifierType.Size).ToList();
            Ui.SetOptions(cboSize, new[] { new Option<Modifier>("Regular", null) }
                .Concat(sizes.Select(size => new Option<Modifier>(size.ToString(), size))));
            cboSize.Enabled = sizes.Count > 0;

            clbModifiers.Items.Clear();
            clbModifiers.Items.AddRange(choices.Where(m => m.Type != ModifierType.Size).ToArray<object>());
        }

        private void AddSelectedItem()
        {
            MenuItem menuItem = menuItems.Selected;
            if (menuItem == null)
            {
                throw new BusinessRuleException("Please select an item from the list.");
            }

            List<Modifier> chosen = clbModifiers.CheckedItems.Cast<Modifier>().ToList();
            Modifier size = Ui.GetValue<Modifier>(cboSize);
            if (size != null)
            {
                chosen.Insert(0, size);
            }

            var item = new OrderItem(menuItem, (int)numQuantity.Value, chosen, txtInstructions.Text);
            OrderItem duplicate = order.FindDuplicate(item);
            if (duplicate != null && !Ui.Confirm(FindForm(),
                "The cart already has " + duplicate + ".\n\nAdd " + item.Quantity + " more?", "Item already in the cart"))
            {
                return;
            }

            order.AddItem(item, settings.MaxQuantityPerItem);
            CartChanged();
            ShowItemOptions();
        }

        private void ChangeSelectedQuantity(int difference)
        {
            OrderItem item = GetSelectedCartItem();
            order.ChangeQuantity(item, item.Quantity + difference, settings.MaxQuantityPerItem);
            CartChanged();
        }

        private OrderItem GetSelectedCartItem()
        {
            OrderItem item = cartItems.Selected;
            if (item == null)
            {
                throw new BusinessRuleException("Please select an item in the cart.");
            }
            return item;
        }

        private void CartChanged()
        {
            hasUnsavedChanges = true;
            RefreshCart();
        }

        private void RefreshCart()
        {
            order.Recalculate(Services.Calculator);
            cartItems.Fill(order.ActiveItems);

            OrderTotals totals = order.Totals;
            lblSubtotal.Text = Money.Format(totals.Subtotal);
            lblDiscount.Text = "- " + Money.Format(totals.Discount);
            lblServiceChargeCaption.Text = "Service (" + order.Pricing.ServiceChargeRate.ToString("0.##") + "%)";
            lblServiceCharge.Text = Money.Format(totals.ServiceCharge);
            lblTaxCaption.Text = "Tax (" + order.Pricing.TaxRate.ToString("0.##") + "%"
                + (order.Pricing.PricesIncludeTax ? " included)" : ")");
            lblTax.Text = Money.Format(totals.Tax);
            lblTotal.Text = Money.Format(totals.Total);
        }

        private void ShowOrder(Order newOrder)
        {
            order = newOrder;
            isShowingOrder = true;

            Ui.SetOptions(cboTableNumber, new[] { new Option<int?>(string.Empty, null) }
                .Concat(Services.Orders.GetTables().Select(table =>
                    new Option<int?>(table.TableNumber + (table.IsOccupied ? " (in use)" : string.Empty), table.TableId))));
            cboTableNumber.DropDownWidth = 110;
            Ui.SetValue(cboTableNumber, order.TableId);
            rdoDineIn.Checked = order.Type == OrderType.DineIn;
            rdoTakeout.Checked = order.Type == OrderType.Takeout;
            rdoPickup.Checked = order.Type == OrderType.Pickup;
            txtCustomerName.Text = order.CustomerName;
            Ui.SetValue(cboDiscount, order.Discount.Kind);

            lblTitle.Text = order.IsSaved ? "Edit Order" : "New Order";
            lblOrderNumber.Text = "Order #: " + (order.IsSaved ? order.OrderNumber : "NEW");
            btnSendToKitchen.Text = order.IsSaved ? "Save Changes (F9)" : "Send to Kitchen (F9)";
            cboTableNumber.Enabled = order.Type == OrderType.DineIn;

            isShowingOrder = false;
            hasUnsavedChanges = false;
            RefreshCart();
        }

        private void ReadOrderDetails()
        {
            order.Type = rdoDineIn.Checked ? OrderType.DineIn : rdoTakeout.Checked ? OrderType.Takeout : OrderType.Pickup;
            order.TableId = order.Type == OrderType.DineIn ? Ui.GetValue<int?>(cboTableNumber) : null;
            order.CustomerName = txtCustomerName.Text;
            Services.Orders.Validate(order);
        }

        /// <summary>Two orders on one table are allowed, but only when the cashier means it.</summary>
        private bool ConfirmTable()
        {
            Table table = Services.Orders.GetTables().FirstOrDefault(t => t.TableId == order.TableId);
            return order.IsSaved || table == null || !table.IsOccupied
                || Ui.Confirm(FindForm(), "Table " + table.TableNumber + " already has an active order. Use it again?", "Table in use");
        }

        private void SaveOrder()
        {
            if (!order.IsSaved)
            {
                Services.Orders.CreateOrder(CurrentUser, order);
            }
            else if (hasUnsavedChanges)
            {
                Services.Orders.UpdateOrder(CurrentUser, order);
            }
            hasUnsavedChanges = false;
        }

        private void StartNewOrder()
        {
            txtSearchMenu.Clear();
            ShowOrder(Services.Orders.StartOrder());
            txtSearchMenu.Focus();
        }

        private void btnSendToKitchen_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                ReadOrderDetails();
                if (!ConfirmTable())
                {
                    return;
                }

                bool wasSaved = order.IsSaved;
                SaveOrder();
                Ui.ShowInfo(FindForm(), "Order " + order.OrderNumber
                    + (wasSaved ? " was updated." : " was sent to the kitchen.") + "\nTotal: " + Money.Format(order.Totals.Total));
                StartNewOrder();
            });
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                ReadOrderDetails();
                if (!ConfirmTable())
                {
                    return;
                }

                // The order is sent to the kitchen when the payment is confirmed.
                using (var paymentForm = new FrmPayment(Services, CurrentUser, order, SaveOrder))
                {
                    if (paymentForm.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        StartNewOrder();
                    }
                    else if (order.IsSaved && !hasUnsavedChanges)
                    {
                        ShowOrder(Services.Orders.GetOrder(order.OrderId));
                    }
                }
            });
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                bool isCancelled = order.IsSaved
                    ? OrderActions.Cancel(FindForm(), Services, CurrentUser, order)
                    : !order.ActiveItems.Any() || Ui.Confirm(FindForm(), "Remove all items from the cart?", "Cancel Order");
                if (isCancelled)
                {
                    StartNewOrder();
                }
            });
        }

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            if (CanLeave())
            {
                Run(StartNewOrder);
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            Run(AddSelectedItem);
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            ShowItemOptions();
        }

        private void btnIncreaseQty_Click(object sender, EventArgs e)
        {
            Run(() => ChangeSelectedQuantity(1));
        }

        private void btnDecreaseQty_Click(object sender, EventArgs e)
        {
            Run(() => ChangeSelectedQuantity(-1));
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                OrderItem item = GetSelectedCartItem();
                if (Ui.Confirm(FindForm(), "Remove " + item + "?", "Remove Item"))
                {
                    order.RemoveItem(item);
                    CartChanged();
                }
            });
        }

        private void txtSearchMenu_TextChanged(object sender, EventArgs e)
        {
            Run(LoadMenuItems);
        }

        private void txtSearchMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnAddToCart.PerformClick();
            }
            else if (e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;
                dgvMenuItems.Focus();
            }
        }

        private void dgvMenuItems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Run(AddSelectedItem);
            }
        }

        private void cboDiscount_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Run(() =>
            {
                DiscountKind kind = Ui.GetValue<DiscountKind>(cboDiscount);
                decimal? promoRate = 0;
                if (kind == DiscountKind.Promo)
                {
                    promoRate = FrmPrompt.AskNumber(FindForm(), "Promo Discount",
                        "Discount in percent (up to " + settings.MaxPromoDiscountRate.ToString("0.##") + "%)",
                        settings.MaxPromoDiscountRate);
                }
                if (promoRate != null)
                {
                    order.ApplyDiscount(DiscountPolicy.Create(kind, settings, promoRate.Value));
                    CartChanged();
                }
            });
            Ui.SetValue(cboDiscount, order.Discount.Kind);
        }

        private void OrderDetails_Changed(object sender, EventArgs e)
        {
            if (!isShowingOrder)
            {
                cboTableNumber.Enabled = rdoDineIn.Checked;
                hasUnsavedChanges = true;
            }
        }
    }
}
