USE CoffeeDarkMatterV5;
GO

CREATE OR ALTER VIEW dbo.OrderFullCost
AS
SELECT
    o.Id AS OrderId,
    o.OrderNumber,
    o.OrderDate,
    buyer.Name AS BuyerName,
    p.Name AS ProductName,
    oi.Quantity AS ProductQuantity,
    oi.SalePrice,
    oi.Quantity * oi.SalePrice AS SaleAmount,
    ISNULL(SUM(pm.ConsumptionRate * m.Price), 0) AS MaterialCostPerProduct,
    oi.Quantity * ISNULL(SUM(pm.ConsumptionRate * m.Price), 0) AS MaterialCostForQuantity,
    oi.Quantity * oi.SalePrice + oi.Quantity * ISNULL(SUM(pm.ConsumptionRate * m.Price), 0) AS FullLineCost
FROM dbo.Orders o
JOIN dbo.Customers buyer ON buyer.Id = o.BuyerId
JOIN dbo.OrderItems oi ON oi.OrderId = o.Id
JOIN dbo.Products p ON p.Id = oi.ProductId
LEFT JOIN dbo.ProductMaterials pm ON pm.ProductId = p.Id
LEFT JOIN dbo.Materials m ON m.Id = pm.MaterialId
GROUP BY o.Id, o.OrderNumber, o.OrderDate, buyer.Name, p.Name, oi.Quantity, oi.SalePrice;
GO

SELECT
    OrderNumber,
    BuyerName,
    SUM(SaleAmount) AS ProductsSaleAmount,
    SUM(MaterialCostForQuantity) AS MaterialsCostAmount,
    SUM(FullLineCost) AS FullOrderCost
FROM dbo.OrderFullCost
WHERE OrderNumber = N'1'
GROUP BY OrderNumber, BuyerName;
GO

SELECT *
FROM dbo.OrderFullCost
WHERE OrderNumber = N'1'
ORDER BY ProductName;
GO
