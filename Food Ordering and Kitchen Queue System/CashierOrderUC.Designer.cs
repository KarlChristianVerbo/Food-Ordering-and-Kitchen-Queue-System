namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class CashierOrderUC
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.components = new System.ComponentModel.Container();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblOrderNumber = new System.Windows.Forms.Label();
            this.grpOrderType = new System.Windows.Forms.GroupBox();
            this.rdoDineIn = new System.Windows.Forms.RadioButton();
            this.rdoTakeout = new System.Windows.Forms.RadioButton();
            this.rdoPickup = new System.Windows.Forms.RadioButton();
            this.lblTableNumber = new System.Windows.Forms.Label();
            this.cboTableNumber = new System.Windows.Forms.ComboBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblSearchMenu = new System.Windows.Forms.Label();
            this.txtSearchMenu = new System.Windows.Forms.TextBox();
            this.flpCategories = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCategoryAll = new System.Windows.Forms.Button();
            this.btnCategoryMeals = new System.Windows.Forms.Button();
            this.btnCategoryDrinks = new System.Windows.Forms.Button();
            this.btnCategoryDesserts = new System.Windows.Forms.Button();
            this.btnCategorySnacks = new System.Windows.Forms.Button();
            this.pnlMenuItems = new System.Windows.Forms.Panel();
            this.dgvMenuItems = new System.Windows.Forms.DataGridView();
            this.colMenuItemsPhoto = new System.Windows.Forms.DataGridViewImageColumn();
            this.colMenuItemsItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMenuItemsPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpItemOptions = new System.Windows.Forms.GroupBox();
            this.picSelectedItem = new System.Windows.Forms.PictureBox();
            this.lblSelectedItem = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblSize = new System.Windows.Forms.Label();
            this.cboSize = new System.Windows.Forms.ComboBox();
            this.lblModifiers = new System.Windows.Forms.Label();
            this.clbModifiers = new System.Windows.Forms.CheckedListBox();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.txtInstructions = new System.Windows.Forms.TextBox();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.btnClearSelection = new System.Windows.Forms.Button();
            this.pnlCart = new System.Windows.Forms.Panel();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.colCartItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartDetails = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnIncreaseQty = new System.Windows.Forms.Button();
            this.btnDecreaseQty = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.lblSubtotalCaption = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDiscountCaption = new System.Windows.Forms.Label();
            this.lblServiceChargeCaption = new System.Windows.Forms.Label();
            this.cboDiscount = new System.Windows.Forms.ComboBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblServiceCharge = new System.Windows.Forms.Label();
            this.lblTaxCaption = new System.Windows.Forms.Label();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnSendToKitchen = new System.Windows.Forms.Button();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnClearOrder = new System.Windows.Forms.Button();
            this.toolTipMain = new System.Windows.Forms.ToolTip(this.components);
            this.grpOrderType.SuspendLayout();
            this.flpCategories.SuspendLayout();
            this.pnlMenuItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuItems)).BeginInit();
            this.grpItemOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSelectedItem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.pnlCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.DimGray;
            this.lblWelcome.Location = new System.Drawing.Point(32, 18);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(143, 18);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Cashier";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(28, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(134, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "New Order";
            // 
            // lblOrderNumber
            // 
            this.lblOrderNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOrderNumber.Font = new System.Drawing.Font("Georgia", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblOrderNumber.Location = new System.Drawing.Point(760, 45);
            this.lblOrderNumber.Name = "lblOrderNumber";
            this.lblOrderNumber.Size = new System.Drawing.Size(225, 22);
            this.lblOrderNumber.TabIndex = 2;
            this.lblOrderNumber.Text = "Order #: NEW";
            this.lblOrderNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpOrderType
            // 
            this.grpOrderType.Controls.Add(this.rdoDineIn);
            this.grpOrderType.Controls.Add(this.rdoTakeout);
            this.grpOrderType.Controls.Add(this.rdoPickup);
            this.grpOrderType.Controls.Add(this.lblTableNumber);
            this.grpOrderType.Controls.Add(this.cboTableNumber);
            this.grpOrderType.Controls.Add(this.lblCustomerName);
            this.grpOrderType.Controls.Add(this.txtCustomerName);
            this.grpOrderType.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpOrderType.Location = new System.Drawing.Point(20, 80);
            this.grpOrderType.Name = "grpOrderType";
            this.grpOrderType.Size = new System.Drawing.Size(315, 115);
            this.grpOrderType.TabIndex = 3;
            this.grpOrderType.TabStop = false;
            this.grpOrderType.Text = "Order Type";
            // 
            // rdoDineIn
            // 
            this.rdoDineIn.AutoSize = true;
            this.rdoDineIn.Checked = true;
            this.rdoDineIn.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoDineIn.Location = new System.Drawing.Point(15, 25);
            this.rdoDineIn.Name = "rdoDineIn";
            this.rdoDineIn.Size = new System.Drawing.Size(84, 22);
            this.rdoDineIn.TabIndex = 0;
            this.rdoDineIn.TabStop = true;
            this.rdoDineIn.Text = "Dine-in";
            this.rdoDineIn.UseVisualStyleBackColor = true;
            this.rdoDineIn.CheckedChanged += new System.EventHandler(this.OrderDetails_Changed);
            // 
            // rdoTakeout
            // 
            this.rdoTakeout.AutoSize = true;
            this.rdoTakeout.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoTakeout.Location = new System.Drawing.Point(110, 25);
            this.rdoTakeout.Name = "rdoTakeout";
            this.rdoTakeout.Size = new System.Drawing.Size(84, 22);
            this.rdoTakeout.TabIndex = 1;
            this.rdoTakeout.Text = "Takeout";
            this.rdoTakeout.UseVisualStyleBackColor = true;
            this.rdoTakeout.CheckedChanged += new System.EventHandler(this.OrderDetails_Changed);
            // 
            // rdoPickup
            // 
            this.rdoPickup.AutoSize = true;
            this.rdoPickup.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoPickup.Location = new System.Drawing.Point(215, 25);
            this.rdoPickup.Name = "rdoPickup";
            this.rdoPickup.Size = new System.Drawing.Size(75, 22);
            this.rdoPickup.TabIndex = 2;
            this.rdoPickup.Text = "Pickup";
            this.rdoPickup.UseVisualStyleBackColor = true;
            this.rdoPickup.CheckedChanged += new System.EventHandler(this.OrderDetails_Changed);
            // 
            // lblTableNumber
            // 
            this.lblTableNumber.AutoSize = true;
            this.lblTableNumber.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTableNumber.Location = new System.Drawing.Point(12, 55);
            this.lblTableNumber.Name = "lblTableNumber";
            this.lblTableNumber.Size = new System.Drawing.Size(66, 18);
            this.lblTableNumber.TabIndex = 3;
            this.lblTableNumber.Text = "Table #";
            // 
            // cboTableNumber
            // 
            this.cboTableNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTableNumber.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTableNumber.FormattingEnabled = true;
            this.cboTableNumber.Items.AddRange(new object[] {
            "T1",
            "T2",
            "T3",
            "T4",
            "T5",
            "T6",
            "T7",
            "T8"});
            this.cboTableNumber.Location = new System.Drawing.Point(15, 75);
            this.cboTableNumber.Name = "cboTableNumber";
            this.cboTableNumber.Size = new System.Drawing.Size(100, 28);
            this.cboTableNumber.TabIndex = 4;
            this.cboTableNumber.SelectionChangeCommitted += new System.EventHandler(this.OrderDetails_Changed);
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerName.Location = new System.Drawing.Point(127, 55);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(194, 18);
            this.lblCustomerName.TabIndex = 5;
            this.lblCustomerName.Text = "Customer / Pickup Name";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCustomerName.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerName.Location = new System.Drawing.Point(130, 75);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(170, 27);
            this.txtCustomerName.TabIndex = 6;
            this.txtCustomerName.TextChanged += new System.EventHandler(this.OrderDetails_Changed);
            // 
            // lblSearchMenu
            // 
            this.lblSearchMenu.AutoSize = true;
            this.lblSearchMenu.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchMenu.Location = new System.Drawing.Point(18, 203);
            this.lblSearchMenu.Name = "lblSearchMenu";
            this.lblSearchMenu.Size = new System.Drawing.Size(177, 18);
            this.lblSearchMenu.TabIndex = 4;
            this.lblSearchMenu.Text = "Search Item (Ctrl+F)";
            // 
            // txtSearchMenu
            // 
            this.txtSearchMenu.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchMenu.Location = new System.Drawing.Point(20, 223);
            this.txtSearchMenu.Name = "txtSearchMenu";
            this.txtSearchMenu.Size = new System.Drawing.Size(315, 27);
            this.txtSearchMenu.TabIndex = 5;
            this.txtSearchMenu.TextChanged += new System.EventHandler(this.txtSearchMenu_TextChanged);
            this.txtSearchMenu.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchMenu_KeyDown);
            // 
            // flpCategories
            // 
            this.flpCategories.Controls.Add(this.btnCategoryAll);
            this.flpCategories.Controls.Add(this.btnCategoryMeals);
            this.flpCategories.Controls.Add(this.btnCategoryDrinks);
            this.flpCategories.Controls.Add(this.btnCategoryDesserts);
            this.flpCategories.Controls.Add(this.btnCategorySnacks);
            this.flpCategories.AutoScroll = true;
            this.flpCategories.Location = new System.Drawing.Point(20, 257);
            this.flpCategories.Name = "flpCategories";
            this.flpCategories.Size = new System.Drawing.Size(315, 75);
            this.flpCategories.TabIndex = 6;
            // 
            // btnCategoryAll
            // 
            this.btnCategoryAll.BackColor = System.Drawing.Color.White;
            this.btnCategoryAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategoryAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategoryAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryAll.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategoryAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategoryAll.Location = new System.Drawing.Point(3, 3);
            this.btnCategoryAll.Name = "btnCategoryAll";
            this.btnCategoryAll.Size = new System.Drawing.Size(96, 30);
            this.btnCategoryAll.TabIndex = 0;
            this.btnCategoryAll.Text = "All";
            this.btnCategoryAll.UseVisualStyleBackColor = false;
            // 
            // btnCategoryMeals
            // 
            this.btnCategoryMeals.BackColor = System.Drawing.Color.White;
            this.btnCategoryMeals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategoryMeals.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategoryMeals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryMeals.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategoryMeals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategoryMeals.Location = new System.Drawing.Point(105, 3);
            this.btnCategoryMeals.Name = "btnCategoryMeals";
            this.btnCategoryMeals.Size = new System.Drawing.Size(96, 30);
            this.btnCategoryMeals.TabIndex = 1;
            this.btnCategoryMeals.Text = "Meals";
            this.btnCategoryMeals.UseVisualStyleBackColor = false;
            // 
            // btnCategoryDrinks
            // 
            this.btnCategoryDrinks.BackColor = System.Drawing.Color.White;
            this.btnCategoryDrinks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategoryDrinks.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategoryDrinks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryDrinks.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategoryDrinks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategoryDrinks.Location = new System.Drawing.Point(207, 3);
            this.btnCategoryDrinks.Name = "btnCategoryDrinks";
            this.btnCategoryDrinks.Size = new System.Drawing.Size(96, 30);
            this.btnCategoryDrinks.TabIndex = 2;
            this.btnCategoryDrinks.Text = "Drinks";
            this.btnCategoryDrinks.UseVisualStyleBackColor = false;
            // 
            // btnCategoryDesserts
            // 
            this.btnCategoryDesserts.BackColor = System.Drawing.Color.White;
            this.btnCategoryDesserts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategoryDesserts.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategoryDesserts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryDesserts.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategoryDesserts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategoryDesserts.Location = new System.Drawing.Point(3, 39);
            this.btnCategoryDesserts.Name = "btnCategoryDesserts";
            this.btnCategoryDesserts.Size = new System.Drawing.Size(96, 30);
            this.btnCategoryDesserts.TabIndex = 3;
            this.btnCategoryDesserts.Text = "Desserts";
            this.btnCategoryDesserts.UseVisualStyleBackColor = false;
            // 
            // btnCategorySnacks
            // 
            this.btnCategorySnacks.BackColor = System.Drawing.Color.White;
            this.btnCategorySnacks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCategorySnacks.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategorySnacks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategorySnacks.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategorySnacks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCategorySnacks.Location = new System.Drawing.Point(105, 39);
            this.btnCategorySnacks.Name = "btnCategorySnacks";
            this.btnCategorySnacks.Size = new System.Drawing.Size(96, 30);
            this.btnCategorySnacks.TabIndex = 4;
            this.btnCategorySnacks.Text = "Snacks";
            this.btnCategorySnacks.UseVisualStyleBackColor = false;
            // 
            // pnlMenuItems
            // 
            this.pnlMenuItems.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlMenuItems.BackColor = System.Drawing.Color.White;
            this.pnlMenuItems.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMenuItems.Controls.Add(this.dgvMenuItems);
            this.pnlMenuItems.Location = new System.Drawing.Point(20, 337);
            this.pnlMenuItems.Name = "pnlMenuItems";
            this.pnlMenuItems.Size = new System.Drawing.Size(315, 296);
            this.pnlMenuItems.TabIndex = 7;
            // 
            // dgvMenuItems
            // 
            this.dgvMenuItems.AllowUserToAddRows = false;
            this.dgvMenuItems.AllowUserToDeleteRows = false;
            this.dgvMenuItems.AllowUserToResizeRows = false;
            this.dgvMenuItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMenuItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvMenuItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMenuItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMenuItems.ColumnHeadersHeight = 36;
            this.dgvMenuItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMenuItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMenuItemsPhoto,
            this.colMenuItemsItem,
            this.colMenuItemsPrice});
            this.dgvMenuItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMenuItems.EnableHeadersVisualStyles = false;
            this.dgvMenuItems.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMenuItems.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvMenuItems.Location = new System.Drawing.Point(0, 0);
            this.dgvMenuItems.MultiSelect = false;
            this.dgvMenuItems.Name = "dgvMenuItems";
            this.dgvMenuItems.ReadOnly = true;
            this.dgvMenuItems.RowHeadersVisible = false;
            this.dgvMenuItems.RowHeadersWidth = 51;
            this.dgvMenuItems.RowTemplate.Height = 46;
            this.dgvMenuItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenuItems.Size = new System.Drawing.Size(313, 294);
            this.dgvMenuItems.TabIndex = 0;
            this.dgvMenuItems.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMenuItems_CellDoubleClick);
            // 
            // colMenuItemsPhoto
            // 
            this.colMenuItemsPhoto.FillWeight = 60F;
            this.colMenuItemsPhoto.HeaderText = "Picture";
            this.colMenuItemsPhoto.MinimumWidth = 6;
            this.colMenuItemsPhoto.Name = "colMenuItemsPhoto";
            this.colMenuItemsPhoto.ReadOnly = true;
            // 
            // colMenuItemsItem
            // 
            this.colMenuItemsItem.FillWeight = 130F;
            this.colMenuItemsItem.HeaderText = "Menu Item";
            this.colMenuItemsItem.MinimumWidth = 6;
            this.colMenuItemsItem.Name = "colMenuItemsItem";
            this.colMenuItemsItem.ReadOnly = true;
            // 
            // colMenuItemsPrice
            // 
            this.colMenuItemsPrice.FillWeight = 70F;
            this.colMenuItemsPrice.HeaderText = "Price";
            this.colMenuItemsPrice.MinimumWidth = 6;
            this.colMenuItemsPrice.Name = "colMenuItemsPrice";
            this.colMenuItemsPrice.ReadOnly = true;
            // 
            // grpItemOptions
            // 
            this.grpItemOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.grpItemOptions.Controls.Add(this.picSelectedItem);
            this.grpItemOptions.Controls.Add(this.lblSelectedItem);
            this.grpItemOptions.Controls.Add(this.lblQuantity);
            this.grpItemOptions.Controls.Add(this.numQuantity);
            this.grpItemOptions.Controls.Add(this.lblSize);
            this.grpItemOptions.Controls.Add(this.cboSize);
            this.grpItemOptions.Controls.Add(this.lblModifiers);
            this.grpItemOptions.Controls.Add(this.clbModifiers);
            this.grpItemOptions.Controls.Add(this.lblInstructions);
            this.grpItemOptions.Controls.Add(this.txtInstructions);
            this.grpItemOptions.Controls.Add(this.btnAddToCart);
            this.grpItemOptions.Controls.Add(this.btnClearSelection);
            this.grpItemOptions.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpItemOptions.Location = new System.Drawing.Point(350, 80);
            this.grpItemOptions.Name = "grpItemOptions";
            this.grpItemOptions.Size = new System.Drawing.Size(250, 553);
            this.grpItemOptions.TabIndex = 8;
            this.grpItemOptions.TabStop = false;
            this.grpItemOptions.Text = "Item Options";
            // 
            // picSelectedItem
            // 
            this.picSelectedItem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.picSelectedItem.BackColor = System.Drawing.Color.White;
            this.picSelectedItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picSelectedItem.Location = new System.Drawing.Point(125, 64);
            this.picSelectedItem.Name = "picSelectedItem";
            this.picSelectedItem.Size = new System.Drawing.Size(110, 78);
            this.picSelectedItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSelectedItem.TabStop = false;
            // 
            // lblSelectedItem
            // 
            this.lblSelectedItem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSelectedItem.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblSelectedItem.Location = new System.Drawing.Point(12, 28);
            this.lblSelectedItem.Name = "lblSelectedItem";
            this.lblSelectedItem.Size = new System.Drawing.Size(225, 36);
            this.lblSelectedItem.TabIndex = 0;
            this.lblSelectedItem.Text = "Select an item from the list";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.Location = new System.Drawing.Point(12, 70);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(74, 18);
            this.lblQuantity.TabIndex = 1;
            this.lblQuantity.Text = "Quantity";
            // 
            // numQuantity
            // 
            this.numQuantity.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numQuantity.Location = new System.Drawing.Point(15, 90);
            this.numQuantity.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(100, 27);
            this.numQuantity.TabIndex = 2;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSize.Location = new System.Drawing.Point(12, 125);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(40, 18);
            this.lblSize.TabIndex = 3;
            this.lblSize.Text = "Size";
            // 
            // cboSize
            // 
            this.cboSize.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSize.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSize.FormattingEnabled = true;
            this.cboSize.Items.AddRange(new object[] {
            "Regular",
            "Medium",
            "Large"});
            this.cboSize.Location = new System.Drawing.Point(15, 145);
            this.cboSize.Name = "cboSize";
            this.cboSize.Size = new System.Drawing.Size(220, 28);
            this.cboSize.TabIndex = 4;
            // 
            // lblModifiers
            // 
            this.lblModifiers.AutoSize = true;
            this.lblModifiers.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModifiers.Location = new System.Drawing.Point(12, 182);
            this.lblModifiers.Name = "lblModifiers";
            this.lblModifiers.Size = new System.Drawing.Size(168, 18);
            this.lblModifiers.TabIndex = 5;
            this.lblModifiers.Text = "Add-ons / Modifiers";
            // 
            // clbModifiers
            // 
            this.clbModifiers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.clbModifiers.CheckOnClick = true;
            this.clbModifiers.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clbModifiers.FormattingEnabled = true;
            this.clbModifiers.Items.AddRange(new object[] {
            "Extra Rice",
            "Extra Cheese",
            "No Onions",
            "Less Ice",
            "Spicy"});
            this.clbModifiers.IntegralHeight = false;
            this.clbModifiers.Location = new System.Drawing.Point(15, 202);
            this.clbModifiers.Name = "clbModifiers";
            this.clbModifiers.Size = new System.Drawing.Size(220, 130);
            this.clbModifiers.TabIndex = 6;
            // 
            // lblInstructions
            // 
            this.lblInstructions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.Location = new System.Drawing.Point(12, 342);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(177, 18);
            this.lblInstructions.TabIndex = 7;
            this.lblInstructions.Text = "Special Instructions";
            // 
            // txtInstructions
            // 
            this.txtInstructions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInstructions.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInstructions.Location = new System.Drawing.Point(15, 362);
            this.txtInstructions.Multiline = true;
            this.txtInstructions.Name = "txtInstructions";
            this.txtInstructions.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInstructions.Size = new System.Drawing.Size(220, 75);
            this.txtInstructions.TabIndex = 8;
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToCart.FlatAppearance.BorderSize = 0;
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(15, 450);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(220, 42);
            this.btnAddToCart.TabIndex = 9;
            this.btnAddToCart.Text = "Add to Cart (F8)";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // btnClearSelection
            // 
            this.btnClearSelection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearSelection.BackColor = System.Drawing.Color.White;
            this.btnClearSelection.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearSelection.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnClearSelection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSelection.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearSelection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnClearSelection.Location = new System.Drawing.Point(15, 500);
            this.btnClearSelection.Name = "btnClearSelection";
            this.btnClearSelection.Size = new System.Drawing.Size(220, 34);
            this.btnClearSelection.TabIndex = 10;
            this.btnClearSelection.Text = "Clear";
            this.btnClearSelection.UseVisualStyleBackColor = false;
            this.btnClearSelection.Click += new System.EventHandler(this.btnClearSelection_Click);
            // 
            // pnlCart
            // 
            this.pnlCart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlCart.BackColor = System.Drawing.Color.White;
            this.pnlCart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCart.Controls.Add(this.lblCartTitle);
            this.pnlCart.Controls.Add(this.dgvCart);
            this.pnlCart.Controls.Add(this.btnIncreaseQty);
            this.pnlCart.Controls.Add(this.btnDecreaseQty);
            this.pnlCart.Controls.Add(this.btnRemoveItem);
            this.pnlCart.Controls.Add(this.lblSubtotalCaption);
            this.pnlCart.Controls.Add(this.lblSubtotal);
            this.pnlCart.Controls.Add(this.lblDiscountCaption);
            this.pnlCart.Controls.Add(this.lblServiceChargeCaption);
            this.pnlCart.Controls.Add(this.cboDiscount);
            this.pnlCart.Controls.Add(this.lblDiscount);
            this.pnlCart.Controls.Add(this.lblServiceCharge);
            this.pnlCart.Controls.Add(this.lblTaxCaption);
            this.pnlCart.Controls.Add(this.lblTax);
            this.pnlCart.Controls.Add(this.lblTotalCaption);
            this.pnlCart.Controls.Add(this.lblTotal);
            this.pnlCart.Controls.Add(this.btnSendToKitchen);
            this.pnlCart.Controls.Add(this.btnPay);
            this.pnlCart.Controls.Add(this.btnCancelOrder);
            this.pnlCart.Controls.Add(this.btnClearOrder);
            this.pnlCart.Location = new System.Drawing.Point(615, 80);
            this.pnlCart.Name = "pnlCart";
            this.pnlCart.Size = new System.Drawing.Size(370, 553);
            this.pnlCart.TabIndex = 9;
            // 
            // lblCartTitle
            // 
            this.lblCartTitle.AutoSize = true;
            this.lblCartTitle.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartTitle.Location = new System.Drawing.Point(10, 10);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.Size = new System.Drawing.Size(80, 16);
            this.lblCartTitle.TabIndex = 0;
            this.lblCartTitle.Text = "ORDER CART";
            // 
            // dgvCart
            // 
            this.dgvCart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.AllowUserToResizeRows = false;
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCart.ColumnHeadersHeight = 36;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCartItem,
            this.colCartQty,
            this.colCartDetails,
            this.colCartAmount});
            this.dgvCart.EnableHeadersVisualStyles = false;
            this.dgvCart.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvCart.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvCart.Location = new System.Drawing.Point(0, 35);
            this.dgvCart.MultiSelect = false;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.RowTemplate.Height = 28;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(368, 174);
            this.dgvCart.TabIndex = 1;
            // 
            // colCartItem
            // 
            this.colCartItem.FillWeight = 100F;
            this.colCartItem.HeaderText = "Item";
            this.colCartItem.MinimumWidth = 6;
            this.colCartItem.Name = "colCartItem";
            this.colCartItem.ReadOnly = true;
            // 
            // colCartQty
            // 
            this.colCartQty.FillWeight = 42F;
            this.colCartQty.HeaderText = "Qty";
            this.colCartQty.MinimumWidth = 6;
            this.colCartQty.Name = "colCartQty";
            this.colCartQty.ReadOnly = true;
            // 
            // colCartDetails
            // 
            this.colCartDetails.FillWeight = 110F;
            this.colCartDetails.HeaderText = "Modifiers / Notes";
            this.colCartDetails.MinimumWidth = 6;
            this.colCartDetails.Name = "colCartDetails";
            this.colCartDetails.ReadOnly = true;
            // 
            // colCartAmount
            // 
            this.colCartAmount.FillWeight = 75F;
            this.colCartAmount.HeaderText = "Amount";
            this.colCartAmount.MinimumWidth = 6;
            this.colCartAmount.Name = "colCartAmount";
            this.colCartAmount.ReadOnly = true;
            // 
            // btnIncreaseQty
            // 
            this.btnIncreaseQty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnIncreaseQty.BackColor = System.Drawing.Color.White;
            this.btnIncreaseQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIncreaseQty.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnIncreaseQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIncreaseQty.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncreaseQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnIncreaseQty.Location = new System.Drawing.Point(10, 216);
            this.btnIncreaseQty.Name = "btnIncreaseQty";
            this.btnIncreaseQty.Size = new System.Drawing.Size(40, 30);
            this.btnIncreaseQty.TabIndex = 2;
            this.btnIncreaseQty.Text = "+";
            this.btnIncreaseQty.UseVisualStyleBackColor = false;
            this.toolTipMain.SetToolTip(this.btnIncreaseQty, "Increase quantity");
            this.btnIncreaseQty.Click += new System.EventHandler(this.btnIncreaseQty_Click);
            // 
            // btnDecreaseQty
            // 
            this.btnDecreaseQty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDecreaseQty.BackColor = System.Drawing.Color.White;
            this.btnDecreaseQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDecreaseQty.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnDecreaseQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDecreaseQty.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDecreaseQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnDecreaseQty.Location = new System.Drawing.Point(55, 216);
            this.btnDecreaseQty.Name = "btnDecreaseQty";
            this.btnDecreaseQty.Size = new System.Drawing.Size(40, 30);
            this.btnDecreaseQty.TabIndex = 3;
            this.btnDecreaseQty.Text = "-";
            this.btnDecreaseQty.UseVisualStyleBackColor = false;
            this.toolTipMain.SetToolTip(this.btnDecreaseQty, "Decrease quantity");
            this.btnDecreaseQty.Click += new System.EventHandler(this.btnDecreaseQty_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemoveItem.BackColor = System.Drawing.Color.Firebrick;
            this.btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.Location = new System.Drawing.Point(100, 216);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(140, 30);
            this.btnRemoveItem.TabIndex = 4;
            this.btnRemoveItem.Text = "Remove Item";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // lblSubtotalCaption
            // 
            this.lblSubtotalCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSubtotalCaption.AutoSize = true;
            this.lblSubtotalCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotalCaption.Location = new System.Drawing.Point(10, 259);
            this.lblSubtotalCaption.Name = "lblSubtotalCaption";
            this.lblSubtotalCaption.Size = new System.Drawing.Size(74, 18);
            this.lblSubtotalCaption.TabIndex = 5;
            this.lblSubtotalCaption.Text = "Subtotal";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtotal.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotal.Location = new System.Drawing.Point(220, 259);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(140, 22);
            this.lblSubtotal.TabIndex = 6;
            this.lblSubtotal.Text = "₱ 0.00";
            this.lblSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDiscountCaption
            // 
            this.lblDiscountCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDiscountCaption.AutoSize = true;
            this.lblDiscountCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscountCaption.Location = new System.Drawing.Point(10, 290);
            this.lblDiscountCaption.Name = "lblDiscountCaption";
            this.lblDiscountCaption.Size = new System.Drawing.Size(74, 18);
            this.lblDiscountCaption.TabIndex = 7;
            this.lblDiscountCaption.Text = "Discount";
            // 
            // lblServiceChargeCaption
            // 
            this.lblServiceChargeCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblServiceChargeCaption.AutoSize = true;
            this.lblServiceChargeCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServiceChargeCaption.Location = new System.Drawing.Point(10, 321);
            this.lblServiceChargeCaption.Name = "lblServiceChargeCaption";
            this.lblServiceChargeCaption.Size = new System.Drawing.Size(74, 18);
            this.lblServiceChargeCaption.TabIndex = 7;
            this.lblServiceChargeCaption.Text = "Service (0%)";
            // 
            // cboDiscount
            // 
            this.cboDiscount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cboDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiscount.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDiscount.FormattingEnabled = true;
            this.cboDiscount.Items.AddRange(new object[] {
            "None",
            "Senior Citizen",
            "PWD",
            "Promo"});
            this.cboDiscount.Location = new System.Drawing.Point(90, 286);
            this.cboDiscount.Name = "cboDiscount";
            this.cboDiscount.Size = new System.Drawing.Size(130, 28);
            this.cboDiscount.TabIndex = 8;
            this.cboDiscount.SelectionChangeCommitted += new System.EventHandler(this.cboDiscount_SelectionChangeCommitted);
            // 
            // lblDiscount
            // 
            this.lblDiscount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDiscount.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscount.Location = new System.Drawing.Point(230, 290);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(130, 22);
            this.lblDiscount.TabIndex = 9;
            this.lblDiscount.Text = "- ₱ 0.00";
            this.lblDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblServiceCharge
            // 
            this.lblServiceCharge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblServiceCharge.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblServiceCharge.Location = new System.Drawing.Point(230, 321);
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Size = new System.Drawing.Size(130, 22);
            this.lblServiceCharge.TabIndex = 9;
            this.lblServiceCharge.Text = "₱ 0.00";
            this.lblServiceCharge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTaxCaption
            // 
            this.lblTaxCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTaxCaption.AutoSize = true;
            this.lblTaxCaption.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTaxCaption.Location = new System.Drawing.Point(10, 352);
            this.lblTaxCaption.Name = "lblTaxCaption";
            this.lblTaxCaption.Size = new System.Drawing.Size(83, 18);
            this.lblTaxCaption.TabIndex = 10;
            this.lblTaxCaption.Text = "Tax (12%)";
            // 
            // lblTax
            // 
            this.lblTax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTax.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTax.Location = new System.Drawing.Point(220, 352);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(140, 22);
            this.lblTax.TabIndex = 11;
            this.lblTax.Text = "₱ 0.00";
            this.lblTax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCaption.Location = new System.Drawing.Point(10, 382);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(68, 26);
            this.lblTotalCaption.TabIndex = 12;
            this.lblTotalCaption.Text = "TOTAL";
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTotal.Location = new System.Drawing.Point(160, 379);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(200, 30);
            this.lblTotal.TabIndex = 13;
            this.lblTotal.Text = "₱ 0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSendToKitchen
            // 
            this.btnSendToKitchen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendToKitchen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnSendToKitchen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendToKitchen.FlatAppearance.BorderSize = 0;
            this.btnSendToKitchen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendToKitchen.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSendToKitchen.ForeColor = System.Drawing.Color.White;
            this.btnSendToKitchen.Location = new System.Drawing.Point(10, 420);
            this.btnSendToKitchen.Name = "btnSendToKitchen";
            this.btnSendToKitchen.Size = new System.Drawing.Size(348, 38);
            this.btnSendToKitchen.TabIndex = 14;
            this.btnSendToKitchen.Text = "Send to Kitchen (F9)";
            this.btnSendToKitchen.UseVisualStyleBackColor = false;
            this.btnSendToKitchen.Click += new System.EventHandler(this.btnSendToKitchen_Click);
            // 
            // btnPay
            // 
            this.btnPay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPay.FlatAppearance.BorderSize = 0;
            this.btnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPay.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPay.ForeColor = System.Drawing.Color.White;
            this.btnPay.Location = new System.Drawing.Point(10, 464);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(348, 38);
            this.btnPay.TabIndex = 15;
            this.btnPay.Text = "Pay (F10)";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancelOrder.BackColor = System.Drawing.Color.Firebrick;
            this.btnCancelOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelOrder.FlatAppearance.BorderSize = 0;
            this.btnCancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelOrder.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.Location = new System.Drawing.Point(10, 508);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(170, 34);
            this.btnCancelOrder.TabIndex = 16;
            this.btnCancelOrder.Text = "Cancel Order";
            this.btnCancelOrder.UseVisualStyleBackColor = false;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // btnClearOrder
            // 
            this.btnClearOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClearOrder.BackColor = System.Drawing.Color.White;
            this.btnClearOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearOrder.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnClearOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearOrder.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnClearOrder.Location = new System.Drawing.Point(188, 508);
            this.btnClearOrder.Name = "btnClearOrder";
            this.btnClearOrder.Size = new System.Drawing.Size(170, 34);
            this.btnClearOrder.TabIndex = 17;
            this.btnClearOrder.Text = "New (Ctrl+N)";
            this.btnClearOrder.UseVisualStyleBackColor = false;
            this.btnClearOrder.Click += new System.EventHandler(this.btnClearOrder_Click);
            // 
            // CashierOrderUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblOrderNumber);
            this.Controls.Add(this.grpOrderType);
            this.Controls.Add(this.lblSearchMenu);
            this.Controls.Add(this.txtSearchMenu);
            this.Controls.Add(this.flpCategories);
            this.Controls.Add(this.pnlMenuItems);
            this.Controls.Add(this.grpItemOptions);
            this.Controls.Add(this.pnlCart);
            this.Name = "CashierOrderUC";
            this.Size = new System.Drawing.Size(1005, 653);
            this.grpOrderType.ResumeLayout(false);
            this.grpOrderType.PerformLayout();
            this.flpCategories.ResumeLayout(false);
            this.flpCategories.PerformLayout();
            this.pnlMenuItems.ResumeLayout(false);
            this.pnlMenuItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuItems)).EndInit();
            this.grpItemOptions.ResumeLayout(false);
            this.grpItemOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSelectedItem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.pnlCart.ResumeLayout(false);
            this.pnlCart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblOrderNumber;
        private System.Windows.Forms.GroupBox grpOrderType;
        private System.Windows.Forms.RadioButton rdoDineIn;
        private System.Windows.Forms.RadioButton rdoTakeout;
        private System.Windows.Forms.RadioButton rdoPickup;
        private System.Windows.Forms.Label lblTableNumber;
        private System.Windows.Forms.ComboBox cboTableNumber;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblSearchMenu;
        private System.Windows.Forms.TextBox txtSearchMenu;
        private System.Windows.Forms.FlowLayoutPanel flpCategories;
        private System.Windows.Forms.Button btnCategoryAll;
        private System.Windows.Forms.Button btnCategoryMeals;
        private System.Windows.Forms.Button btnCategoryDrinks;
        private System.Windows.Forms.Button btnCategoryDesserts;
        private System.Windows.Forms.Button btnCategorySnacks;
        private System.Windows.Forms.Panel pnlMenuItems;
        private System.Windows.Forms.DataGridView dgvMenuItems;
        private System.Windows.Forms.DataGridViewImageColumn colMenuItemsPhoto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuItemsItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuItemsPrice;
        private System.Windows.Forms.GroupBox grpItemOptions;
        private System.Windows.Forms.PictureBox picSelectedItem;
        private System.Windows.Forms.Label lblSelectedItem;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.ComboBox cboSize;
        private System.Windows.Forms.Label lblModifiers;
        private System.Windows.Forms.CheckedListBox clbModifiers;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.TextBox txtInstructions;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Button btnClearSelection;
        private System.Windows.Forms.Panel pnlCart;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartAmount;
        private System.Windows.Forms.Button btnIncreaseQty;
        private System.Windows.Forms.Button btnDecreaseQty;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Label lblSubtotalCaption;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDiscountCaption;
        private System.Windows.Forms.Label lblServiceChargeCaption;
        private System.Windows.Forms.ComboBox cboDiscount;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblServiceCharge;
        private System.Windows.Forms.Label lblTaxCaption;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnSendToKitchen;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Button btnClearOrder;
        private System.Windows.Forms.ToolTip toolTipMain;
    }
}
