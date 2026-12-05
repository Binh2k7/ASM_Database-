/*
===========================================================
Fix_Assessor_Feedback.sql
Applies the assessor-required fixes on an EXISTING MilkTeaStoreDB:
  1) OrderDetails.CostPrice  – snapshot cost at time of sale
  2) vw_ProfitReport         – uses historical CostPrice (not current)
  3) usp_AddOrderDetail      – writes CostPrice when inserting/updating lines
  4) usp_ChangePassword      – procedure for first-login / change password
  5) Backfill existing OrderDetails from current Products.CostPrice
     (documented as ESTIMATE only for old rows; new sales are accurate)

Run on MilkTeaStoreDB after ASM.sql.
Then re-run relevant parts of ASM_Verification.sql if needed.
===========================================================
*/
USE MilkTeaStoreDB;
GO

-----------------------------------------------------------
-- 1. Add CostPrice column to OrderDetails (historical cost)
-----------------------------------------------------------
IF COL_LENGTH('dbo.OrderDetails', 'CostPrice') IS NULL
BEGIN
    ALTER TABLE dbo.OrderDetails ADD CostPrice DECIMAL(12,2) NULL;
END
GO

-- Backfill existing rows from current product cost (ESTIMATE – state this clearly in the report)
UPDATE od
SET od.CostPrice = p.CostPrice
FROM dbo.OrderDetails AS od
INNER JOIN dbo.Products AS p ON od.ProductID = p.ProductID
WHERE od.CostPrice IS NULL;
GO

-- Enforce NOT NULL + CHECK after backfill
ALTER TABLE dbo.OrderDetails ALTER COLUMN CostPrice DECIMAL(12,2) NOT NULL;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = 'CK_OrderDetails_CostPrice' AND parent_object_id = OBJECT_ID('dbo.OrderDetails')
)
    ALTER TABLE dbo.OrderDetails
    ADD CONSTRAINT CK_OrderDetails_CostPrice CHECK (CostPrice >= 0);
GO

-----------------------------------------------------------
-- 2. Recreate vw_ProfitReport using historical CostPrice
-----------------------------------------------------------
IF OBJECT_ID('dbo.vw_ProfitReport', 'V') IS NOT NULL
    DROP VIEW dbo.vw_ProfitReport;
GO
CREATE VIEW dbo.vw_ProfitReport AS
SELECT p.ProductID, p.ProductName,
       SUM(od.Quantity) AS QuantitySold,
       SUM(od.Subtotal) AS Revenue,
       SUM(od.Quantity * od.CostPrice) AS ProductCost,   -- historical, not p.CostPrice
       SUM(od.Subtotal) - SUM(od.Quantity * od.CostPrice) AS Profit
FROM dbo.OrderDetails od
INNER JOIN dbo.Orders o ON od.OrderID = o.OrderID
INNER JOIN dbo.Products p ON od.ProductID = p.ProductID
WHERE o.Status = 'Completed'
GROUP BY p.ProductID, p.ProductName;
GO

-- Re-grant (Manager role)
GRANT SELECT ON dbo.vw_ProfitReport TO dbMilkTeaManager;
GO

-----------------------------------------------------------
-- 3. Recreate usp_AddOrderDetail to snapshot CostPrice
-----------------------------------------------------------
IF OBJECT_ID('dbo.usp_AddOrderDetail', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_AddOrderDetail;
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
    BEGIN ROLLBACK; THROW 50011, 'Order does not exist.', 1; END;
    IF @OrderStatus <> 'Pending'
    BEGIN ROLLBACK; THROW 50012, 'Cannot add items to a Completed or Cancelled order.', 1; END;

    DECLARE @UnitPrice DECIMAL(12,2), @CostPrice DECIMAL(12,2), @Stock INT;
    SELECT @UnitPrice = UnitPrice, @CostPrice = CostPrice, @Stock = StockQuantity
    FROM dbo.Products WITH (UPDLOCK, ROWLOCK)
    WHERE ProductID = @ProductID AND Status = 1;

    IF @UnitPrice IS NULL
    BEGIN ROLLBACK; THROW 50003, 'Product does not exist or is inactive.', 1; END;
    IF @Quantity < 1
    BEGIN ROLLBACK; THROW 50004, 'Quantity must be at least 1.', 1; END;
    IF @Stock < @Quantity
    BEGIN ROLLBACK; THROW 50005, 'Not enough stock.', 1; END;

    IF EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderID = @OrderID AND ProductID = @ProductID)
        UPDATE dbo.OrderDetails
        SET Quantity = Quantity + @Quantity
            -- CostPrice stays as the original snapshot for the first line of this product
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

-- Re-grant Sales execute right
GRANT EXECUTE ON dbo.usp_AddOrderDetail TO dbMilkTeaSales;
GO

-----------------------------------------------------------
-- 4. usp_ChangePassword  (first-login / normal change)
-----------------------------------------------------------
IF OBJECT_ID('dbo.usp_ChangePassword', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_ChangePassword;
GO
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

GRANT EXECUTE ON dbo.usp_ChangePassword TO dbMilkTeaAdmin;
GRANT EXECUTE ON dbo.usp_ChangePassword TO dbMilkTeaSales;
GRANT EXECUTE ON dbo.usp_ChangePassword TO dbMilkTeaWarehouse;
GRANT EXECUTE ON dbo.usp_ChangePassword TO dbMilkTeaManager;
GO

-----------------------------------------------------------
-- 5. Proof query: change product cost, profit of old orders stays the same
-----------------------------------------------------------
-- Example (run manually and screenshot):
-- SELECT ProductID, ProductName, Profit FROM dbo.vw_ProfitReport WHERE ProductID = 1;
-- UPDATE dbo.Products SET CostPrice = CostPrice + 1000 WHERE ProductID = 1;
-- SELECT ProductID, ProductName, Profit FROM dbo.vw_ProfitReport WHERE ProductID = 1;
-- -- Profit must be UNCHANGED for already-sold lines (historical CostPrice).

PRINT N'=== Fix_Assessor_Feedback.sql completed ===';
PRINT N'1. OrderDetails.CostPrice added + backfilled (estimate for old rows).';
PRINT N'2. vw_ProfitReport now uses od.CostPrice (historical).';
PRINT N'3. usp_AddOrderDetail snapshots CostPrice at sale time.';
PRINT N'4. usp_ChangePassword created.';
GO
