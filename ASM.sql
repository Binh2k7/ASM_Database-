/*
===========================================================
MILK TEA STORE SALES MANAGEMENT SYSTEM
SQL Server Database - Final Version
===========================================================
*/

USE master;
GO

IF DB_ID('MilkTeaStoreDB') IS NULL
    CREATE DATABASE MilkTeaStoreDB;
GO

USE MilkTeaStoreDB;
GO

-----------------------------------------------------------
-- CLEAN OLD OBJECTS
-----------------------------------------------------------
DROP VIEW IF EXISTS dbo.vw_ProfitReport;
DROP VIEW IF EXISTS dbo.vw_MonthlyRevenue;
DROP VIEW IF EXISTS dbo.vw_TopProducts;
DROP VIEW IF EXISTS dbo.vw_CustomerPurchaseHistory;
DROP VIEW IF EXISTS dbo.vw_InventoryReport;
DROP VIEW IF EXISTS dbo.vw_DailyRevenue;
GO

DROP PROCEDURE IF EXISTS dbo.usp_CreateOrder;
DROP PROCEDURE IF EXISTS dbo.usp_AddOrderDetail;
DROP PROCEDURE IF EXISTS dbo.usp_RecordPayment;
DROP PROCEDURE IF EXISTS dbo.usp_RecordPurchase;
DROP PROCEDURE IF EXISTS dbo.usp_SearchProducts;
GO

DROP TABLE IF EXISTS dbo.Payments;
DROP TABLE IF EXISTS dbo.OrderDetails;
DROP TABLE IF EXISTS dbo.Orders;
DROP TABLE IF EXISTS dbo.PurchaseDetails;
DROP TABLE IF EXISTS dbo.Purchases;
DROP TABLE IF EXISTS dbo.Products;
DROP TABLE IF EXISTS dbo.Categories;
DROP TABLE IF EXISTS dbo.Customers;
DROP TABLE IF EXISTS dbo.Employees;
DROP TABLE IF EXISTS dbo.Suppliers;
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
    CONSTRAINT UQ_Customers_Phone UNIQUE (Phone),
    CONSTRAINT UQ_Customers_Email UNIQUE (Email),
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
    CONSTRAINT PK_Employees PRIMARY KEY (EmployeeID),
    CONSTRAINT UQ_Employees_Phone UNIQUE (Phone),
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
    CONSTRAINT UQ_Suppliers_Name UNIQUE (SupplierName),
    CONSTRAINT UQ_Suppliers_Phone UNIQUE (Phone)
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
-- SAMPLE DATA
-----------------------------------------------------------
INSERT INTO dbo.Categories (CategoryName, Description) VALUES
(N'Milk Tea', N'Milk tea drinks'),
(N'Fruit Tea', N'Fruit tea drinks'),
(N'Coffee', N'Coffee drinks'),
(N'Snacks', N'Food and snacks');
GO

INSERT INTO dbo.Customers (CustomerName, Phone, Address, Email) VALUES
(N'Nguyen Van An', '0901000001', N'Can Tho', 'an@example.com'),
(N'Tran Thi Binh', '0901000002', N'Can Tho', 'binh@example.com'),
(N'Le Minh Chau', '0901000003', N'Can Tho', 'chau@example.com');
GO

INSERT INTO dbo.Employees (EmployeeName, Phone, Position, Username, PasswordHash, MustChangePassword) VALUES
(N'Administrator', '0911000001', 'Admin', 'admin', 'DEMO_HASH_ADMIN', 0),
(N'Sales Staff', '0911000002', 'Sales', 'sales01', 'DEMO_HASH_SALES', 1),
(N'Warehouse Staff', '0911000003', 'Warehouse', 'warehouse01', 'DEMO_HASH_WAREHOUSE', 1),
(N'Store Manager', '0911000004', 'Manager', 'manager01', 'DEMO_HASH_MANAGER', 1);
GO

INSERT INTO dbo.Suppliers (SupplierName, Phone, Address) VALUES
(N'ABC Beverage Supplier', '0922000001', N'Can Tho'),
(N'Fresh Tea Supplier', '0922000002', N'Ho Chi Minh City');
GO

INSERT INTO dbo.Products (CategoryID, ProductName, UnitPrice, CostPrice, StockQuantity, ImagePath) VALUES
(1, N'Classic Milk Tea', 25000, 10000, 100, N'/images/classic-milk-tea.jpg'),
(1, N'Brown Sugar Milk Tea', 30000, 12000, 80, N'/images/brown-sugar-milk-tea.jpg'),
(2, N'Peach Fruit Tea', 28000, 11000, 70, N'/images/peach-fruit-tea.jpg'),
(2, N'Mango Fruit Tea', 30000, 12000, 60, N'/images/mango-fruit-tea.jpg'),
(3, N'Milk Coffee', 25000, 9000, 90, N'/images/milk-coffee.jpg'),
(4, N'French Fries', 20000, 7000, 50, N'/images/french-fries.jpg');
GO

INSERT INTO dbo.Purchases (SupplierID, EmployeeID, PurchaseDate, TotalCost) VALUES
(1, 3, '2026-09-01', 1000000),
(2, 3, '2026-09-05', 750000);
GO

INSERT INTO dbo.PurchaseDetails (PurchaseID, ProductID, Quantity, UnitCost) VALUES
(1, 1, 50, 10000),
(1, 2, 40, 12000),
(2, 3, 30, 11000),
(2, 4, 25, 12000);
GO

INSERT INTO dbo.Orders (CustomerID, EmployeeID, OrderDate, TotalAmount, Status) VALUES
(1, 2, '2026-09-10 09:30:00', 50000, 'Completed'),
(2, 2, '2026-09-10 10:15:00', 58000, 'Completed'),
(3, 2, '2026-09-11 14:20:00', 80000, 'Completed'),
(1, 2, '2026-09-12 16:10:00', 50000, 'Completed'),
(NULL, 2, '2026-09-13 18:00:00', 30000, 'Completed');
GO

INSERT INTO dbo.OrderDetails (OrderID, ProductID, Quantity, UnitPrice) VALUES
(1, 1, 1, 25000),
(1, 5, 1, 25000),
(2, 2, 1, 30000),
(2, 3, 1, 28000),
(3, 4, 2, 30000),
(3, 6, 1, 20000),
(4, 5, 2, 25000),
(5, 2, 1, 30000);
GO

INSERT INTO dbo.Payments (OrderID, Amount, PaymentMethod, PaymentStatus) VALUES
(1, 50000, 'Cash', 'Paid'),
(2, 58000, 'Card', 'Paid'),
(3, 80000, 'BankTransfer', 'Paid'),
(4, 50000, 'Cash', 'Paid'),
(5, 30000, 'Cash', 'Paid');
GO

-- Cập nhật TotalAmount + TotalCost + StockQuantity cuối cùng
UPDATE o
SET TotalAmount = (SELECT SUM(od.Subtotal) FROM dbo.OrderDetails od WHERE od.OrderID = o.OrderID)
FROM dbo.Orders o;

UPDATE p
SET TotalCost = (SELECT SUM(pd.Subtotal) FROM dbo.PurchaseDetails pd WHERE pd.PurchaseID = p.PurchaseID)
FROM dbo.Purchases p;

UPDATE p
SET StockQuantity =
    p.StockQuantity
    + ISNULL((SELECT SUM(pd.Quantity) FROM dbo.PurchaseDetails pd WHERE pd.ProductID = p.ProductID), 0)
    - ISNULL((SELECT SUM(od.Quantity) FROM dbo.OrderDetails od WHERE od.ProductID = p.ProductID), 0)
FROM dbo.Products p;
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
       SUM(od.Quantity * p.CostPrice) AS ProductCost,
       SUM(od.Subtotal) - SUM(od.Quantity * p.CostPrice) AS Profit
FROM dbo.OrderDetails od
INNER JOIN dbo.Orders o ON od.OrderID = o.OrderID
INNER JOIN dbo.Products p ON od.ProductID = p.ProductID
WHERE o.Status = 'Completed'
GROUP BY p.ProductID, p.ProductName;
GO

-----------------------------------------------------------
-- STORED PROCEDURES
-----------------------------------------------------------
CREATE PROCEDURE dbo.usp_SearchProducts
    @Keyword    NVARCHAR(100) = NULL,
    @CategoryID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.ProductID, p.ProductName, c.CategoryName,
           p.UnitPrice, p.CostPrice, p.StockQuantity, p.ImagePath, p.Status
    FROM dbo.Products p
    INNER JOIN dbo.Categories c ON p.CategoryID = c.CategoryID
    WHERE (@Keyword IS NULL OR p.ProductName LIKE N'%' + @Keyword + N'%')
      AND (@CategoryID IS NULL OR p.CategoryID = @CategoryID)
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
    SELECT @OrderStatus = Status FROM dbo.Orders WHERE OrderID = @OrderID;

    IF @OrderStatus IS NULL
    BEGIN
        ROLLBACK; THROW 50011, 'Order does not exist.', 1;
    END;

    IF @OrderStatus <> 'Pending'
    BEGIN
        ROLLBACK; THROW 50012, 'Cannot add items to a Completed or Cancelled order.', 1;
    END;

    DECLARE @UnitPrice DECIMAL(12,2), @Stock INT;
    SELECT @UnitPrice = UnitPrice, @Stock = StockQuantity
    FROM dbo.Products WITH (UPDLOCK, ROWLOCK)
    WHERE ProductID = @ProductID AND Status = 1;

    IF @UnitPrice IS NULL
    BEGIN
        ROLLBACK; THROW 50003, 'Product does not exist or is inactive.', 1;
    END;

    IF @Quantity < 1
    BEGIN
        ROLLBACK; THROW 50004, 'Quantity must be at least 1.', 1;
    END;

    IF @Stock < @Quantity
    BEGIN
        ROLLBACK; THROW 50005, 'Not enough stock.', 1;
    END;

    IF EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderID = @OrderID AND ProductID = @ProductID)
        UPDATE dbo.OrderDetails
        SET Quantity = Quantity + @Quantity
        WHERE OrderID = @OrderID AND ProductID = @ProductID;
    ELSE
        INSERT INTO dbo.OrderDetails (OrderID, ProductID, Quantity, UnitPrice)
        VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice);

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

    DECLARE @OrderTotal DECIMAL(12,2), @OrderStatus VARCHAR(20);
    SELECT @OrderTotal = TotalAmount, @OrderStatus = Status
    FROM dbo.Orders WHERE OrderID = @OrderID;

    IF @OrderTotal IS NULL THROW 50006, 'Order does not exist.', 1;
    IF @OrderStatus = 'Cancelled' THROW 50006, 'Order is cancelled.', 1;
    IF @OrderStatus = 'Completed' THROW 50013, 'Order is already completed.', 1;
    IF @Amount <= 0 THROW 50007, 'Payment amount must be greater than zero.', 1;
    IF @Amount <> @OrderTotal THROW 50010, 'Payment amount must equal the order total.', 1;

    INSERT INTO dbo.Payments (OrderID, Amount, PaymentMethod, PaymentStatus)
    VALUES (@OrderID, @Amount, @PaymentMethod, 'Paid');

    UPDATE dbo.Orders SET Status = 'Completed' WHERE OrderID = @OrderID;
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
        ROLLBACK; THROW 50014, 'Supplier does not exist.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeID = @EmployeeID AND IsActive = 1)
    BEGIN
        ROLLBACK; THROW 50015, 'Employee does not exist or is inactive.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductID = @ProductID AND Status = 1)
    BEGIN
        ROLLBACK; THROW 50016, 'Product does not exist or is inactive.', 1;
    END;

    IF @Quantity < 1
    BEGIN
        ROLLBACK; THROW 50008, 'Purchase quantity must be at least 1.', 1;
    END;

    IF @UnitCost < 0
    BEGIN
        ROLLBACK; THROW 50009, 'Unit cost cannot be negative.', 1;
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

-- Sales: chỉ SELECT + EXECUTE stored procedures (không bypass)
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
GO

-- Warehouse
GRANT SELECT ON dbo.Products TO dbMilkTeaWarehouse;
GRANT SELECT, INSERT, UPDATE ON dbo.Purchases TO dbMilkTeaWarehouse;
GRANT SELECT, INSERT, UPDATE ON dbo.PurchaseDetails TO dbMilkTeaWarehouse;
GRANT SELECT ON dbo.Suppliers TO dbMilkTeaWarehouse;
GRANT EXECUTE ON dbo.usp_RecordPurchase TO dbMilkTeaWarehouse;
GO

-- Manager: chỉ xem báo cáo
GRANT SELECT ON dbo.vw_DailyRevenue TO dbMilkTeaManager;
GRANT SELECT ON dbo.vw_MonthlyRevenue TO dbMilkTeaManager;
GRANT SELECT ON dbo.vw_TopProducts TO dbMilkTeaManager;
GRANT SELECT ON dbo.vw_CustomerPurchaseHistory TO dbMilkTeaManager;
GRANT SELECT ON dbo.vw_InventoryReport TO dbMilkTeaManager;
GRANT SELECT ON dbo.vw_ProfitReport TO dbMilkTeaManager;
GO

-----------------------------------------------------------
-- BASIC CRUD EVIDENCE
-----------------------------------------------------------
SELECT * FROM dbo.Products;

INSERT INTO dbo.Products (CategoryID, ProductName, UnitPrice, CostPrice, StockQuantity)
VALUES (1, N'Test Milk Tea', 26000, 10000, 20);

UPDATE dbo.Products SET UnitPrice = 27000 WHERE ProductName = N'Test Milk Tea';
DELETE FROM dbo.Products WHERE ProductName = N'Test Milk Tea';
GO

-----------------------------------------------------------
-- REPORT EVIDENCE
-----------------------------------------------------------
SELECT CAST(OrderDate AS DATE) AS SaleDate, COUNT(*) AS NumberOfOrders, SUM(TotalAmount) AS Revenue
FROM dbo.Orders WHERE Status = 'Completed'
GROUP BY CAST(OrderDate AS DATE) ORDER BY SaleDate;
GO

SELECT TOP 10 p.ProductName, SUM(od.Quantity) AS TotalSold, SUM(od.Subtotal) AS SalesValue
FROM dbo.OrderDetails od
INNER JOIN dbo.Orders o ON od.OrderID = o.OrderID
INNER JOIN dbo.Products p ON od.ProductID = p.ProductID
WHERE o.Status = 'Completed'
GROUP BY p.ProductName ORDER BY TotalSold DESC;
GO

SELECT e.EmployeeName, COUNT(o.OrderID) AS NumberOfOrders, SUM(o.TotalAmount) AS Revenue
FROM dbo.Employees e
LEFT JOIN dbo.Orders o ON e.EmployeeID = o.EmployeeID AND o.Status = 'Completed'
GROUP BY e.EmployeeName ORDER BY Revenue DESC;
GO

SELECT c.CustomerName, COUNT(o.OrderID) AS NumberOfOrders, SUM(o.TotalAmount) AS TotalSpending
FROM dbo.Customers c
INNER JOIN dbo.Orders o ON c.CustomerID = o.CustomerID
WHERE o.Status = 'Completed'
GROUP BY c.CustomerName ORDER BY TotalSpending DESC;
GO

SELECT * FROM dbo.vw_InventoryReport ORDER BY StockQuantity ASC;
SELECT * FROM dbo.vw_ProfitReport ORDER BY Profit DESC;
SELECT * FROM dbo.vw_MonthlyRevenue ORDER BY SaleYear, SaleMonth;
GO

-----------------------------------------------------------
-- PERFORMANCE EVIDENCE
-----------------------------------------------------------
SET STATISTICS TIME ON;
SET STATISTICS IO ON;

SELECT c.CustomerName, o.OrderDate, p.ProductName, od.Quantity, od.Subtotal
FROM dbo.Customers c
INNER JOIN dbo.Orders o ON c.CustomerID = o.CustomerID
INNER JOIN dbo.OrderDetails od ON o.OrderID = od.OrderID
INNER JOIN dbo.Products p ON od.ProductID = p.ProductID
WHERE o.OrderDate >= '2026-09-01'
ORDER BY o.OrderDate DESC;

SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;
GO

DBCC CHECKCONSTRAINTS;
GO

-----------------------------------------------------------
-- NEGATIVE TEST (bỏ comment và chạy để chụp lỗi)
-----------------------------------------------------------
/*
DECLARE @NewOrderID INT;
EXEC dbo.usp_CreateOrder @CustomerID = 1, @EmployeeID = 2, @OrderID = @NewOrderID OUTPUT;

-- Lỗi 50012: Add vào Order đã Completed
EXEC dbo.usp_AddOrderDetail @OrderID = 1, @ProductID = 1, @Quantity = 1;

-- Lỗi 50005: Insufficient stock
EXEC dbo.usp_AddOrderDetail @OrderID = @NewOrderID, @ProductID = 1, @Quantity = 99999;

-- Lỗi 50010: Payment amount không khớp
EXEC dbo.usp_RecordPayment @OrderID = @NewOrderID, @Amount = 1, @PaymentMethod = 'Cash';
*/

-----------------------------------------------------------
-- BACKUP (tạo thư mục C:\SQLBackup trước, sau đó bỏ comment)
-----------------------------------------------------------
/*
BACKUP DATABASE MilkTeaStoreDB
TO DISK = 'C:\SQLBackup\MilkTeaStoreDB.bak'
WITH INIT, COMPRESSION;
*/
-----------------------------------------------------------
-- DISCOUNT CODES (add-on)
-----------------------------------------------------------
IF OBJECT_ID('dbo.DiscountCodes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DiscountCodes
    (
        DiscountID      INT IDENTITY(1,1) NOT NULL,
        Code            VARCHAR(30) NOT NULL,
        Description     NVARCHAR(200) NULL,
        DiscountType    VARCHAR(10) NOT NULL,  -- Percent | Amount
        DiscountValue   DECIMAL(12,2) NOT NULL,
        MinOrderAmount  DECIMAL(12,2) NOT NULL CONSTRAINT DF_Discount_MinOrder DEFAULT (0),
        ValidFrom       DATE NOT NULL,
        ValidTo         DATE NOT NULL,
        MaxUsage        INT NULL,              -- NULL = unlimited
        UsedCount       INT NOT NULL CONSTRAINT DF_Discount_Used DEFAULT (0),
        IsActive        BIT NOT NULL CONSTRAINT DF_Discount_Active DEFAULT (1),
        CreatedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_Discount_Created DEFAULT (SYSDATETIME()),
        CONSTRAINT PK_DiscountCodes PRIMARY KEY (DiscountID),
        CONSTRAINT UQ_DiscountCodes_Code UNIQUE (Code),
        CONSTRAINT CK_Discount_Type CHECK (DiscountType IN ('Percent','Amount')),
        CONSTRAINT CK_Discount_Value CHECK (DiscountValue > 0),
        CONSTRAINT CK_Discount_Dates CHECK (ValidTo >= ValidFrom)
    );
END
GO

-- Sample discount codes
IF NOT EXISTS (SELECT 1 FROM dbo.DiscountCodes WHERE Code = 'WELCOME10')
BEGIN
    INSERT INTO dbo.DiscountCodes (Code, Description, DiscountType, DiscountValue, MinOrderAmount, ValidFrom, ValidTo, MaxUsage)
    VALUES
    ('WELCOME10', N'10% off for new customers', 'Percent', 10, 50000, '2026-01-01', '2026-12-31', 100),
    ('SAVE20K',   N'Flat 20,000 VND off', 'Amount', 20000, 100000, '2026-01-01', '2026-12-31', NULL),
    ('TEA15',     N'15% off milk tea orders', 'Percent', 15, 0, '2026-09-01', '2026-12-31', 50);
END
GO
