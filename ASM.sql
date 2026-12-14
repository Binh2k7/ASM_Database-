/*
===========================================================
MILK TEA STORE SALES MANAGEMENT SYSTEM
SQL Server Database - Final Version (Fixed)
===========================================================
*/
USE master;
GO
IF DB_ID('MilkTeaStoreDB') IS NOT NULL
BEGIN
    ALTER DATABASE MilkTeaStoreDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MilkTeaStoreDB;
END
GO
CREATE DATABASE MilkTeaStoreDB;
GO
USE MilkTeaStoreDB;
GO

-----------------------------------------------------------
-- TABLES
-----------------------------------------------------------
CREATE TABLE dbo.Categories
(
    CategoryID   INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    Description  NVARCHAR(255) NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_Categories_CategoryName UNIQUE (CategoryName)
);
GO

CREATE TABLE dbo.Customers
(
    CustomerID   INT IDENTITY(1,1) NOT NULL,
    CustomerName NVARCHAR(100) NOT NULL,
    Phone        VARCHAR(15) NULL,
    Address      NVARCHAR(255) NULL,
    Email        VARCHAR(150) NULL,
    CONSTRAINT PK_Customers PRIMARY KEY (CustomerID),
    CONSTRAINT CK_Customers_Name CHECK (LEN(LTRIM(RTRIM(CustomerName))) > 0)
);
GO

CREATE TABLE dbo.Employees
(
    EmployeeID         INT IDENTITY(1,1) NOT NULL,
    EmployeeName       NVARCHAR(100) NOT NULL,
    Phone              VARCHAR(15) NULL,
    Position           VARCHAR(20) NOT NULL,
    Username           VARCHAR(50) NOT NULL,
    PasswordHash       VARCHAR(255) NOT NULL,
    MustChangePassword BIT NOT NULL CONSTRAINT DF_Employees_MustChangePassword DEFAULT (1),
    IsActive           BIT NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT (1),
    CanViewReports     BIT NOT NULL CONSTRAINT DF_Employees_CanViewReports DEFAULT (0),
    CONSTRAINT PK_Employees PRIMARY KEY (EmployeeID),
    CONSTRAINT UQ_Employees_Username UNIQUE (Username),
    CONSTRAINT CK_Employees_Position CHECK (Position IN ('Admin','Sales','Warehouse','Manager')),
    CONSTRAINT CK_Employees_Name CHECK (LEN(LTRIM(RTRIM(EmployeeName))) > 0)
);
GO

CREATE TABLE dbo.Suppliers
(
    SupplierID   INT IDENTITY(1,1) NOT NULL,
    SupplierName NVARCHAR(150) NOT NULL,
    Phone        VARCHAR(15) NULL,
    Address      NVARCHAR(255) NULL,
    CONSTRAINT PK_Suppliers PRIMARY KEY (SupplierID),
    CONSTRAINT UQ_Suppliers_Name UNIQUE (SupplierName)
);
GO

CREATE TABLE dbo.Products
(
    ProductID     INT IDENTITY(1,1) NOT NULL,
    CategoryID    INT NOT NULL,
    ProductName   NVARCHAR(100) NOT NULL,
    UnitPrice     DECIMAL(12,2) NOT NULL,
    CostPrice     DECIMAL(12,2) NOT NULL,
    StockQuantity INT NOT NULL CONSTRAINT DF_Products_Stock DEFAULT (0),
    ImagePath     NVARCHAR(500) NULL,
    Status        BIT NOT NULL CONSTRAINT DF_Products_Status DEFAULT (1),
    CONSTRAINT PK_Products PRIMARY KEY (ProductID),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID) REFERENCES dbo.Categories(CategoryID),
    CONSTRAINT UQ_Products_Name UNIQUE (ProductName),
    CONSTRAINT CK_Products_UnitPrice CHECK (UnitPrice > 0),
    CONSTRAINT CK_Products_CostPrice CHECK (CostPrice >= 0),
    CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0),
    CONSTRAINT CK_Products_PriceRelation CHECK (CostPrice <= UnitPrice)
);
GO

CREATE TABLE dbo.Orders
(
    OrderID     INT IDENTITY(1,1) NOT NULL,
    CustomerID  INT NULL,
    EmployeeID  INT NOT NULL,
    OrderDate   DATETIME2(0) NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT (SYSDATETIME()),
    TotalAmount DECIMAL(12,2) NOT NULL CONSTRAINT DF_Orders_TotalAmount DEFAULT (0),
    Status      VARCHAR(20) NOT NULL CONSTRAINT DF_Orders_Status DEFAULT ('Pending'),
    CONSTRAINT PK_Orders PRIMARY KEY (OrderID),
    CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID),
    CONSTRAINT FK_Orders_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT CK_Orders_TotalAmount CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Orders_Status CHECK (Status IN ('Pending','Completed','Cancelled'))
);
GO

CREATE TABLE dbo.OrderDetails
(
    OrderDetailID INT IDENTITY(1,1) NOT NULL,
    OrderID       INT NOT NULL,
    ProductID     INT NOT NULL,
    Quantity      INT NOT NULL,
    UnitPrice     DECIMAL(12,2) NOT NULL,
    CostPrice     DECIMAL(12,2) NULL,  -- filled at insert by procedure; backfilled for sample data
    Subtotal      AS (CONVERT(DECIMAL(12,2), Quantity * UnitPrice)) PERSISTED,
    CONSTRAINT PK_OrderDetails PRIMARY KEY (OrderDetailID),
    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderID) REFERENCES dbo.Orders(OrderID),
    CONSTRAINT FK_OrderDetails_Products FOREIGN KEY (ProductID) REFERENCES dbo.Products(ProductID),
    CONSTRAINT UQ_OrderDetails_Order_Product UNIQUE (OrderID, ProductID),
    CONSTRAINT CK_OrderDetails_Quantity CHECK (Quantity >= 1),
    CONSTRAINT CK_OrderDetails_UnitPrice CHECK (UnitPrice > 0)
);
GO

CREATE TABLE dbo.Payments
(
    PaymentID     INT IDENTITY(1,1) NOT NULL,
    OrderID       INT NOT NULL,
    PaymentDate   DATETIME2(0) NOT NULL CONSTRAINT DF_Payments_Date DEFAULT (SYSDATETIME()),
    Amount        DECIMAL(12,2) NOT NULL,
    PaymentMethod VARCHAR(20) NOT NULL,
    PaymentStatus VARCHAR(20) NOT NULL CONSTRAINT DF_Payments_Status DEFAULT ('Paid'),
    CONSTRAINT PK_Payments PRIMARY KEY (PaymentID),
    CONSTRAINT FK_Payments_Orders FOREIGN KEY (OrderID) REFERENCES dbo.Orders(OrderID),
    CONSTRAINT UQ_Payments_Order UNIQUE (OrderID),
    CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Payments_Method CHECK (PaymentMethod IN ('Cash','Card','BankTransfer')),
    CONSTRAINT CK_Payments_Status CHECK (PaymentStatus IN ('Pending','Paid','Refunded'))
);
GO

CREATE TABLE dbo.Purchases
(
    PurchaseID   INT IDENTITY(1,1) NOT NULL,
    SupplierID   INT NOT NULL,
    EmployeeID   INT NOT NULL,
    PurchaseDate DATETIME2(0) NOT NULL CONSTRAINT DF_Purchases_Date DEFAULT (SYSDATETIME()),
    TotalCost    DECIMAL(12,2) NOT NULL CONSTRAINT DF_Purchases_TotalCost DEFAULT (0),
    CONSTRAINT PK_Purchases PRIMARY KEY (PurchaseID),
    CONSTRAINT FK_Purchases_Suppliers FOREIGN KEY (SupplierID) REFERENCES dbo.Suppliers(SupplierID),
    CONSTRAINT FK_Purchases_Employees FOREIGN KEY (EmployeeID) REFERENCES dbo.Employees(EmployeeID),
    CONSTRAINT CK_Purchases_TotalCost CHECK (TotalCost >= 0)
);
GO

CREATE TABLE dbo.PurchaseDetails
(
    PurchaseDetailID INT IDENTITY(1,1) NOT NULL,
    PurchaseID       INT NOT NULL,
    ProductID        INT NOT NULL,
    Quantity         INT NOT NULL,
    UnitCost         DECIMAL(12,2) NOT NULL,
    Subtotal         AS (CONVERT(DECIMAL(12,2), Quantity * UnitCost)) PERSISTED,
    CONSTRAINT PK_PurchaseDetails PRIMARY KEY (PurchaseDetailID),
    CONSTRAINT FK_PurchaseDetails_Purchases FOREIGN KEY (PurchaseID) REFERENCES dbo.Purchases(PurchaseID),
    CONSTRAINT FK_PurchaseDetails_Products FOREIGN KEY (ProductID) REFERENCES dbo.Products(ProductID),
    CONSTRAINT UQ_PurchaseDetails_Purchase_Product UNIQUE (PurchaseID, ProductID),
    CONSTRAINT CK_PurchaseDetails_Quantity CHECK (Quantity >= 1),
    CONSTRAINT CK_PurchaseDetails_UnitCost CHECK (UnitCost >= 0)
);
GO

-----------------------------------------------------------
-- FILTERED UNIQUE INDEXES (allow multiple NULLs)
-----------------------------------------------------------
CREATE UNIQUE INDEX UQ_Customers_Phone
    ON dbo.Customers(Phone) WHERE Phone IS NOT NULL;
GO
CREATE UNIQUE INDEX UQ_Customers_Email
    ON dbo.Customers(Email) WHERE Email IS NOT NULL;
GO
CREATE UNIQUE INDEX UQ_Employees_Phone
    ON dbo.Employees(Phone) WHERE Phone IS NOT NULL;
GO
CREATE UNIQUE INDEX UQ_Suppliers_Phone
    ON dbo.Suppliers(Phone) WHERE Phone IS NOT NULL;
GO

-----------------------------------------------------------
-- INDEXES
-----------------------------------------------------------
CREATE INDEX IX_Products_CategoryID ON dbo.Products(CategoryID);
CREATE INDEX IX_Products_ProductName ON dbo.Products(ProductName);
CREATE INDEX IX_Customers_CustomerName ON dbo.Customers(CustomerName);
CREATE INDEX IX_Orders_OrderDate ON dbo.Orders(OrderDate);
CREATE INDEX IX_Orders_CustomerID ON dbo.Orders(CustomerID);
CREATE INDEX IX_Orders_EmployeeID ON dbo.Orders(EmployeeID);
CREATE INDEX IX_OrderDetails_OrderID ON dbo.OrderDetails(OrderID);
CREATE INDEX IX_OrderDetails_ProductID ON dbo.OrderDetails(ProductID);
CREATE INDEX IX_Purchases_PurchaseDate ON dbo.Purchases(PurchaseDate);
CREATE INDEX IX_PurchaseDetails_ProductID ON dbo.PurchaseDetails(ProductID);
GO

-----------------------------------------------------------
-- DISCOUNT CODES
-----------------------------------------------------------
CREATE TABLE dbo.DiscountCodes
(
    DiscountID      INT IDENTITY(1,1) NOT NULL,
    Code            VARCHAR(30) NOT NULL,
    Description     NVARCHAR(200) NULL,
    DiscountType    VARCHAR(10) NOT NULL,
    DiscountValue   DECIMAL(12,2) NOT NULL,
    MinOrderAmount  DECIMAL(12,2) NOT NULL CONSTRAINT DF_Discount_MinOrder DEFAULT (0),
    ValidFrom       DATE NOT NULL,
    ValidTo         DATE NOT NULL,
    MaxUsage        INT NULL,
    UsedCount       INT NOT NULL CONSTRAINT DF_Discount_Used DEFAULT (0),
    IsActive        BIT NOT NULL CONSTRAINT DF_Discount_Active DEFAULT (1),
    CreatedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_Discount_Created DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_DiscountCodes PRIMARY KEY (DiscountID),
    CONSTRAINT UQ_DiscountCodes_Code UNIQUE (Code),
    CONSTRAINT CK_Discount_Type CHECK (DiscountType IN ('Percent','Amount')),
    CONSTRAINT CK_Discount_Value CHECK (DiscountValue > 0),
    CONSTRAINT CK_Discount_Dates CHECK (ValidTo >= ValidFrom)
);
GO

-----------------------------------------------------------
-- SAMPLE DATA
-----------------------------------------------------------
INSERT INTO dbo.Categories (CategoryName, Description) VALUES
(N'Milk Tea', N'Milk tea drinks'),
(N'Fruit Tea', N'Fruit tea drinks'),
(N'Coffee', N'Coffee drinks'),
(N'Snacks', N'Food and snacks'),
(N'Smoothie', N'Sinh tố trái cây tươi'),
(N'Topping', N'Topping thêm cho đồ uống'),
(N'Special Drink', N'Đồ uống đặc biệt theo mùa');
GO

INSERT INTO dbo.Customers (CustomerName, Phone, Address, Email) VALUES
(N'Nguyen Van An', '0901000001', N'Can Tho', 'an@example.com'),
(N'Tran Thi Binh', '0901000002', N'Can Tho', 'binh@example.com'),
(N'Le Minh Chau', '0901000003', N'Can Tho', 'chau@example.com'),
(N'Pham Hoang Dung', '0901000004', N'Ninh Kieu, Can Tho', 'dung.ph@example.com'),
(N'Vo Thi Em', '0901000005', N'Cai Rang, Can Tho', 'em.vo@example.com'),
(N'Huynh Van Phuc', '0901000006', N'O Mon, Can Tho', NULL),
(N'Do Thi Giang', '0901000007', N'Binh Thuy, Can Tho', 'giang.do@example.com'),
(N'Nguyen Minh Hai', '0901000008', N'Can Tho', 'hai.nm@example.com'),
(N'Tran Quoc Khanh', NULL, N'Ho Chi Minh City', 'khanh.tq@example.com'),
(N'Le Thi Lan', '0901000010', N'Can Tho', 'lan.le@example.com'),
(N'Phan Van Minh', '0901000011', N'Vinh Long', NULL),
(N'Bui Thi Nga', '0901000012', N'Can Tho', 'nga.bui@example.com'),
(N'Dang Hoang Phu', '0901000013', N'Can Tho', 'phu.dh@example.com');
GO

INSERT INTO dbo.Employees (EmployeeName, Phone, Position, Username, PasswordHash, MustChangePassword, IsActive) VALUES
(N'Administrator', '0911000001', 'Admin', 'admin', 'DEMO_HASH_ADMIN', 0, 1),
(N'Sales Staff', '0911000002', 'Sales', 'sales01', 'DEMO_HASH_SALES', 1, 1),
(N'Warehouse Staff', '0911000003', 'Warehouse', 'warehouse01', 'DEMO_HASH_WAREHOUSE', 1, 1),
(N'Store Manager', '0911000004', 'Manager', 'manager01', 'DEMO_HASH_MANAGER', 1, 1),
(N'Nguyen Thi Mai', '0911000005', 'Sales', 'sales02', 'DEMO_HASH_SALES02', 1, 1),
(N'Tran Van Long', '0911000006', 'Warehouse', 'warehouse02', 'DEMO_HASH_WH02', 1, 1),
(N'Le Hoang Nam', '0911000007', 'Manager', 'manager02', 'DEMO_HASH_MGR02', 0, 1),
(N'Pham Thi Oanh', '0911000008', 'Sales', 'sales03', 'DEMO_HASH_SALES03', 1, 0);
GO

INSERT INTO dbo.Suppliers (SupplierName, Phone, Address) VALUES
(N'ABC Beverage Supplier', '0922000001', N'Can Tho'),
(N'Fresh Tea Supplier', '0922000002', N'Ho Chi Minh City'),
(N'Can Tho Dairy Co', '0922000003', N'Can Tho'),
(N'Premium Coffee Beans', '0922000004', N'Da Lat'),
(N'Snack & Topping VN', '0922000005', N'Binh Duong');
GO

INSERT INTO dbo.Products (CategoryID, ProductName, UnitPrice, CostPrice, StockQuantity, ImagePath, Status) VALUES
(1, N'Classic Milk Tea', 25000, 10000, 0, N'/images/classic-milk-tea.jpg', 1),
(1, N'Brown Sugar Milk Tea', 30000, 12000, 0, N'/images/brown-sugar-milk-tea.jpg', 1),
(2, N'Peach Fruit Tea', 28000, 11000, 0, N'/images/peach-fruit-tea.jpg', 1),
(2, N'Mango Fruit Tea', 30000, 12000, 0, N'/images/mango-fruit-tea.jpg', 1),
(3, N'Milk Coffee', 25000, 9000, 0, N'/images/milk-coffee.jpg', 1),
(4, N'French Fries', 20000, 7000, 0, N'/images/french-fries.jpg', 1),
(1, N'Taro Milk Tea', 32000, 13000, 0, N'/images/taro-milk-tea.jpg', 1),
(1, N'Matcha Latte', 35000, 15000, 0, N'/images/matcha-latte.jpg', 1),
(2, N'Lychee Fruit Tea', 29000, 11500, 0, N'/images/lychee-fruit-tea.jpg', 1),
(2, N'Passion Fruit Tea', 27000, 10500, 0, N'/images/passion-fruit-tea.jpg', 1),
(3, N'Black Coffee', 20000, 7000, 0, N'/images/black-coffee.jpg', 1),
(3, N'Cappuccino', 32000, 14000, 0, N'/images/cappuccino.jpg', 1),
(4, N'Chicken Nuggets', 25000, 9000, 0, N'/images/chicken-nuggets.jpg', 1),
(4, N'Cheese Stick', 22000, 8000, 0, N'/images/cheese-stick.jpg', 1),
(5, N'Mango Smoothie', 38000, 16000, 0, N'/images/mango-smoothie.jpg', 1),
(5, N'Strawberry Smoothie', 36000, 15000, 0, N'/images/strawberry-smoothie.jpg', 1),
(6, N'Pearl Topping', 5000, 1500, 0, N'/images/pearl.jpg', 1),
(6, N'Jelly Topping', 5000, 1800, 0, N'/images/jelly.jpg', 1),
(7, N'Seasonal Special - Autumn', 45000, 18000, 0, N'/images/autumn-special.jpg', 1),
(1, N'Old Classic (Ngưng bán)', 22000, 9000, 0, N'/images/old-classic.jpg', 0);
GO

INSERT INTO dbo.Purchases (SupplierID, EmployeeID, PurchaseDate, TotalCost) VALUES
(1, 3, '2026-09-01', 0),
(2, 3, '2026-09-05', 0),
(1, 3, '2026-09-08', 0),
(3, 6, '2026-09-12', 0),
(4, 3, '2026-09-15', 0),
(2, 6, '2026-09-18', 0),
(5, 3, '2026-09-20', 0),
(1, 6, '2026-09-25', 0);
GO

INSERT INTO dbo.PurchaseDetails (PurchaseID, ProductID, Quantity, UnitCost) VALUES
(1, 1, 50, 10000),
(1, 2, 40, 12000),
(2, 3, 30, 11000),
(2, 4, 25, 12000),
(3, 1, 60, 10000),
(3, 5, 40, 9000),
(3, 11, 80, 7000),
(4, 7, 50, 9000),
(4, 8, 40, 8000),
(4, 17, 100, 1500),
(4, 18, 80, 1800),
(5, 9, 35, 16000),
(5, 10, 30, 15000),
(5, 19, 20, 18000),
(6, 2, 50, 12000),
(6, 6, 40, 14000),
(6, 12, 45, 11500),
(7, 13, 100, 7000),
(7, 3, 40, 11000),
(7, 4, 35, 12000),
(7, 14, 50, 8000),   -- <-- added (Cheese Stick)
(7, 15, 30, 16000),   -- <-- added (Mango Smoothie – optional but recommended)
(7, 16, 30, 15000),   -- <-- added (Strawberry Smoothie – optional but recommended)
(8, 1, 100, 9800),
(8, 2, 80, 11800),
(8, 5, 90, 8800),
(8, 11, 120, 6800);
GO

INSERT INTO dbo.Orders (CustomerID, EmployeeID, OrderDate, TotalAmount, Status) VALUES
(1, 2, '2026-09-10 09:30:00', 0, 'Completed'),
(2, 2, '2026-09-10 10:15:00', 0, 'Completed'),
(3, 2, '2026-09-11 14:20:00', 0, 'Completed'),
(1, 2, '2026-09-12 16:10:00', 0, 'Completed'),
(NULL, 2, '2026-09-13 18:00:00', 0, 'Completed'),
(4, 2, '2026-09-14 08:45:00', 0, 'Completed'),
(5, 5, '2026-09-14 11:20:00', 0, 'Completed'),
(NULL, 2, '2026-09-14 15:30:00', 0, 'Completed'),
(6, 5, '2026-09-15 09:10:00', 0, 'Completed'),
(7, 2, '2026-09-15 13:40:00', 0, 'Completed'),
(1, 5, '2026-09-16 10:00:00', 0, 'Cancelled'),
(8, 2, '2026-09-16 16:25:00', 0, 'Completed'),
(9, 5, '2026-09-17 08:15:00', 0, 'Completed'),
(NULL, 2, '2026-09-17 12:50:00', 0, 'Completed'),
(10, 5, '2026-09-18 14:30:00', 0, 'Completed'),
(2, 2, '2026-09-18 17:45:00', 0, 'Completed'),
(3, 5, '2026-09-19 09:30:00', 0, 'Pending'),
(4, 2, '2026-09-19 11:00:00', 0, 'Completed'),
(NULL, 5, '2026-09-20 15:20:00', 0, 'Completed'),
(5, 2, '2026-09-21 10:40:00', 0, 'Completed'),
(6, 5, '2026-09-22 13:15:00', 0, 'Completed'),
(7, 2, '2026-09-23 16:00:00', 0, 'Completed'),
(1, 5, '2026-09-24 09:50:00', 0, 'Pending'),
(8, 2, '2026-09-25 12:30:00', 0, 'Completed'),
(9, 5, '2026-09-26 14:10:00', 0, 'Completed'),
-- Added 26th order so existing OrderDetails / Payments rows are valid
(10, 2, '2026-09-27 11:00:00', 0, 'Completed');
GO

INSERT INTO dbo.OrderDetails (OrderID, ProductID, Quantity, UnitPrice) VALUES
(1, 1, 1, 25000),
(1, 5, 1, 25000),
(2, 2, 1, 30000),
(2, 3, 1, 28000),
(3, 4, 2, 30000),
(3, 6, 1, 20000),
(4, 5, 2, 25000),
(5, 2, 1, 30000),
(6, 7, 1, 32000),
(6, 9, 1, 38000),
(6, 17, 2, 5000),
(6, 6, 1, 20000),
(7, 8, 1, 32000),
(8, 2, 1, 30000),
(8, 18, 1, 5000),
(8, 13, 1, 20000),
(9, 9, 2, 38000),
(9, 10, 1, 36000),
(9, 7, 1, 25000),
(9, 17, 2, 5000),
(10, 3, 1, 28000),
(10, 4, 1, 30000),
(10, 6, 1, 20000),
(11, 1, 1, 25000),
(12, 5, 1, 25000),
(12, 11, 1, 20000),
(12, 14, 1, 22000),
(12, 18, 2, 5000),
(13, 9, 2, 38000),
(13, 10, 1, 36000),
(13, 2, 1, 30000),
(13, 7, 1, 25000),
(13, 17, 3, 5000),
(14, 13, 1, 20000),
(15, 4, 1, 30000),
(15, 12, 1, 29000),
(15, 6, 1, 20000),
(16, 8, 1, 32000),
(16, 9, 1, 38000),
(16, 14, 1, 22000),
(16, 17, 2, 5000),
(17, 1, 1, 25000),
(17, 5, 1, 25000),
(18, 9, 3, 38000),
(18, 10, 2, 36000),
(18, 19, 1, 45000),
(18, 7, 1, 25000),
(18, 17, 4, 5000),
(19, 2, 1, 30000),
(19, 18, 1, 5000),
(20, 3, 2, 28000),
(20, 11, 1, 20000),
(20, 6, 1, 20000),
(21, 5, 1, 25000),
(21, 12, 1, 29000),
(21, 14, 1, 22000),
(22, 9, 1, 38000),
(22, 10, 1, 36000),
(22, 13, 1, 20000),
(22, 17, 2, 5000),
(23, 4, 1, 30000),
(23, 8, 1, 32000),
(23, 7, 1, 25000),
(23, 18, 2, 5000),
(24, 1, 1, 25000),
(24, 17, 1, 5000),
(25, 2, 1, 30000),
(25, 3, 1, 28000),
(25, 6, 1, 20000),
(26, 9, 1, 38000),
(26, 5, 1, 25000),
(26, 14, 1, 22000),
(26, 18, 1, 5000);
GO

INSERT INTO dbo.Payments (OrderID, Amount, PaymentMethod, PaymentStatus) VALUES
(1, 50000, 'Cash', 'Paid'),
(2, 58000, 'Card', 'Paid'),
(3, 80000, 'BankTransfer', 'Paid'),
(4, 50000, 'Cash', 'Paid'),
(5, 30000, 'Cash', 'Paid'),
(6, 95000, 'Card', 'Paid'),
(7, 32000, 'Cash', 'Paid'),
(8, 45000, 'Cash', 'Paid'),
(9, 128000, 'BankTransfer', 'Paid'),
(10, 67000, 'Card', 'Paid'),
(12, 89000, 'Cash', 'Paid'),
(13, 156000, 'BankTransfer', 'Paid'),
(14, 20000, 'Cash', 'Paid'),
(15, 73000, 'Card', 'Paid'),
(16, 110000, 'BankTransfer', 'Paid'),
(18, 215000, 'BankTransfer', 'Paid'),
(19, 35000, 'Cash', 'Paid'),
(20, 92000, 'Card', 'Paid'),
(21, 61000, 'Cash', 'Paid'),
(22, 145000, 'BankTransfer', 'Paid'),
(25, 78000, 'Cash', 'Paid'),
(26, 99000, 'Card', 'Paid');
GO

-----------------------------------------------------------
-- CẬP NHẬT LẠI DỮ LIỆU SAU KHI INSERT
-----------------------------------------------------------
-- Snapshot historical cost for sample OrderDetails (from current product cost at load time)
UPDATE od SET od.CostPrice = p.CostPrice
FROM dbo.OrderDetails od
INNER JOIN dbo.Products p ON od.ProductID = p.ProductID;
GO

ALTER TABLE dbo.OrderDetails ALTER COLUMN CostPrice DECIMAL(12,2) NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_OrderDetails_CostPrice')
    ALTER TABLE dbo.OrderDetails ADD CONSTRAINT CK_OrderDetails_CostPrice CHECK (CostPrice >= 0);
GO

UPDATE o
SET TotalAmount = ISNULL((SELECT SUM(od.Subtotal) FROM dbo.OrderDetails od WHERE od.OrderID = o.OrderID), 0)
FROM dbo.Orders o;
GO

UPDATE p
SET TotalCost = ISNULL((SELECT SUM(pd.Subtotal) FROM dbo.PurchaseDetails pd WHERE pd.PurchaseID = p.PurchaseID), 0)
FROM dbo.Purchases p;
GO

UPDATE p
SET StockQuantity = 
    ISNULL((SELECT SUM(pd.Quantity) FROM dbo.PurchaseDetails pd WHERE pd.ProductID = p.ProductID), 0)
    - ISNULL((
        SELECT SUM(od.Quantity) 
        FROM dbo.OrderDetails od
        INNER JOIN dbo.Orders o ON od.OrderID = o.OrderID
        WHERE od.ProductID = p.ProductID 
          AND o.Status <> 'Cancelled'
    ), 0)
FROM dbo.Products p;
GO

INSERT INTO dbo.DiscountCodes (Code, Description, DiscountType, DiscountValue, MinOrderAmount, ValidFrom, ValidTo, MaxUsage)
VALUES
('WELCOME10', N'10% off for new customers', 'Percent', 10, 50000, '2026-01-01', '2026-12-31', 100),
('SAVE20K',   N'Flat 20,000 VND off', 'Amount', 20000, 100000, '2026-01-01', '2026-12-31', NULL),
('TEA15',     N'15% off milk tea orders', 'Percent', 15, 0, '2026-09-01', '2026-12-31', 50);
GO

-----------------------------------------------------------
-- VIEWS
-----------------------------------------------------------
CREATE VIEW dbo.vw_DailyRevenue AS
SELECT CAST(OrderDate AS DATE) AS SaleDate,
       COUNT(*) AS NumberOfOrders,
       SUM(TotalAmount) AS Revenue
FROM dbo.Orders
WHERE Status = 'Completed'
GROUP BY CAST(OrderDate AS DATE);
GO

CREATE VIEW dbo.vw_MonthlyRevenue AS
SELECT YEAR(OrderDate) AS SaleYear,
       MONTH(OrderDate) AS SaleMonth,
       COUNT(*) AS NumberOfOrders,
       SUM(TotalAmount) AS Revenue
FROM dbo.Orders
WHERE Status = 'Completed'
GROUP BY YEAR(OrderDate), MONTH(OrderDate);
GO

CREATE VIEW dbo.vw_TopProducts AS
SELECT p.ProductID, p.ProductName,
       SUM(od.Quantity) AS TotalSold,
       SUM(od.Subtotal) AS SalesValue
FROM dbo.OrderDetails od
INNER JOIN dbo.Orders o ON od.OrderID = o.OrderID
INNER JOIN dbo.Products p ON od.ProductID = p.ProductID
WHERE o.Status = 'Completed'
GROUP BY p.ProductID, p.ProductName;
GO

CREATE VIEW dbo.vw_CustomerPurchaseHistory AS
SELECT c.CustomerID, c.CustomerName, o.OrderID, o.OrderDate,
       p.ProductName, od.Quantity, od.UnitPrice, od.Subtotal
FROM dbo.Customers c
INNER JOIN dbo.Orders o ON c.CustomerID = o.CustomerID
INNER JOIN dbo.OrderDetails od ON o.OrderID = od.OrderID
INNER JOIN dbo.Products p ON od.ProductID = p.ProductID;
GO

CREATE VIEW dbo.vw_InventoryReport AS
SELECT p.ProductID, p.ProductName, c.CategoryName,
       p.StockQuantity, p.CostPrice, p.UnitPrice, p.ImagePath,
       CASE WHEN p.StockQuantity = 0 THEN 'Out of Stock'
            WHEN p.StockQuantity <= 20 THEN 'Low Stock'
            ELSE 'Available' END AS StockStatus
FROM dbo.Products p
INNER JOIN dbo.Categories c ON p.CategoryID = c.CategoryID;
GO

CREATE VIEW dbo.vw_ProfitReport AS
SELECT p.ProductID, p.ProductName,
       SUM(od.Quantity) AS QuantitySold,
       SUM(od.Subtotal) AS Revenue,
       SUM(od.Quantity * od.CostPrice) AS ProductCost,   -- historical cost at sale time
       SUM(od.Subtotal) - SUM(od.Quantity * od.CostPrice) AS Profit
FROM dbo.OrderDetails od
INNER JOIN dbo.Orders o ON od.OrderID = o.OrderID
INNER JOIN dbo.Products p ON od.ProductID = p.ProductID
WHERE o.Status = 'Completed'
GROUP BY p.ProductID, p.ProductName;
GO

-----------------------------------------------------------
-- ADDITIONAL VIEWS (for Admin reports)
-----------------------------------------------------------
CREATE VIEW dbo.vw_YearlyRevenue AS
SELECT YEAR(OrderDate) AS SaleYear,
       COUNT(*) AS NumberOfOrders,
       SUM(TotalAmount) AS Revenue
FROM dbo.Orders
WHERE Status = 'Completed'
GROUP BY YEAR(OrderDate);
GO

CREATE VIEW dbo.vw_ImportByProduct AS
SELECT p.ProductID, p.ProductName, c.CategoryName,
       SUM(pd.Quantity) AS TotalImported,
       SUM(pd.Subtotal) AS TotalImportValue,
       COUNT(DISTINCT pu.PurchaseID) AS NumberOfPurchases
FROM dbo.PurchaseDetails pd
INNER JOIN dbo.Purchases pu ON pd.PurchaseID = pu.PurchaseID
INNER JOIN dbo.Products p ON pd.ProductID = p.ProductID
INNER JOIN dbo.Categories c ON p.CategoryID = c.CategoryID
GROUP BY p.ProductID, p.ProductName, c.CategoryName;
GO

CREATE VIEW dbo.vw_ProfitByEmployee AS
SELECT e.EmployeeID, e.EmployeeName, e.Position,
       COUNT(DISTINCT o.OrderID) AS OrdersHandled,
       SUM(od.Subtotal) AS Revenue,
       SUM(od.Quantity * od.CostPrice) AS ProductCost,
       SUM(od.Subtotal) - SUM(od.Quantity * od.CostPrice) AS Profit
FROM dbo.Employees e
INNER JOIN dbo.Orders o ON e.EmployeeID = o.EmployeeID
INNER JOIN dbo.OrderDetails od ON o.OrderID = od.OrderID
WHERE o.Status = 'Completed'
GROUP BY e.EmployeeID, e.EmployeeName, e.Position;
GO

-----------------------------------------------------------
-- STORED PROCEDURES
-----------------------------------------------------------
CREATE PROCEDURE dbo.usp_SearchProducts
    @Keyword    NVARCHAR(100) = NULL,
    @CategoryID INT = NULL,
    @ProductID  INT = NULL,
    @MinPrice   DECIMAL(12,2) = NULL,
    @MaxPrice   DECIMAL(12,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @MinPrice IS NOT NULL AND @MaxPrice IS NOT NULL AND @MinPrice > @MaxPrice
        THROW 50030, 'MinPrice cannot be greater than MaxPrice.', 1;

    SELECT p.ProductID, p.ProductName, c.CategoryName,
           p.UnitPrice, p.CostPrice, p.StockQuantity, p.ImagePath, p.Status
    FROM dbo.Products p
    INNER JOIN dbo.Categories c ON p.CategoryID = c.CategoryID
    WHERE (@Keyword IS NULL OR LTRIM(RTRIM(@Keyword)) = N'' OR p.ProductName LIKE N'%' + @Keyword + N'%')
      AND (@CategoryID IS NULL OR p.CategoryID = @CategoryID)
      AND (@ProductID IS NULL OR p.ProductID = @ProductID)
      AND (@MinPrice IS NULL OR p.UnitPrice >= @MinPrice)
      AND (@MaxPrice IS NULL OR p.UnitPrice <= @MaxPrice)
    ORDER BY p.ProductName;
END;
GO

CREATE PROCEDURE dbo.usp_CreateOrder
    @CustomerID INT = NULL,
    @EmployeeID INT,
    @OrderID    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeID = @EmployeeID AND IsActive = 1)
        THROW 50001, 'Employee does not exist or is inactive.', 1;
    IF @CustomerID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerID = @CustomerID)
        THROW 50002, 'Customer does not exist.', 1;
    INSERT INTO dbo.Orders (CustomerID, EmployeeID, TotalAmount, Status)
    VALUES (@CustomerID, @EmployeeID, 0, 'Pending');
    SET @OrderID = SCOPE_IDENTITY();
END;
GO

CREATE PROCEDURE dbo.usp_AddOrderDetail
    @OrderID   INT,
    @ProductID INT,
    @Quantity  INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    DECLARE @OrderStatus VARCHAR(20);
    SELECT @OrderStatus = Status FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;
    IF @OrderStatus IS NULL
    BEGIN
        ROLLBACK;
        THROW 50011, 'Order does not exist.', 1;
    END;
    IF @OrderStatus <> 'Pending'
    BEGIN
        ROLLBACK;
        THROW 50012, 'Cannot add items to a Completed or Cancelled order.', 1;
    END;
    DECLARE @UnitPrice DECIMAL(12,2), @CostPrice DECIMAL(12,2), @Stock INT;
    SELECT @UnitPrice = UnitPrice, @CostPrice = CostPrice, @Stock = StockQuantity
    FROM dbo.Products WITH (UPDLOCK, ROWLOCK)
    WHERE ProductID = @ProductID AND Status = 1;
    IF @UnitPrice IS NULL
    BEGIN
        ROLLBACK;
        THROW 50003, 'Product does not exist or is inactive.', 1;
    END;
    IF @Quantity < 1
    BEGIN
        ROLLBACK;
        THROW 50004, 'Quantity must be at least 1.', 1;
    END;
    IF @Stock < @Quantity
    BEGIN
        ROLLBACK;
        THROW 50005, 'Not enough stock.', 1;
    END;
    IF EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderID = @OrderID AND ProductID = @ProductID)
        UPDATE dbo.OrderDetails
        SET Quantity = Quantity + @Quantity
        WHERE OrderID = @OrderID AND ProductID = @ProductID;
    ELSE
        INSERT INTO dbo.OrderDetails (OrderID, ProductID, Quantity, UnitPrice, CostPrice)
        VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice, @CostPrice);
    UPDATE dbo.Products
    SET StockQuantity = StockQuantity - @Quantity
    WHERE ProductID = @ProductID;
    UPDATE dbo.Orders
    SET TotalAmount = (SELECT SUM(Subtotal) FROM dbo.OrderDetails WHERE OrderID = @OrderID)
    WHERE OrderID = @OrderID;
    COMMIT;
END;
GO

CREATE PROCEDURE dbo.usp_RecordPayment
    @OrderID       INT,
    @Amount        DECIMAL(12,2),
    @PaymentMethod VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    DECLARE @OrderTotal DECIMAL(12,2), @OrderStatus VARCHAR(20);
    SELECT @OrderTotal = TotalAmount, @OrderStatus = Status
    FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderID = @OrderID;
    IF @OrderTotal IS NULL THROW 50006, 'Order does not exist.', 1;
    IF @OrderStatus = 'Cancelled' THROW 50006, 'Order is cancelled.', 1;
    IF @OrderStatus = 'Completed' THROW 50013, 'Order is already completed.', 1;
    IF @Amount <= 0 THROW 50007, 'Payment amount must be greater than zero.', 1;
    IF @Amount <> @OrderTotal THROW 50010, 'Payment amount must equal the order total.', 1;
    INSERT INTO dbo.Payments (OrderID, Amount, PaymentMethod, PaymentStatus)
    VALUES (@OrderID, @Amount, @PaymentMethod, 'Paid');
    UPDATE dbo.Orders SET Status = 'Completed' WHERE OrderID = @OrderID;
    COMMIT;
END;
GO

CREATE PROCEDURE dbo.usp_CancelOrder
    @OrderID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    IF NOT EXISTS (SELECT 1 FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK)
                   WHERE OrderID = @OrderID AND Status = 'Pending')
        THROW 50030, 'Only a Pending order can be cancelled.', 1;
    UPDATE p
    SET p.StockQuantity = p.StockQuantity + od.Quantity
    FROM dbo.Products p
    JOIN dbo.OrderDetails od ON od.ProductID = p.ProductID
    WHERE od.OrderID = @OrderID;
    UPDATE dbo.Orders SET Status = 'Cancelled' WHERE OrderID = @OrderID;
    COMMIT;
END;
GO

CREATE PROCEDURE dbo.usp_RecordPurchase
    @SupplierID INT,
    @EmployeeID INT,
    @ProductID  INT,
    @Quantity   INT,
    @UnitCost   DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    IF NOT EXISTS (SELECT 1 FROM dbo.Suppliers WHERE SupplierID = @SupplierID)
    BEGIN
        ROLLBACK;
        THROW 50014, 'Supplier does not exist.', 1;
    END;
    IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeID = @EmployeeID AND IsActive = 1)
    BEGIN
        ROLLBACK;
        THROW 50015, 'Employee does not exist or is inactive.', 1;
    END;
    IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductID = @ProductID AND Status = 1)
    BEGIN
        ROLLBACK;
        THROW 50016, 'Product does not exist or is inactive.', 1;
    END;
    IF @Quantity < 1
    BEGIN
        ROLLBACK;
        THROW 50008, 'Purchase quantity must be at least 1.', 1;
    END;
    IF @UnitCost < 0
    BEGIN
        ROLLBACK;
        THROW 50009, 'Unit cost cannot be negative.', 1;
    END;
    DECLARE @PurchaseID INT;
    INSERT INTO dbo.Purchases (SupplierID, EmployeeID, TotalCost)
    VALUES (@SupplierID, @EmployeeID, 0);
    SET @PurchaseID = SCOPE_IDENTITY();
    INSERT INTO dbo.PurchaseDetails (PurchaseID, ProductID, Quantity, UnitCost)
    VALUES (@PurchaseID, @ProductID, @Quantity, @UnitCost);
    UPDATE dbo.Products
    SET StockQuantity = StockQuantity + @Quantity
    WHERE ProductID = @ProductID;
    UPDATE dbo.Purchases
    SET TotalCost = (SELECT SUM(Subtotal) FROM dbo.PurchaseDetails WHERE PurchaseID = @PurchaseID)
    WHERE PurchaseID = @PurchaseID;
    COMMIT;
    SELECT @PurchaseID AS PurchaseID;
END;
GO

-----------------------------------------------------------
-- usp_ChangePassword (first-login / normal change)
-----------------------------------------------------------
CREATE PROCEDURE dbo.usp_ChangePassword
    @EmployeeID   INT,
    @NewHash      VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeID = @EmployeeID AND IsActive = 1)
        THROW 50020, 'Employee does not exist or is inactive.', 1;
    IF @NewHash IS NULL OR LEN(@NewHash) < 20
        THROW 50021, 'Invalid password hash.', 1;

    UPDATE dbo.Employees
    SET PasswordHash = @NewHash,
        MustChangePassword = 0
    WHERE EmployeeID = @EmployeeID;
END;
GO

-----------------------------------------------------------
-- SECURITY ROLES
-----------------------------------------------------------
IF DATABASE_PRINCIPAL_ID('dbMilkTeaAdmin') IS NULL
    CREATE ROLE dbMilkTeaAdmin;
GO
IF DATABASE_PRINCIPAL_ID('dbMilkTeaSales') IS NULL
    CREATE ROLE dbMilkTeaSales;
GO
IF DATABASE_PRINCIPAL_ID('dbMilkTeaWarehouse') IS NULL
    CREATE ROLE dbMilkTeaWarehouse;
GO
IF DATABASE_PRINCIPAL_ID('dbMilkTeaManager') IS NULL
    CREATE ROLE dbMilkTeaManager;
GO

-- Admin: full access
GRANT SELECT, INSERT, UPDATE, DELETE, EXECUTE ON SCHEMA::dbo TO dbMilkTeaAdmin;
GO

-- Sales
GRANT SELECT ON dbo.Categories TO dbMilkTeaSales;
GRANT SELECT, INSERT, UPDATE ON dbo.Customers TO dbMilkTeaSales;
GRANT SELECT ON dbo.Products TO dbMilkTeaSales;
GRANT SELECT ON dbo.Orders TO dbMilkTeaSales;
GRANT SELECT ON dbo.OrderDetails TO dbMilkTeaSales;
GRANT SELECT ON dbo.Payments TO dbMilkTeaSales;
GRANT EXECUTE ON dbo.usp_SearchProducts TO dbMilkTeaSales;
GRANT EXECUTE ON dbo.usp_CreateOrder TO dbMilkTeaSales;
GRANT EXECUTE ON dbo.usp_AddOrderDetail TO dbMilkTeaSales;
GRANT EXECUTE ON dbo.usp_RecordPayment TO dbMilkTeaSales;
GRANT EXECUTE ON dbo.usp_CancelOrder TO dbMilkTeaSales;
GO

-- Warehouse
GRANT SELECT ON dbo.Products TO dbMilkTeaWarehouse;
GRANT SELECT, INSERT, UPDATE ON dbo.Purchases TO dbMilkTeaWarehouse;
GRANT SELECT, INSERT, UPDATE ON dbo.PurchaseDetails TO dbMilkTeaWarehouse;
GRANT SELECT ON dbo.Suppliers TO dbMilkTeaWarehouse;
GRANT EXECUTE ON dbo.usp_RecordPurchase TO dbMilkTeaWarehouse;
GO

-- Manager: read-only report views (UR10). In the application a Manager also
-- needs Employees.CanViewReports = 1, which Admin sets.
GRANT SELECT ON dbo.vw_DailyRevenue TO dbMilkTeaManager;
GRANT SELECT ON dbo.vw_MonthlyRevenue TO dbMilkTeaManager;
GRANT SELECT ON dbo.vw_TopProducts TO dbMilkTeaManager;
GRANT SELECT ON dbo.vw_InventoryReport TO dbMilkTeaManager;
GRANT SELECT ON dbo.vw_ProfitReport TO dbMilkTeaManager;
GO

-- ChangePassword for all roles (first login / self service)
GRANT EXECUTE ON dbo.usp_ChangePassword TO dbMilkTeaAdmin;
GRANT EXECUTE ON dbo.usp_ChangePassword TO dbMilkTeaSales;
GRANT EXECUTE ON dbo.usp_ChangePassword TO dbMilkTeaWarehouse;
GRANT EXECUTE ON dbo.usp_ChangePassword TO dbMilkTeaManager;
GO

-- Explicit note: the 3 new views (vw_YearlyRevenue, vw_ImportByProduct, vw_ProfitByEmployee)
-- are only accessible via schema GRANT to dbMilkTeaAdmin. No GRANT to Sales/Warehouse/Manager on these three.

PRINT N'=== Database MilkTeaStoreDB created successfully (merged ASM + Fix + Additions) ===';
PRINT N'  - OrderDetails.CostPrice (historical) already in schema';
PRINT N'  - vw_ProfitReport uses historical CostPrice';
PRINT N'  - usp_SearchProducts supports ProductID / MinPrice / MaxPrice';
PRINT N'  - New views: vw_YearlyRevenue, vw_ImportByProduct, vw_ProfitByEmployee (Admin only)';
PRINT N'  - Manager has no SELECT on report views';
PRINT N'  - usp_ChangePassword + DiscountCodes included';
GO