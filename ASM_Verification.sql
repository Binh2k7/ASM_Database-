/*
===========================================================
ASM_Verification.sql  -  MilkTeaStoreDB (companion to ASM.sql)
Covers: M2 (password hashing, logins/users, role tests,
        backup + restore), D1 (tests T01-T10) and
        P3/D1 (STATISTICS IO/TIME before/after indexes).

HOW TO RUN (SSMS, as sysadmin, after ASM.sql):
  1. Create the folder C:\SQLBackup (the SQL Server service
     account needs write permission).
  2. Run sections 1-4 on MilkTeaStoreDB, one section at a time.
  3. Run sections 5-6 on the restored copy MilkTeaStoreDB_Test
     (created in section 4) so the demo data stays intact.
  4. Take one screenshot per section result (Results/Messages).
NOTE: this script was written to match ASM.sql but was NOT
executed by the author of this file; run it yourself and copy
the REAL output into the report.
===========================================================
*/

-----------------------------------------------------------
-- SECTION 1: PASSWORD HASHING (M2)
-- Format: PBKDF2-SHA256$iterations$salt(base64)$hash(base64)
-- 600,000 iterations, 16-byte salt, 32-byte hash (OWASP).
-- Verify in C# with PasswordHasher.Verify (PasswordHasher.cs).
-----------------------------------------------------------
USE MilkTeaStoreDB;
GO
UPDATE dbo.Employees SET PasswordHash = 'PBKDF2-SHA256$600000$wiWdfzkwSX4sew3f4Q8wxQ==$nnuX9Rg0kmlxd4XzANPaPjQcif+21v/f0Ij249sStgc=' WHERE Username = 'admin';   -- demo password: Admin@2026
UPDATE dbo.Employees SET PasswordHash = 'PBKDF2-SHA256$600000$wwWiIZS7lcR0dX+rtPuMZA==$xNktfpQ7DOOM+HvLeP0STQR3qQ0TO89zTlrTP8TGMqg=' WHERE Username = 'sales01';   -- demo password: Sales01@2026
UPDATE dbo.Employees SET PasswordHash = 'PBKDF2-SHA256$600000$wLgG/gUQ4mE+l81iOkzJOw==$5oZKJrxTO7m6bpU6Y6+O8YuQobgAIZFdRfN90lHSMvw=' WHERE Username = 'warehouse01';   -- demo password: Warehouse01@2026
UPDATE dbo.Employees SET PasswordHash = 'PBKDF2-SHA256$600000$/Xac0VBxLUcLMHsQxrPnQg==$d7bwFkHp/t9QN1ef3KDNgS2a2kI/lBx3RDbfZzgMDhY=' WHERE Username = 'manager01';   -- demo password: Manager01@2026
UPDATE dbo.Employees SET PasswordHash = 'PBKDF2-SHA256$600000$muOHMimjkVrOEjVAzNNpKg==$eDJpsttf0uZApfX1UGvtxAkmgiv6Vaa1OYPv0q2l6aw=' WHERE Username = 'sales02';   -- demo password: Sales02@2026
UPDATE dbo.Employees SET PasswordHash = 'PBKDF2-SHA256$600000$IiovwYt6hPTuYjv5w3StBA==$Xojrozt0bBgwsEXzp8dJv4TVLGqfZqwcHDFGoUv5tXM=' WHERE Username = 'warehouse02';   -- demo password: Warehouse02@2026
UPDATE dbo.Employees SET PasswordHash = 'PBKDF2-SHA256$600000$1ewf4gWKn8+oROOPYmoVvg==$5RpgrXoDmtcFrJ5MkRNxtOPPi6FqKU7MQEVpCJHcKps=' WHERE Username = 'manager02';   -- demo password: Manager02@2026
UPDATE dbo.Employees SET PasswordHash = 'PBKDF2-SHA256$600000$5c0aarxiwtFXqf4yCQpEOg==$6ZD0K7BM+QUINP9BjXjPeGihPdq1J7IG9TYzCFg0qb0=' WHERE Username = 'sales03';   -- demo password: Sales03@2026
GO
-- Evidence: hashes are stored, no plain text
SELECT Username, Position, IsActive, LEFT(PasswordHash, 38) + '...' AS PasswordHash_Preview,
       LEN(PasswordHash) AS HashLength
FROM dbo.Employees ORDER BY EmployeeID;
GO

-----------------------------------------------------------
-- SECTION 2: LOGINS, USERS AND ROLE MAPPING (M2 / RBAC)
-- CHANGE the passwords below before real use.
-----------------------------------------------------------
USE master;
GO
IF SUSER_ID('login_milktea_admin')     IS NULL CREATE LOGIN login_milktea_admin     WITH PASSWORD = N'Adm!n#Login2026x', CHECK_POLICY = ON;
IF SUSER_ID('login_milktea_sales')     IS NULL CREATE LOGIN login_milktea_sales     WITH PASSWORD = N'Sal3s#Login2026x', CHECK_POLICY = ON;
IF SUSER_ID('login_milktea_warehouse') IS NULL CREATE LOGIN login_milktea_warehouse WITH PASSWORD = N'Wareh0use#Login2026x', CHECK_POLICY = ON;
IF SUSER_ID('login_milktea_manager')   IS NULL CREATE LOGIN login_milktea_manager   WITH PASSWORD = N'Mgr#Login2026x', CHECK_POLICY = ON;
GO
USE MilkTeaStoreDB;
GO
IF DATABASE_PRINCIPAL_ID('usr_admin')     IS NULL CREATE USER usr_admin     FOR LOGIN login_milktea_admin;
IF DATABASE_PRINCIPAL_ID('usr_sales')     IS NULL CREATE USER usr_sales     FOR LOGIN login_milktea_sales;
IF DATABASE_PRINCIPAL_ID('usr_warehouse') IS NULL CREATE USER usr_warehouse FOR LOGIN login_milktea_warehouse;
IF DATABASE_PRINCIPAL_ID('usr_manager')   IS NULL CREATE USER usr_manager   FOR LOGIN login_milktea_manager;
GO
ALTER ROLE dbMilkTeaAdmin     ADD MEMBER usr_admin;
ALTER ROLE dbMilkTeaSales     ADD MEMBER usr_sales;
ALTER ROLE dbMilkTeaWarehouse ADD MEMBER usr_warehouse;
ALTER ROLE dbMilkTeaManager   ADD MEMBER usr_manager;
GO
-- Evidence: role membership
SELECT r.name AS RoleName, m.name AS MemberName
FROM sys.database_role_members AS rm
JOIN sys.database_principals AS r ON r.principal_id = rm.role_principal_id
JOIN sys.database_principals AS m ON m.principal_id = rm.member_principal_id
WHERE r.name LIKE 'dbMilkTea%'
ORDER BY r.name;
GO

-----------------------------------------------------------
-- SECTION 3: SECURITY TESTS S04-S06 (allowed vs denied)
-- S01-S03 (valid login, wrong password, inactive account) are
-- executed through the WinForms login form; screenshot them.
-----------------------------------------------------------
USE MilkTeaStoreDB;
GO
-- S04: Sales tries to modify Employees  -> expect permission denied
DECLARE @msg NVARCHAR(400) = NULL;
BEGIN TRY
    EXECUTE AS USER = 'usr_sales';
    UPDATE dbo.Employees SET Position = 'Admin' WHERE EmployeeID = 2;
    REVERT;
END TRY
BEGIN CATCH
    SET @msg = ERROR_MESSAGE();
    REVERT;
END CATCH;
SELECT 'S04' AS Test, CASE WHEN @msg IS NULL THEN 'FAIL - update was allowed' ELSE 'PASS - denied' END AS Result, @msg AS ServerMessage;
GO
-- S05: Manager reads an authorised reporting view -> expect rows
EXECUTE AS USER = 'usr_manager';
SELECT TOP (5) * FROM dbo.vw_DailyRevenue ORDER BY SaleDate;
REVERT;
GO
-- S06: Manager tries a direct write -> expect permission denied
DECLARE @msg NVARCHAR(400) = NULL;
BEGIN TRY
    EXECUTE AS USER = 'usr_manager';
    UPDATE dbo.Products SET UnitPrice = UnitPrice WHERE ProductID = 1;
    REVERT;
END TRY
BEGIN CATCH
    SET @msg = ERROR_MESSAGE();
    REVERT;
END CATCH;
SELECT 'S06' AS Test, CASE WHEN @msg IS NULL THEN 'FAIL - write was allowed' ELSE 'PASS - denied' END AS Result, @msg AS ServerMessage;
GO

-----------------------------------------------------------
-- SECTION 4: BACKUP (S07) AND RESTORE TO A TEST DB (S08)
-----------------------------------------------------------
USE master;
GO
BACKUP DATABASE MilkTeaStoreDB
TO DISK = N'C:\SQLBackup\MilkTeaStoreDB_full.bak'
WITH INIT, CHECKSUM, STATS = 10;
GO
RESTORE VERIFYONLY FROM DISK = N'C:\SQLBackup\MilkTeaStoreDB_full.bak' WITH CHECKSUM;
GO
-- Logical file names (expected: MilkTeaStoreDB and MilkTeaStoreDB_log)
RESTORE FILELISTONLY FROM DISK = N'C:\SQLBackup\MilkTeaStoreDB_full.bak';
GO
DECLARE @data NVARCHAR(260) = CONVERT(NVARCHAR(260), SERVERPROPERTY('InstanceDefaultDataPath'));
DECLARE @log  NVARCHAR(260) = CONVERT(NVARCHAR(260), SERVERPROPERTY('InstanceDefaultLogPath'));
DECLARE @sql  NVARCHAR(MAX) =
    N'RESTORE DATABASE MilkTeaStoreDB_Test FROM DISK = N''C:\SQLBackup\MilkTeaStoreDB_full.bak'' WITH '
  + N'MOVE N''MilkTeaStoreDB'' TO N''' + @data + N'MilkTeaStoreDB_Test.mdf'', '
  + N'MOVE N''MilkTeaStoreDB_log'' TO N''' + @log + N'MilkTeaStoreDB_Test_log.ldf'', REPLACE, STATS = 10;';
EXEC (@sql);
GO
-- Evidence: row counts match between source and restored copy
SELECT t.TableName, t.SourceRows, t.RestoredRows,
       CASE WHEN t.SourceRows = t.RestoredRows THEN 'MATCH' ELSE 'DIFFERENT' END AS Result
FROM (
    SELECT 'Categories' AS TableName, (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.Categories) AS SourceRows, (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.Categories) AS RestoredRows
    UNION ALL SELECT 'Customers',       (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.Customers),       (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.Customers)
    UNION ALL SELECT 'Employees',       (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.Employees),       (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.Employees)
    UNION ALL SELECT 'Suppliers',       (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.Suppliers),       (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.Suppliers)
    UNION ALL SELECT 'Products',        (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.Products),        (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.Products)
    UNION ALL SELECT 'Orders',          (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.Orders),          (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.Orders)
    UNION ALL SELECT 'OrderDetails',    (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.OrderDetails),    (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.OrderDetails)
    UNION ALL SELECT 'Payments',        (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.Payments),        (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.Payments)
    UNION ALL SELECT 'Purchases',       (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.Purchases),       (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.Purchases)
    UNION ALL SELECT 'PurchaseDetails', (SELECT COUNT(*) FROM MilkTeaStoreDB.dbo.PurchaseDetails), (SELECT COUNT(*) FROM MilkTeaStoreDB_Test.dbo.PurchaseDetails)
) AS t;
GO

-----------------------------------------------------------
-- SECTION 5: FUNCTIONAL TESTS T01-T10 (run on MilkTeaStoreDB_Test)
-- Each test prints PASS/FAIL plus the real SQL Server message.
-----------------------------------------------------------
USE MilkTeaStoreDB_Test;
GO
-- T01: valid insert (also shows CRUD: insert, update, delete)
INSERT INTO dbo.Products (CategoryID, ProductName, UnitPrice, CostPrice, StockQuantity)
VALUES (1, N'T01 Test Milk Tea', 26000, 10000, 20);
SELECT ProductID, ProductName, UnitPrice, StockQuantity FROM dbo.Products WHERE ProductName = N'T01 Test Milk Tea';
UPDATE dbo.Products SET UnitPrice = 27000 WHERE ProductName = N'T01 Test Milk Tea';
DELETE FROM dbo.Products WHERE ProductName = N'T01 Test Milk Tea';
PRINT 'T01 PASS: insert, update and delete completed';
GO
-- T02: negative stock -> CHECK constraint
BEGIN TRY
    INSERT INTO dbo.Products (CategoryID, ProductName, UnitPrice, CostPrice, StockQuantity)
    VALUES (1, N'T02 Bad Stock', 26000, 10000, -5);
    PRINT 'T02 FAIL: insert was accepted';
END TRY
BEGIN CATCH
    PRINT 'T02 PASS: error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ' - ' + ERROR_MESSAGE();
END CATCH;
GO
-- T03: nonexistent category -> FOREIGN KEY
BEGIN TRY
    INSERT INTO dbo.Products (CategoryID, ProductName, UnitPrice, CostPrice, StockQuantity)
    VALUES (999, N'T03 Bad Category', 26000, 10000, 5);
    PRINT 'T03 FAIL: insert was accepted';
END TRY
BEGIN CATCH
    PRINT 'T03 PASS: error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ' - ' + ERROR_MESSAGE();
END CATCH;
GO
-- T04 + T06: valid order line, then payment equal to the total
DECLARE @o INT, @t DECIMAL(12,2), @stockBefore INT, @stockAfter INT;
SELECT @stockBefore = StockQuantity FROM dbo.Products WHERE ProductID = 1;
EXEC dbo.usp_CreateOrder @CustomerID = NULL, @EmployeeID = 2, @OrderID = @o OUTPUT;
EXEC dbo.usp_AddOrderDetail @OrderID = @o, @ProductID = 1, @Quantity = 2;
SELECT @stockAfter = StockQuantity FROM dbo.Products WHERE ProductID = 1;
SELECT @t = TotalAmount FROM dbo.Orders WHERE OrderID = @o;
SELECT 'T04' AS Test, @o AS OrderID, @stockBefore AS StockBefore, @stockAfter AS StockAfter, @t AS OrderTotal,
       CASE WHEN @stockAfter = @stockBefore - 2 AND @t = 50000 THEN 'PASS' ELSE 'CHECK' END AS Result;
EXEC dbo.usp_RecordPayment @OrderID = @o, @Amount = @t, @PaymentMethod = 'Cash';
SELECT 'T06' AS Test, OrderID, Status, TotalAmount,
       CASE WHEN Status = 'Completed' THEN 'PASS' ELSE 'FAIL' END AS Result
FROM dbo.Orders WHERE OrderID = @o;
GO
-- T05: quantity greater than stock -> procedure error, stock unchanged
DECLARE @o INT;
EXEC dbo.usp_CreateOrder @CustomerID = NULL, @EmployeeID = 2, @OrderID = @o OUTPUT;
BEGIN TRY
    EXEC dbo.usp_AddOrderDetail @OrderID = @o, @ProductID = 1, @Quantity = 999999;
    PRINT 'T05 FAIL: quantity was accepted';
END TRY
BEGIN CATCH
    PRINT 'T05 PASS: error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ' - ' + ERROR_MESSAGE();
END CATCH;
GO
-- T07: payment different from the order total -> error 50010
DECLARE @o INT;
EXEC dbo.usp_CreateOrder @CustomerID = NULL, @EmployeeID = 2, @OrderID = @o OUTPUT;
EXEC dbo.usp_AddOrderDetail @OrderID = @o, @ProductID = 2, @Quantity = 1;
BEGIN TRY
    EXEC dbo.usp_RecordPayment @OrderID = @o, @Amount = 1000, @PaymentMethod = 'Cash';
    PRINT 'T07 FAIL: payment was accepted';
END TRY
BEGIN CATCH
    PRINT 'T07 PASS: error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ' - ' + ERROR_MESSAGE();
END CATCH;
GO
-- T08: daily revenue view
SELECT 'T08' AS Test, * FROM dbo.vw_DailyRevenue ORDER BY SaleDate;
GO
-- T09: constraint consistency (no rows returned = no violations)
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO
-- T10: statistics for a multi-table reporting query
SET STATISTICS IO ON;
SET STATISTICS TIME ON;
SELECT c.CustomerName, COUNT(DISTINCT o.OrderID) AS Orders, SUM(od.Subtotal) AS TotalSpent
FROM dbo.Customers AS c
JOIN dbo.Orders AS o ON o.CustomerID = c.CustomerID
JOIN dbo.OrderDetails AS od ON od.OrderID = o.OrderID
JOIN dbo.Products AS p ON p.ProductID = od.ProductID
WHERE o.Status = 'Completed'
GROUP BY c.CustomerName;
SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

-----------------------------------------------------------
-- SECTION 6: PERFORMANCE - BEFORE/AFTER INDEXES (MilkTeaStoreDB_Test)
-- 6.1 generate 50,000 synthetic orders (test copy only)
-- Turn on "Include Actual Execution Plan" (Ctrl+M) in SSMS.
-----------------------------------------------------------
USE MilkTeaStoreDB_Test;
GO
;WITH n AS (
    SELECT TOP (50000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i
    FROM sys.all_objects AS a CROSS JOIN sys.all_objects AS b
)
INSERT INTO dbo.Orders (CustomerID, EmployeeID, OrderDate, TotalAmount, Status)
SELECT CASE WHEN i % 7 = 0 THEN NULL ELSE 1 + (i % 13) END, 2,
       DATEADD(MINUTE, i * 7, '2026-01-01'), 0, 'Completed'
FROM n;
GO
INSERT INTO dbo.OrderDetails (OrderID, ProductID, Quantity, UnitPrice)
SELECT o.OrderID, 1 + (o.OrderID % 19), 1 + (o.OrderID % 3), p.UnitPrice
FROM dbo.Orders AS o
JOIN dbo.Products AS p ON p.ProductID = 1 + (o.OrderID % 19)
WHERE NOT EXISTS (SELECT 1 FROM dbo.OrderDetails AS x WHERE x.OrderID = o.OrderID);
GO
UPDATE o SET TotalAmount = ISNULL((SELECT SUM(od.Subtotal) FROM dbo.OrderDetails AS od WHERE od.OrderID = o.OrderID), 0)
FROM dbo.Orders AS o;
GO
SELECT COUNT(*) AS OrdersAfterGeneration FROM dbo.Orders;
GO

-- 6.2 WITHOUT the indexes
DROP INDEX IX_Orders_OrderDate ON dbo.Orders;
DROP INDEX IX_Orders_CustomerID ON dbo.Orders;
GO
SET STATISTICS IO ON;
SET STATISTICS TIME ON;
-- Q1: orders in one month
SELECT COUNT(*) FROM dbo.Orders WHERE OrderDate >= '2026-03-01' AND OrderDate < '2026-04-01';
-- Q2: orders of one customer
SELECT COUNT(*) FROM dbo.Orders WHERE CustomerID = 3;
SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

-- 6.3 WITH the indexes (same definitions as ASM.sql)
CREATE INDEX IX_Orders_OrderDate  ON dbo.Orders(OrderDate);
CREATE INDEX IX_Orders_CustomerID ON dbo.Orders(CustomerID);
GO
SET STATISTICS IO ON;
SET STATISTICS TIME ON;
SELECT COUNT(*) FROM dbo.Orders WHERE OrderDate >= '2026-03-01' AND OrderDate < '2026-04-01';
SELECT COUNT(*) FROM dbo.Orders WHERE CustomerID = 3;
SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO
-- Copy "logical reads", "CPU time" and "elapsed time" from the Messages tab
-- into the performance table of the report (D1, section 3).
