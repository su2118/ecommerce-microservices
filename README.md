# ProductService Microservice

ProductService is a .NET 8 Web API microservice for managing products in an e-commerce system. 
It supports CRUD operations and connects to a SQL Server database.

## Features
- Add, update, delete, and retrieve products
- Connects to SQL Server using Entity Framework Core
- Swagger UI for API testing
- Clean architecture with DbContext and Controllers

## Technologies
- .NET 8
- C#
- Entity Framework Core 8
- SQL Server
- Swagger / OpenAPI

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/su2118/ecommerce-microservices.git
	```

2. Open the solution in Visual Studio.
3. Ensure SQL Server is installed and running.
4. Update the connection string in appsettings.json.
	``` bash 
	"DefaultConnection": "Server=YOUR_SERVER_NAME;Database=ProductsDb;Trusted_Connection=True;TrustServerCertificate=True"
	```
5. Apply migrations to create the database.
	```bash
	Update-Databse
	```
6. Run the project (F5). Swagger UI will open for testing API endpoints.


---

## API Endpoints

- `GET /api/Products` - Retrieve all products
- `GET /api/Products/{id}` - Retrieve a product by ID
- `POST /api/Products` - Add a new product
- `PUT /api/Products/{id}` - Update a product
- `DELETE /api/Products/{id}` - Delete a product






