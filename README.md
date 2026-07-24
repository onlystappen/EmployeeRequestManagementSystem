# 🏢 Employee Request Management System (ERMS)

[![.NET Core](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat&logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

**ERMS (Employee Request Management System)** is a full-stack, enterprise-grade web application built with **ASP.NET Core Web API** and **ASP.NET Core MVC**. It digitizes and streamlines organizational workflows by enabling employees to submit requests (e.g., leave, equipment, support) and managers/admins to review, approve, or reject them in real time.

---

## ✨ Key Features

### 👤 Role-Based Access Control (RBAC)
- **Employee:** Submit requests, track real-time request statuses, and leave comments on existing requests.
- **Manager:** Review pending requests submitted by direct reports via a dedicated **Approval Inbox**, approve or reject requests with notes.
- **Admin:** Full control over system configurations including department management, request type definitions, and user roles.

### 📋 Request & Approval Management
- Multi-status lifecycle (`Pending`, `Approved`, `Rejected`, `Cancelled`).
- Dynamic request types and priority indicators (`Low`, `Normal`, `Urgent`).
- Real-time inbox for line managers filtering only pending direct-report requests.

### 🔐 Authentication & Security
- Secure user authentication using **JWT (JSON Web Tokens)** for API communication and **Cookie-based Authentication** for the MVC frontend.
- Password hashing and claims-based authorization rules.

### 🔍 Search & Filtering
- Server-side pagination and real-time filtering by status, request type, or title keyword.

---

## 🛠️ Architecture & Tech Stack

The system follows **Clean Architecture** principles to ensure loose coupling, high testability, and separation of concerns.

- **Backend Framework:** ASP.NET Core 8.0 Web API
- **Frontend Framework:** ASP.NET Core MVC with Bootstrap 5
- **Persistence & ORM:** Entity Framework Core, MS SQL Server
- **Client Communication:** Typed `HttpClient` (`IErmsApiClient`) bridging Web API and MVC controllers
- **Design Patterns:** Repository Pattern, Dependency Injection (DI), DTO Pattern

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [MS SQL Server](https://www.microsoft.com/en-us/sql-server/) or LocalDB
- Visual Studio 2022 or VS Code

### Installation & Setup

1. **Clone the Repository**
   ```bash
   git clone https.://[github.com/onlystappen/EmployeeRequestManagementSystem.git](https://github.com/onlystappen/EmployeeRequestManagementSystem.git)
   cd EmployeeRequestManagementSystem



1. Configure Database Connection
Update the connection string in ERMS.Api/appsettings.json:
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ErmsDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

2. Apply Database Migrations
Open Package Manager Console or terminal and run:

dotnet ef database update --project ERMS.Infrastructure --startup-project ERMS.Api

3. Run the Application
Start both the API and Web projects (or set startup projects to multiple):

# Run API
dotnet run --project ERMS.Api

# Run MVC Web UI
dotnet run --project ERMS.Web
