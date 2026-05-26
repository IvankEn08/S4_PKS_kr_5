# Контрольная работа 5

Система управления товарами интернет-магазина: клиент на Blazor WebAssembly,
сервер на ASP.NET Core, хранение данных через Entity Framework Core и SQLite.

## Структура

- `BlazorClient` - Blazor WebAssembly интерфейс.
- `BlazorServer` - ASP.NET Core host и REST API.
- `BlazorShared` - общая модель `Product`.
- `BlazorShop.sln` - файл решения.

## Что реализовано

- Отображение списка товаров.
- Добавление нового товара.
- Изменение выбранного товара.
- Удаление товара с подтверждением в браузере.
- Светлая и темная темы с переключателем.
- Хранение товаров в SQLite-БД через EF Core.
- Начальное заполнение БД тремя товарами при первом запуске.

## API

- `GET /api/products` - список товаров.
- `GET /api/products/{id}` - товар по идентификатору.
- `POST /api/products` - добавить товар.
- `PUT /api/products` - изменить товар из тела запроса.
- `PUT /api/products/{id}` - изменить товар по id.
- `DELETE /api/products?id={id}` - удалить товар.
- `DELETE /api/products/{id}` - удалить товар по id.

## Запуск

```powershell
dotnet restore
dotnet run --project BlazorServer
```
