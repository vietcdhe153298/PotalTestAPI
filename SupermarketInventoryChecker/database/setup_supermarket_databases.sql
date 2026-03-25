IF DB_ID(N'SupermarketStore1') IS NULL
BEGIN
    CREATE DATABASE SupermarketStore1;
END
GO

IF DB_ID(N'SupermarketStore2') IS NULL
BEGIN
    CREATE DATABASE SupermarketStore2;
END
GO

USE SupermarketStore1;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        ProductCode NVARCHAR(50) NOT NULL PRIMARY KEY,
        ProductName NVARCHAR(200) NOT NULL,
        ManufactureDate DATE NOT NULL,
        Origin NVARCHAR(100) NOT NULL
    );
END
GO

MERGE dbo.Products AS target
USING
(
    VALUES
        (N'SP001', N'Sua tuoi Vinamilk 1L', CAST('2026-03-01' AS DATE), N'Viet Nam'),
        (N'SP002', N'Gao ST25 5kg', CAST('2026-02-15' AS DATE), N'Viet Nam'),
        (N'SP003', N'Banh quy bo', CAST('2026-03-10' AS DATE), N'Thai Lan')
) AS source(ProductCode, ProductName, ManufactureDate, Origin)
ON target.ProductCode = source.ProductCode
WHEN MATCHED THEN
    UPDATE SET
        ProductName = source.ProductName,
        ManufactureDate = source.ManufactureDate,
        Origin = source.Origin
WHEN NOT MATCHED THEN
    INSERT (ProductCode, ProductName, ManufactureDate, Origin)
    VALUES (source.ProductCode, source.ProductName, source.ManufactureDate, source.Origin);
GO

USE SupermarketStore2;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        ProductCode NVARCHAR(50) NOT NULL PRIMARY KEY,
        ProductName NVARCHAR(200) NOT NULL,
        ManufactureDate DATE NOT NULL,
        Origin NVARCHAR(100) NOT NULL
    );
END
GO

MERGE dbo.Products AS target
USING
(
    VALUES
        (N'SP001', N'Sua tuoi Vinamilk 1L', CAST('2026-03-01' AS DATE), N'Viet Nam'),
        (N'SP004', N'Nuoc cam ep', CAST('2026-03-12' AS DATE), N'Viet Nam'),
        (N'SP005', N'Mi y spaghetti', CAST('2026-01-20' AS DATE), N'Y')
) AS source(ProductCode, ProductName, ManufactureDate, Origin)
ON target.ProductCode = source.ProductCode
WHEN MATCHED THEN
    UPDATE SET
        ProductName = source.ProductName,
        ManufactureDate = source.ManufactureDate,
        Origin = source.Origin
WHEN NOT MATCHED THEN
    INSERT (ProductCode, ProductName, ManufactureDate, Origin)
    VALUES (source.ProductCode, source.ProductName, source.ManufactureDate, source.Origin);
GO
