USE CoffeeDarkMatterV5;
GO

INSERT INTO dbo.Customers (Id, Name, Inn, Address, Phone, IsSalesman, IsBuyer)
VALUES
('000000001', N'ООО "Поставка"', N'', N'г.Пятигорск', N'+79198634592', 1, 1),
('000000002', N'ООО "Кинотеатр Квант"', N'26320045123', N'г. Железноводск, ул. Мира, 123', N'+79884581555', 1, 0),
('000000008', N'ООО "Новый JDTO"', N'26320045111', N'г. Железноводсу', N'+79884581555', 1, 0),
('000000003', N'ООО "Ромашка"', N'4140784214', N'г. Омск, ул. Строителей, 294', N'+79882584546', 0, 1),
('000000009', N'ООО "Ипподром"', N'5874045632', N'г. Уфа, ул. Набережная,  37', N'+79627486389', 1, 1),
('000000010', N'ООО "Ассоль"', N'2629011278', N'г. Калуга, ул. Пушкина, 94', N'+79184572398', 0, 1),
('000000100', N'ООО "Кофейня Темная материя"', N'', N'', N'', 1, 0);

INSERT INTO dbo.Products (Name, Unit, SalePrice)
VALUES
(N'Раф "Имбирный пряник" 400г.', N'шт', 450.00),
(N'Раф "Черный лес" 300г.', N'шт', 440.00),
(N'Эспрессо 450г.', N'шт', 320.00),
(N'Латте "Ваниль" 250г.', N'шт', 210.00);

INSERT INTO dbo.Materials (Name, Unit, Price)
VALUES
(N'Американо', N'шт', 220.00),
(N'Сироп "Имбирный пряник"', N'кг', 550.00),
(N'Взбитые сливки', N'кг', 250.00);

INSERT INTO dbo.ProductMaterials (ProductId, MaterialId, ConsumptionRate)
SELECT p.Id, m.Id, v.ConsumptionRate
FROM (VALUES
    (N'Раф "Имбирный пряник" 400г.', N'Американо', 0.1500),
    (N'Раф "Имбирный пряник" 400г.', N'Сироп "Имбирный пряник"', 0.0450),
    (N'Раф "Имбирный пряник" 400г.', N'Взбитые сливки', 0.3000)
) AS v(ProductName, MaterialName, ConsumptionRate)
JOIN dbo.Products p ON p.Name = v.ProductName
JOIN dbo.Materials m ON m.Name = v.MaterialName;

INSERT INTO dbo.Orders (OrderNumber, OrderDate, SalesmanId, BuyerId)
VALUES (N'1', '2025-06-09', N'000000100', N'000000010');

INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, Unit, SalePrice)
SELECT o.Id, p.Id, v.Quantity, v.Unit, v.SalePrice
FROM dbo.Orders o
CROSS APPLY (VALUES
    (N'Раф "Имбирный пряник" 400г.', 5.000, N'шт', 450.00),
    (N'Раф "Черный лес" 300г.', 4.000, N'шт', 440.00),
    (N'Эспрессо 450г.', 8.000, N'шт', 320.00),
    (N'Латте "Ваниль" 250г.', 10.000, N'шт', 210.00)
) AS v(ProductName, Quantity, Unit, SalePrice)
JOIN dbo.Products p ON p.Name = v.ProductName
WHERE o.OrderNumber = N'1';

INSERT INTO dbo.Users (Login, Password, FullName, Role)
VALUES
(N'admin', N'admin123', N'Главный администратор', N'Администратор'),
(N'user', N'user123', N'Обычный пользователь', N'Пользователь');
GO
