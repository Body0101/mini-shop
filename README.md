# GDG Backend Shop

A small ASP.NET Core MVC shop built with in-memory product data as part of the GDG Backend Track Session 6 lab.

## Features

- Product list and individual product detail pages
- Product descriptions, prices, and categories
- Search by product name, description, or category
- Category filters that can be combined with search
- Friendly empty state when no products match
- Product data remains intact when filters are used

## Requirements

- .NET 10 SDK

## Run locally

```bash
git clone https://github.com/romanyn36/gdg-backend-shop.git
cd gdg-backend-shop
dotnet watch
```

Open the local URL printed by `dotnet watch` (usually `http://localhost:5027`). Visit `/Products` to browse the shop.

## Project structure

```text
Controllers/ProductsController.cs  Product search, filtering, and details actions
Models/Product.cs                  Product model
Views/Products/                    Product list and details pages
wwwroot/                           Static assets and Bootstrap
Program.cs                         Application setup and MVC routing
```

Products are stored in memory, so changes reset when the app restarts. Database persistence is planned for a later session.
