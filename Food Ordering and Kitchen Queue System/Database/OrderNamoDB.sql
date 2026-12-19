/* =====================================================================
   OrderNamo - Food Ordering and Kitchen Queue System
   Creates the MySQL database, tables, views and starting data.

   How to run in SQLyog: paste everything in the Query tab and choose
   Execute All Queries. Running it twice is safe, nothing is deleted.

   Starting accounts:  admin / admin123
                       cashier / cashier123
                       kitchen / kitchen123
   ===================================================================== */
CREATE DATABASE IF NOT EXISTS OrderNamoDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE OrderNamoDB;

/* ---------- Users ---------- */
CREATE TABLE IF NOT EXISTS Users
(
    UserId        INT          NOT NULL AUTO_INCREMENT,
    FirstName     VARCHAR(50)  NOT NULL,
    MiddleName    VARCHAR(50)  NULL,
    LastName      VARCHAR(50)  NOT NULL,
    FullName      VARCHAR(160) NOT NULL,  -- First Middle Last, kept by the app for reports
    Username      VARCHAR(50)  NOT NULL,
    PasswordHash  VARCHAR(200) NOT NULL,
    Role          VARCHAR(20)  NOT NULL,
    IsActive      TINYINT(1)   NOT NULL DEFAULT 1,
    DateCreated   DATETIME(6)  NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin', 'Cashier', 'KitchenStaff'))
) ENGINE = InnoDB;

/* ---------- Menu ---------- */
CREATE TABLE IF NOT EXISTS MenuCategories
(
    CategoryId   INT          NOT NULL AUTO_INCREMENT,
    Name         VARCHAR(50)  NOT NULL,
    Description  VARCHAR(200) NULL,
    IsActive     TINYINT(1)   NOT NULL DEFAULT 1,
    PRIMARY KEY (CategoryId),
    CONSTRAINT UQ_MenuCategories_Name UNIQUE (Name)
) ENGINE = InnoDB;

-- IsDeleted hides an item but keeps the row, because old orders still refer to it.
-- ActiveName is empty for deleted items, so only the names in use must be unique.
CREATE TABLE IF NOT EXISTS MenuItems
(
    MenuItemId   INT           NOT NULL AUTO_INCREMENT,
    CategoryId   INT           NOT NULL,
    Name         VARCHAR(100)  NOT NULL,
    Description  VARCHAR(300)  NULL,
    Price        DECIMAL(10,2) NOT NULL,
    IsAvailable  TINYINT(1)    NOT NULL DEFAULT 1,
    IsDeleted    TINYINT(1)    NOT NULL DEFAULT 0,
    Photo        MEDIUMBLOB    NULL,
    ActiveName   VARCHAR(100)  GENERATED ALWAYS AS (IF(IsDeleted = 0, Name, NULL)) STORED,
    PRIMARY KEY (MenuItemId),
    CONSTRAINT UQ_MenuItems_Name UNIQUE (ActiveName),
    CONSTRAINT FK_MenuItems_Category FOREIGN KEY (CategoryId) REFERENCES MenuCategories (CategoryId),
    CONSTRAINT CK_MenuItems_Price CHECK (Price > 0)
) ENGINE = InnoDB;

-- CategoryId is NULL when the modifier applies to all items.
CREATE TABLE IF NOT EXISTS Modifiers
(
    ModifierId   INT           NOT NULL AUTO_INCREMENT,
    Name         VARCHAR(50)   NOT NULL,
    Type         VARCHAR(10)   NOT NULL,
    ExtraPrice   DECIMAL(10,2) NOT NULL,
    CategoryId   INT           NULL,
    IsDeleted    TINYINT(1)    NOT NULL DEFAULT 0,
    PRIMARY KEY (ModifierId),
    CONSTRAINT FK_Modifiers_Category FOREIGN KEY (CategoryId) REFERENCES MenuCategories (CategoryId),
    CONSTRAINT CK_Modifiers_Type CHECK (Type IN ('Size', 'AddOn', 'Option')),
    CONSTRAINT CK_Modifiers_Price CHECK (ExtraPrice >= 0)
) ENGINE = InnoDB;

CREATE TABLE IF NOT EXISTS PriceHistory
(
    PriceHistoryId   INT           NOT NULL AUTO_INCREMENT,
    MenuItemId       INT           NOT NULL,
    OldPrice         DECIMAL(10,2) NOT NULL,
    NewPrice         DECIMAL(10,2) NOT NULL,
    ChangedByUserId  INT           NOT NULL,
    ChangedAt        DATETIME(6)   NOT NULL,
    PRIMARY KEY (PriceHistoryId),
    CONSTRAINT FK_PriceHistory_Item FOREIGN KEY (MenuItemId) REFERENCES MenuItems (MenuItemId),
    CONSTRAINT FK_PriceHistory_User FOREIGN KEY (ChangedByUserId) REFERENCES Users (UserId)
) ENGINE = InnoDB;

/* ---------- Orders ---------- */
CREATE TABLE IF NOT EXISTS Tables
(
    TableId      INT         NOT NULL AUTO_INCREMENT,
    TableNumber  VARCHAR(10) NOT NULL,
    Capacity     INT         NOT NULL,
    PRIMARY KEY (TableId),
    CONSTRAINT UQ_Tables_Number UNIQUE (TableNumber),
    CONSTRAINT CK_Tables_Capacity CHECK (Capacity > 0)
) ENGINE = InnoDB;

-- The rates and totals are copied into the order on purpose: changing the
-- settings later must not change the amount of an order that already exists.
-- OrderNumber is made from OrderId right after the row is added.
CREATE TABLE IF NOT EXISTS Orders
(
    OrderId            INT           NOT NULL AUTO_INCREMENT,
    OrderNumber        VARCHAR(20)   NULL,
    OrderType          VARCHAR(10)   NOT NULL,
    Status             VARCHAR(20)   NOT NULL,
    TableId            INT           NULL,
    CustomerName       VARCHAR(100)  NULL,
    DiscountKind       VARCHAR(20)   NOT NULL,
    DiscountRate       DECIMAL(5,2)  NOT NULL,
    TaxRate            DECIMAL(5,2)  NOT NULL,
    ServiceChargeRate  DECIMAL(5,2)  NOT NULL,
    PricesIncludeTax   TINYINT(1)    NOT NULL,
    Subtotal           DECIMAL(12,2) NOT NULL,
    Discount           DECIMAL(12,2) NOT NULL,
    ServiceCharge      DECIMAL(12,2) NOT NULL,
    Tax                DECIMAL(12,2) NOT NULL,
    Total              DECIMAL(12,2) NOT NULL,
    CreatedByUserId    INT           NOT NULL,
    UpdatedByUserId    INT           NULL,
    CreatedAt          DATETIME(6)   NOT NULL,
    UpdatedAt          DATETIME(6)   NULL,
    PRIMARY KEY (OrderId),
    CONSTRAINT UQ_Orders_Number UNIQUE (OrderNumber),
    INDEX IX_Orders_Status_CreatedAt (Status, CreatedAt),
    INDEX IX_Orders_CreatedAt (CreatedAt),
    CONSTRAINT FK_Orders_Table FOREIGN KEY (TableId) REFERENCES Tables (TableId),
    CONSTRAINT FK_Orders_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users (UserId),
    CONSTRAINT FK_Orders_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES Users (UserId),
    CONSTRAINT CK_Orders_Type CHECK (OrderType IN ('DineIn', 'Takeout', 'Pickup')),
    CONSTRAINT CK_Orders_Status CHECK (Status IN ('New', 'Accepted', 'Preparing', 'Ready', 'ServedOrPickedUp', 'Cancelled')),
    CONSTRAINT CK_Orders_DiscountKind CHECK (DiscountKind IN ('None', 'SeniorCitizen', 'Pwd', 'Promo')),
    CONSTRAINT CK_Orders_Rates CHECK (DiscountRate BETWEEN 0 AND 100 AND TaxRate BETWEEN 0 AND 100 AND ServiceChargeRate BETWEEN 0 AND 100),
    CONSTRAINT CK_Orders_Amounts CHECK (Subtotal >= 0 AND Discount >= 0 AND ServiceCharge >= 0 AND Tax >= 0 AND Total >= 0)
) ENGINE = InnoDB;

-- ItemName and UnitPrice are the values at the time of sale.
CREATE TABLE IF NOT EXISTS OrderItems
(
    OrderItemId          INT           NOT NULL AUTO_INCREMENT,
    OrderId              INT           NOT NULL,
    MenuItemId           INT           NOT NULL,
    ItemName             VARCHAR(100)  NOT NULL,
    Quantity             INT           NOT NULL,
    UnitPrice            DECIMAL(10,2) NOT NULL,
    SpecialInstructions  VARCHAR(200)  NULL,
    IsCancelled          TINYINT(1)    NOT NULL DEFAULT 0,
    PRIMARY KEY (OrderItemId),
    CONSTRAINT FK_OrderItems_Order FOREIGN KEY (OrderId) REFERENCES Orders (OrderId),
    CONSTRAINT FK_OrderItems_Item FOREIGN KEY (MenuItemId) REFERENCES MenuItems (MenuItemId),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_Price CHECK (UnitPrice >= 0)
) ENGINE = InnoDB;

CREATE TABLE IF NOT EXISTS OrderItemModifiers
(
    OrderItemId   INT           NOT NULL,
    ModifierId    INT           NOT NULL,
    ModifierName  VARCHAR(50)   NOT NULL,
    ExtraPrice    DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (OrderItemId, ModifierId),
    CONSTRAINT FK_OrderItemModifiers_Item FOREIGN KEY (OrderItemId) REFERENCES OrderItems (OrderItemId),
    CONSTRAINT FK_OrderItemModifiers_Modifier FOREIGN KEY (ModifierId) REFERENCES Modifiers (ModifierId),
    CONSTRAINT CK_OrderItemModifiers_Price CHECK (ExtraPrice >= 0)
) ENGINE = InnoDB;

CREATE TABLE IF NOT EXISTS OrderStatusHistory
(
    HistoryId        INT          NOT NULL AUTO_INCREMENT,
    OrderId          INT          NOT NULL,
    Status           VARCHAR(20)  NOT NULL,
    ChangedByUserId  INT          NOT NULL,
    ChangedAt        DATETIME(6)  NOT NULL,
    Remarks          VARCHAR(300) NULL,
    PRIMARY KEY (HistoryId),
    CONSTRAINT UQ_StatusHistory_Order_Status UNIQUE (OrderId, Status),
    CONSTRAINT FK_StatusHistory_Order FOREIGN KEY (OrderId) REFERENCES Orders (OrderId),
    CONSTRAINT FK_StatusHistory_User FOREIGN KEY (ChangedByUserId) REFERENCES Users (UserId),
    CONSTRAINT CK_StatusHistory_Status CHECK (Status IN ('New', 'Accepted', 'Preparing', 'Ready', 'ServedOrPickedUp', 'Cancelled'))
) ENGINE = InnoDB;

/* ---------- Payments ---------- */
CREATE TABLE IF NOT EXISTS PaymentMethods
(
    PaymentMethodId  INT         NOT NULL AUTO_INCREMENT,
    Name             VARCHAR(50) NOT NULL,
    IsCash           TINYINT(1)  NOT NULL DEFAULT 0,
    IsEnabled        TINYINT(1)  NOT NULL DEFAULT 1,
    PRIMARY KEY (PaymentMethodId),
    CONSTRAINT UQ_PaymentMethods_Name UNIQUE (Name)
) ENGINE = InnoDB;

-- One full payment per order. The unique constraint also blocks double payment.
CREATE TABLE IF NOT EXISTS Payments
(
    PaymentId         INT           NOT NULL AUTO_INCREMENT,
    OrderId           INT           NOT NULL,
    PaymentMethodId   INT           NOT NULL,
    AmountDue         DECIMAL(12,2) NOT NULL,
    AmountTendered    DECIMAL(12,2) NOT NULL,
    ChangeAmount      DECIMAL(12,2) GENERATED ALWAYS AS (AmountTendered - AmountDue) STORED,
    ReferenceNumber   VARCHAR(50)   NULL,
    ReceivedByUserId  INT           NOT NULL,
    PaidAt            DATETIME(6)   NOT NULL,
    PRIMARY KEY (PaymentId),
    CONSTRAINT UQ_Payments_Order UNIQUE (OrderId),
    INDEX IX_Payments_PaidAt (PaidAt),
    CONSTRAINT FK_Payments_Order FOREIGN KEY (OrderId) REFERENCES Orders (OrderId),
    CONSTRAINT FK_Payments_Method FOREIGN KEY (PaymentMethodId) REFERENCES PaymentMethods (PaymentMethodId),
    CONSTRAINT FK_Payments_User FOREIGN KEY (ReceivedByUserId) REFERENCES Users (UserId),
    CONSTRAINT CK_Payments_Due CHECK (AmountDue >= 0),
    CONSTRAINT CK_Payments_Tendered CHECK (AmountTendered >= AmountDue)
) ENGINE = InnoDB;

-- ReceiptNumber is made from ReceiptId right after the row is added.
CREATE TABLE IF NOT EXISTS Receipts
(
    ReceiptId      INT         NOT NULL AUTO_INCREMENT,
    ReceiptNumber  VARCHAR(20) NULL,
    PaymentId      INT         NOT NULL,
    IssuedAt       DATETIME(6) NOT NULL,
    PRIMARY KEY (ReceiptId),
    CONSTRAINT UQ_Receipts_Number UNIQUE (ReceiptNumber),
    CONSTRAINT UQ_Receipts_Payment UNIQUE (PaymentId),
    CONSTRAINT FK_Receipts_Payment FOREIGN KEY (PaymentId) REFERENCES Payments (PaymentId)
) ENGINE = InnoDB;

-- Voids (unpaid orders) and refunds (paid orders), with who asked and who approved.
CREATE TABLE IF NOT EXISTS Refunds
(
    RefundId           INT           NOT NULL AUTO_INCREMENT,
    OrderId            INT           NOT NULL,
    OrderItemId        INT           NULL,
    RefundType         VARCHAR(10)   NOT NULL,
    Amount             DECIMAL(12,2) NOT NULL,
    Reason             VARCHAR(300)  NOT NULL,
    Status             VARCHAR(10)   NOT NULL,
    RequestedByUserId  INT           NOT NULL,
    RequestedAt        DATETIME(6)   NOT NULL,
    ApprovedByUserId   INT           NULL,
    ApprovedAt         DATETIME(6)   NULL,
    ManagerRemarks     VARCHAR(300)  NULL,
    PRIMARY KEY (RefundId),
    CONSTRAINT FK_Refunds_Order FOREIGN KEY (OrderId) REFERENCES Orders (OrderId),
    CONSTRAINT FK_Refunds_OrderItem FOREIGN KEY (OrderItemId) REFERENCES OrderItems (OrderItemId),
    CONSTRAINT FK_Refunds_RequestedBy FOREIGN KEY (RequestedByUserId) REFERENCES Users (UserId),
    CONSTRAINT FK_Refunds_ApprovedBy FOREIGN KEY (ApprovedByUserId) REFERENCES Users (UserId),
    CONSTRAINT CK_Refunds_Type CHECK (RefundType IN ('VoidOrder', 'VoidItem', 'Refund')),
    CONSTRAINT CK_Refunds_Amount CHECK (Amount >= 0),
    CONSTRAINT CK_Refunds_Reason CHECK (CHAR_LENGTH(Reason) > 0),
    CONSTRAINT CK_Refunds_Status CHECK (Status IN ('Pending', 'Approved', 'Rejected'))
) ENGINE = InnoDB;

/* ---------- Settings and activity ---------- */
CREATE TABLE IF NOT EXISTS Settings
(
    SettingKey    VARCHAR(50)  NOT NULL,
    SettingValue  VARCHAR(300) NOT NULL,
    PRIMARY KEY (SettingKey)
) ENGINE = InnoDB;

CREATE TABLE IF NOT EXISTS ActivityRecords
(
    ActivityId  INT          NOT NULL AUTO_INCREMENT,
    UserId      INT          NOT NULL,
    Action      VARCHAR(20)  NOT NULL,
    Details     VARCHAR(500) NOT NULL,
    LoggedAt    DATETIME(6)  NOT NULL,
    PRIMARY KEY (ActivityId),
    INDEX IX_Activity_LoggedAt (LoggedAt),
    CONSTRAINT FK_Activity_User FOREIGN KEY (UserId) REFERENCES Users (UserId)
) ENGINE = InnoDB;

/* ---------- Views ---------- */
-- The time an order reached each status, read from the status history.
CREATE OR REPLACE VIEW OrderTimeline AS
SELECT  o.OrderId,
        o.CreatedAt AS ReceivedAt,
        MAX(CASE WHEN h.Status = 'Accepted' THEN h.ChangedAt END) AS AcceptedAt,
        MAX(CASE WHEN h.Status = 'Preparing' THEN h.ChangedAt END) AS PreparingAt,
        MAX(CASE WHEN h.Status = 'Ready' THEN h.ChangedAt END) AS ReadyAt,
        MAX(CASE WHEN h.Status IN ('ServedOrPickedUp', 'Cancelled') THEN h.ChangedAt END) AS CompletedAt
FROM Orders o
LEFT JOIN OrderStatusHistory h ON h.OrderId = o.OrderId
GROUP BY o.OrderId, o.CreatedAt;

-- What was paid for each order and how much of it was given back.
CREATE OR REPLACE VIEW OrderPayments AS
SELECT  p.PaymentId, p.OrderId, p.PaidAt,
        p.AmountDue AS AmountPaid,
        IFNULL((SELECT SUM(r.Amount) FROM Refunds r
                WHERE r.OrderId = p.OrderId AND r.RefundType = 'Refund' AND r.Status = 'Approved'), 0) AS AmountRefunded
FROM Payments p;

/* ---------- Starting data ---------- */
-- IGNORE skips the rows that are already there.
INSERT IGNORE INTO Users (UserId, FirstName, LastName, FullName, Username, PasswordHash, Role) VALUES
(1, 'System',  'Admin',   'System Admin',  'admin',   '100000.8p6dNqF/XJXIouwOEQ/sug==.u5R7n3txV+fNuGwt9jnxjBYqVpHJCWmxu+4KLzh3pWU=', 'Admin'),
(2, 'Main',    'Cashier', 'Main Cashier',  'cashier', '100000.RxAxC+NU8qCZJLaFMFxoQw==.xqw6D3dW3nXeJnwcQIiW86lQRluezSUTHODbQk9lbW4=', 'Cashier'),
(3, 'Kitchen', 'Staff',   'Kitchen Staff', 'kitchen', '100000.xuVQbxztBWXh5Rn0ajaVZA==.K7LZ83F7Q+IXPupNBkUNZ7RJ50W7lm0Fu8KpvnaicI4=', 'KitchenStaff');

INSERT IGNORE INTO MenuCategories (CategoryId, Name, Description) VALUES
(1, 'Meals', 'Rice meals and main dishes'),
(2, 'Drinks', 'Hot and cold drinks'),
(3, 'Desserts', 'Sweets'),
(4, 'Snacks', 'Light bites');

INSERT IGNORE INTO MenuItems (MenuItemId, CategoryId, Name, Description, Price) VALUES
(1,  1, 'Chicken Adobo',     'Chicken in soy sauce and vinegar, with rice', 120.00),
(2,  1, 'Pork Sinigang',     'Sour tamarind soup, with rice',               140.00),
(3,  1, 'Beef Tapa',         'Cured beef with egg and garlic rice',         135.00),
(4,  1, 'Fried Chicken',     'Two pieces, with rice',                       115.00),
(5,  2, 'Iced Tea',          'House blend',                                  35.00),
(6,  2, 'Calamansi Juice',   'Freshly squeezed',                             40.00),
(7,  2, 'Brewed Coffee',     'Local beans',                                  50.00),
(8,  3, 'Halo-Halo',         'Shaved ice with milk and toppings',            85.00),
(9,  3, 'Leche Flan',        'Caramel custard',                              60.00),
(10, 4, 'Lumpiang Shanghai', 'Six pieces',                                   75.00),
(11, 4, 'Cheeseburger',      'Beef patty with cheese',                       90.00),
(12, 4, 'French Fries',      'Salted',                                       55.00);

INSERT IGNORE INTO Modifiers (ModifierId, Name, Type, ExtraPrice, CategoryId) VALUES
(1, 'Medium',       'Size',   10.00, 2),
(2, 'Large',        'Size',   20.00, 2),
(3, 'Extra Rice',   'AddOn',  20.00, 1),
(4, 'Extra Egg',    'AddOn',  15.00, 1),
(5, 'Extra Cheese', 'AddOn',  15.00, 4),
(6, 'No Onions',    'Option',  0.00, 1),
(7, 'Spicy',        'Option',  0.00, 1),
(8, 'Less Ice',     'Option',  0.00, 2),
(9, 'Less Sugar',   'Option',  0.00, 2);

INSERT IGNORE INTO Tables (TableId, TableNumber, Capacity) VALUES
(1, 'T1', 2), (2, 'T2', 2), (3, 'T3', 4), (4, 'T4', 4), (5, 'T5', 4), (6, 'T6', 4), (7, 'T7', 6), (8, 'T8', 8);

INSERT IGNORE INTO PaymentMethods (PaymentMethodId, Name, IsCash) VALUES
(1, 'Cash', 1), (2, 'GCash', 0), (3, 'Maya', 0), (4, 'Credit / Debit Card', 0);

INSERT IGNORE INTO Settings (SettingKey, SettingValue) VALUES
('TaxRate', '12'),
('ServiceChargeRate', '0'),
('SeniorPwdDiscountRate', '20'),
('MaxPromoDiscountRate', '100'),
('PricesIncludeTax', 'False'),
('LateThresholdMinutes', '15'),
('EditAllowedUntil', 'Accepted'),
('MaxQuantityPerItem', '50'),
('ConfirmBeforeCancel', 'True'),
('RequireManagerApproval', 'True'),
('StoreName', 'OrderNamo'),
('StoreAddress', ''),
('ReceiptFooter', 'Thank you! Feeding you like family.');
