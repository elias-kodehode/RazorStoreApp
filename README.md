# RazorStore

**English** · [Norsk (bokmål)](README.nb.md)

A full-stack webshop built with **ASP.NET Core Razor Pages, C#, SQL Server, Entity Framework Core and Dapper**.

## Project purpose

The primary purpose of this project was to **learn ASP.NET Core Razor Pages by building a complete, practical application** rather than following isolated tutorials. Building a webshop provided an opportunity to explore server-rendered web development, page handlers, model binding, validation, reusable partial views, authentication, dependency injection and database-backed business logic.

As the project evolved, it also became a way to learn relational database design, handwritten SQL with Dapper, asynchronous UI interactions and administrative workflows. The focus is on understanding how the different parts of a .NET web application work together and improving the implementation incrementally.

> **Project status:** An evolving educational and portfolio project. Purchases use simulated store credit; no real payments are processed.

## Contents

- [Features](#features)
- [Technology stack](#technology-stack)
- [Architecture](#architecture)
- [Database and SQL](#database-and-sql)
- [Authentication and business rules](#authentication-and-business-rules)
- [Getting started](#getting-started)
- [Explore the application](#explore-the-application)
- [Learning outcomes](#learning-outcomes)
- [Limitations and future improvements](#limitations-and-future-improvements)

## Features

### Storefront

- Public product browsing with images, descriptions and prices in Norwegian kroner (NOK).
- Search across product names and descriptions, with optional minimum and maximum price filters.
- Price sorting and database-side pagination (12 products per page by default).
- Query-string-based search and filters, making searches bookmarkable and shareable.
- Server-side input validation, empty-results messaging and out-of-range page handling.
- Product details displayed in a Bootstrap modal, loaded asynchronously as a Razor partial view.

### Basket and checkout

- Authenticated customers can add products, update quantities and remove items.
- A basket preview modal is accessible from the navigation bar without leaving the current page.
- A navigation badge displays the total number of units in the active basket, recalculated on page load.
- A dedicated basket page provides full basket management and checkout.
- Available store credit, purchase total and remaining credit are displayed before checkout.
- Successful purchases create historical order records and deduct simulated credit.
- Customers can view their own order history and individual order details.

### Administration

- Product listing, creation, editing and deletion actions.
- Customer listing and role management.
- Administrative credit allocation and customer purchase history.
- Order listing and individual order details.
- Order statistics, including total orders, sales value, average order value and total quantities sold.

### Background processing and development data

- Baskets expire after five days; applicable basket operations refresh their expiration.
- A hosted background service periodically deletes expired baskets.
- Development startup seeds roles, an administrator, sample products, fictional customers and historical orders.
- Product data comes from [DummyJSON](https://dummyjson.com/), while [Bogus](https://github.com/bchavez/Bogus) generates synthetic customer and order data.

## Technology stack

| Technology | Purpose |
| --- | --- |
| C# / .NET 11 | Application logic and modern language features |
| ASP.NET Core Razor Pages | Server-rendered pages, handlers, model binding and validation |
| ASP.NET Core Identity | Authentication and role management |
| SQL Server | Relational data storage |
| Entity Framework Core | Migrations, relationships, change tracking and persistence |
| Dapper | Handwritten, parameterized SQL for product reads and basket quantity |
| Bootstrap and Bootstrap Icons | Responsive layout, components and modals |
| JavaScript / Fetch API | Asynchronous product and basket previews |
| Bogus / DummyJSON | Development-only demonstration data |

## Architecture

The application separates presentation, business logic and data access without introducing a generic abstraction for every operation.

```mermaid
flowchart TD
    Browser[Browser / Razor views]
    Pages[Razor PageModels]
    Repo[ProductRepository and BasketRepository / Dapper]
    Services[Basket, Order and UserManagement services]
    EF[EF Core / AppDbContext]
    Identity[ASP.NET Core Identity]
    SQL[(SQL Server)]

    Browser --> Pages
    Pages --> Repo
    Pages --> Services
    Pages --> EF
    Services --> Repo
    Services --> EF
    Services --> Identity
    Identity --> EF
    Repo -->|Uses context connection| SQL
    EF --> SQL
```

### Project structure

```text
RazorShoppingApp/
├── Common/             # Shared sorting and pagination types
├── Data/               # Database configuration, identity and seeders
│   └── Repositories/   # Dapper product and basket queries
├── Extensions/         # Reusable helpers, including currency formatting
├── Models/             # Products, baskets, orders and their items
├── Pages/
│   ├── Dashboard/      # Administrator pages
│   └── Shared/         # Layout and reusable Razor partial views
├── Results/            # Typed outcomes of business operations
├── Services/           # Business logic and background processing
├── wwwroot/            # Styles, scripts and static assets
└── Program.cs          # Startup, dependency injection and middleware
```

**PageModels** handle requests, validate input and prepare data for views. **Services** own business operations such as basket management, credit checks and checkout. **Repositories** encapsulate reusable SQL queries. Some page-specific reads and administrative writes still use EF Core directly.

Shared Razor partial views allow customer and administrator pages to render order items and summaries without duplicating markup. Modal previews use the same server-rendered approach: JavaScript requests HTML from a page handler instead of maintaining a separate client-side rendering system.

## Database and SQL

### Hybrid data access

Rather than replacing EF Core throughout the application, the project uses Dapper for product reads and basket quantity aggregation while retaining EF Core for writes, migrations, Identity and existing relational queries.

Dapper uses the database connection associated with the scoped EF Core context. Both approaches therefore work with the same SQL Server database.

The [product repository](RazorShoppingApp/Data/Repositories/ProductRepository.cs) demonstrates:

- Parameterized `LIKE` queries across multiple columns.
- Optional nullable price filters.
- Allowlisted SQL sorting fragments rather than arbitrary user-provided SQL.
- A unique ID tie-breaker for deterministic pagination.
- SQL Server `OFFSET` / `FETCH NEXT` pagination.
- Dapper's `QueryMultipleAsync` to retrieve the current page and matching count in one round trip.
- A separate catalog count to distinguish all available products from matching results.

An example of the filtering logic:

```sql
WHERE (Name LIKE @SearchTerm OR Description LIKE @SearchTerm)
  AND (@MinPrice IS NULL OR Price >= @MinPrice)
  AND (@MaxPrice IS NULL OR Price <= @MaxPrice)
```

Search terms, prices and pagination values are passed as parameters. Sorting syntax is selected from predefined clauses in C# because SQL keywords cannot be supplied as ordinary query parameters.

The [basket repository](RazorShoppingApp/Data/Repositories/BasketRepository.cs) uses an `INNER JOIN`, `SUM` and `COALESCE` to calculate the authenticated customer's active basket quantity without loading product entities. Expired baskets are excluded and an empty result returns zero.

### Data model

```mermaid
erDiagram
    APPLICATION_USER ||--o| BASKET : owns
    APPLICATION_USER ||--o{ ORDER : places
    BASKET ||--o{ BASKET_ITEM : contains
    PRODUCT ||--o{ BASKET_ITEM : references
    ORDER ||--o{ ORDER_ITEM : contains
    PRODUCT ||--o{ ORDER_ITEM : references
```

Important database decisions:

- A user can have one basket and multiple orders.
- Composite unique indexes prevent duplicate product entries within a basket or order.
- Monetary values use decimal precision (18,2), not floating-point values.
- Order items snapshot product names and unit prices at checkout, preserving historical purchase information when the catalog changes.
- Foreign-key restrictions protect historical order references from accidental product deletion.

## Authentication and business rules

ASP.NET Core Identity handles authentication and role membership. The administration folder is protected by an administrator authorization policy. Basket and customer order pages require authentication, and customer queries filter by the authenticated user's ID.

Administrative credit and role operations also verify the caller's administrator role. The role-toggle operation prevents administrators from modifying their own admin role.

Checkout follows this sequence:

1. Retrieve the authenticated customer's active basket.
2. Reject missing or empty baskets and check available credit.
3. Create an order containing snapshot names, prices and quantities.
4. Deduct store credit and remove the basket.
5. Persist the changes together through a single EF Core `SaveChangesAsync` call.

Expected business outcomes are represented by typed result unions, such as successful checkout, insufficient credit and an empty basket. Page handlers translate these outcomes into navigation or user feedback.

A background service uses its own dependency injection scope to clean up expired baskets at approximately 30-minute intervals.

## Getting started

### Prerequisites

- A .NET 11 SDK compatible with the project's target framework and language features.
- A running SQL Server instance and permission to create or update a development database.
- The EF Core CLI tool (`dotnet-ef`), with a version compatible with EF Core 11.
- Internet access on the initial development run for DummyJSON product seeding and for loading external assets.

### 1. Clone the repository

```bash
git clone https://github.com/elias-kodehode/RazorStoreApp.git
cd RazorStoreApp
cd RazorShoppingApp
dotnet restore
```

### 2. Configure the database

The application reads its SQL Server connection string from `ConnectionStrings:DefaultConnection`.

Use .NET User Secrets to configure it locally without committing credentials to Git. For example, on Windows with SQL Server LocalDB:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=(localdb)\MSSQLLocalDB;Database=RazorStoreDev;Trusted_Connection=True;TrustServerCertificate=True'
```

For a different SQL Server installation, substitute the appropriate server and authentication settings. Use a dedicated development database.

### 3. Apply migrations

Install the EF Core CLI if necessary, selecting a version compatible with the project's EF Core packages:

```bash
dotnet tool install --global dotnet-ef --version 11.0.0
dotnet ef database update
```

If the tool is already installed, check its version with `dotnet ef --version` instead.

### 4. Run the application

```bash
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

Open [https://localhost:7069](https://localhost:7069), or use the URL printed in the console.

The Development environment automatically attempts to seed an empty catalog with up to 50 products, create 50 fictional customers and generate sample historical purchases. Existing data is checked before seeding. The exact number of orders varies.

### 5. Try the demo accounts

The development administrator is configured in [IdentitySeeder.cs](RazorShoppingApp/Data/IdentitySeeder.cs). Synthetic customers are configured in [CustomerSeeder.cs](RazorShoppingApp/Data/CustomerSeeder.cs).

These seeders contain development-only credentials for local demonstration. Do not reuse those credentials or expose a seeded development instance publicly. A newly registered customer may need an administrator to allocate store credit before completing a purchase.

## Explore the application

| Route | What to explore |
| --- | --- |
| `/` | Product browsing, searching, price filters and pagination |
| `/Basket` | Quantity management, available credit and checkout |
| `/Orders` | Customer order history |
| `/Order/{id}` | Individual customer order details |
| `/Dashboard` | Administration entry point |
| `/Dashboard/Products` | Product management |
| `/Dashboard/Users` | User and credit management |
| `/Dashboard/Orders` | Order statistics and order management |
| `/Dashboard/Orders/{id}` | Administrator order details |

A suggested review flow:

1. Browse the storefront anonymously and try a search or price filter.
2. Sign in, add a product and open the basket preview from the navigation bar.
3. Open the full basket, review credit and complete a simulated purchase.
4. Inspect the resulting order in the customer's history.
5. Sign in as the development administrator to review customers, products and order statistics.

Example shareable search:

```text
/?Search=phone&MinPrice=500&Sorting=PriceAscending&PageNumber=1
```

### Key source files

| File | What it demonstrates |
| --- | --- |
| [Pages/Index.cshtml.cs](RazorShoppingApp/Pages/Index.cshtml.cs) | GET/POST handlers, model binding, validation and pagination |
| [ProductRepository.cs](RazorShoppingApp/Data/Repositories/ProductRepository.cs) | Parameterized Dapper queries and SQL pagination |
| [BasketRepository.cs](RazorShoppingApp/Data/Repositories/BasketRepository.cs) | SQL joins and quantity aggregation for the navigation badge |
| [BasketService.cs](RazorShoppingApp/Services/BasketService.cs) | Basket lifecycle, ownership and quantity management |
| [OrderService.cs](RazorShoppingApp/Services/OrderService.cs) | Checkout rules and order persistence |
| [BasketCleanerService.cs](RazorShoppingApp/Services/BasketCleanerService.cs) | Hosted background processing |
| [_BasketPreview.cshtml](RazorShoppingApp/Pages/Shared/_BasketPreview.cshtml) | Reusable server-rendered modal content |
| [AppDbContext.cs](RazorShoppingApp/Data/AppDbContext.cs) | Entity relationships, constraints and decimal precision |

## Learning outcomes

This project demonstrates practical experience with:

| Area | What was explored |
| --- | --- |
| Razor Pages | GET/POST handlers, routing, model binding, Tag Helpers, validation, layouts and partial views |
| C# | Async/await, LINQ, records, result unions, generics and extension methods |
| SQL | Parameter binding, optional filters, ordering, aggregation, pagination and multiple result sets |
| EF Core | Entity relationships, migrations, constraints, tracking and persistence |
| Application design | Dependency injection, scoped services, repositories and separation of business rules from presentation |
| Security | Identity, role-based access, ownership checks, antiforgery-protected forms and parameterized SQL |
| Frontend | Responsive Bootstrap layouts and asynchronous server-rendered modal content |
| Background work | Hosted services, cancellation and scoped database access |

A key architectural lesson is that technology choices should solve concrete problems. Dapper was introduced to learn SQL directly, not because EF Core needed to be removed. Reusable product queries were extracted into a repository, while existing business operations remained in services.

## Limitations and future improvements

This is an evolving educational application. Opportunities for further work include:

- Automated integration tests covering SQL queries, authorization and checkout.
- Stronger concurrency handling for simultaneous basket updates and purchases.
- A user-friendly product deletion or archival workflow for products referenced by historical orders.
- More polished customer order history and administration overview pages.
- Improved modal error handling and asynchronous badge updates without a page reload.
- Preserving a pending add-to-basket action through login.
- Additional Dapper queries for relational joins and reporting.
- Production-ready email delivery, secrets management, deployment and payment integration.

The application uses fictional data and simulated credit. It does not handle real payment processing, fulfillment or production-grade inventory management.

---

Built as a hands-on project to learn Razor Pages and develop practical full-stack .NET skills.