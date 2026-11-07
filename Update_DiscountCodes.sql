/*
  Run this on existing MilkTeaStoreDB if you already executed ASM.sql before.
*/
USE MilkTeaStoreDB;
GO

IF OBJECT_ID('dbo.DiscountCodes', 'U') IS NULL
BEGIN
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
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DiscountCodes WHERE Code = 'WELCOME10')
BEGIN
    INSERT INTO dbo.DiscountCodes (Code, Description, DiscountType, DiscountValue, MinOrderAmount, ValidFrom, ValidTo, MaxUsage)
    VALUES
    ('WELCOME10', N'10% off for new customers', 'Percent', 10, 50000, '2026-01-01', '2026-12-31', 100),
    ('SAVE20K',   N'Flat 20,000 VND off', 'Amount', 20000, 100000, '2026-01-01', '2026-12-31', NULL),
    ('TEA15',     N'15% off milk tea orders', 'Percent', 15, 0, '2026-09-01', '2026-12-31', 50);
END
GO

SELECT * FROM dbo.DiscountCodes;
