namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class AdminMenuUC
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabMenu = new System.Windows.Forms.TabControl();
            this.tabMenuItems = new System.Windows.Forms.TabPage();
            this.grpItemDetails = new System.Windows.Forms.GroupBox();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.lblItemDescription = new System.Windows.Forms.Label();
            this.txtItemDescription = new System.Windows.Forms.TextBox();
            this.lblItemPrice = new System.Windows.Forms.Label();
            this.numItemPrice = new System.Windows.Forms.NumericUpDown();
            this.lblItemCategory = new System.Windows.Forms.Label();
            this.cboItemCategory = new System.Windows.Forms.ComboBox();
            this.chkItemAvailable = new System.Windows.Forms.CheckBox();
            this.lblAvailabilityHint = new System.Windows.Forms.Label();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnUpdateItem = new System.Windows.Forms.Button();
            this.btnDeleteItem = new System.Windows.Forms.Button();
            this.btnClearItem = new System.Windows.Forms.Button();
            this.lblSearchItem = new System.Windows.Forms.Label();
            this.txtSearchItem = new System.Windows.Forms.TextBox();
            this.cboFilterCategory = new System.Windows.Forms.ComboBox();
            this.dgvMenuItems = new System.Windows.Forms.DataGridView();
            this.colMenuItemsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMenuItemsDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMenuItemsCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMenuItemsPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMenuItemsAvailable = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnToggleAvailability = new System.Windows.Forms.Button();
            this.tabCategories = new System.Windows.Forms.TabPage();
            this.grpCategoryDetails = new System.Windows.Forms.GroupBox();
            this.lblCategoryName = new System.Windows.Forms.Label();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.lblCategoryDescription = new System.Windows.Forms.Label();
            this.txtCategoryDescription = new System.Windows.Forms.TextBox();
            this.chkCategoryActive = new System.Windows.Forms.CheckBox();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.btnUpdateCategory = new System.Windows.Forms.Button();
            this.btnDeleteCategory = new System.Windows.Forms.Button();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.colCategoriesName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoriesDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoriesItemCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategoriesActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tabModifiers = new System.Windows.Forms.TabPage();
            this.grpModifierDetails = new System.Windows.Forms.GroupBox();
            this.lblModifierName = new System.Windows.Forms.Label();
            this.txtModifierName = new System.Windows.Forms.TextBox();
            this.lblModifierType = new System.Windows.Forms.Label();
            this.cboModifierType = new System.Windows.Forms.ComboBox();
            this.lblModifierPrice = new System.Windows.Forms.Label();
            this.numModifierPrice = new System.Windows.Forms.NumericUpDown();
            this.lblModifierAppliesTo = new System.Windows.Forms.Label();
            this.cboModifierAppliesTo = new System.Windows.Forms.ComboBox();
            this.btnAddModifier = new System.Windows.Forms.Button();
            this.btnUpdateModifier = new System.Windows.Forms.Button();
            this.btnDeleteModifier = new System.Windows.Forms.Button();
            this.dgvModifiers = new System.Windows.Forms.DataGridView();
            this.colModifiersName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModifiersType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModifiersPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModifiersAppliesTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPriceHistory = new System.Windows.Forms.TabPage();
            this.lblPriceHistoryItem = new System.Windows.Forms.Label();
            this.cboPriceHistoryItem = new System.Windows.Forms.ComboBox();
            this.dgvPriceHistory = new System.Windows.Forms.DataGridView();
            this.colPriceHistoryItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriceHistoryOldPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriceHistoryNewPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriceHistoryChangedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPriceHistoryDateChanged = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabMenu.SuspendLayout();
            this.tabMenuItems.SuspendLayout();
            this.grpItemDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numItemPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuItems)).BeginInit();
            this.tabCategories.SuspendLayout();
            this.grpCategoryDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.tabModifiers.SuspendLayout();
            this.grpModifierDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numModifierPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvModifiers)).BeginInit();
            this.tabPriceHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPriceHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.DimGray;
            this.lblWelcome.Location = new System.Drawing.Point(32, 18);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(126, 18);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Admin";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(28, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(220, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Menu Management";
            // 
            // tabMenu
            // 
            this.tabMenu.Controls.Add(this.tabMenuItems);
            this.tabMenu.Controls.Add(this.tabCategories);
            this.tabMenu.Controls.Add(this.tabModifiers);
            this.tabMenu.Controls.Add(this.tabPriceHistory);
            this.tabMenu.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabMenu.Location = new System.Drawing.Point(30, 85);
            this.tabMenu.Name = "tabMenu";
            this.tabMenu.SelectedIndex = 0;
            this.tabMenu.Size = new System.Drawing.Size(945, 545);
            this.tabMenu.TabIndex = 2;
            // 
            // tabMenuItems
            // 
            this.tabMenuItems.BackColor = System.Drawing.Color.FloralWhite;
            this.tabMenuItems.Controls.Add(this.grpItemDetails);
            this.tabMenuItems.Controls.Add(this.lblSearchItem);
            this.tabMenuItems.Controls.Add(this.txtSearchItem);
            this.tabMenuItems.Controls.Add(this.cboFilterCategory);
            this.tabMenuItems.Controls.Add(this.dgvMenuItems);
            this.tabMenuItems.Controls.Add(this.btnToggleAvailability);
            this.tabMenuItems.Location = new System.Drawing.Point(4, 25);
            this.tabMenuItems.Name = "tabMenuItems";
            this.tabMenuItems.Padding = new System.Windows.Forms.Padding(3);
            this.tabMenuItems.Size = new System.Drawing.Size(937, 516);
            this.tabMenuItems.TabIndex = 0;
            this.tabMenuItems.Text = "Menu Items";
            this.tabMenuItems.UseVisualStyleBackColor = false;
            // 
            // grpItemDetails
            // 
            this.grpItemDetails.Controls.Add(this.lblItemName);
            this.grpItemDetails.Controls.Add(this.txtItemName);
            this.grpItemDetails.Controls.Add(this.lblItemDescription);
            this.grpItemDetails.Controls.Add(this.txtItemDescription);
            this.grpItemDetails.Controls.Add(this.lblItemPrice);
            this.grpItemDetails.Controls.Add(this.numItemPrice);
            this.grpItemDetails.Controls.Add(this.lblItemCategory);
            this.grpItemDetails.Controls.Add(this.cboItemCategory);
            this.grpItemDetails.Controls.Add(this.chkItemAvailable);
            this.grpItemDetails.Controls.Add(this.lblAvailabilityHint);
            this.grpItemDetails.Controls.Add(this.btnAddItem);
            this.grpItemDetails.Controls.Add(this.btnUpdateItem);
            this.grpItemDetails.Controls.Add(this.btnDeleteItem);
            this.grpItemDetails.Controls.Add(this.btnClearItem);
            this.grpItemDetails.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpItemDetails.Location = new System.Drawing.Point(10, 8);
            this.grpItemDetails.Name = "grpItemDetails";
            this.grpItemDetails.Size = new System.Drawing.Size(300, 480);
            this.grpItemDetails.TabIndex = 0;
            this.grpItemDetails.TabStop = false;
            this.grpItemDetails.Text = "Item Details";
            // 
            // lblItemName
            // 
            this.lblItemName.AutoSize = true;
            this.lblItemName.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemName.Location = new System.Drawing.Point(12, 25);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(40, 18);
            this.lblItemName.TabIndex = 0;
            this.lblItemName.Text = "Name";
            // 
            // txtItemName
            // 
            this.txtItemName.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemName.Location = new System.Drawing.Point(15, 45);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(270, 27);
            this.txtItemName.TabIndex = 1;
            // 
            // lblItemDescription
            // 
            this.lblItemDescription.AutoSize = true;
            this.lblItemDescription.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemDescription.Location = new System.Drawing.Point(12, 83);
            this.lblItemDescription.Name = "lblItemDescription";
            this.lblItemDescription.Size = new System.Drawing.Size(100, 18);
            this.lblItemDescription.TabIndex = 2;
            this.lblItemDescription.Text = "Description";
            // 
            // txtItemDescription
            // 
            this.txtItemDescription.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemDescription.Location = new System.Drawing.Point(15, 103);
            this.txtItemDescription.Multiline = true;
            this.txtItemDescription.Name = "txtItemDescription";
            this.txtItemDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtItemDescription.Size = new System.Drawing.Size(270, 60);
            this.txtItemDescription.TabIndex = 3;
            // 
            // lblItemPrice
            // 
            this.lblItemPrice.AutoSize = true;
            this.lblItemPrice.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemPrice.Location = new System.Drawing.Point(12, 176);
            this.lblItemPrice.Name = "lblItemPrice";
            this.lblItemPrice.Size = new System.Drawing.Size(83, 18);
            this.lblItemPrice.TabIndex = 4;
            this.lblItemPrice.Text = "Price (₱)";
            // 
            // numItemPrice
            // 
            this.numItemPrice.DecimalPlaces = 2;
            this.numItemPrice.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numItemPrice.Location = new System.Drawing.Point(15, 196);
            this.numItemPrice.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numItemPrice.Name = "numItemPrice";
            this.numItemPrice.Size = new System.Drawing.Size(130, 27);
            this.numItemPrice.TabIndex = 5;
            this.numItemPrice.ThousandsSeparator = true;
            // 
            // lblItemCategory
            // 
            this.lblItemCategory.AutoSize = true;
            this.lblItemCategory.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCategory.Location = new System.Drawing.Point(155, 176);
            this.lblItemCategory.Name = "lblItemCategory";
            this.lblItemCategory.Size = new System.Drawing.Size(74, 18);
            this.lblItemCategory.TabIndex = 6;
            this.lblItemCategory.Text = "Category";
            // 
            // cboItemCategory
            // 
            this.cboItemCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItemCategory.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboItemCategory.FormattingEnabled = true;
            this.cboItemCategory.Items.AddRange(new object[] {
            "Meals",
            "Drinks",
            "Desserts",
            "Snacks"});
            this.cboItemCategory.Location = new System.Drawing.Point(155, 196);
            this.cboItemCategory.Name = "cboItemCategory";
            this.cboItemCategory.Size = new System.Drawing.Size(130, 28);
            this.cboItemCategory.TabIndex = 7;
            // 
            // chkItemAvailable
            // 
            this.chkItemAvailable.AutoSize = true;
            this.chkItemAvailable.Checked = true;
            this.chkItemAvailable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkItemAvailable.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkItemAvailable.Location = new System.Drawing.Point(15, 239);
            this.chkItemAvailable.Name = "chkItemAvailable";
            this.chkItemAvailable.Size = new System.Drawing.Size(211, 22);
            this.chkItemAvailable.TabIndex = 8;
            this.chkItemAvailable.Text = "Available for ordering";
            this.chkItemAvailable.UseVisualStyleBackColor = true;
            // 
            // lblAvailabilityHint
            // 
            this.lblAvailabilityHint.Font = new System.Drawing.Font("Georgia", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailabilityHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblAvailabilityHint.Location = new System.Drawing.Point(15, 264);
            this.lblAvailabilityHint.Name = "lblAvailabilityHint";
            this.lblAvailabilityHint.Size = new System.Drawing.Size(270, 36);
            this.lblAvailabilityHint.TabIndex = 9;
            this.lblAvailabilityHint.Text = "Uncheck to set the item temporarily\nunavailable without deleting it.";
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(15, 345);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(270, 36);
            this.btnAddItem.TabIndex = 10;
            this.btnAddItem.Text = "Add";
            this.btnAddItem.UseVisualStyleBackColor = false;
            // 
            // btnUpdateItem
            // 
            this.btnUpdateItem.BackColor = System.Drawing.Color.White;
            this.btnUpdateItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnUpdateItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateItem.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnUpdateItem.Location = new System.Drawing.Point(15, 387);
            this.btnUpdateItem.Name = "btnUpdateItem";
            this.btnUpdateItem.Size = new System.Drawing.Size(132, 36);
            this.btnUpdateItem.TabIndex = 11;
            this.btnUpdateItem.Text = "Update";
            this.btnUpdateItem.UseVisualStyleBackColor = false;
            // 
            // btnDeleteItem
            // 
            this.btnDeleteItem.BackColor = System.Drawing.Color.Firebrick;
            this.btnDeleteItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteItem.FlatAppearance.BorderSize = 0;
            this.btnDeleteItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteItem.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteItem.ForeColor = System.Drawing.Color.White;
            this.btnDeleteItem.Location = new System.Drawing.Point(153, 387);
            this.btnDeleteItem.Name = "btnDeleteItem";
            this.btnDeleteItem.Size = new System.Drawing.Size(132, 36);
            this.btnDeleteItem.TabIndex = 12;
            this.btnDeleteItem.Text = "Delete";
            this.btnDeleteItem.UseVisualStyleBackColor = false;
            // 
            // btnClearItem
            // 
            this.btnClearItem.BackColor = System.Drawing.Color.White;
            this.btnClearItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnClearItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearItem.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnClearItem.Location = new System.Drawing.Point(15, 429);
            this.btnClearItem.Name = "btnClearItem";
            this.btnClearItem.Size = new System.Drawing.Size(270, 32);
            this.btnClearItem.TabIndex = 13;
            this.btnClearItem.Text = "Clear";
            this.btnClearItem.UseVisualStyleBackColor = false;
            // 
            // lblSearchItem
            // 
            this.lblSearchItem.AutoSize = true;
            this.lblSearchItem.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchItem.Location = new System.Drawing.Point(325, 14);
            this.lblSearchItem.Name = "lblSearchItem";
            this.lblSearchItem.Size = new System.Drawing.Size(57, 18);
            this.lblSearchItem.TabIndex = 1;
            this.lblSearchItem.Text = "Search";
            // 
            // txtSearchItem
            // 
            this.txtSearchItem.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchItem.Location = new System.Drawing.Point(385, 10);
            this.txtSearchItem.Name = "txtSearchItem";
            this.txtSearchItem.Size = new System.Drawing.Size(300, 27);
            this.txtSearchItem.TabIndex = 2;
            // 
            // cboFilterCategory
            // 
            this.cboFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterCategory.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilterCategory.FormattingEnabled = true;
            this.cboFilterCategory.Items.AddRange(new object[] {
            "All Categories",
            "Meals",
            "Drinks",
            "Desserts",
            "Snacks"});
            this.cboFilterCategory.Location = new System.Drawing.Point(700, 10);
            this.cboFilterCategory.Name = "cboFilterCategory";
            this.cboFilterCategory.Size = new System.Drawing.Size(225, 28);
            this.cboFilterCategory.TabIndex = 3;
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
            this.colMenuItemsName,
            this.colMenuItemsDescription,
            this.colMenuItemsCategory,
            this.colMenuItemsPrice,
            this.colMenuItemsAvailable});
            this.dgvMenuItems.EnableHeadersVisualStyles = false;
            this.dgvMenuItems.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMenuItems.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvMenuItems.Location = new System.Drawing.Point(325, 48);
            this.dgvMenuItems.MultiSelect = false;
            this.dgvMenuItems.Name = "dgvMenuItems";
            this.dgvMenuItems.ReadOnly = true;
            this.dgvMenuItems.RowHeadersVisible = false;
            this.dgvMenuItems.RowHeadersWidth = 51;
            this.dgvMenuItems.RowTemplate.Height = 28;
            this.dgvMenuItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenuItems.Size = new System.Drawing.Size(600, 398);
            this.dgvMenuItems.TabIndex = 4;
            // 
            // colMenuItemsName
            // 
            this.colMenuItemsName.FillWeight = 120F;
            this.colMenuItemsName.HeaderText = "Name";
            this.colMenuItemsName.MinimumWidth = 6;
            this.colMenuItemsName.Name = "colMenuItemsName";
            this.colMenuItemsName.ReadOnly = true;
            // 
            // colMenuItemsDescription
            // 
            this.colMenuItemsDescription.FillWeight = 160F;
            this.colMenuItemsDescription.HeaderText = "Description";
            this.colMenuItemsDescription.MinimumWidth = 6;
            this.colMenuItemsDescription.Name = "colMenuItemsDescription";
            this.colMenuItemsDescription.ReadOnly = true;
            // 
            // colMenuItemsCategory
            // 
            this.colMenuItemsCategory.FillWeight = 80F;
            this.colMenuItemsCategory.HeaderText = "Category";
            this.colMenuItemsCategory.MinimumWidth = 6;
            this.colMenuItemsCategory.Name = "colMenuItemsCategory";
            this.colMenuItemsCategory.ReadOnly = true;
            // 
            // colMenuItemsPrice
            // 
            this.colMenuItemsPrice.FillWeight = 60F;
            this.colMenuItemsPrice.HeaderText = "Price";
            this.colMenuItemsPrice.MinimumWidth = 6;
            this.colMenuItemsPrice.Name = "colMenuItemsPrice";
            this.colMenuItemsPrice.ReadOnly = true;
            // 
            // colMenuItemsAvailable
            // 
            this.colMenuItemsAvailable.FillWeight = 75F;
            this.colMenuItemsAvailable.HeaderText = "Available";
            this.colMenuItemsAvailable.MinimumWidth = 6;
            this.colMenuItemsAvailable.Name = "colMenuItemsAvailable";
            this.colMenuItemsAvailable.ReadOnly = true;
            // 
            // btnToggleAvailability
            // 
            this.btnToggleAvailability.BackColor = System.Drawing.Color.White;
            this.btnToggleAvailability.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleAvailability.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnToggleAvailability.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleAvailability.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggleAvailability.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnToggleAvailability.Location = new System.Drawing.Point(325, 453);
            this.btnToggleAvailability.Name = "btnToggleAvailability";
            this.btnToggleAvailability.Size = new System.Drawing.Size(200, 35);
            this.btnToggleAvailability.TabIndex = 5;
            this.btnToggleAvailability.Text = "Toggle Availability";
            this.btnToggleAvailability.UseVisualStyleBackColor = false;
            // 
            // tabCategories
            // 
            this.tabCategories.BackColor = System.Drawing.Color.FloralWhite;
            this.tabCategories.Controls.Add(this.grpCategoryDetails);
            this.tabCategories.Controls.Add(this.dgvCategories);
            this.tabCategories.Location = new System.Drawing.Point(4, 25);
            this.tabCategories.Name = "tabCategories";
            this.tabCategories.Padding = new System.Windows.Forms.Padding(3);
            this.tabCategories.Size = new System.Drawing.Size(937, 516);
            this.tabCategories.TabIndex = 1;
            this.tabCategories.Text = "Categories";
            this.tabCategories.UseVisualStyleBackColor = false;
            // 
            // grpCategoryDetails
            // 
            this.grpCategoryDetails.Controls.Add(this.lblCategoryName);
            this.grpCategoryDetails.Controls.Add(this.txtCategoryName);
            this.grpCategoryDetails.Controls.Add(this.lblCategoryDescription);
            this.grpCategoryDetails.Controls.Add(this.txtCategoryDescription);
            this.grpCategoryDetails.Controls.Add(this.chkCategoryActive);
            this.grpCategoryDetails.Controls.Add(this.btnAddCategory);
            this.grpCategoryDetails.Controls.Add(this.btnUpdateCategory);
            this.grpCategoryDetails.Controls.Add(this.btnDeleteCategory);
            this.grpCategoryDetails.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCategoryDetails.Location = new System.Drawing.Point(10, 8);
            this.grpCategoryDetails.Name = "grpCategoryDetails";
            this.grpCategoryDetails.Size = new System.Drawing.Size(300, 300);
            this.grpCategoryDetails.TabIndex = 0;
            this.grpCategoryDetails.TabStop = false;
            this.grpCategoryDetails.Text = "Category Details";
            // 
            // lblCategoryName
            // 
            this.lblCategoryName.AutoSize = true;
            this.lblCategoryName.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoryName.Location = new System.Drawing.Point(12, 25);
            this.lblCategoryName.Name = "lblCategoryName";
            this.lblCategoryName.Size = new System.Drawing.Size(117, 18);
            this.lblCategoryName.TabIndex = 0;
            this.lblCategoryName.Text = "Category Name";
            // 
            // txtCategoryName
            // 
            this.txtCategoryName.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategoryName.Location = new System.Drawing.Point(15, 45);
            this.txtCategoryName.Name = "txtCategoryName";
            this.txtCategoryName.Size = new System.Drawing.Size(270, 27);
            this.txtCategoryName.TabIndex = 1;
            // 
            // lblCategoryDescription
            // 
            this.lblCategoryDescription.AutoSize = true;
            this.lblCategoryDescription.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoryDescription.Location = new System.Drawing.Point(12, 83);
            this.lblCategoryDescription.Name = "lblCategoryDescription";
            this.lblCategoryDescription.Size = new System.Drawing.Size(100, 18);
            this.lblCategoryDescription.TabIndex = 2;
            this.lblCategoryDescription.Text = "Description";
            // 
            // txtCategoryDescription
            // 
            this.txtCategoryDescription.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategoryDescription.Location = new System.Drawing.Point(15, 103);
            this.txtCategoryDescription.Multiline = true;
            this.txtCategoryDescription.Name = "txtCategoryDescription";
            this.txtCategoryDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCategoryDescription.Size = new System.Drawing.Size(270, 60);
            this.txtCategoryDescription.TabIndex = 3;
            // 
            // chkCategoryActive
            // 
            this.chkCategoryActive.AutoSize = true;
            this.chkCategoryActive.Checked = true;
            this.chkCategoryActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCategoryActive.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCategoryActive.Location = new System.Drawing.Point(15, 175);
            this.chkCategoryActive.Name = "chkCategoryActive";
            this.chkCategoryActive.Size = new System.Drawing.Size(75, 22);
            this.chkCategoryActive.TabIndex = 4;
            this.chkCategoryActive.Text = "Active";
            this.chkCategoryActive.UseVisualStyleBackColor = true;
            // 
            // btnAddCategory
            // 
            this.btnAddCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddCategory.FlatAppearance.BorderSize = 0;
            this.btnAddCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCategory.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCategory.ForeColor = System.Drawing.Color.White;
            this.btnAddCategory.Location = new System.Drawing.Point(15, 210);
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new System.Drawing.Size(270, 36);
            this.btnAddCategory.TabIndex = 5;
            this.btnAddCategory.Text = "Add";
            this.btnAddCategory.UseVisualStyleBackColor = false;
            // 
            // btnUpdateCategory
            // 
            this.btnUpdateCategory.BackColor = System.Drawing.Color.White;
            this.btnUpdateCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateCategory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnUpdateCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateCategory.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnUpdateCategory.Location = new System.Drawing.Point(15, 252);
            this.btnUpdateCategory.Name = "btnUpdateCategory";
            this.btnUpdateCategory.Size = new System.Drawing.Size(132, 36);
            this.btnUpdateCategory.TabIndex = 6;
            this.btnUpdateCategory.Text = "Update";
            this.btnUpdateCategory.UseVisualStyleBackColor = false;
            // 
            // btnDeleteCategory
            // 
            this.btnDeleteCategory.BackColor = System.Drawing.Color.Firebrick;
            this.btnDeleteCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteCategory.FlatAppearance.BorderSize = 0;
            this.btnDeleteCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCategory.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteCategory.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCategory.Location = new System.Drawing.Point(153, 252);
            this.btnDeleteCategory.Name = "btnDeleteCategory";
            this.btnDeleteCategory.Size = new System.Drawing.Size(132, 36);
            this.btnDeleteCategory.TabIndex = 7;
            this.btnDeleteCategory.Text = "Delete";
            this.btnDeleteCategory.UseVisualStyleBackColor = false;
            // 
            // dgvCategories
            // 
            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.AllowUserToDeleteRows = false;
            this.dgvCategories.AllowUserToResizeRows = false;
            this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategories.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCategories.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCategories.ColumnHeadersHeight = 36;
            this.dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCategories.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCategoriesName,
            this.colCategoriesDescription,
            this.colCategoriesItemCount,
            this.colCategoriesActive});
            this.dgvCategories.EnableHeadersVisualStyles = false;
            this.dgvCategories.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvCategories.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvCategories.Location = new System.Drawing.Point(325, 10);
            this.dgvCategories.MultiSelect = false;
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.ReadOnly = true;
            this.dgvCategories.RowHeadersVisible = false;
            this.dgvCategories.RowHeadersWidth = 51;
            this.dgvCategories.RowTemplate.Height = 28;
            this.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.Size = new System.Drawing.Size(600, 478);
            this.dgvCategories.TabIndex = 1;
            // 
            // colCategoriesName
            // 
            this.colCategoriesName.FillWeight = 100F;
            this.colCategoriesName.HeaderText = "Category";
            this.colCategoriesName.MinimumWidth = 6;
            this.colCategoriesName.Name = "colCategoriesName";
            this.colCategoriesName.ReadOnly = true;
            // 
            // colCategoriesDescription
            // 
            this.colCategoriesDescription.FillWeight = 180F;
            this.colCategoriesDescription.HeaderText = "Description";
            this.colCategoriesDescription.MinimumWidth = 6;
            this.colCategoriesDescription.Name = "colCategoriesDescription";
            this.colCategoriesDescription.ReadOnly = true;
            // 
            // colCategoriesItemCount
            // 
            this.colCategoriesItemCount.FillWeight = 60F;
            this.colCategoriesItemCount.HeaderText = "No. of Items";
            this.colCategoriesItemCount.MinimumWidth = 6;
            this.colCategoriesItemCount.Name = "colCategoriesItemCount";
            this.colCategoriesItemCount.ReadOnly = true;
            // 
            // colCategoriesActive
            // 
            this.colCategoriesActive.FillWeight = 50F;
            this.colCategoriesActive.HeaderText = "Active";
            this.colCategoriesActive.MinimumWidth = 6;
            this.colCategoriesActive.Name = "colCategoriesActive";
            this.colCategoriesActive.ReadOnly = true;
            // 
            // tabModifiers
            // 
            this.tabModifiers.BackColor = System.Drawing.Color.FloralWhite;
            this.tabModifiers.Controls.Add(this.grpModifierDetails);
            this.tabModifiers.Controls.Add(this.dgvModifiers);
            this.tabModifiers.Location = new System.Drawing.Point(4, 25);
            this.tabModifiers.Name = "tabModifiers";
            this.tabModifiers.Padding = new System.Windows.Forms.Padding(3);
            this.tabModifiers.Size = new System.Drawing.Size(937, 516);
            this.tabModifiers.TabIndex = 2;
            this.tabModifiers.Text = "Add-ons, Sizes & Modifiers";
            this.tabModifiers.UseVisualStyleBackColor = false;
            // 
            // grpModifierDetails
            // 
            this.grpModifierDetails.Controls.Add(this.lblModifierName);
            this.grpModifierDetails.Controls.Add(this.txtModifierName);
            this.grpModifierDetails.Controls.Add(this.lblModifierType);
            this.grpModifierDetails.Controls.Add(this.cboModifierType);
            this.grpModifierDetails.Controls.Add(this.lblModifierPrice);
            this.grpModifierDetails.Controls.Add(this.numModifierPrice);
            this.grpModifierDetails.Controls.Add(this.lblModifierAppliesTo);
            this.grpModifierDetails.Controls.Add(this.cboModifierAppliesTo);
            this.grpModifierDetails.Controls.Add(this.btnAddModifier);
            this.grpModifierDetails.Controls.Add(this.btnUpdateModifier);
            this.grpModifierDetails.Controls.Add(this.btnDeleteModifier);
            this.grpModifierDetails.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpModifierDetails.Location = new System.Drawing.Point(10, 8);
            this.grpModifierDetails.Name = "grpModifierDetails";
            this.grpModifierDetails.Size = new System.Drawing.Size(300, 340);
            this.grpModifierDetails.TabIndex = 0;
            this.grpModifierDetails.TabStop = false;
            this.grpModifierDetails.Text = "Modifier Details";
            // 
            // lblModifierName
            // 
            this.lblModifierName.AutoSize = true;
            this.lblModifierName.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModifierName.Location = new System.Drawing.Point(12, 25);
            this.lblModifierName.Name = "lblModifierName";
            this.lblModifierName.Size = new System.Drawing.Size(40, 18);
            this.lblModifierName.TabIndex = 0;
            this.lblModifierName.Text = "Name";
            // 
            // txtModifierName
            // 
            this.txtModifierName.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModifierName.Location = new System.Drawing.Point(15, 45);
            this.txtModifierName.Name = "txtModifierName";
            this.txtModifierName.Size = new System.Drawing.Size(270, 27);
            this.txtModifierName.TabIndex = 1;
            // 
            // lblModifierType
            // 
            this.lblModifierType.AutoSize = true;
            this.lblModifierType.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModifierType.Location = new System.Drawing.Point(12, 83);
            this.lblModifierType.Name = "lblModifierType";
            this.lblModifierType.Size = new System.Drawing.Size(40, 18);
            this.lblModifierType.TabIndex = 2;
            this.lblModifierType.Text = "Type";
            // 
            // cboModifierType
            // 
            this.cboModifierType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModifierType.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboModifierType.FormattingEnabled = true;
            this.cboModifierType.Items.AddRange(new object[] {
            "Size",
            "Add-on",
            "Option"});
            this.cboModifierType.Location = new System.Drawing.Point(15, 103);
            this.cboModifierType.Name = "cboModifierType";
            this.cboModifierType.Size = new System.Drawing.Size(270, 28);
            this.cboModifierType.TabIndex = 3;
            // 
            // lblModifierPrice
            // 
            this.lblModifierPrice.AutoSize = true;
            this.lblModifierPrice.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModifierPrice.Location = new System.Drawing.Point(12, 141);
            this.lblModifierPrice.Name = "lblModifierPrice";
            this.lblModifierPrice.Size = new System.Drawing.Size(134, 18);
            this.lblModifierPrice.TabIndex = 4;
            this.lblModifierPrice.Text = "Extra Price (₱)";
            // 
            // numModifierPrice
            // 
            this.numModifierPrice.DecimalPlaces = 2;
            this.numModifierPrice.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numModifierPrice.Location = new System.Drawing.Point(15, 161);
            this.numModifierPrice.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numModifierPrice.Name = "numModifierPrice";
            this.numModifierPrice.Size = new System.Drawing.Size(270, 27);
            this.numModifierPrice.TabIndex = 5;
            this.numModifierPrice.ThousandsSeparator = true;
            // 
            // lblModifierAppliesTo
            // 
            this.lblModifierAppliesTo.AutoSize = true;
            this.lblModifierAppliesTo.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModifierAppliesTo.Location = new System.Drawing.Point(12, 199);
            this.lblModifierAppliesTo.Name = "lblModifierAppliesTo";
            this.lblModifierAppliesTo.Size = new System.Drawing.Size(92, 18);
            this.lblModifierAppliesTo.TabIndex = 6;
            this.lblModifierAppliesTo.Text = "Applies To";
            // 
            // cboModifierAppliesTo
            // 
            this.cboModifierAppliesTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModifierAppliesTo.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboModifierAppliesTo.FormattingEnabled = true;
            this.cboModifierAppliesTo.Items.AddRange(new object[] {
            "All Items",
            "Meals",
            "Drinks",
            "Desserts",
            "Snacks"});
            this.cboModifierAppliesTo.Location = new System.Drawing.Point(15, 219);
            this.cboModifierAppliesTo.Name = "cboModifierAppliesTo";
            this.cboModifierAppliesTo.Size = new System.Drawing.Size(270, 28);
            this.cboModifierAppliesTo.TabIndex = 7;
            // 
            // btnAddModifier
            // 
            this.btnAddModifier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnAddModifier.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddModifier.FlatAppearance.BorderSize = 0;
            this.btnAddModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddModifier.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddModifier.ForeColor = System.Drawing.Color.White;
            this.btnAddModifier.Location = new System.Drawing.Point(15, 255);
            this.btnAddModifier.Name = "btnAddModifier";
            this.btnAddModifier.Size = new System.Drawing.Size(270, 36);
            this.btnAddModifier.TabIndex = 8;
            this.btnAddModifier.Text = "Add";
            this.btnAddModifier.UseVisualStyleBackColor = false;
            // 
            // btnUpdateModifier
            // 
            this.btnUpdateModifier.BackColor = System.Drawing.Color.White;
            this.btnUpdateModifier.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateModifier.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnUpdateModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateModifier.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateModifier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnUpdateModifier.Location = new System.Drawing.Point(15, 297);
            this.btnUpdateModifier.Name = "btnUpdateModifier";
            this.btnUpdateModifier.Size = new System.Drawing.Size(132, 36);
            this.btnUpdateModifier.TabIndex = 9;
            this.btnUpdateModifier.Text = "Update";
            this.btnUpdateModifier.UseVisualStyleBackColor = false;
            // 
            // btnDeleteModifier
            // 
            this.btnDeleteModifier.BackColor = System.Drawing.Color.Firebrick;
            this.btnDeleteModifier.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteModifier.FlatAppearance.BorderSize = 0;
            this.btnDeleteModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteModifier.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteModifier.ForeColor = System.Drawing.Color.White;
            this.btnDeleteModifier.Location = new System.Drawing.Point(153, 297);
            this.btnDeleteModifier.Name = "btnDeleteModifier";
            this.btnDeleteModifier.Size = new System.Drawing.Size(132, 36);
            this.btnDeleteModifier.TabIndex = 10;
            this.btnDeleteModifier.Text = "Delete";
            this.btnDeleteModifier.UseVisualStyleBackColor = false;
            // 
            // dgvModifiers
            // 
            this.dgvModifiers.AllowUserToAddRows = false;
            this.dgvModifiers.AllowUserToDeleteRows = false;
            this.dgvModifiers.AllowUserToResizeRows = false;
            this.dgvModifiers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvModifiers.BackgroundColor = System.Drawing.Color.White;
            this.dgvModifiers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvModifiers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvModifiers.ColumnHeadersHeight = 36;
            this.dgvModifiers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvModifiers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colModifiersName,
            this.colModifiersType,
            this.colModifiersPrice,
            this.colModifiersAppliesTo});
            this.dgvModifiers.EnableHeadersVisualStyles = false;
            this.dgvModifiers.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvModifiers.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvModifiers.Location = new System.Drawing.Point(325, 10);
            this.dgvModifiers.MultiSelect = false;
            this.dgvModifiers.Name = "dgvModifiers";
            this.dgvModifiers.ReadOnly = true;
            this.dgvModifiers.RowHeadersVisible = false;
            this.dgvModifiers.RowHeadersWidth = 51;
            this.dgvModifiers.RowTemplate.Height = 28;
            this.dgvModifiers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvModifiers.Size = new System.Drawing.Size(600, 478);
            this.dgvModifiers.TabIndex = 1;
            // 
            // colModifiersName
            // 
            this.colModifiersName.FillWeight = 120F;
            this.colModifiersName.HeaderText = "Modifier";
            this.colModifiersName.MinimumWidth = 6;
            this.colModifiersName.Name = "colModifiersName";
            this.colModifiersName.ReadOnly = true;
            // 
            // colModifiersType
            // 
            this.colModifiersType.FillWeight = 70F;
            this.colModifiersType.HeaderText = "Type";
            this.colModifiersType.MinimumWidth = 6;
            this.colModifiersType.Name = "colModifiersType";
            this.colModifiersType.ReadOnly = true;
            // 
            // colModifiersPrice
            // 
            this.colModifiersPrice.FillWeight = 70F;
            this.colModifiersPrice.HeaderText = "Extra Price";
            this.colModifiersPrice.MinimumWidth = 6;
            this.colModifiersPrice.Name = "colModifiersPrice";
            this.colModifiersPrice.ReadOnly = true;
            // 
            // colModifiersAppliesTo
            // 
            this.colModifiersAppliesTo.FillWeight = 100F;
            this.colModifiersAppliesTo.HeaderText = "Applies To";
            this.colModifiersAppliesTo.MinimumWidth = 6;
            this.colModifiersAppliesTo.Name = "colModifiersAppliesTo";
            this.colModifiersAppliesTo.ReadOnly = true;
            // 
            // tabPriceHistory
            // 
            this.tabPriceHistory.BackColor = System.Drawing.Color.FloralWhite;
            this.tabPriceHistory.Controls.Add(this.lblPriceHistoryItem);
            this.tabPriceHistory.Controls.Add(this.cboPriceHistoryItem);
            this.tabPriceHistory.Controls.Add(this.dgvPriceHistory);
            this.tabPriceHistory.Location = new System.Drawing.Point(4, 25);
            this.tabPriceHistory.Name = "tabPriceHistory";
            this.tabPriceHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tabPriceHistory.Size = new System.Drawing.Size(937, 516);
            this.tabPriceHistory.TabIndex = 3;
            this.tabPriceHistory.Text = "Price History";
            this.tabPriceHistory.UseVisualStyleBackColor = false;
            // 
            // lblPriceHistoryItem
            // 
            this.lblPriceHistoryItem.AutoSize = true;
            this.lblPriceHistoryItem.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceHistoryItem.Location = new System.Drawing.Point(10, 14);
            this.lblPriceHistoryItem.Name = "lblPriceHistoryItem";
            this.lblPriceHistoryItem.Size = new System.Drawing.Size(83, 18);
            this.lblPriceHistoryItem.TabIndex = 0;
            this.lblPriceHistoryItem.Text = "Menu Item";
            // 
            // cboPriceHistoryItem
            // 
            this.cboPriceHistoryItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPriceHistoryItem.Font = new System.Drawing.Font("Georgia", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPriceHistoryItem.FormattingEnabled = true;
            this.cboPriceHistoryItem.Items.AddRange(new object[] {
            "All Items"});
            this.cboPriceHistoryItem.Location = new System.Drawing.Point(95, 10);
            this.cboPriceHistoryItem.Name = "cboPriceHistoryItem";
            this.cboPriceHistoryItem.Size = new System.Drawing.Size(300, 28);
            this.cboPriceHistoryItem.TabIndex = 1;
            // 
            // dgvPriceHistory
            // 
            this.dgvPriceHistory.AllowUserToAddRows = false;
            this.dgvPriceHistory.AllowUserToDeleteRows = false;
            this.dgvPriceHistory.AllowUserToResizeRows = false;
            this.dgvPriceHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPriceHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvPriceHistory.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPriceHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvPriceHistory.ColumnHeadersHeight = 36;
            this.dgvPriceHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPriceHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPriceHistoryItem,
            this.colPriceHistoryOldPrice,
            this.colPriceHistoryNewPrice,
            this.colPriceHistoryChangedBy,
            this.colPriceHistoryDateChanged});
            this.dgvPriceHistory.EnableHeadersVisualStyles = false;
            this.dgvPriceHistory.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPriceHistory.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvPriceHistory.Location = new System.Drawing.Point(10, 48);
            this.dgvPriceHistory.MultiSelect = false;
            this.dgvPriceHistory.Name = "dgvPriceHistory";
            this.dgvPriceHistory.ReadOnly = true;
            this.dgvPriceHistory.RowHeadersVisible = false;
            this.dgvPriceHistory.RowHeadersWidth = 51;
            this.dgvPriceHistory.RowTemplate.Height = 28;
            this.dgvPriceHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPriceHistory.Size = new System.Drawing.Size(915, 440);
            this.dgvPriceHistory.TabIndex = 2;
            // 
            // colPriceHistoryItem
            // 
            this.colPriceHistoryItem.FillWeight = 140F;
            this.colPriceHistoryItem.HeaderText = "Menu Item";
            this.colPriceHistoryItem.MinimumWidth = 6;
            this.colPriceHistoryItem.Name = "colPriceHistoryItem";
            this.colPriceHistoryItem.ReadOnly = true;
            // 
            // colPriceHistoryOldPrice
            // 
            this.colPriceHistoryOldPrice.FillWeight = 70F;
            this.colPriceHistoryOldPrice.HeaderText = "Old Price";
            this.colPriceHistoryOldPrice.MinimumWidth = 6;
            this.colPriceHistoryOldPrice.Name = "colPriceHistoryOldPrice";
            this.colPriceHistoryOldPrice.ReadOnly = true;
            // 
            // colPriceHistoryNewPrice
            // 
            this.colPriceHistoryNewPrice.FillWeight = 70F;
            this.colPriceHistoryNewPrice.HeaderText = "New Price";
            this.colPriceHistoryNewPrice.MinimumWidth = 6;
            this.colPriceHistoryNewPrice.Name = "colPriceHistoryNewPrice";
            this.colPriceHistoryNewPrice.ReadOnly = true;
            // 
            // colPriceHistoryChangedBy
            // 
            this.colPriceHistoryChangedBy.FillWeight = 100F;
            this.colPriceHistoryChangedBy.HeaderText = "Changed By";
            this.colPriceHistoryChangedBy.MinimumWidth = 6;
            this.colPriceHistoryChangedBy.Name = "colPriceHistoryChangedBy";
            this.colPriceHistoryChangedBy.ReadOnly = true;
            // 
            // colPriceHistoryDateChanged
            // 
            this.colPriceHistoryDateChanged.FillWeight = 110F;
            this.colPriceHistoryDateChanged.HeaderText = "Date Changed";
            this.colPriceHistoryDateChanged.MinimumWidth = 6;
            this.colPriceHistoryDateChanged.Name = "colPriceHistoryDateChanged";
            this.colPriceHistoryDateChanged.ReadOnly = true;
            // 
            // AdminMenuUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tabMenu);
            this.Name = "AdminMenuUC";
            this.Size = new System.Drawing.Size(1005, 653);
            this.tabMenu.ResumeLayout(false);
            this.tabMenuItems.ResumeLayout(false);
            this.tabMenuItems.PerformLayout();
            this.grpItemDetails.ResumeLayout(false);
            this.grpItemDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numItemPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenuItems)).EndInit();
            this.tabCategories.ResumeLayout(false);
            this.tabCategories.PerformLayout();
            this.grpCategoryDetails.ResumeLayout(false);
            this.grpCategoryDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.tabModifiers.ResumeLayout(false);
            this.tabModifiers.PerformLayout();
            this.grpModifierDetails.ResumeLayout(false);
            this.grpModifierDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numModifierPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvModifiers)).EndInit();
            this.tabPriceHistory.ResumeLayout(false);
            this.tabPriceHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPriceHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabMenu;
        private System.Windows.Forms.TabPage tabMenuItems;
        private System.Windows.Forms.GroupBox grpItemDetails;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblItemDescription;
        private System.Windows.Forms.TextBox txtItemDescription;
        private System.Windows.Forms.Label lblItemPrice;
        private System.Windows.Forms.NumericUpDown numItemPrice;
        private System.Windows.Forms.Label lblItemCategory;
        private System.Windows.Forms.ComboBox cboItemCategory;
        private System.Windows.Forms.CheckBox chkItemAvailable;
        private System.Windows.Forms.Label lblAvailabilityHint;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnUpdateItem;
        private System.Windows.Forms.Button btnDeleteItem;
        private System.Windows.Forms.Button btnClearItem;
        private System.Windows.Forms.Label lblSearchItem;
        private System.Windows.Forms.TextBox txtSearchItem;
        private System.Windows.Forms.ComboBox cboFilterCategory;
        private System.Windows.Forms.DataGridView dgvMenuItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuItemsName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuItemsDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuItemsCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMenuItemsPrice;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colMenuItemsAvailable;
        private System.Windows.Forms.Button btnToggleAvailability;
        private System.Windows.Forms.TabPage tabCategories;
        private System.Windows.Forms.GroupBox grpCategoryDetails;
        private System.Windows.Forms.Label lblCategoryName;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.Label lblCategoryDescription;
        private System.Windows.Forms.TextBox txtCategoryDescription;
        private System.Windows.Forms.CheckBox chkCategoryActive;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.Button btnUpdateCategory;
        private System.Windows.Forms.Button btnDeleteCategory;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoriesName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoriesDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoriesItemCount;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCategoriesActive;
        private System.Windows.Forms.TabPage tabModifiers;
        private System.Windows.Forms.GroupBox grpModifierDetails;
        private System.Windows.Forms.Label lblModifierName;
        private System.Windows.Forms.TextBox txtModifierName;
        private System.Windows.Forms.Label lblModifierType;
        private System.Windows.Forms.ComboBox cboModifierType;
        private System.Windows.Forms.Label lblModifierPrice;
        private System.Windows.Forms.NumericUpDown numModifierPrice;
        private System.Windows.Forms.Label lblModifierAppliesTo;
        private System.Windows.Forms.ComboBox cboModifierAppliesTo;
        private System.Windows.Forms.Button btnAddModifier;
        private System.Windows.Forms.Button btnUpdateModifier;
        private System.Windows.Forms.Button btnDeleteModifier;
        private System.Windows.Forms.DataGridView dgvModifiers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModifiersName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModifiersType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModifiersPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModifiersAppliesTo;
        private System.Windows.Forms.TabPage tabPriceHistory;
        private System.Windows.Forms.Label lblPriceHistoryItem;
        private System.Windows.Forms.ComboBox cboPriceHistoryItem;
        private System.Windows.Forms.DataGridView dgvPriceHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriceHistoryItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriceHistoryOldPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriceHistoryNewPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriceHistoryChangedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPriceHistoryDateChanged;
    }
}
