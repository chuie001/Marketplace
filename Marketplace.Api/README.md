# Marketplace API

A RESTful API for managing jobs and job offers between customers and contractors.

---

## Prerequisites

Make sure you have the following installed before running the project:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (version 17.x or later)
- No database installation required — the project uses **SQLite**

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/chuie001/marketplace-api.git
cd marketplace-api
```

### 2. Open the solution

Open `Marketplace.sln` in Visual Studio.

### 3. Apply database migrations

Open the **Package Manager Console** in Visual Studio:

```
Tools → NuGet Package Manager → Package Manager Console
```

Make sure the default project is set to `Marketplace.Infrastructure`, then run:

```bash
Update-Database
```

This will create the SQLite database file automatically.

### 4. Run the project

Press **F5** or click the **Run** button in Visual Studio.

The API will launch and open Swagger UI at:

```
https://localhost:{port}/swagger
```

---

## Project Structure

```
Marketplace.API/             → Controllers, Program.cs, startup configuration
Marketplace.Application/     → Interfaces, DTOs, Validators, business logic
Marketplace.Infrastructure/  → AppDbContext, Repositories, EF Core migrations
Marketplace.Domain/          → Entities (Job, JobOffer, Customer, Contractor)
```

---

## API Endpoints

### Customers

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/customers?page=1&pageSize=300` | Get all customers |
| GET | `/api/customers/{id}` | Get customer by ID |
| GET | `/api/customers/{LastName}` | Get customer by LastName |


### Contractors

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/contractors?page=1&pageSize=100` | Get all contractors |
| GET | `/api/contractors/{id}` | Get contractor by ID |
| GET | `/api/contractors/{Name}` | Get contractor by Name |


### Jobs

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/jobs` | Get all jobs |
| GET | `/api/jobs/{id}` | Get job by ID |
| GET | `/api/jobs/{CustomerID}` | Get job by CustomerID |
| GET | `/api/jobs/available/` | Get Available Jobs |
| POST | `/api/jobs` | Create a new job |
| PUT | `/api/jobs/{id}` | Update a job |
| DELETE | `/api/jobs/{id}` | Delete a job |

### Job Offers

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/joboffers` | Get all job offers |
| GET | `/api/joboffers/{id}` | Get job offer by ID |
| POST | `/api/joboffers` | Create a new job offer |
| PUT | `/api/joboffers/{id}` | Update a job offer |
| DELETE | `/api/joboffers/{id}` | Delete a job offer |
| POST | `/api/joboffers/{id}/accept` | Accept a job offer |
| POST | `/api/joboffers/{id}/reject` | Reject a job offer |

---

## Testing with Postman

To accept a job offer, send a POST request with `customerId` as a query parameter:

```
POST https://localhost:{port}/api/joboffers/{offerId}/accept?customerId={customerId}
```

---

## Running Unit Tests

no unit testing

---

## Tech Stack

- **Framework:** ASP.NET Core 10
- **Database:** SQLite via Entity Framework Core
- **Architecture:** Clean Architecture (Domain, Application, Infrastructure, API)
- **Patterns:** Repository Pattern, Dependency Injection, Validator Pattern, LRU Cache

---

## LRU Cache

The API implements a **Least Recently Used (LRU) Cache** for frequently accessed accounts (customers and contractors) to improve performance at scale. The cache automatically evicts the least recently accessed entries when the capacity limit is reached, reducing database load for repeated lookups.

---

## Scalability Notes

The system is designed with 100,000 contractors and 10,000,000 customers in mind. The following measures have been implemented to support this scale:

**What's implemented:**

- **Pagination** — all list endpoints use `page` and `pageSize` parameters with a hard cap of 100 rows per request, preventing full table scans on every call
- **LRU Cache** — frequently accessed customers and contractors are cached in memory (capacity: 1,000 entries) to reduce repeated DB hits
- **Database indexes** — indexes on `Customer.LastName`, `Customer.LastName + FirstName`, and `Contractor.Name` to speed up search queries
- **AsNoTracking** — read-only queries skip EF Core's change tracker, reducing memory overhead

**Known limitations at production scale:**

- **SQLite** is a single-writer database and will become a bottleneck under concurrent load. For production, this should be replaced with **PostgreSQL** or **SQL Server**
- **`CountAsync()`** on 10M rows performs a full table scan on every paginated request. At scale this should be replaced with an estimated count or cached count
- **LRU Cache is in-process** — if the API runs on multiple server instances, each has its own separate cache. A distributed cache like **Redis** would be needed for multi-instance deployments
- **Search queries** are not cached because the search terms are unpredictable, meaning every search hits the database directly

