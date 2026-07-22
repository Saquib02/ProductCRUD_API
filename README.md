#Product CRUD API (.NET)

This is a .NET 10 Web API project that provides CRUD operations for products with JWT Authentication and Authorization.

Features
Product CRUD (Create, Read, Update, Delete)
JWT Authentication
Authorization using [Authorize]
Swagger UI for testing
Entity Framework Core with SQL Server
Default Login Credentials

Use the following credentials to login:

Username: admin
Password: 123

Authentication Flow
Call the login API
You will receive a JWT token
Use this token to access protected APIs
Important (Swagger Usage)

After login, copy your token.

DO NOT add:
Bearer {token}

ONLY paste your token directly:
your_token_here

Then click Authorize in Swagger and you will be authenticated.

API Endpoints

Public Endpoint:
POST /api/auth/login

Protected Endpoints:
GET /api/products
GET /api/products/{id}
POST /api/products
PUT /api/products/{id}
DELETE /api/products/{id}

How to Run
Clone the project
Update connection string in appsettings.json
Run using:
dotnet run
Open Swagger:
https://localhost:{port}/swagger
Notes
All product endpoints require authentication
Token expires based on configuration
Login again if token expires
Summary

This project demonstrates a secure Product API using authentication and authorization with JWT. with test cases
