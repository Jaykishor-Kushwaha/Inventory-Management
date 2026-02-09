🏪 Inventory Management API

A scalable and cleanly structured Inventory Management Web API built using ASP.NET Core 8, Entity Framework Core, and SQL Server.

This project demonstrates modern backend development practices including the Generic Repository Pattern, Dependency Injection, Global Exception Handling Middleware, and standardized API responses using a generic ApiResponse<T> wrapper.

The project is designed to grow over time as new features and architectural improvements are implemented.



🚀 Features

✅ Full CRUD operations for Categories

✅ Entity Framework Core (Code-First Approach)

✅ SQL Server Integration

✅ Generic Repository Pattern

✅ Dependency Injection

✅ Global Exception Handling Middleware

✅ Standardized API Response Structure (ApiResponse<T>)

✅ RESTful API Design

✅ Swagger UI for API Testing



🏗 Architecture Overview

The project follows a clean layered architecture:

Controllers → Repository Layer → DbContext → SQL Server


📁 Project Structure
Controllers      → API endpoints
Models           → Entity classes
Data             → DbContext
Interfaces       → Repository contracts
Repositories     → Generic repository implementation
Responses        → ApiResponse<T> wrapper
Middleware       → Global exception handling

🧠 Key Concepts Implemented
🔹 Generic Repository Pattern

Reusable CRUD logic implemented once and used across all entities.

🔹 Dependency Injection

Services are registered in Program.cs and injected where needed.

🔹 Global Exception Handling

Centralized middleware captures unhandled exceptions and returns a consistent error response.

🔹 Standardized API Response

All endpoints return responses wrapped in:

{
  "success": true,
  "message": "Operation successful",
  "data": {}
}

🛠 Technologies Used

ASP.NET Core 8

Entity Framework Core 8

SQL Server (SQLEXPRESS / LocalDB)

Swagger (Swashbuckle)

⚙️ Getting Started
1️⃣ Clone the repository
git clone https://github.com/your-username/inventory-management-api.git

2️⃣ Configure Database

Update appsettings.json with your SQL Server connection string:

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=InventoryDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

3️⃣ Apply Migrations
Add-Migration InitialCreate
Update-Database

4️⃣ Run the Application
dotnet run


Swagger UI will be available at:

https://localhost:{port}/swagger


📦 Example API Response
{
  "success": true,
  "message": "Category created successfully",
  "data": {
    "id": 1,
    "name": "Electronics",
    "description": "Electronic Items"
  }
}


📈 Future Enhancements

DTO Pattern implementation

Validation using Data Annotations / FluentValidation

Service Layer abstraction

JWT Authentication & Authorization

Product, Supplier, and Order modules

Logging & Monitoring

Unit and Integration Testing

🎯 Purpose

This project was built to:

Strengthen understanding of ASP.NET Core architecture

Practice clean code and scalable design patterns

Implement database integration using EF Core

Build a strong backend development foundation
