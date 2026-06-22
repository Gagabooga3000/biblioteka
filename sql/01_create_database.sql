IF DB_ID(N'CoffeeDarkMatterV5') IS NULL
BEGIN
    CREATE DATABASE CoffeeDarkMatterV5;
END
GO

USE CoffeeDarkMatterV5;
GO

DROP VIEW IF EXISTS dbo.OrderFullCost;
DROP TABLE IF EXISTS dbo.OrderItems;
DROP TABLE IF EXISTS dbo.Orders;
DROP TABLE IF EXISTS dbo.ProductMaterials;
DROP TABLE IF EXISTS dbo.Products;
DROP TABLE IF EXISTS dbo.Materials;
DROP TABLE IF EXISTS dbo.Customers;
DROP TABLE IF EXISTS dbo.Users;
GO

CREATE TABLE dbo.Customers
(
    Id NVARCHAR(9) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Inn NVARCHAR(20) NULL,
    Address NVARCHAR(300) NULL,
    Phone NVARCHAR(30) NULL,
    IsSalesman BIT NOT NULL CONSTRAINT DF_Customers_IsSalesman DEFAULT 0,
    IsBuyer BIT NOT NULL CONSTRAINT DF_Customers_IsBuyer DEFAULT 0
);

CREATE TABLE dbo.Products
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL CONSTRAINT UQ_Products_Name UNIQUE,
    Unit NVARCHAR(20) NOT NULL,
    SalePrice DECIMAL(12,2) NOT NULL CONSTRAINT CK_Products_SalePrice CHECK (SalePrice >= 0)
);

CREATE TABLE dbo.Materials
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Materials PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL CONSTRAINT UQ_Materials_Name UNIQUE,
    Unit NVARCHAR(20) NOT NULL,
    Price DECIMAL(12,2) NOT NULL CONSTRAINT CK_Materials_Price CHECK (Price >= 0)
);

CREATE TABLE dbo.ProductMaterials
(
    ProductId INT NOT NULL,
    MaterialId INT NOT NULL,
    ConsumptionRate DECIMAL(12,4) NOT NULL CONSTRAINT CK_ProductMaterials_ConsumptionRate CHECK (ConsumptionRate > 0),
    CONSTRAINT PK_ProductMaterials PRIMARY KEY (ProductId, MaterialId),
    CONSTRAINT FK_ProductMaterials_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id),
    CONSTRAINT FK_ProductMaterials_Materials FOREIGN KEY (MaterialId) REFERENCES dbo.Materials(Id)
);

CREATE TABLE dbo.Orders
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    OrderNumber NVARCHAR(30) NOT NULL CONSTRAINT UQ_Orders_OrderNumber UNIQUE,
    OrderDate DATE NOT NULL,
    SalesmanId NVARCHAR(9) NOT NULL,
    BuyerId NVARCHAR(9) NOT NULL,
    CONSTRAINT FK_Orders_Salesman FOREIGN KEY (SalesmanId) REFERENCES dbo.Customers(Id),
    CONSTRAINT FK_Orders_Buyer FOREIGN KEY (BuyerId) REFERENCES dbo.Customers(Id)
);

CREATE TABLE dbo.OrderItems
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity DECIMAL(12,3) NOT NULL CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    Unit NVARCHAR(20) NOT NULL,
    SalePrice DECIMAL(12,2) NOT NULL CONSTRAINT CK_OrderItems_SalePrice CHECK (SalePrice >= 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id),
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id)
);

CREATE TABLE dbo.Users
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(120) NOT NULL,
    Role NVARCHAR(20) NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Администратор', N'Пользователь')),
    IsBlocked BIT NOT NULL CONSTRAINT DF_Users_IsBlocked DEFAULT 0,
    FailedAttempts INT NOT NULL CONSTRAINT DF_Users_FailedAttempts DEFAULT 0 CONSTRAINT CK_Users_FailedAttempts CHECK (FailedAttempts >= 0 AND FailedAttempts <= 3),
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
);
GO
