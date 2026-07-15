# Rental Management API

Rental Management API is a backend REST API built with **ASP.NET Core Web API** and **Entity Framework Core**.
This project is designed to manage car rental operations, including car data, customer data, and rental transactions.

The main purpose of this project is to demonstrate backend development skills using C#, ASP.NET Core, RESTful API design, database integration, business validation, and API documentation with Swagger.

---

## Tech Stack

* C#
* ASP.NET Core Web API
* Entity Framework Core
* SQLite
* Swagger / OpenAPI
* Git

---

## Features

### Car Management

* Create car data
* View all cars
* View car detail by ID
* Update car data
* Delete car data
* Prevent duplicate license plate numbers
* Manage car availability status

### Customer Management

* Create customer data
* View all customers
* View customer detail by ID
* Update customer data
* Delete customer data
* Validate required customer information

### Rental Transaction

* Create rental transaction
* View all rental transactions
* View rental detail by ID
* Automatically calculate rental duration
* Automatically calculate total rental price
* Change car availability when a car is rented
* Mark rental transaction as completed
* Cancel rental transaction
* Return car availability after completion or cancellation

---

## Business Rules

This project includes several basic business rules:

* A car can only be rented if it is available.
* A car becomes unavailable after a rental transaction is created.
* A car becomes available again after the rental is completed or cancelled.
* Rental end date must be greater than rental start date.
* Total price is calculated automatically based on rental duration and daily rental price.
* Duplicate license plate numbers are not allowed.
* Customer name and phone number are required.

---

## Project Structure

```text
RentalManagementApi
├── Data
│   └── AppDbContext.cs
├── Models
│   ├── Mobil.cs
│   ├── Customer.cs
│   └── RentalTransaction.cs
├── Migrations
├── Program.cs
├── appsettings.json
└── RentalManagementApi.csproj
```

---

## API Endpoints

### Root

| Method | Endpoint | Description             |
| ------ | -------- | ----------------------- |
| GET    | `/`      | Check if API is running |

---

### Cars

| Method | Endpoint           | Description      |
| ------ | ------------------ | ---------------- |
| GET    | `/api/mobils`      | Get all cars     |
| GET    | `/api/mobils/{id}` | Get car by ID    |
| POST   | `/api/mobils`      | Create a new car |
| PUT    | `/api/mobils/{id}` | Update car data  |
| DELETE | `/api/mobils/{id}` | Delete car data  |

---

### Customers

| Method | Endpoint              | Description           |
| ------ | --------------------- | --------------------- |
| GET    | `/api/customers`      | Get all customers     |
| GET    | `/api/customers/{id}` | Get customer by ID    |
| POST   | `/api/customers`      | Create a new customer |
| PUT    | `/api/customers/{id}` | Update customer data  |
| DELETE | `/api/customers/{id}` | Delete customer data  |

---

### Rental Transactions

| Method | Endpoint                     | Description                     |
| ------ | ---------------------------- | ------------------------------- |
| GET    | `/api/rentals`               | Get all rental transactions     |
| GET    | `/api/rentals/{id}`          | Get rental transaction by ID    |
| POST   | `/api/rentals`               | Create a new rental transaction |
| PUT    | `/api/rentals/{id}/complete` | Complete rental transaction     |
| PUT    | `/api/rentals/{id}/cancel`   | Cancel rental transaction       |

---

## How to Run the Project

### 1. Clone Repository

```bash
git clone https://github.com/your-username/rental-management-api.git
cd rental-management-api
```

If you use SSH:

```bash
git clone git@github.com:your-username/rental-management-api.git
cd rental-management-api
```

---

### 2. Restore Dependencies

```bash
dotnet restore
```

---

### 3. Apply Database Migration

```bash
dotnet ef database update
```

This command will create the SQLite database file based on the existing migrations.

---

### 4. Run the API

```bash
dotnet run
```

The application will run on a local port, for example:

```text
http://localhost:5240
```

The port may be different depending on your local environment.

---

### 5. Open Swagger Documentation

Open this URL in your browser:

```text
http://localhost:5240/swagger
```

Replace `5240` with the port shown in your terminal.

---

## Example Request Body

### Create Car

```json
{
  "nomorPolisi": "AA 1234 BB",
  "merk": "Toyota",
  "tipe": "Avanza",
  "hargaSewaPerHari": 350000,
  "isAvailable": true
}
```

---

### Create Customer

```json
{
  "nama": "Budi Santoso",
  "nomorTelepon": "081234567890",
  "alamat": "Magelang"
}
```

---

### Create Rental Transaction

```json
{
  "mobilId": 1,
  "customerId": 1,
  "tanggalMulai": "2026-07-16T00:00:00",
  "tanggalSelesai": "2026-07-19T00:00:00"
}
```

Expected result:

```text
jumlahHari = 3
totalHarga = hargaSewaPerHari × 3
status = Booked
```

After the rental transaction is created, the selected car availability will be changed to unavailable.

---

## Testing Flow

You can test the API using Swagger with this flow:

1. Create a car using `POST /api/mobils`
2. Create a customer using `POST /api/customers`
3. Create a rental transaction using `POST /api/rentals`
4. Check car availability using `GET /api/mobils/{id}`
5. Complete the rental using `PUT /api/rentals/{id}/complete`
6. Check car availability again

Expected behavior:

* Before rental: car is available
* After rental is created: car is unavailable
* After rental is completed: car becomes available again

---

## Current Status

This project is currently in the MVP stage.

Completed:

* ASP.NET Core Web API setup
* SQLite database integration
* Entity Framework Core setup
* Car CRUD
* Customer CRUD
* Rental transaction flow
* Swagger documentation
* Basic business validation

---

## Planned Improvements

The next improvements planned for this project are:

* JWT authentication
* Role-based authorization
* PostgreSQL support
* Clean Architecture refactor
* DTO and request validation improvement
* Redis caching
* RabbitMQ notification
* Unit testing
* Docker Compose setup
* Deployment preparation

---

## Learning Purpose

This project was built as part of my learning journey to strengthen backend development skills using the .NET ecosystem.

The project focuses on:

* Building RESTful APIs with ASP.NET Core
* Managing database operations using Entity Framework Core
* Designing basic business logic for rental transactions
* Understanding backend project structure
* Preparing a backend portfolio for software developer roles

---

## Author

**Syaifudin Fendi Prasetyo**

Backend / Full-Stack Developer
Indonesia
