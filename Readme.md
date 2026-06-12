# Cinema Booking Management System

## Mission Specifications

You are tasked with developing a real-life **Cinema Booking Management System (CBMS)** back-end using **.NET Web API**.

The system aims to manage core cinema operations including customers, movies, screening halls, and ticket booking.

This project requires creating a robust system accessible via API endpoints, following modern development practices including DTOs, Repository Pattern, and Dependency Injection.

---

## Primary Objectives

1. Develop a Cinema Booking Management System using Web API in .NET.
2. Verify that the output of the application matches the specifications via Swagger or Postman.

---

# Requirements

## 1. Set Up Environment

- Initialize .NET Web API project.
- Install necessary NuGet packages.

---

## 2. Create Models & Manage Relationships

Define the core entity models with the specified properties and validation rules.

Implement the appropriate relationships between entities using foreign keys and navigation properties.

### Entities Specifications

#### Customer

| Property | Type | Validation |
|----------|------|------------|
| Id | Integer | PK |
| Name | String | Required, Max 100 |
| Email | String | Required, Valid Email |

#### Movie

| Property | Type | Validation |
|----------|------|------------|
| Id | Integer | PK |
| Title | String | Required, Max 150 |
| Duration | Integer | Required |

#### Hall

| Property | Type | Validation |
|----------|------|------------|
| Id | Integer | PK |
| Name | String | Required, Max 50 |
| Capacity | Integer | Required |

#### Ticket

| Property | Type | Validation |
|----------|------|------------|
| Id | Integer | PK |
| SeatNumber | String | Required |
| Price | Decimal | Required |
| ShowTime | DateTime | Required |

---

### Relationships Specifications

#### Customer ↔ Movie (Many-to-Many)

A customer can book tickets for multiple movies, and a movie can be booked by multiple customers.

#### Customer ↔ Ticket (One-to-One)

A customer can book only one active ticket at a time, and each ticket belongs to one customer.

#### Hall ↔ Movie (One-to-Many)

A hall can host multiple movies (different showtimes), but each movie is assigned to only one hall.

---

## 3. Controller Guidelines

- All controllers must support the specified CRUD operations.
- Use DTOs strictly to manage data transfer between client and server; do not expose entities directly.
- Use Dependency Injection to interact with Repositories.
- Ensure proper validation for required fields, email formats, and booking rules, returning appropriate HTTP status codes (e.g., `400 Bad Request` for validation errors).

---

## 4. Implement HallController

Implement the following actions using the Repository Pattern:

### POST `/api/halls`

- Add a new hall.
- Returns:
  - `200 OK` on success
  - `400 Bad Request` for validation errors

---

## 5. Implement MovieController

Implement the following actions using the Repository Pattern:

### POST `/api/movies`

- Add a new movie.
- Assign an existing hall to the movie.
- Returns:
  - `200 OK`
  - `400 Bad Request` for validation errors

### GET `/api/movies/{id}`

- Get a specific movie along with the hall it is screened in.

---

## 6. Implement CustomerController

Implement the following actions using the Repository Pattern:

### POST `/api/customers`

- Add a new customer.
- This operation must also allow:
  - Booking an existing movie.
  - Creating a ticket for the selected seat. *(Optional)*
- Returns:
  - `200 OK` on success
  - `400 Bad Request` for validation errors

### GET `/api/customers`

- Get all customers, including:
  - Their booked movie(s)
  - Ticket information

### PUT `/api/customers/{id}`

- Update a customer's basic information.
- Update:
  - Ticket details (seat, showtime)
  - Booked movie (optional)
- Returns:
  - `200 OK`
  - `404 Not Found` if the customer does not exist

### DELETE `/api/customers/{id}`

- Cancel booking and delete a specific customer.
- Returns:
  - `200 OK`
  - `404 Not Found` if the customer does not exist

---

## 7. Create DTOs

- Use Data Transfer Objects (DTOs) for efficient data transfer between client and server.
- Create DTOs for:
  - Customer
  - Movie
  - Hall
  - Ticket

---

## 8. Implement Repository Pattern & Dependency Injection

- Create interfaces and implementations.
- Register services in `Program.cs` for dependency injection.

---

## 9. Testing and Validation

- Verify all endpoints using Swagger or Postman.
- Ensure realistic booking behavior and seat availability handling.

---

# Holistic Assessment Elements

## First Element: Develop an Application with Web API Technology

### Evidence and Proof Requirements

1. Design models and manage relationships.
2. Create DTOs for data transfer.
3. Implement Repository Pattern and Dependency Injection.
4. Develop controllers for functions.
5. Enforce validation rules.

---

## Student Performance Checklist

| # | Step Description |
|---|------------------|
| 1 | Initialize the .NET Web API project and ensure correct project structure. |
| 2 | Install and verify all required NuGet packages. |
| 3 | Configure the database connection string in `appsettings.json`. |
| 4 | Configure `Program.cs` to use the connection string and required services. |
| 5 | Create `ApplicationDbContext` and inherit from `DbContext` correctly. |
| 6 | Create the Customer model with required properties and validations. |
| 7 | Create the Movie model with required properties and validations. |
| 8 | Create the Hall model with required properties and validations. |
| 9 | Create the Ticket model with required properties and validations. |
| 10 | Implement Many-to-Many relationship between Customer and Movie correctly. |
| 11 | Implement One-to-One relationship between Customer and Ticket correctly. |
| 12 | Implement One-to-Many relationship between Hall and Movie correctly. |
| 13 | Apply migrations and update the database successfully. |
| 14 | Apply data annotations and validation rules. |
| 15 | Create DTOs for Customer, Movie, Hall, and Ticket. |
| 16 | Ensure entities are not exposed directly and DTOs are used in all controllers. |
| 17 | Create repository interfaces for controllers. |
| 18 | Implement repository classes with required CRUD operations. |
| 19 | Register repositories and DbContext in `Program.cs` using Dependency Injection. |
| 20 | Create `HallController` with POST endpoint using repository pattern. |
| 21 | Create `MovieController` with POST and GET endpoints and hall assignment. |
| 22 | Create `CustomerController` with POST (assign movies and ticket), GET, PUT, and DELETE endpoints. |
| 23 | Implement `POST /api/hall` to add a new hall. |
| 24 | Implement `POST /api/movie` to add a new movie and assign an existing hall. |
| 25 | Implement `GET /api/movie/{id}` to get a specific movie along with the hall it is screened in. |
| 26 | Implement `POST /api/customer` to add a new customer and allow booking an existing movie and creating a ticket for the selected seat. |
| 27 | Implement `GET /api/customer` to retrieve customers including their booked movie and ticket information. |
| 28 | Implement `PUT /api/customer/{id}` to update customer information, ticket details, and booked movie. |
| 29 | Implement `DELETE /api/customer/{id}` to cancel booking and delete a specific customer. |
| 30 | Ensure controllers return correct HTTP status codes (`200`, `400`, `404`). |

---

# Second Element: Verify That the Output of the Application Matches the Specifications

## Evidence and Proof Requirements

1. Test each controller endpoint for functionality.
2. Ensure models and DTOs map correctly.
3. Verify repository CRUD operations for accuracy.

---

## Student Performance (API Testing via Swagger or Postman)

| # | Step Description |
|---|------------------|
| 31 | Run the application successfully and open Swagger UI. |
| 32 | Verify that all required API endpoints appear correctly in Swagger. |
| 33 | Test `POST /api/halls` endpoint using Swagger with valid data. |
| 34 | Verify hall creation and correct response returned. |
| 35 | Test `POST /api/movies` endpoint and assign an existing hall. |
| 36 | Test `GET /api/movies/{id}` endpoint and verify hall assignment. |
| 37 | Test `POST /api/customers` endpoint using Swagger with valid data. |
| 38 | Assign existing movies to customers during creation using Swagger (if existing movies added). |
| 39 | Add ticket information for the customer during creation (if implemented). |
| 40 | Test `GET /api/customers` endpoint and verify returned customers, movies, and ticket data. |
| 41 | Test `PUT /api/customers/{id}` endpoint to update customer information. |
| 42 | Update ticket data and assigned movies (if implemented). |
| 43 | Update assigned movies using Swagger (if implemented). |
| 44 | Test `DELETE /api/customers/{id}` endpoint using Swagger. |
| 45 | Verify correct behavior when deleting an existing customer. |
| 46 | Verify correct HTTP status codes returned (`200`, `400`, `404`). |
| 47 | Ensure validation errors appear correctly in Swagger for invalid inputs. |
| 48 | Fix any issues discovered during Swagger testing. |
| 49 | Re-test endpoints using Swagger after applying fixes. |
| 50 | Confirm that all endpoints behave according to the mission specifications. |
