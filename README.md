 # 🏋️ Gym Management API

A backend RESTful API for managing gym operations, built with **ASP.NET Core Web API** and designed using **Clean Architecture** principles.

The project manages gym members, subscriptions, attendance, trainers, authentication, authorization, and role-based access control.

---

## 🚀 Features

### 👤 Members Management

* Create, update, delete, and retrieve members.
* Member information management.
* Assign members to trainers.
* Prevent duplicate member names.

### 💳 Subscriptions Management

* Create and manage member subscriptions.
* Track subscription start and end dates.
* Manage subscription status.
* Store subscription prices.
* Validate that a member has an active subscription before checking in.

### 🕐 Attendance Management

* Check-in members.
* Check-out members.
* Prevent duplicate check-ins.
* Prevent invalid check-outs.
* Validate member existence.
* Validate subscription existence.
* Validate that the subscription is active.
* Store check-in and check-out timestamps.

### 🏋️ Trainers Management

* Create, update, delete, and retrieve trainers.
* Store trainer information.
* Store trainer specialization.
* Store trainer salary.
* One-to-Many relationship between trainers and members.

### 🔐 Authentication & Authorization

* User registration.
* User login.
* Password hashing using ASP.NET Core Identity.
* JWT Authentication.
* Role-Based Authorization.
* User roles stored using ASP.NET Core Identity.
* Roles included inside JWT Claims.

---

## 🏗️ Architecture

The project follows **Clean Architecture** to separate responsibilities and reduce coupling between application layers.

```text
                    ┌─────────────────────┐
                    │     API Layer       │
                    │ Controllers/Swagger │
                    └──────────┬──────────┘
                               │
                               ▼
                    ┌─────────────────────┐
                    │     Core Layer      │
                    │ Commands / Queries  │
                    │ Handlers / DTOs     │
                    └──────────┬──────────┘
                               │
                               ▼
                    ┌─────────────────────┐
                    │   Services Layer    │
                    │ Business Logic      │
                    └──────────┬──────────┘
                               │
                               ▼
                    ┌─────────────────────┐
                    │ Infrastructure      │
                    │ Repositories / EF   │
                    └──────────┬──────────┘
                               │
                               ▼
                    ┌─────────────────────┐
                    │    SQL Server       │
                    └─────────────────────┘
```

### Project Structure

```text
GymManagement
│
├── GymManagement.API
│   ├── Controllers
│   ├── Router
│   └── Program.cs
│
├── GymManagement.Core
│   ├── Features
│   │   ├── Members
│   │   ├── Subscriptions
│   │   ├── Attendances
│   │   ├── Trainers
│   │   └── Authentication
│   ├── Commands
│   ├── Queries
│   ├── Handlers
│   └── DTOs
│
├── GymManagement.Data
│   └── Models
│
├── GymManagement.Services
│   └── Services
│
├── GymManagement.Infrastructure
│   ├── Repositories
│   ├── AppDbContext
│   └── Dependency Injection
│
└── GymManagement.sln
```

---

## 🛠️ Technologies & Tools

### Backend

* **C#**
* **ASP.NET Core Web API**
* **.NET 8**
* **Entity Framework Core**
* **SQL Server**
* **LINQ**
* **MediatR**
* **AutoMapper**

### Authentication

* **ASP.NET Core Identity**
* **JWT Bearer Authentication**
* **Role-Based Authorization**

### Architecture & Design Patterns

* Clean Architecture
* Repository Pattern
* Generic Repository
* Dependency Injection
* CQRS
* Mediator Pattern
* DTO Pattern

### Development Tools

* Visual Studio
* SQL Server
* Swagger / OpenAPI
* Git
* GitHub

---

## 🔐 Authentication Flow

### Register

The user registers using:

```json
{
  "email": "user@gmail.com",
  "password": "Password@123",
  "role": "User"
}
```

The application:

```text
Register
   ↓
Create ApplicationUser
   ↓
Hash Password
   ↓
Create / Validate Role
   ↓
Assign Role to User
   ↓
Store User in Identity
```

---

### Login

The user sends:

```json
{
  "email": "user@gmail.com",
  "password": "Password@123"
}
```

The application:

```text
Login
   ↓
Find User
   ↓
Validate Password
   ↓
Get User Roles
   ↓
Generate JWT
   ↓
Return Access Token
```

The user's role is stored inside the JWT Claims.

Example:

```text
NameIdentifier
Email
Role
```

This allows endpoints to use:

```csharp
[Authorize]
```

or:

```csharp
[Authorize(Roles = "Admin")]
```

---

## 🕐 Attendance Business Rules

The attendance system contains several business validations.

### Check-In

A member can check in only if:

```text
Member Exists
      ↓
Subscription Exists
      ↓
Subscription Is Active
      ↓
Member Is Not Already Checked In
      ↓
Create Attendance
      ↓
Store Check-In Time
```

### Check-Out

A member can check out only if:

```text
Member Exists
      ↓
Subscription Exists
      ↓
Subscription Is Active
      ↓
Active Attendance Exists
      ↓
Update Check-Out Time
```

This prevents invalid attendance records and duplicate check-ins/check-outs.

---

## 🗄️ Database Relationships

### Trainer → Members

A trainer can have multiple members.

```text
Trainer
   │
   ├── Member
   ├── Member
   └── Member
```

Relationship:

```text
One Trainer
     ↓
Many Members
```

### Member → Subscriptions

A member can have subscriptions associated with their membership history.

### Member → Attendance

A member can have multiple attendance records.

```text
Member
   │
   ├── Attendance
   ├── Attendance
   └── Attendance
```

---

## 📦 Database

The project uses:

* SQL Server
* Entity Framework Core
* EF Core Migrations
* ASP.NET Core Identity

Identity manages tables such as:

```text
AspNetUsers
AspNetRoles
AspNetUserRoles
```

Application tables include:

```text
Members
Subscriptions
Attendances
Trainers
```

---

## ⚙️ Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/youssef-sameh4/Gym-Management.git
```

### 2. Open the Project

Open:

```text
GymManagement.sln
```

using Visual Studio.

### 3. Configure the Database

Update the connection string in:

```text
appsettings.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=GymDb;TrustServerCertificate=True;Trusted_Connection=True;"
  }
}
```

### 4. Configure JWT

Add your JWT configuration:

```json
{
  "Jwt": {
    "Key": "YOUR_SECRET_KEY",
    "Issuer": "GymManagementAPI",
    "Audience": "GymManagementClient",
    "DurationInMinutes": 60
  }
}
```

> **Important:** Never commit real JWT secrets, passwords, or production connection strings to GitHub.

For production environments, use environment variables, User Secrets, or another secure secret-management solution.

### 5. Apply Migrations

Using Package Manager Console:

```powershell
Update-Database
```

Or using the .NET CLI:

```bash
dotnet ef database update
```

### 6. Run the API

Run the project from Visual Studio or:

```bash
dotnet run
```

### 7. Open Swagger

Swagger will be available at:

```text
https://localhost:<port>/swagger
```

Swagger provides an interactive interface for testing all API endpoints.

---

## 📌 Example API Operations

### Members

```http
POST   /Api/v1/MemberCreate
GET    /Api/v1/MemberList
GET    /Api/v1/Member/{id}
PUT    /Api/v1/MemberUpdate
DELETE /Api/v1/Member/{id}
```

### Attendance

```http
POST /Api/v1/AttendanceCheckIn
POST /Api/v1/AttendanceCheckOut
```

### Authentication

```http
POST /Api/v1/AuthRegister
POST /Api/v1/AuthLogin
```

---

## 🧠 What I Learned From This Project

This project helped me practice and apply several backend development concepts:

* Building RESTful APIs with ASP.NET Core.
* Designing a project using Clean Architecture.
* Implementing Repository and Generic Repository Patterns.
* Applying Dependency Injection.
* Using CQRS with MediatR.
* Working with Entity Framework Core.
* Managing database relationships and migrations.
* Implementing ASP.NET Core Identity.
* Implementing JWT Authentication.
* Implementing Role-Based Authorization.
* Designing business rules and validations.
* Working with SQL Server.
* Testing APIs using Swagger.
* Using Git and GitHub for version control.

---

## 🔮 Future Improvements

Possible future improvements include:

* Refresh Token support.
* Pagination and filtering.
* Advanced member search.
* Payment management.
* Gym expenses management.
* Trainer schedules.
* Notifications.
* Dashboard and statistics.
* Unit and Integration Testing.
* Global Exception Handling.
* Logging and monitoring.
* Docker support.

---

## 👨‍💻 Author

**Youssef Sameh**

Backend Developer | ASP.NET Core

GitHub:

https://github.com/youssef-sameh4

---

## ⭐ Support

If you find this project useful or interesting, feel free to ⭐ the repository.
