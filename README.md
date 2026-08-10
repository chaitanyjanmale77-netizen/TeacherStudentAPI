# Teacher Student API

A production-oriented ASP.NET Core Web API demonstrating layered architecture, separation of concerns, reusable data-access abstractions, specification-based querying, request validation, standardized API responses, JWT authentication with role-based authorization, cross-cutting concerns, structured logging, and SQL Server persistence.

---

## 📌 Overview

The **Teacher Student API** is a backend application built with ASP.NET Core and SQL Server, modeling a simple academic domain: Teachers, Students, Courses, and Enrollments.

The project focuses on building a maintainable Web API using commonly used enterprise backend patterns and practices rather than keeping business logic directly inside controllers.

### Key Goals

* Build a clean and maintainable ASP.NET Core API
* Separate API, business, and persistence responsibilities
* Avoid exposing database entities directly through API contracts
* Centralize validation and object mapping
* Support reusable database operations
* Encapsulate complex querying using the Specification Pattern
* Provide consistent API responses
* Implement pagination, search, and filtering
* Secure endpoints using JWT authentication and role-based authorization
* Handle errors centrally through global exception middleware
* Implement structured application logging

---

## 🛠️ Tech Stack

| Technology                                  | Purpose                        |
| -------------------------------------------- | ------------------------------- |
| **C#**                                       | Application development         |
| **ASP.NET Core Web API**                     | HTTP API                        |
| **Entity Framework Core**                    | ORM / data access                |
| **SQL Server**                               | Relational database              |
| **AutoMapper**                               | Entity ↔ DTO mapping            |
| **FluentValidation**                         | Request validation               |
| **Serilog**                                  | Application logging              |
| **JWT Bearer Authentication**                | Authentication                   |
| **BCrypt.Net**                               | Password hashing                 |
| **Swagger / OpenAPI**                        | API documentation and testing    |

---

## 🏗️ Architecture

The application follows a layered architecture.

```text
                    Client
                      │
                      ▼
              ┌─────────────────┐
              │   Middleware    │
              │ Exception/CORS/ │
              │  RateLimit/Auth │
              └────────┬────────┘
                       │
                       ▼
              ┌─────────────────┐
              │   Controller    │
              │ HTTP/API Layer  │
              └────────┬────────┘
                       │
                       ▼
              ┌─────────────────┐
              │    Service      │
              │ Business Logic  │
              └────────┬────────┘
                       │
                       ▼
              ┌─────────────────┐
              │   Repository    │
              │ Data Access     │
              └────────┬────────┘
                       │
                       ▼
              ┌─────────────────┐
              │ Specification   │
              │ Query Logic     │
              └────────┬────────┘
                       │
                       ▼
              ┌─────────────────┐
              │    EF Core      │
              │   ORM / LINQ    │
              └────────┬────────┘
                       │
                       ▼
              ┌─────────────────┐
              │   SQL Server    │
              └─────────────────┘
```

### Layer Responsibilities

| Layer              | Responsibility                                             |
| ------------------- | ------------------------------------------------------------ |
| **Middleware**      | Cross-cutting concerns: exceptions, CORS, rate limiting, auth |
| **Controller**      | Handles HTTP requests, responses and routing                 |
| **Service**         | Contains application/business logic                          |
| **Repository**      | Abstracts persistence operations                             |
| **Specification**   | Encapsulates filtering, sorting and pagination rules          |
| **EF Core**         | Translates LINQ expressions into database queries             |
| **SQL Server**      | Persists application data                                     |

---

## 📁 Project Structure

```text
TeacherStudentAPI.Api/
│
├── Controllers/
│   ├── StudentsController.cs
│   ├── TeachersController.cs
│   ├── CoursesController.cs
│   ├── EnrollmentsController.cs
│   └── AuthController.cs
│
├── Services/
│   ├── IStudentService.cs / StudentService.cs
│   ├── ITeacherService.cs / TeacherService.cs
│   ├── ICourseService.cs / CourseService.cs
│   ├── IEnrollmentService.cs / EnrollmentService.cs
│   └── IAuthService.cs / AuthService.cs
│
├── Repositories/
│   ├── Generic/
│   │   ├── IGenericRepository.cs
│   │   └── GenericRepository.cs
│   ├── IStudentRepository.cs / StudentRepository.cs
│   ├── ITeacherRepository.cs / TeacherRepository.cs
│   └── ICourseRepository.cs / CourseRepository.cs
│
├── Specifications/
│   ├── ISpecification.cs
│   ├── BaseSpecification.cs
│   ├── SpecificationEvaluator.cs
│   ├── StudentSpecification.cs
│   ├── TeacherSpecification.cs
│   ├── CourseSpecification.cs
│   └── EnrollmentSpecification.cs
│
├── DTOs/
│   ├── Student/
│   ├── Teacher/
│   ├── Course/
│   ├── Enrollment/
│   └── Auth/
│
├── Validators/
│   ├── CreateStudentDtoValidator.cs
│   ├── CreateTeacherDtoValidator.cs
│   ├── CreateCourseDtoValidator.cs
│   └── CreateEnrollmentDtoValidator.cs
│
├── Profiles/
│   ├── StudentProfile.cs
│   ├── TeacherProfile.cs
│   ├── CourseProfile.cs
│   └── EnrollmentProfile.cs
│
├── Common/
│   ├── ApiResponse.cs
│   ├── PagedResult.cs
│   ├── QueryParams.cs
│   ├── JwtSettings.cs
│   └── Middleware/
│       └── ExceptionMiddleware.cs
│
├── Entities/
│   ├── BaseEntity.cs
│   ├── Teacher.cs
│   ├── Student.cs
│   ├── Course.cs
│   ├── Enrollment.cs
│   └── User.cs
│
├── Data/
│   ├── AppDbContext.cs
│   └── Configurations/
│       ├── TeacherConfiguration.cs
│       ├── StudentConfiguration.cs
│       ├── CourseConfiguration.cs
│       ├── EnrollmentConfiguration.cs
│       └── UserConfiguration.cs
│
├── Migrations/
│
├── Program.cs
└── appsettings.json
```

---
## 📐 Architecture Diagram

![TeacherStudentAPI Architecture](## 📐 Architecture Diagram

![TeacherStudentAPI Architecture](https://www.plantuml.com/plantuml/png/ZLZ_Rjis4FvVJq5um9PYSTQkNRi6HL35FreNtPR5AVOtBPrjefIeaLHSRokmXzWJxab6IjHyqb7P9C2HxhuJl-_kH59vRIpNjYvamgLKXq9y4kKkCHz5MN7D2xRXsSUTLdMPpvHKcdsnR0w4C7kUguEBObik3I1F4vOfNO9cpv4zazoOr5ejDhM5LQRAjVWDsECXXFsUC7TS4mfpVxO-fNFGmVuizMTZJxLM1sfUgj86wvFKdIThm-39q-R-BV0SD1bsyVrYjdoQV4OqAuVXEnWbclgJ4dtP7AUnxL42soYPkuSdLbXtTmSysuDcQrldK5gMtgpOtt_-nMPAWrENxOM5pDOQagGZCN6OYHlqyVBPCcqfXJo6XvYP6qmhAK5xTpY-Pc_0fbAUFUgRhe-h_4pas3hJm2sSjN_2G-TMOSY7AlSGaP-7opXi3X8QM6lyZCW6vOWiSivKhGt4VOlIcueWbFhJskv7Cd0BEs4iwBFkOa3tlTg9ygpv3HxF-JFA_GyYpoKSk0PVWhahmkDU2HQVCgYiKEK9YBoJTx_SDVmcZ1lsxc3zDVBVSWllHI7i81dQt2WficEFoXhqlSYWROLq-Ipm4AMBtl8Cs2hKf0LY7jI1mq9bQ1XsqB2sPZGAsMdGgPWq4FkYmJvxD0nRlNcO1_RgZukBI0gGS8IZch7I3aP5OcaO6LU5jGGSClJAVWkLCi8gVUmg_v9KVh9w0oLeaPt0h-wkcgQZ7joVes74CT9hqSTINxpZei7K5-sxQ2nnDJwQWZRZSOrO6KR7HM4f61rNWRaZS5HHZFHq6gSn1gOini6KHM_ogI0JMv5nFzVvHanTAtuNMurwI5fNwiQb8ruwDSGH0uQBUovhxbHq_HptulXhFXY-2oMEjgk86TU7qXp1ZwSbZX_DKnm-cZXSsnlGng-EPRkuVElFNcNJgffl_18BdonUNpknXbso-MODzbKmN25C47Z210F2154dI7kF44Z72NMoOUG7WmVpTrTaB-AJjIYjiCUUd5LEDaLvQiEEnrzYh6dtElavynV17T_pq9U4D7wqrp6vO8uEuqNsiGKNyfpTEET1wVmjDtlalLKIq3ESDhxXnh_aFxzdVWa2tRuplyhsBl4ud3JSkL4VaabydM3gGj9ZRgypS0bZiycJ2PjEhzYauELn4XxjYcyRl_7OZiiGEnWhX8w3y1ipl_l9i2_PkgugfQr_QQwNpnVBs7GujmePXrjisYizOs3Lio5Eo1xsGRTWAbKE8oPf9JfFDwiX4qRUE7svSzJITaXael9kjDeA2OHoiFki1Jne8TNEfUh5yiLYcIHViQaxMC55oRPI7PhRX7xI-7AGBTqbgmsO9EICe8DzW6wP4N1h7c1FIIRuuA9iV066O6yRm9A-bXP7blK-wHwsDVqd52MYXxtdKlZvpB1xmP5G74YtJ5Za_qCcL9CFm8j9WCQHqQNKHMng8VEncFWw_oybFBZ7upakD6IcbJ7JhBPMbBlHfhouk8fz-xc13ffN5UHiSnoB2z-13bjfPI6p3wBHDwABi7iNOkL34UZxqGNib1DNjlXEecddBQzFWsnIPVQYCW-fHHE6Lwd1rheqOs0qPvp0x4mAOncKUQM4YtaqV1DyP7zUSS45hzfEHUqTiAs5GiTOXJd88TslwuPIMM0RPQqgcDgYvIPXRAssbkNDodvvMkpPDxtLdjTMJGjUUhL-u5vpNwpvFSpslDo1ISsnp9WlXHOv953cp0zEAFI_SBlrsx0zD_imnFLC7oi_kF_VGYQvACmb-v4NiFAINU-3FWyR0B_Iey5UkwkwaFy0))

<details>
<summary>View PlantUML source</summary>

```plantuml
@startuml TeacherStudentAPI_Architecture
' ... full diagram source ...
@enduml
```

</details>
# ✨ Key Features

## Domain Model

The API models a simple academic relationship:

* A **Teacher** teaches many **Courses**
* A **Student** enrolls in many **Courses** through an **Enrollment**
* An **Enrollment** is the join entity connecting Students and Courses, carrying its own `EnrolledAt` timestamp

## CRUD Operations

The API provides full CRUD for the core entities:

* Create / Retrieve / Update / Delete Teachers
* Create / Retrieve / Update / Delete Students
* Create / Retrieve / Update / Delete Courses
* Create / Retrieve / Delete Enrollments (no update — enrolling is create/delete, not edit)

---

## DTO-Based API Contracts

The API uses separate DTOs instead of exposing database entities directly.

### Request DTOs

* `CreateStudentDto`, `UpdateStudentDto`
* `CreateTeacherDto`, `UpdateTeacherDto`
* `CreateCourseDto`, `UpdateCourseDto`
* `CreateEnrollmentDto`

### Response DTOs

* `StudentDto`, `TeacherDto`, `CourseDto`, `EnrollmentDto`

Some response DTOs flatten related data — for example, `CourseDto.TeacherName` is composed from `Teacher.FirstName` + `Teacher.LastName` via an AutoMapper `ForMember` mapping, rather than exposing the nested Teacher object.

```text
Database Entity
      │
      │ AutoMapper
      ▼
     DTO
      │
      ▼
   API Client
```

### Why?

* Prevents accidental exposure of entity properties
* Keeps API contracts independent from database models
* Allows request and response models to evolve independently

---

# 🧩 Design Patterns & Practices

## Dependency Injection

Dependencies are injected through constructors and registered through ASP.NET Core's built-in dependency injection container.

Example dependency flow:

```text
Controller
    ↓
IStudentService
    ↓
IStudentRepository
    ↓
AppDbContext
```

## Repository Pattern

The repository layer separates persistence logic from the service layer. Entity-specific repositories (Student, Teacher, Course) extend the generic repository and add specialized queries such as `GetByEmailAsync` and `GetWithEnrollmentsAsync`.

```text
StudentService
      ↓
IStudentRepository
      ↓
StudentRepository
      ↓
AppDbContext
```

## Generic Repository

Common CRUD operations are implemented once using generics and registered as an open generic in the DI container:

```csharp
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
```

```text
IGenericRepository<T>
        ↓
GenericRepository<T>
```

This provides reusable operations such as Get by ID, Get all, Add, Update, Delete, plus spec-aware querying (`GetAllWithSpecAsync`, `CountAsync`).

## Specification Pattern

The Specification Pattern keeps query construction outside the repository, so filtering, sorting, includes, and pagination for each entity are expressed as reusable objects rather than one-off LINQ scattered across repository methods.

```text
StudentSpecification
        ↓
SpecificationEvaluator
        ↓
IQueryable
        ↓
EF Core
        ↓
SQL Server
```

## Base Entity + Soft Delete

All entities inherit from `BaseEntity`, which centralizes `Id`, `CreatedAt`, `UpdatedAt`, `IsDeleted`, and `DeletedAt`. A `SaveChangesAsync` override on `AppDbContext` automatically:

* Sets `CreatedAt` on insert
* Sets `UpdatedAt` on modify
* Converts any `Remove()` call into a soft delete (`IsDeleted = true`, `DeletedAt = now`)

Global query filters (`HasQueryFilter`) ensure soft-deleted rows are excluded from every query automatically, with no need to repeat `.Where(x => !x.IsDeleted)` throughout the codebase.

---

# 🔎 Searching, Filtering & Pagination

Resources can be queried using parameters such as:

```text
search
pageNumber
pageSize
```

Course listings additionally support filtering by `teacherId`, and Student listings support `minAge` / `maxAge`.

Example:

```http
GET /api/students?pageNumber=1&pageSize=10&search=john&minAge=10&maxAge=20
```

Pagination is implemented using `Skip()` / `Take()` via the Specification pattern, and page size is capped server-side to prevent unbounded result sets.

---

# ✅ Request Validation

The API uses **FluentValidation** to validate incoming DTOs, wired in via `AddFluentValidationAutoValidation()` so invalid requests are rejected with `400 Bad Request` before reaching the controller action.

Example validation rules for `CreateStudentDto`:

| Field       | Validation                  |
| ------------ | ----------------------------- |
| `FirstName`  | Required, max length          |
| `LastName`   | Required, max length          |
| `Email`      | Required, valid email format   |
| `Age`        | Between 5 and 100              |

Business-rule validation that requires a database lookup (duplicate email, invalid foreign key, duplicate enrollment) is handled in the **Service layer**, not FluentValidation, since validators are synchronous and have no database access.

---

# 🔄 AutoMapper

AutoMapper centralizes mapping between entities and DTOs, including flattening relational data:

```text
Course
   ↕
CourseDto  (TeacherName flattened from Course.Teacher)

CreateCourseDto
   ↓
Course

UpdateCourseDto
   ↓
Course
```

Mapping configuration lives in `Profiles/`, keeping mapping logic out of controllers and services.

---

# 📦 Standardized API Responses

The API uses a generic response wrapper:

```text
ApiResponse<T>
```

```json
{
  "success": true,
  "message": "Student created successfully",
  "data": { "id": 1, "firstName": "John", "lastName": "Doe" },
  "errors": null
}
```

The generic design allows the same response structure to be reused for every resource, success or failure.

---

# 🔐 Authentication & Authorization

The API uses **JWT Bearer authentication** with **role-based authorization**.

### Roles

* `Teacher` — can create/update/delete Teachers and Courses
* `Student` — can create Enrollments

### Auth Flow

```text
POST /api/auth/register  → creates a User (password hashed via BCrypt), returns a JWT
POST /api/auth/login     → verifies credentials, returns a JWT
```

Tokens carry `NameIdentifier`, `Email`, and `Role` claims. Protected endpoints are annotated with `[Authorize]` or `[Authorize(Roles = "Teacher")]` / `[Authorize(Roles = "Student")]` as appropriate; read (`GET`) endpoints remain publicly accessible.

```json
{
  "email": "teacher1@test.com",
  "password": "Test123!",
  "role": "Teacher"
}
```

---

# 🛡️ Cross-Cutting Concerns

## Global Exception Middleware

A custom `ExceptionMiddleware` wraps the entire request pipeline and converts exceptions into consistent `ApiResponse<T>` JSON, without leaking internal details to the client:

| Exception Type                    | Status Code           |
| ----------------------------------- | ------------------------ |
| `UnauthorizedAccessException`       | `401 Unauthorized`        |
| `InvalidOperationException`         | `409 Conflict`            |
| Any other unhandled exception       | `500 Internal Server Error` (generic message; full details logged server-side only) |

## CORS

A named CORS policy restricts cross-origin browser access to explicitly allowed frontend origins, applied before authorization in the middleware pipeline.

## Rate Limiting

A fixed-window rate limiter (100 requests/minute, partitioned per client IP) protects the API from abuse, returning `429 Too Many Requests` with a standardized `ApiResponse<T>` body when exceeded.

---

# 📝 Logging

The application uses **Serilog** for structured application logging, writing to both console and rolling daily log files.

Logging provides visibility into:

* Request/response summaries (via `UseSerilogRequestLogging`)
* Business rule violations (warnings)
* Unhandled exceptions (errors, with full stack traces)
* Key service operations (creation, updates, deletions)

Log calls use structured templates (`_logger.LogInformation("Created student with Id {StudentId}", id)`) rather than string interpolation, keeping log data queryable.

---

# 🗄️ Database

The application uses **SQL Server** with **Entity Framework Core**.

### Database capabilities demonstrated

* `DbContext` / `DbSet`
* Fluent API configuration via `IEntityTypeConfiguration<T>`
* EF Core migrations
* LINQ queries via `IQueryable`
* Async database operations
* Global query filters for soft delete
* Unique indexes (email uniqueness, duplicate-enrollment prevention)
* Restricted cascade delete behavior

### Data Access Flow

```text
LINQ
  ↓
IQueryable
  ↓
EF Core
  ↓
SQL
  ↓
SQL Server
```

---

# 🌐 API Endpoints

## Students

| Method   | Endpoint               | Auth              | Purpose             |
| -------- | ------------------------ | ------------------- | ---------------------- |
| `GET`    | `/api/students`          | Public               | Get students (paginated) |
| `GET`    | `/api/students/{id}`     | Public               | Get student by ID       |
| `POST`   | `/api/students`          | Public               | Create student            |
| `PUT`    | `/api/students/{id}`     | Public               | Update student            |
| `DELETE` | `/api/students/{id}`     | Public               | Delete student (soft)     |

## Teachers

| Method   | Endpoint               | Auth              | Purpose             |
| -------- | ------------------------ | ------------------- | ---------------------- |
| `GET`    | `/api/teachers`          | Public               | Get teachers (paginated) |
| `GET`    | `/api/teachers/{id}`     | Public               | Get teacher by ID       |
| `POST`   | `/api/teachers`          | Teacher role          | Create teacher            |
| `PUT`    | `/api/teachers/{id}`     | Teacher role          | Update teacher            |
| `DELETE` | `/api/teachers/{id}`     | Teacher role          | Delete teacher (soft)     |

## Courses

| Method   | Endpoint               | Auth              | Purpose             |
| -------- | ------------------------ | ------------------- | ---------------------- |
| `GET`    | `/api/courses`           | Public               | Get courses (paginated, filterable by teacherId) |
| `GET`    | `/api/courses/{id}`      | Public               | Get course by ID        |
| `POST`   | `/api/courses`           | Teacher role          | Create course              |
| `PUT`    | `/api/courses/{id}`      | Teacher role          | Update course              |
| `DELETE` | `/api/courses/{id}`      | Teacher role          | Delete course (soft)       |

## Enrollments

| Method   | Endpoint                | Auth              | Purpose             |
| -------- | -------------------------- | ------------------- | ---------------------- |
| `GET`    | `/api/enrollments`          | Any authenticated user | Get enrollments (paginated) |
| `POST`   | `/api/enrollments`          | Student role          | Enroll a student in a course |
| `DELETE` | `/api/enrollments/{id}`     | Any authenticated user | Delete enrollment (soft) |

## Auth

| Method   | Endpoint              | Purpose        |
| -------- | ------------------------ | ------------------ |
| `POST`   | `/api/auth/register`      | Register a new user  |
| `POST`   | `/api/auth/login`         | Log in, receive JWT   |

---

# 📥 Example Request

### Register + Login

```http
POST /api/auth/register
Content-Type: application/json
```

```json
{
  "email": "teacher1@test.com",
  "password": "Test123!",
  "role": "Teacher"
}
```

### Create Course (requires Teacher JWT)

```http
POST /api/courses
Authorization: Bearer <token>
Content-Type: application/json
```

```json
{
  "title": "Introduction to Algorithms",
  "teacherId": 1
}
```

### Example Response

```json
{
  "success": true,
  "message": "Course created successfully",
  "data": {
    "id": 1,
    "title": "Introduction to Algorithms",
    "teacherId": 1,
    "teacherName": "Jane Smith"
  },
  "errors": null
}
```

---

# 🔍 Example Query

Search and paginate students by age range:

```http
GET /api/students?pageNumber=1&pageSize=10&search=john&minAge=15&maxAge=25
```

The query is handled through the Specification Pattern rather than putting filtering and pagination logic directly inside the controller or repository.

---

# 🧠 Design Decisions

<details>
<summary><strong>Why use DTOs?</strong></summary>

DTOs prevent database entities from becoming the API contract, allowing the persistence model and external API model to evolve independently.

</details>

<details>
<summary><strong>Why use a Service Layer?</strong></summary>

The service layer keeps business/application logic — including cross-entity validation like "does this TeacherId exist" or "is this student already enrolled" — outside controllers, which remain focused on HTTP concerns.

</details>

<details>
<summary><strong>Why use Repository Pattern?</strong></summary>

Repositories isolate persistence concerns from application logic and provide an abstraction over data access, making the data layer swappable and easier to test.

</details>

<details>
<summary><strong>Why use a Generic Repository?</strong></summary>

Common CRUD operations do not need to be rewritten for every entity. Generic repository functionality provides reusable persistence operations while entity-specific repositories handle specialized behavior (e.g. `GetByEmailAsync`).

</details>

<details>
<summary><strong>Why use Specification Pattern?</strong></summary>

Filtering, searching, sorting and pagination can make repository methods increasingly complex. Specifications move query definition into dedicated, composable objects and keep repositories focused on data access.

</details>

<details>
<summary><strong>Why use FluentValidation?</strong></summary>

Validation rules are kept separate from controllers and DTOs, making validation explicit, testable, and easy to maintain — while business rules requiring database access stay in the service layer where they belong.

</details>

<details>
<summary><strong>Why a BaseEntity for audit fields?</strong></summary>

Rather than repeating `CreatedAt`, `UpdatedAt`, `IsDeleted`, `DeletedAt` on every entity, a shared base class centralizes these fields, and a `SaveChangesAsync` override automatically maintains them — including transparently converting hard deletes into soft deletes.

</details>

<details>
<summary><strong>Why separate User from Teacher/Student?</strong></summary>

`User` represents the authentication identity (email, password hash, role), while `Teacher`/`Student` represent domain profiles. Keeping these separate mirrors how many real systems decouple login credentials from business/domain data.

</details>

<details>
<summary><strong>Why global exception middleware instead of try/catch in every controller?</strong></summary>

Centralizing exception handling in one middleware component avoids repeating try/catch logic across every controller action, guarantees a consistent error response shape, and ensures internal exception details are never accidentally leaked to API clients.

</details>

---

# 🚀 Running Locally

## Prerequisites

Install:

* [.NET SDK 8.0](https://dotnet.microsoft.com/)
* SQL Server / SQL Server LocalDB
* Git

## Clone the Repository

```bash
git clone <repository-url>
cd TeacherStudentAPI/TeacherStudentAPI.Api
```

## Restore Dependencies

```bash
dotnet restore
```

## Configure Database

Update the SQL Server connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TeacherStudentDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Configure JWT settings:

```json
"JwtSettings": {
  "Secret": "YourSecretKeyHereAtLeast32CharsLong!",
  "Issuer": "TeacherStudentAPI",
  "Audience": "TeacherStudentAPIUsers",
  "ExpiryMinutes": 60
}
```

> Do not commit production secrets or credentials to source control.

## Apply Migrations

```bash
dotnet ef database update
```

## Run the API

```bash
dotnet run
```

## API Documentation

Once the application is running, open `/swagger` to explore and test endpoints. Use the **Authorize** button to attach a JWT obtained from `/api/auth/login`.

---

# 🗺️ Planned Improvements

| Feature                        | Purpose                                 |
| --------------------------------- | ------------------------------------------ |
| **Unit Tests (xUnit + Moq)**       | Test service-layer business logic in isolation |
| **Integration Tests**              | Test full HTTP request lifecycle via `WebApplicationFactory` |
| **API Versioning**                 | Support `/api/v1/...` for backward-compatible evolution |
| **Swagger XML Docs**               | Richer endpoint documentation in Swagger UI |
| **Refresh Tokens**                 | Maintain secure long-lived sessions |
| **Docker / Docker Compose**        | Containerize the API and SQL Server together |

---

# 📚 Engineering Concepts Demonstrated

### Architecture

* Layered Architecture
* Separation of Concerns
* Dependency Injection

### Design Patterns

* Repository Pattern
* Generic Repository
* Specification Pattern

### API Development

* RESTful APIs
* DTOs
* Standardized Responses
* Pagination, Searching, Filtering
* JWT Authentication & Role-Based Authorization

### Data Access

* Entity Framework Core
* LINQ / `IQueryable`
* SQL Server
* EF Core Migrations
* Soft Delete & Audit Fields

### Cross-Cutting Concerns

* Global Exception Handling
* CORS
* Rate Limiting
* Validation
* Object Mapping
* Structured Logging

---

# 🎯 What This Project Demonstrates

The purpose of this project is not simply to demonstrate CRUD operations. It demonstrates how a basic ASP.NET Core API can be progressively structured into a maintainable, secured backend application:

```
Basic CRUD API
      ↓
Layered Architecture
      ↓
Service + Repository
      ↓
Generic Repository
      ↓
DTOs +  AutoMapper
      ↓
Validation
      ↓
Standardized Responses
      ↓
Pagination + Search + Filtering
      ↓
Specification Pattern
      ↓
Global Exception Handling + CORS + Rate Limiting
      ↓
JWT Authentication + Role-Based Authorization
      ↓
Logging
```

The emphasis is on **separation of responsibilities, maintainability, reusable abstractions, and practical backend engineering decisions**.
