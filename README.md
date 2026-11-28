# Product Management API

A RESTful backend service built with **ASP.NET Core (.NET 10)** for managing products, categories, customers and orders in an e-commerce context.

The project focuses on clean backend structure: a layered architecture, the Repository and Unit of Work patterns, request validation, DTO mapping and centralized error handling.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?logo=swagger&logoColor=black)

<!-- Add a screenshot of the Swagger UI here, for example: -->
<!-- ![Swagger UI](docs/swagger.png) -->

---

## Features

- **Full CRUD** endpoints for Products, Categories, Customers, Orders and Order Items
- **Filtering:** products by category, orders by customer
- **Automatic order totals:** the order total is recalculated whenever order items are added or updated, using each product's unit price
- **Request validation** with FluentValidation (required fields, max lengths, positive prices, non-negative stock)
- **DTOs** for create, update and response models, mapped to entities with AutoMapper
- **Centralized error handling** through custom middleware that returns consistent JSON errors (400 / 404 / 500)
- **Structured logging** with `ILogger` in the service layer
- **Code-first database** with Entity Framework Core migrations on SQL Server
- **Interactive API documentation** with Swagger / OpenAPI

---

## Tech Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core Web API (.NET 10) |
| Language | C# |
| ORM | Entity Framework Core 10 (code-first, migrations) |
| Database | SQL Server |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| API docs | Swagger (Swashbuckle) / OpenAPI |

---

## Architecture

Each layer has one responsibility:

```
HTTP request
   │
   ▼
Controllers        → receive requests, return HTTP responses
   │
   ▼
Services           → business logic, validation rules, logging
   │
   ▼
Unit of Work       → coordinates repositories and saves changes in one transaction
   │
   ▼
Repositories       → data access for each entity
   │
   ▼
AppDbContext (EF Core) → SQL Server
```

### Project structure

```
Product Management API/
├── Controllers/     # API endpoints
├── Services/        # Business logic (interface + implementation per entity)
├── Repositories/    # Data access (interface + implementation per entity)
├── UOW/             # Unit of Work
├── Data/
│   ├── AppDbContext.cs
│   └── Entities/    # Product, Category, Customer, Orders, OrderItems
├── DTO/             # Create / Update / Response DTOs
├── Mappings/        # AutoMapper profiles
├── Validators/      # FluentValidation validators
├── Middleware/      # Global error handling
└── Migrations/      # EF Core migrations
```

### Data model

```
Category 1 ── * Product 1 ── * OrderItems * ── 1 Orders * ── 1 Customer
```

---

## API Endpoints

All endpoints use the base route `/api/{controller}`.

| Resource | Endpoints |
|---|---|
| **Products** | `GET /api/Products?categoryid={id}` · `GET /api/Products/{id}` · `POST /api/Products` · `PUT /api/Products/{id}` · `DELETE /api/Products/{id}` |
| **Categories** | `GET /api/Category` · `GET /api/Category/{id}` · `POST /api/Category` · `PUT /api/Category/{id}` · `DELETE /api/Category/{id}` |
| **Customers** | `GET /api/Customer` · `GET /api/Customer/{id}` · `POST /api/Customer` · `PUT /api/Customer/{id}` · `DELETE /api/Customer/{id}` |
| **Orders** | `GET /api/Orders?customerId={id}` · `GET /api/Orders/{id}` · `POST /api/Orders` · `PUT /api/Orders/{id}` · `DELETE /api/Orders/{id}` |
| **Order Items** | `GET /api/OrderItems` · `GET /api/OrderItems/{id}` · `POST /api/OrderItems` · `PUT /api/OrderItems/{id}` · `DELETE /api/OrderItems/{id}` |

### Example: create a product

```http
POST /api/Products
Content-Type: application/json

{
  "productName": "Wireless Mouse",
  "description": "Ergonomic 2.4 GHz wireless mouse",
  "price": 24.99,
  "stockQuantity": 150,
  "categoryId": 1
}
```

### Error response format

```json
{
  "message": "Resource not found.",
  "details": "Product with ID 42 does not exist."
}
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express or Developer edition)
- EF Core CLI tools: `dotnet tool install --global dotnet-ef`

### Run locally

1. **Clone the repository**
   ```bash
   git clone https://github.com/ErgiKuka/Product-Management-API.git
   cd "Product-Management-API/Product Management API"
   ```

2. **Set your connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ProductManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Create the database**
   ```bash
   dotnet ef database update
   ```

4. **Run the API**
   ```bash
   dotnet run
   ```

5. Open **Swagger UI** at `https://localhost:<port>/swagger` to test the endpoints.

---

## Author

**Ergi Kuka**: Junior Backend Developer (C# / .NET)
[LinkedIn](https://linkedin.com/in/ergi-kuka-967139308) · [GitHub](https://github.com/ErgiKuka)
