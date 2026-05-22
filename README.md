# LendingPad Sample Project

## 📌 Overview

This project is a **.NET 8.0 Web API** implementation built as part of a technical assignment. It demonstrates RESTful API design, clean coding practices, and usage of an **in-memory data provider** instead of a database like RavenDB.

The application manages two core entities:

* **Product**
* **Order**

***

## Features

1. RESTful API design  
2. In-memory data storage (no external DB required)  
3. CRUD operations for Product and Order  
4. Clean separation using Repository Pattern  
5. Swagger UI for API testing  
6. Postman collection included

***

## Project Structure

```
LendingPadSampleProject/
 ├── Controllers/        # API endpoints
 ├── Models/             # Domain entities
 ├── Repositories/       # In-memory data handling
 ├── Program.cs          # Application entry point
 └── LendingPadSampleProject.csproj
```

***

## Technologies Used

* .NET 8.0 Web API
* C#
* Swagger (Swashbuckle)
* Postman

***

## Getting Started

### Prerequisites

* .NET 8.0 SDK
* Postman (optional for API testing)

***

### Run the application

```bash
dotnet restore
dotnet run
```

***

### Access Swagger UI

After running the app, open:

```
https://localhost:<port>/swagger
```

***

## API Endpoints

### Product APIs

| Method | Endpoint           |
| ------ | ------------------ |
| GET    | /api/products      |
| GET    | /api/products/{id} |
| POST   | /api/products      |
| PUT    | /api/products/{id} |
| DELETE | /api/products/{id} |

***

### Order APIs

| Method | Endpoint         |
| ------ | ---------------- |
| GET    | /api/orders      |
| GET    | /api/orders/{id} |
| POST   | /api/orders      |
| PUT    | /api/orders/{id} |
| DELETE | /api/orders/{id} |

***

## Postman Collection

A ready-to-use Postman collection is included.

### How to use:

1. Open Postman
2. Click **Import**
3. Select the collection file
4. Set environment variable:

```
baseUrl = https://localhost:<port>
```

***

## Sample Requests

### Create Product

```json
POST /api/products
{
  "name": "Laptop",
  "price": 1200
}
```

### Create Order

```json
POST /api/orders
{
  "productId": 1,
  "quantity": 2
}
```

***

## Assignment Tasks Covered

### Task 1

* Fixed API issues (routing, validation, error handling)

### Task 2

* Created entities: Product, Order
* Implemented full CRUD APIs
* Used in-memory storage
* Designed API structure using OOP principles

***

## Improvements (Future Scope)

* Add database integration (SQL / NoSQL)
* Add validation attributes
* Add filtering & pagination
* Implement service layer
* Add authentication & authorization

***

## Author

**Ramesh Ravichandran**  
