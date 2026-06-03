# SecureFileTransfer

Enterprise-grade Managed File Transfer platform built with ASP.NET Core MVC, Entity Framework Core, SQL Server, and Cloudinary.

SecureFileTransfer enables organizations to upload, manage, share, and control access to files through a centralized web application with role-based authorization, cloud storage integration, and secure download workflows.

---

## Project Overview

Organizations often rely on email attachments, shared drives, and third-party storage platforms to exchange files. These approaches create challenges related to security, access control, auditing, and file management.

SecureFileTransfer solves these problems by providing a centralized file management platform where users can securely upload, share, and access files while administrators maintain visibility and control over the system.

---

## Key Features

### Authentication & Authorization

* ASP.NET Core Identity Authentication
* User Registration & Login
* Role-Based Access Control (RBAC)
* Admin & User Roles
* Secure Logout with Anti-Forgery Protection

### File Management

* Upload Files to Cloudinary
* Download Files Securely
* Delete Files
* Share Files with Other Users
* Access Level Management

### Access Control

* Public Files
* Private Files
* Shared Files
* User-Specific Permissions

### Administration

* Admin Dashboard
* User Management
* File Monitoring
* System Overview

### Security

* Password Policy Enforcement
* Account Lockout Protection
* CSRF Protection
* File Extension Validation
* Secure Download Proxy

---

## Business Workflow

### User Workflow

1. Register Account
2. Login
3. Upload File
4. Select Access Type
5. Share File (Optional)
6. Download or Manage Files

### Admin Workflow

1. Login as Admin
2. View Dashboard
3. Manage Users
4. Monitor Uploaded Files
5. Review Shared Resources
6. Maintain System Access

---

## Architecture

The project follows a Clean Architecture inspired structure.

### Domain Layer

Contains core business entities and enums.

```text
Domain
│
├── Entities
│   ├── ApplicationUser
│   ├── FileRecord
│   └── FileAccessRecord
│
└── Enums
    └── AccessType
```

### Application Layer

Contains business contracts and application services.

```text
Application
│
├── Interfaces
│   ├── IFileTransferService
│   ├── ICloudinaryService
│   └── IFileDownloadClient
│
└── Services
    └── FileTransferService
```

### Infrastructure Layer

Contains external integrations and data access.

```text
Infrastructure
│
├── Data
│   └── ApplicationDbContext
│
└── Services
    ├── CloudinaryService
    ├── FileDownloadClient
    └── CloudinarySettings
```

### Presentation Layer

Handles MVC controllers, Razor views, and user interaction.

```text
Controllers
Views
ViewModels
wwwroot
```

---

## Technology Stack

| Category             | Technology                  |
| -------------------- | --------------------------- |
| Framework            | ASP.NET Core MVC (.NET 8)   |
| Language             | C#                          |
| Database             | SQL Server                  |
| ORM                  | Entity Framework Core       |
| Authentication       | ASP.NET Core Identity       |
| Cloud Storage        | Cloudinary                  |
| Frontend             | Bootstrap 5                 |
| UI                   | Razor Views                 |
| Architecture         | Clean Architecture Inspired |
| Dependency Injection | Built-In .NET DI            |

---

## Project Structure

```text
SecureFileTransfer
│
├── Application
├── Controllers
├── Domain
├── Infrastructure
├── Migrations
├── Properties
├── ViewModels
├── Views
├── wwwroot
│
├── Program.cs
├── appsettings.json
└── README.md
```

---

## Screenshots

### Home Page

![Home Page](photo/UserHomePage.png)

### Register Page

![Register Page](photo/UserRegister.png)

### Login Page

![Login Page](photo/UserLogin.png)

### Upload File

![Upload File](photo/UserUploadFile.png)

### File Management

![File Management](photo/UserFileList.png)

### Share File

![Share File](photo/FileShare.png)

### Admin Dashboard

![Admin Dashboard](photo/Admindashborad.png)

### User Management

![User Management](photo/AdminUserList.png)

### File Monitoring

![File Monitoring](photo/AdminFileMonitoring.png)

### System Overview

![File Monitoring](photo/AdminFileShare.png)


---

## Database Design

### ApplicationUser

Stores user information and authentication data.

### FileRecord

Stores uploaded file metadata.

### FileAccessRecord

Maintains file sharing and access permissions.

### AccessType

Defines visibility:

* Public
* Private
* Shared

---

## Installation

### Navigate to Project

```bash
cd SecureFileTransfer
```

### Restore Packages

```bash
dotnet restore
```

### Apply Migrations

```bash
dotnet ef database update
```

### Run Application

```bash
dotnet run
```

---

## Configuration

### Database Connection

Update:

```json
ConnectionStrings
```

inside:

```text
appsettings.json
```

### Cloudinary Settings

Configure:

```json
Cloudinary
{
    CloudName
    ApiKey
    ApiSecret
}
```
