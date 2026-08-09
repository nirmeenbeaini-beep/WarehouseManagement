# Warehouse Management API

ASP.NET Core Web API for managing warehouse products, suppliers, inventory updates, product images, and supplier assignments.

## Implemented Tasks

### Product Management

The API supports:

- Get all products
- Filter products by availability
- Get product by ID
- Search products by name and supplier
- Create products
- Prevent duplicate SKUs
- Update product quantity
- Update product price
- Upload product images
- Soft delete/archive products
- Get warehouse server time using the `Accept-Language` header

### Supplier Module

The supplier module includes:

- Supplier model
- Supplier DTOs
- Supplier service
- Supplier controller
- Get all suppliers
- Get supplier by ID
- Create supplier
- Deactivate supplier

### Product-Supplier Assignment

Products can be assigned to suppliers using:

`POST /api/products/{id}/assign-supplier/{supplierId}`

Validation includes:

- Product must exist
- Supplier must exist
- Archived products cannot be assigned to suppliers

## Product Endpoints

| Method | Endpoint                                          | Description                |
| ------ | ------------------------------------------------- | -------------------------- |
| GET    | `/api/products`                                   | Get all products           |
| GET    | `/api/products/{id}`                              | Get product by ID          |
| GET    | `/api/products/search`                            | Search products            |
| POST   | `/api/products`                                   | Create product             |
| POST   | `/api/products/{id}/quantity`                     | Update product quantity    |
| POST   | `/api/products/{id}/price`                        | Update product price       |
| POST   | `/api/products/{id}/image`                        | Upload product image       |
| DELETE | `/api/products/{id}`                              | Archive product            |
| GET    | `/api/products/server-time`                       | Get formatted server time  |
| POST   | `/api/products/{id}/assign-supplier/{supplierId}` | Assign supplier to product |

## Supplier Endpoints

| Method | Endpoint              | Description         |
| ------ | --------------------- | ------------------- |
| GET    | `/api/suppliers`      | Get all suppliers   |
| GET    | `/api/suppliers/{id}` | Get supplier by ID  |
| POST   | `/api/suppliers`      | Create supplier     |
| DELETE | `/api/suppliers/{id}` | Deactivate supplier |

## Data Storage

The application currently uses in-memory collections only. No database is used in this session.

## Swagger API Documentation

Swagger UI is available during development at:

`/swagger`

### Product Endpoints

![Products Swagger](screenshots/products-swagger.png)

### Supplier Endpoints

![Suppliers Swagger](screenshots/suppliers-swagger.png)
