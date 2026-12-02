# AttendX

Employee Attendance and Leave Management System

## Overview

AttendX is an administrative employee management system
developed using ASP.NET Core MVC and SQLite.

The system simplifies employee registration, attendance
recording, working-hour calculations, leave management,
notifications and report generation.

## Features

- Administrative dashboard
- Employee registration and management
- Department assignment
- Attendance check-in and check-out
- Automatic working-hour calculation
- Attendance history
- Leave application management
- Leave approval and rejection
- Leave balance management
- Event-driven notifications
- Date-wise and department-wise reports
- CSV export
- Printable reports
- Responsive user interface

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 8 | Application framework |
| ASP.NET Core MVC | Web architecture |
| Entity Framework Core | Database ORM |
| SQLite | Database |
| Razor | View engine |
| HTML5 and CSS3 | User interface |
| Bootstrap | Responsive design |
| JavaScript | Client-side functionality |
| LINQ | Data processing |

## Programming Concepts

- Classes and objects
- Interfaces
- Delegates
- Events
- Collections
- Encapsulation
- Abstraction
- Dependency injection
- Asynchronous programming
- Exception handling

## System Architecture

Browser
    |
MVC Controllers
    |
Service Interfaces
    |
Business Logic Services
    |
Entity Framework Core
    |
SQLite Database

## Project Structure

    AttendX/
    ├── Controllers/
    ├── Data/
    ├── Enums/
    ├── Events/
    ├── Interfaces/
    ├── Migrations/
    ├── Models/
    ├── Services/
    ├── Utilities/
    ├── ViewModels/
    ├── Views/
    ├── wwwroot/
    ├── documentation/
    ├── screenshots/
    ├── Program.cs
    └── README.md

## Database Tables

- Employees
- Departments
- Attendances
- LeaveRequests

## Installation

Requirements:

- .NET 8 SDK
- Entity Framework Core CLI
- Git

Restore dependencies:

    dotnet restore

Install EF Core CLI if required:

    dotnet tool install --global dotnet-ef --version 8.0.31

Initialize the database:

    dotnet ef database update

Build the application:

    dotnet build

Run the application:

    dotnet run --urls http://localhost:5000

Open:

    http://localhost:5000

## Academic Project

Project: Employee Attendance and Leave Management System
for Recording Attendance

Programme: B.Tech Computer Science and Engineering

Difficulty Level: Intermediate

## Limitations

- Designed for local administrative use.
- Authentication is outside the current project scope.
- Notifications are stored in memory.
- Reports are exported in CSV format.

## Developer

Suraj Gurung

GitHub: https://github.com/yoshinoGrg


---

## Application Screenshots

### 1. Management Dashboard
![Dashboard](screenshots/dashboard.png)

### 2. Employee Management
![Employee Management](screenshots/employees.png)

### 3. Employee Registration
![Employee Registration](screenshots/employee-registration.png)

### 4. Attendance Management
![Attendance Management](screenshots/attendance.png)

### 5. Attendance History
![Attendance History](screenshots/attendance-history.png)

### 6. Leave Management
![Leave Management](screenshots/leave-management.png)

### 7. Notification Center
![Notifications](screenshots/notifications.png)

### 8. Reports and Analytics
![Reports](screenshots/reports.png)

