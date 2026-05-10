# Darkhwast (درخواست)

A complaint management system built with ASP.NET Core MVC and SQLite. Clean, monochrome UI inspired by tools like Vercel, Linear, and Notion.

## Technology Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core MVC (.NET 10) |
| Language | C# |
| Database | SQLite (embedded, no server required) |
| ORM | Entity Framework Core 10 |
| Frontend | Razor Views, Bootstrap 5, jQuery |
| Auth | Session-based with PBKDF2 password hashing |
| Architecture | MVC |

**Note**: The complete implementation details are listed in the [HOW.md](https://github.com/MuxammilSidd/darkhwast/blob/main/HOW.md) document, in the root directory.

## Features

- **Role-Based Access Control** — Admin and User roles with separate dashboards and permissions
- **Complaint Lifecycle** — Submit, assign to staff, track status, and resolve complaints
- **5-Stage Status Flow** — Pending → Assigned → In Progress → Resolved → Rejected
- **File Attachments** — Upload images and documents (JPG, PNG, PDF, DOC, DOCX; max 5 MB)
- **Admin Dashboard** — Metrics, complaint queue, user management, reports page
- **User Dashboard** — Personal complaint overview and quick-submit actions
- **Status Timeline** — Visual step-by-step progress tracker per complaint
- **Filtering** — Filter complaints by status, priority, and category; search by title
- **Auto-seeded Database** — Roles, categories, and default accounts created on first run

## Quick Start

### Prerequisites

- [.NET SDK 8.0 or later](https://dotnet.microsoft.com/download) — no database server needed

### Run

```bash
cd Darkhwast
dotnet restore
dotnet run
```

Open **http://localhost:5000** in your browser.

> The SQLite database file `Darkhwast.db` is created automatically in the project directory on first run. No migrations need to be run manually.

### Default Credentials

| Role  | Email               | Password |
|-------|---------------------|----------|
| Admin | admin@darkhwast.com | admin123 |
| User  | ahmed@darkhwast.com | user123  |
| User  | sara@darkhwast.com  | user123  |

## Database

The project uses **SQLite** via Entity Framework Core. The connection string is configured in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=Darkhwast.db"
}
```

`Program.cs` detects whether the connection string points to a `.db` file and automatically selects SQLite. If you provide a SQL Server connection string instead, it will switch to SQL Server — making the provider configurable without code changes.

The database is seeded automatically via `DbSeeder.Seed()` on every startup. Seeding is idempotent — it checks for existing records before inserting.

## Project Structure

```
Darkhwast/
├── Controllers/
│   ├── AccountController.cs      # Login, logout, access denied
│   ├── AdminController.cs        # Admin dashboard, complaints, users, reports
│   ├── ComplaintController.cs    # Complaint CRUD, file upload, tracking
│   ├── HomeController.cs         # Root redirect
│   └── UserDashboardController.cs
│
├── Data/
│   ├── ApplicationDbContext.cs   # EF Core DbContext
│   └── DbSeeder.cs               # Auto-seeds roles, categories, users
│
├── Filters/
│   └── Filters.cs                # SessionAuth + RequireRole action filters
│
├── Models/
│   ├── Category.cs
│   ├── Complaint.cs
│   ├── ComplaintAssignment.cs
│   ├── Role.cs
│   ├── User.cs
│   └── ViewModels/               # View-specific models
│
├── Services/
│   ├── FileUploadService.cs      # File validation and storage
│   └── PasswordHasher.cs         # PBKDF2/SHA-256 hashing
│
├── Views/
│   ├── Account/                  # Login, AccessDenied
│   ├── Admin/                    # Admin pages
│   ├── Complaint/                # Submit, edit, detail, track
│   ├── Shared/                   # _Layout, Error
│   └── UserDashboard/
│
├── wwwroot/
│   ├── css/site.css              # Monochrome design system
│   ├── js/site.js                # Sidebar toggle, UI interactions
│   └── uploads/                  # Uploaded complaint attachments
│
├── appsettings.json              # Configuration (connection string, logging)
├── Program.cs                    # App entry point, DI, middleware, seeding
└── Darkhwast.db                  # SQLite database (auto-created, git-ignored)
```

## Authentication & Security

- Passwords hashed with **PBKDF2 + SHA-256** (10,000 iterations) via `PasswordHasher.cs`
- Session cookie named `Darkhwast.Session`, 30-minute idle timeout, HttpOnly
- `SessionAuth` filter redirects unauthenticated requests to `/Account/Login`
- `RequireRole` filter enforces role-based page access; unauthorized access redirects to `/Account/AccessDenied`

## File Uploads

- Handled by `FileUploadService`
- Allowed types: `.jpg`, `.jpeg`, `.png`, `.gif`, `.pdf`, `.doc`, `.docx`
- Max size: **5 MB**
- Files saved to `wwwroot/uploads/` with a GUID filename; original name preserved in the database

## Design

Minimalist monochrome UI — pure black, white, and grayscale. No color accents. Typography-first layout with thin borders, dense tables, and clean spacing. Inspired by Vercel, Linear, Notion, and GitHub.

