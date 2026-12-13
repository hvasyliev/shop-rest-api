# Shop REST API

A REST API for managing and retrieving data from a shop database
using ASP.NET Core Minimal API and Microsoft SQL Server.

The project was developed as Laboratory Work No. 3 for the
Server Database Solutions course at Kharkiv National University
of Radio Electronics (NURE).

## Features

- Retrieve products, departments, employees, and sales.
- Retrieve detailed product information, including its department
  and sales history.
- Create departments using a stored procedure.
- Register product sales using a stored procedure.
- Decrease product prices in a selected department.
- Execute scalar and table-valued SQL Server functions.
- Handle custom SQL Server exceptions and return appropriate
  HTTP status codes.
- Test API endpoints using Swagger UI.

## Technology Stack

- C#
- .NET 10 LTS
- ASP.NET Core Minimal API
- ADO.NET
- Microsoft.Data.SqlClient
- Microsoft SQL Server
- T-SQL
- OpenAPI
- Swagger UI
- JSON
- Git

## Database

The application uses the `Shop` database containing four
related tables:

- `Departments`
- `Goods`
- `Workers`
- `Sales`

Stored procedures used by the application:

- `usp_insert_depd`
- `usr_ins_sale`
- `DecreaseDepartmentPrices`

User-defined functions used by the application:

- `LESS_THAN_AVG`
- `count_goods`
- `GetMaxProducerChecks`

The database setup script is available in `sql/setup.sql`.

## Project Structure

```text
ShopApi/
├── Data/
├── Endpoints/
├── Models/
├── Properties/
├── sql/
│   └── setup.sql
├── Program.cs
├── appsettings.json
├── ShopApi.csproj
├── ShopApi.http
├── .gitignore
└── README.md
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/goods` | Get all products |
| GET | `/api/goods/{id}` | Get product details and sales |
| GET | `/api/goods/count-below-average` | Count products below the average price |
| GET | `/api/goods/count-below-price?price=100` | Count products below a specified price |
| GET | `/api/departments` | Get all departments |
| POST | `/api/departments` | Create a department |
| PATCH | `/api/departments/{id}/prices` | Decrease department product prices |
| GET | `/api/workers` | Get all employees |
| GET | `/api/sales` | Get all sales |
| POST | `/api/sales` | Register a sale |
| GET | `/api/sales/max-checks?producer=Samsung` | Get maximum producer checks |
| GET | `/api/health` | Check API availability |
| GET | `/api/health/database` | Check database connectivity |

## Prerequisites

- .NET 10 SDK or a compatible newer SDK
- Microsoft SQL Server
- SQL Server Management Studio (recommended)
- Git
- Visual Studio or Visual Studio Code (optional)

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/hvasyliev/shop-rest-api.git
cd shop-rest-api
```

### 2. Set up the database

Open `sql/setup.sql` in SQL Server Management Studio and
execute it on a local SQL Server instance to create and
populate the `Shop` database.

The script is intended for a fresh database setup.
Do not execute it against an existing populated Shop database.

### 3. Configure the database connection

The connection string is defined in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "ShopDatabase": "Server=localhost;Database=Shop;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
  }
}
```

The default configuration uses Windows Authentication.

Update the server name and connection settings if necessary.
The TrustServerCertificate option is intended for local
development only.

### 4. Restore dependencies

```bash
dotnet restore
```

### 5. Run the application

```bash
dotnet run --launch-profile https
```

Open the application URL displayed in the terminal and
append `/swagger` to access Swagger UI.

If the local HTTPS development certificate is not trusted,
run:

```bash
dotnet dev-certs https --trust
```

Alternatively, open the project in Visual Studio and run
it using the HTTPS launch profile.

## Example Requests

### Get product details

```http
GET /api/goods/1
```

Returns product information, its department, and related sales.

### Count products below a specified price

```http
GET /api/goods/count-below-price?price=100
```

Example response:

```json
{
  "count": 4
}
```

### Create a department

```http
POST /api/departments
Content-Type: application/json
```

```json
{
  "name": "Books",
  "info": "Books and magazines"
}
```

### Register a sale

```http
POST /api/sales
Content-Type: application/json
```

```json
{
  "goodId": 3,
  "checkNo": 1008,
  "quantity": 2
}
```

### Decrease product prices

```http
PATCH /api/departments/3/prices
Content-Type: application/json
```

```json
{
  "discount": 10
}
```

POST and PATCH requests modify the database.
Repeated execution may create additional records,
increase sale quantities, or further decrease prices.

## Error Handling

Custom SQL Server exceptions are generated using the
T-SQL `THROW` statement and handled by the application
using `SqlException`.

| SQL Error Number | HTTP Status | Description |
|------------------|-------------|-------------|
| 50001 | 400 Bad Request | Invalid discount |
| 50002 | 404 Not Found | Department not found |
| 50003 | 400 Bad Request | Invalid sale quantity |
| 50004 | 404 Not Found | Product not found |

Example request:

```http
PATCH /api/departments/3/prices
Content-Type: application/json
```

```json
{
  "discount": -10
}
```

Example response (HTTP 400 Bad Request):

```json
{
  "errorNumber": 50001,
  "message": "Відсоток зниження ціни повинен бути від 0 до 100."
}
```

Additional HTTP request examples are available in `ShopApi.http`.

## Author

Herman Vasyliev

Kharkiv National University of Radio Electronics (NURE)

2026