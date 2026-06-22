USE CoffeeDarkMatterV5;
GO

-- В SSMS замените путь на фактический путь к файлу sql\Заказчики.json.
DECLARE @json NVARCHAR(MAX);
SELECT @json = BulkColumn
FROM OPENROWSET(BULK N'C:\Temp\Заказчики.json', SINGLE_CLOB, CODEPAGE = '65001') AS source;

MERGE dbo.Customers AS target
USING OPENJSON(@json)
WITH
(
    Id NVARCHAR(9) '$.id',
    Name NVARCHAR(200) '$.name',
    Inn NVARCHAR(20) '$.inn',
    Address NVARCHAR(300) '$.addres',
    Phone NVARCHAR(30) '$.phone',
    IsSalesman BIT '$.salesman',
    IsBuyer BIT '$.buyer'
) AS source
ON target.Id = source.Id
WHEN MATCHED THEN UPDATE SET
    Name = source.Name,
    Inn = source.Inn,
    Address = source.Address,
    Phone = source.Phone,
    IsSalesman = source.IsSalesman,
    IsBuyer = source.IsBuyer
WHEN NOT MATCHED THEN
    INSERT (Id, Name, Inn, Address, Phone, IsSalesman, IsBuyer)
    VALUES (source.Id, source.Name, source.Inn, source.Address, source.Phone, source.IsSalesman, source.IsBuyer);
GO
