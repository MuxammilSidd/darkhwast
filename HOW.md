# HOW.md — Darkhwast Technical Documentation

## Table of Contents

1. [Project Overview](#project-overview)
2. [Folder Structure](#folder-structure)
3. [MVC Architecture](#mvc-architecture)
4. [Database Schema](#database-schema)
5. [Entity Relationships](#entity-relationships)
6. [Authentication Flow](#authentication-flow)
7. [Session Handling](#session-handling)
8. [Role-Based Access Control](#role-based-access-control)
9. [Controller Descriptions](#controller-descriptions)
10. [Model Descriptions](#model-descriptions)
11. [View Descriptions](#view-descriptions)
12. [File Upload Implementation](#file-upload-implementation)
13. [Validation](#validation)
14. [How to Run the Project](#how-to-run-the-project)
15. [SQL Server Setup](#sql-server-setup)
16. [Connection String Setup](#connection-string-setup)
17. [Entity Framework Migrations](#entity-framework-migrations)
18. [Login Credentials](#login-credentials)
19. [Troubleshooting](#troubleshooting)

---

## Project Overview

Darkhwast (درخواست) is a complaint management system built as a semester assignment for a Web Programming course. It allows users to submit complaints, track their status, and enables administrators to manage, assign, and resolve complaints.

**Key Features:**
- Session-based authentication with secure password hashing (PBKDF2/SHA256)
- Role-based access control (Admin / User)
- Complete complaint lifecycle management
- File attachment support with validation
- Admin dashboard with analytics
- Status tracking with visual timeline
- Filtering and search capabilities

**Technology Stack:**
- ASP.NET Core MVC (.NET 10)
- C# as the primary language
- Entity Framework Core 10 (Code-First approach)
- SQLite (default, zero-config) or SQL Server (optional)
- Razor Views for server-side rendering
- Bootstrap 5 for responsive grid and components
- jQuery for DOM manipulation and AJAX
- Vanilla CSS for custom monochrome design system

---

## Folder Structure

```
Darkhwast/
├── Darkhwast/                      # Main project directory
│   ├── Program.cs                  # Application entry point and configuration
│   ├── appsettings.json            # Configuration (connection strings, logging)
│   ├── Darkhwast.csproj            # Project file with NuGet dependencies
│   │
│   ├── Controllers/                # MVC Controllers (handle HTTP requests)
│   │   ├── AccountController.cs    # Login, Logout, AccessDenied
│   │   ├── AdminController.cs      # Admin dashboard, complaints, users, reports
│   │   ├── ComplaintController.cs  # Complaint CRUD operations
│   │   ├── HomeController.cs       # Root redirect logic
│   │   └── UserDashboardController.cs  # User dashboard
│   │
│   ├── Models/                     # Entity models (database tables)
│   │   ├── User.cs                 # User entity
│   │   ├── Role.cs                 # Role entity (Admin, User)
│   │   ├── Complaint.cs            # Complaint entity
│   │   ├── ComplaintAssignment.cs  # Assignment linking entity
│   │   ├── Category.cs             # Complaint category entity
│   │   └── ViewModels/             # View-specific data transfer objects
│   │       ├── LoginViewModel.cs
│   │       ├── AdminDashboardViewModel.cs
│   │       ├── UserDashboardViewModel.cs
│   │       ├── ComplaintViewModel.cs    # Create and Edit VMs
│   │       ├── AssignComplaintViewModel.cs
│   │       └── UserViewModel.cs         # Create and Edit User VMs
│   │
│   ├── Data/                       # Data access layer
│   │   ├── ApplicationDbContext.cs # EF Core DbContext with relationships
│   │   └── DbSeeder.cs            # Seeds initial roles, categories, users, complaints
│   │
│   ├── Services/                   # Business logic services
│   │   ├── PasswordHasher.cs       # PBKDF2 password hashing
│   │   └── FileUploadService.cs    # File upload validation and storage
│   │
│   ├── Filters/                    # Action filters for middleware-like behavior
│   │   └── AuthFilter.cs          # AuthFilter and RoleFilter classes
│   │
│   ├── Views/                      # Razor views
│   │   ├── _ViewImports.cshtml    # Global using directives and tag helpers
│   │   ├── _ViewStart.cshtml      # Default layout assignment
│   │   ├── Shared/
│   │   │   ├── _Layout.cshtml     # Main layout (navbar, sidebar, footer)
│   │   │   ├── _ValidationScriptsPartial.cshtml
│   │   │   └── Error.cshtml       # Error page
│   │   ├── Account/
│   │   │   ├── Login.cshtml       # Login form
│   │   │   └── AccessDenied.cshtml
│   │   ├── Admin/
│   │   │   ├── Dashboard.cshtml   # Admin dashboard with stats
│   │   │   ├── Complaints.cshtml  # All complaints with filters
│   │   │   ├── ComplaintDetails.cshtml  # Single complaint detail
│   │   │   ├── AssignComplaint.cshtml   # Assignment form
│   │   │   ├── ManageUsers.cshtml      # Users table
│   │   │   ├── CreateUser.cshtml       # Create user form
│   │   │   ├── EditUser.cshtml         # Edit user form
│   │   │   └── Reports.cshtml          # Analytics and statistics
│   │   ├── Complaint/
│   │   │   ├── Create.cshtml      # Submit complaint form
│   │   │   ├── Edit.cshtml        # Edit complaint form
│   │   │   ├── MyComplaints.cshtml # User's complaint list
│   │   │   ├── Details.cshtml     # Complaint details
│   │   │   └── Track.cshtml       # Status timeline
│   │   └── UserDashboard/
│   │       └── Dashboard.cshtml   # User dashboard
│   │
│   └── wwwroot/                   # Static files served to the browser
│       ├── css/
│       │   └── site.css           # Custom monochrome design system
│       ├── js/
│       │   └── site.js            # Client-side JavaScript
│       └── uploads/               # Uploaded attachments stored here
│
├── README.md                      # Project overview and quick start
└── HOW.md                         # This file — detailed documentation
```

---

## MVC Architecture

The application follows the Model-View-Controller pattern:

**Models** represent the data structure and business rules. Entity models map directly to database tables via Entity Framework. ViewModels are used to pass data between controllers and views without exposing database entities directly.

**Views** are Razor (.cshtml) files that render HTML. They receive data from controllers and display it using Razor syntax. A shared `_Layout.cshtml` provides consistent navbar, sidebar, and footer across all authenticated pages.

**Controllers** handle incoming HTTP requests, perform business logic (often by querying the database via EF Core), and return the appropriate view with data. Each controller is focused on a specific domain:
- `AccountController` — Authentication
- `AdminController` — Admin features
- `ComplaintController` — Complaint CRUD
- `UserDashboardController` — User dashboard
- `HomeController` — Root routing

**Request Flow:**
1. Browser sends HTTP request
2. ASP.NET routing maps URL to Controller/Action
3. Action filters run (AuthFilter checks session, RoleFilter checks role)
4. Controller action executes business logic
5. Controller returns a View with a model
6. Razor engine renders HTML
7. Response sent to browser

---

## Database Schema

### Users Table
| Column       | Type         | Constraints                    |
|-------------|--------------|--------------------------------|
| UserId      | int          | Primary Key, Auto-increment    |
| FullName    | nvarchar(100)| Required                       |
| Email       | nvarchar(100)| Required, Unique               |
| PasswordHash| nvarchar(255)| Required (PBKDF2 hash)         |
| RoleId      | int          | Foreign Key -> Roles           |
| IsActive    | bit          | Default: true                  |
| CreatedAt   | datetime     | Default: current timestamp     |

### Roles Table
| Column    | Type         | Constraints                    |
|-----------|--------------|--------------------------------|
| RoleId    | int          | Primary Key, Auto-increment    |
| RoleName  | nvarchar(50) | Required                       |

### Categories Table
| Column       | Type          | Constraints                 |
|-------------|---------------|------------------------------|
| CategoryId  | int           | Primary Key, Auto-increment  |
| CategoryName| nvarchar(100) | Required                     |

### Complaints Table
| Column               | Type          | Constraints                  |
|----------------------|---------------|-------------------------------|
| ComplaintId          | int           | Primary Key, Auto-increment   |
| Title                | nvarchar(200) | Required                      |
| Description          | nvarchar(2000)| Required                      |
| CategoryId           | int           | Foreign Key -> Categories     |
| Priority             | nvarchar(20)  | Required (Low/Medium/High/Critical) |
| Status               | nvarchar(20)  | Default: "Pending"            |
| AttachmentPath       | nvarchar(500) | Nullable                      |
| AttachmentOriginalName| nvarchar(100)| Nullable                      |
| SubmittedByUserId    | int           | Foreign Key -> Users          |
| CreatedAt            | datetime      | Default: current timestamp    |
| UpdatedAt            | datetime      | Nullable                      |

### ComplaintAssignments Table
| Column           | Type          | Constraints                  |
|-----------------|---------------|-------------------------------|
| AssignmentId    | int           | Primary Key, Auto-increment   |
| ComplaintId     | int           | Foreign Key -> Complaints (Unique) |
| AssignedToUserId| int           | Foreign Key -> Users          |
| AssignedByAdminId| int          | Admin who assigned            |
| Notes           | nvarchar(500) | Nullable                      |
| AssignedAt      | datetime      | Default: current timestamp    |

---

## Entity Relationships

```
Roles (1) ──── (Many) Users
Users (1) ──── (Many) Complaints          [SubmittedByUserId]
Categories (1) ──── (Many) Complaints     [CategoryId]
Complaints (1) ──── (0..1) ComplaintAssignments  [ComplaintId]
Users (1) ──── (Many) ComplaintAssignments [AssignedToUserId]
```

- A **Role** can have many **Users** (one-to-many).
- A **User** can submit many **Complaints** (one-to-many).
- A **Category** can be associated with many **Complaints** (one-to-many).
- A **Complaint** can have at most one **Assignment** (one-to-one).
- A **User** can be assigned many **Complaints** (one-to-many through assignments).

These relationships are configured in `ApplicationDbContext.OnModelCreating()` using Fluent API with `DeleteBehavior.Restrict` to prevent cascading deletes on critical relationships.

---

## Authentication Flow

1. User navigates to any page
2. `AuthFilter` checks if `UserId` exists in session
3. If not authenticated, redirected to `/Account/Login`
4. User enters email and password on login form
5. `AccountController.Login()` POST action:
   - Validates form input
   - Looks up user by email (must be active)
   - Verifies password using `PasswordHasher.Verify()` (PBKDF2 comparison)
   - On success: stores `UserId`, `UserName`, `UserEmail`, `UserRole` in session
   - Redirects to role-appropriate dashboard
6. On logout: `HttpContext.Session.Clear()` removes all session data

**Password Security:**
- Passwords are hashed using PBKDF2 with SHA-256
- 128-bit random salt per password
- 100,000 iterations
- Constant-time comparison via `CryptographicOperations.FixedTimeEquals()`
- Stored as Base64 string containing salt + hash

---

## Session Handling

Session is configured in `Program.cs`:
- **Storage**: In-memory distributed cache (`AddDistributedMemoryCache()`)
- **Timeout**: 30 minutes of idle time
- **Cookie**: HttpOnly, Essential, named "Darkhwast.Session"
- **Middleware**: `app.UseSession()` placed before authorization

**Session Variables:**
| Key        | Type   | Description                    |
|-----------|--------|--------------------------------|
| UserId    | int    | Current user's database ID     |
| UserName  | string | Current user's full name       |
| UserEmail | string | Current user's email           |
| UserRole  | string | Current user's role name       |

**Session Expiration:**
- After 30 minutes of inactivity, session expires
- Next request triggers `AuthFilter`, which finds no `UserId` in session
- User is redirected to login page

---

## Role-Based Access Control

RBAC is implemented using two action filters:

**AuthFilter** (`Filters/AuthFilter.cs`):
- Applied to controllers/actions that require authentication
- Checks `Session.GetInt32("UserId")` — redirects to login if null

**RoleFilter** (`Filters/AuthFilter.cs`):
- Takes a required role name as constructor parameter
- Checks `Session.GetString("UserRole")` — redirects to AccessDenied if mismatch
- Applied as `[TypeFilter(typeof(RoleFilter), Arguments = new object[] { "Admin" })]`

**Admin Permissions:**
- View all complaints across all users
- Assign complaints to users
- Update complaint status (any status transition)
- Create, edit, and deactivate users
- View analytics and reports

**User Permissions:**
- Submit new complaints
- View only their own complaints
- Track complaint status (visual timeline)
- Edit complaints only while status is "Pending"
- Download their own attachments

---

## Controller Descriptions

### AccountController
Handles authentication. `Login` GET shows the form; POST validates credentials. `Logout` clears session. `AccessDenied` shows an error page.

### AdminController
Protected by `[AuthFilter]` and `[RoleFilter("Admin")]`. Contains: `Dashboard` (statistics), `Complaints` (filterable list), `ComplaintDetails` (single view), `UpdateStatus` (POST), `AssignComplaint` (GET form + POST), `ManageUsers` (list), `CreateUser`, `EditUser`, `ToggleUserStatus`, `Reports` (analytics).

### ComplaintController
Protected by `[AuthFilter]`. Contains: `Create` (GET form + POST with file upload), `MyComplaints` (filtered by current user), `Details` (with access check), `Edit` (only Pending complaints), `Track` (timeline view), `Download` (secure file download).

### UserDashboardController
Protected by `[AuthFilter]`. Contains: `Dashboard` showing personal complaint stats and recent complaints.

### HomeController
Unprotected. Redirects to login if not authenticated, or to role-appropriate dashboard if authenticated.

---

## Model Descriptions

### Entity Models
- **Role**: Defines system roles (Admin, User). Has `RoleId` and `RoleName`.
- **User**: System user with `FullName`, `Email`, hashed password, role FK, active status.
- **Category**: Complaint categories (Technical, Maintenance, HR, Academic, Other).
- **Complaint**: Core entity with title, description, category FK, priority, status, attachment info, submitter FK, timestamps.
- **ComplaintAssignment**: Links a complaint to an assigned user with notes and timestamp.

### ViewModels
- **LoginViewModel**: Email and password with validation attributes.
- **AdminDashboardViewModel**: Aggregate counts for all statuses, user count, recent complaints.
- **UserDashboardViewModel**: Personal complaint counts and recent list.
- **CreateComplaintViewModel**: Form fields + `IFormFile` for attachment + category list for dropdown.
- **EditComplaintViewModel**: Same as create + existing attachment info + complaint ID.
- **AssignComplaintViewModel**: Complaint reference + user selection dropdown + notes.
- **CreateUserViewModel / EditUserViewModel**: User form fields + role dropdown.

---

## View Descriptions

### Shared/_Layout.cshtml
The master layout. Contains:
- Conditional rendering: authenticated users see navbar + sidebar + content; unauthenticated see auth layout
- Top navbar: brand, user name, role badge, profile dropdown with logout
- Sidebar: role-specific navigation (Admin vs User menus)
- Main content area with alert messages (TempData)
- Footer with project info

### Account Views
- **Login.cshtml**: Centered card with email/password form and demo credentials
- **AccessDenied.cshtml**: Simple error message with home link

### Admin Views
- **Dashboard.cshtml**: 8-card stats grid + recent complaints table
- **Complaints.cshtml**: Filter bar (status, category, priority, search) + full table with inline status update dropdowns
- **ComplaintDetails.cshtml**: Two-column detail grid + status update form
- **AssignComplaint.cshtml**: Form with user selection dropdown and notes
- **ManageUsers.cshtml**: User table with edit and toggle actions
- **CreateUser.cshtml / EditUser.cshtml**: User forms with validation
- **Reports.cshtml**: Summary cards + four report tables (by status, category, priority, monthly)

### Complaint Views
- **Create.cshtml**: Form with title, description, category/priority dropdowns, file upload with preview
- **Edit.cshtml**: Pre-filled form with existing attachment display
- **MyComplaints.cshtml**: Personal complaint table with conditional edit button
- **Details.cshtml**: Two-column layout with info and description/attachment
- **Track.cshtml**: Visual status timeline with dot progression

### UserDashboard Views
- **Dashboard.cshtml**: 4-card stats + quick action buttons + recent table

---

## File Upload Implementation

Handled by `FileUploadService` (`Services/FileUploadService.cs`):

**Validation:**
- Checks file is not null/empty
- Enforces 5 MB maximum size
- Allows only: `.jpg`, `.jpeg`, `.png`, `.gif`, `.bmp`, `.pdf`, `.doc`, `.docx`
- Returns descriptive error message on validation failure

**Storage:**
- Files saved to `wwwroot/uploads/` directory
- Filename: `{GUID}.{extension}` to prevent conflicts
- Original filename preserved in database for display
- Relative path stored in `Complaint.AttachmentPath`

**Download:**
- `ComplaintController.Download()` serves files with correct content type
- Access check ensures users can only download their own attachments
- Admin can download any attachment

**Preview:**
- `FileUploadService.IsImage()` checks extension for image types
- Image files display inline preview in detail views
- Client-side preview shown on file selection (JavaScript FileReader API)

---

## Validation

**Client-Side:**
- jQuery Validation + jQuery Validation Unobtrusive (loaded via CDN)
- Triggered by data attributes generated from model validation annotations
- Provides immediate feedback before form submission

**Server-Side:**
- Data annotation attributes on models: `[Required]`, `[StringLength]`, `[EmailAddress]`
- `ModelState.IsValid` checked in every POST action
- Custom validation: duplicate email check, file type/size validation
- `ModelState.AddModelError()` for custom error messages

**File Validation:**
- Server-side via `FileUploadService.Validate()`
- Client-side `accept` attribute on file input

**Error Display:**
- `asp-validation-summary="ModelOnly"` for general errors
- `asp-validation-for` for field-specific errors
- Red text below fields, red banner for summary

---

## How to Run the Project

### Prerequisites
1. Install [.NET SDK 8.0 or later](https://dotnet.microsoft.com/download)
2. No database server required — SQLite is used by default (embedded)

### Steps

```bash
# 1. Navigate to the project directory
cd Darkhwast

# 2. Restore NuGet packages
dotnet restore

# 3. Run the application
dotnet run
```

The application will be available at `http://localhost:5000` (or the port shown in console output).

**Note:** The database is automatically created and seeded on first run via `DbSeeder.Seed()` in `Program.cs`. No manual migration is required for initial setup.

---

## Database Setup

The project uses **SQLite** by default — no database server installation is required. The database file (`Darkhwast.db`) is created automatically in the project directory on first run.

**To use SQL Server instead:**
Update the connection string in `appsettings.json` to point to your SQL Server instance. The application auto-detects the provider based on the connection string format.

**To verify LocalDB is installed (if using SQL Server):**
```bash
sqllocaldb info
```

**To create a LocalDB instance (if needed):**
```bash
sqllocaldb create mssqllocaldb
sqllocaldb start mssqllocaldb
```

---

## Connection String Setup

Located in `appsettings.json`:

**Default (SQLite — no server needed):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=Darkhwast.db"
  }
}
```

**For SQL Server LocalDB:**
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DarkhwastDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

**For SQL Server with authentication:**
```json
"DefaultConnection": "Server=YOUR_SERVER;Database=DarkhwastDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
```

---

## Entity Framework Migrations

The project uses `EnsureCreated()` for initial database creation. To use migrations instead:

```bash
# Install EF tools globally
dotnet tool install --global dotnet-ef

# Create initial migration
dotnet ef migrations add InitialCreate

# Apply migration to database
dotnet ef database update

# Create subsequent migrations after model changes
dotnet ef migrations add MigrationName
dotnet ef database update
```

---

## Login Credentials

### Admin Account
- **Email**: admin@darkhwast.com
- **Password**: admin123
- **Access**: Full system access — dashboard, all complaints, user management, reports

### User Accounts
- **Email**: ahmed@darkhwast.com | **Password**: user123
- **Email**: sara@darkhwast.com | **Password**: user123
- **Access**: Submit complaints, view own complaints, track status

These accounts are created by `DbSeeder.cs` on first application run.

---

## Troubleshooting

### "Cannot connect to SQL Server" (only if using SQL Server)
- Ensure LocalDB is installed and running: `sqllocaldb start mssqllocaldb`
- Check the connection string in `appsettings.json`
- Try switching to SQLite: `"DefaultConnection": "Data Source=Darkhwast.db"`

### "Login failed for user"
- If using Windows Authentication, ensure `Trusted_Connection=True`
- If using SQL Authentication, verify credentials in connection string

### Database not seeded / tables missing
- Delete the `Darkhwast.db` file (if using SQLite) and restart the application
- The `DbSeeder.Seed()` method runs on every app start but only inserts data if tables are empty

### Build errors after pulling code
```bash
dotnet restore
dotnet build
```

### "Port already in use"
- Change port in `Properties/launchSettings.json`
- Or kill the process using the port

### File upload fails
- Ensure `wwwroot/uploads/` directory exists
- Check file size (max 5 MB)
- Check file type (only jpg, png, gif, bmp, pdf, doc, docx)

### Session expires too quickly
- Adjust `IdleTimeout` in `Program.cs`:
  ```csharp
  options.IdleTimeout = TimeSpan.FromMinutes(60); // Change from 30
  ```

### CSS not loading / styles look wrong
- Ensure `app.UseStaticFiles()` is called in `Program.cs`
- Hard refresh browser: `Ctrl + Shift + R`
- Check browser console for 404 errors on CSS/JS files
