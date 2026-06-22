# В5 - CoffeeDarkMatterIS

Готовое решение для варианта В5: база данных SQL Server, запрос полной стоимости заказа, WinForms-приложение на C# для VS Code и проектная документация.

## Быстрый запуск

1. В SQL Server Management Studio выполните по порядку:
   - `sql/01_create_database.sql`
   - `sql/02_seed_data.sql`
   - `sql/03_order_full_cost_query.sql`
2. Откройте папку проекта в Visual Studio Code.
3. Проверьте строку подключения в `src/CoffeeDarkMatterIS/appsettings.json`. По умолчанию используется `(localdb)\MSSQLLocalDB`.
4. Выполните:

```bash
dotnet restore
dotnet build src/CoffeeDarkMatterIS/CoffeeDarkMatterIS.csproj
dotnet run --project src/CoffeeDarkMatterIS/CoffeeDarkMatterIS.csproj
```

## Тестовые пользователи

- Администратор: `admin` / `admin123`
- Пользователь: `user` / `user123`

## Что реализовано

- обязательные поля логина и пароля;
- проверка связки логин/пароль по таблице `dbo.Users`;
- сообщение при успешной авторизации;
- сообщение при неверных данных;
- интерактивная капча-пазл 2x2;
- блокировка учетной записи после 3 подряд ошибок пароля или капчи;
- отдельное окно администратора;
- добавление пользователей;
- изменение пользователей;
- снятие блокировки;
- проверка уникальности логина.

## Важное ограничение проверки

В текущей Linux-среде нет установленного .NET SDK и SQL Server, поэтому физический `dotnet build` и запуск против SQL Server здесь невозможны. Код подготовлен под .NET 8 Windows Forms и SQL Server; синтаксис проверен статически по структуре файлов, неймспейсам, `using`, моделям, SQL-именам и соответствию вызовов репозитория.
