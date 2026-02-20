# HospitalWeb — Full Project Documentation

> **Target Framework:** .NET 10  
> **Architecture:** ASP.NET Core MVC + Razor Pages  
> **Database:** SQL Server (LocalDB for development)  
> **ORM:** Entity Framework Core 10  
> **Auth:** ASP.NET Core Identity with Role-Based Access Control

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Technology Stack](#2-technology-stack)
3. [File Structure](#3-file-structure)
4. [Database Setup & Configuration](#4-database-setup--configuration)
5. [Data Models & Database Tables](#5-data-models--database-tables)
6. [Entity Relationships (ERD)](#6-entity-relationships-erd)
7. [EF Core Migrations](#7-ef-core-migrations)
8. [Identity Tables (ASP.NET Core Identity)](#8-identity-tables-aspnet-core-identity)
9. [Database Seeding](#9-database-seeding)
10. [Roles & Authorization](#10-roles--authorization)
11. [Features & Business Logic](#11-features--business-logic)
12. [Controllers Reference](#12-controllers-reference)
13. [Views Reference](#13-views-reference)
14. [Navigation & UI Behavior](#14-navigation--ui-behavior)
15. [How to Reproduce the Project from Scratch](#15-how-to-reproduce-the-project-from-scratch)

---

## 1. Project Overview

**HospitalWeb** is a hospital appointment management web application. It allows three types of users — **Admins**, **Doctors**, and **Patients** — to manage medical appointments, doctors, departments, and reviews through a role-based interface.

### Core Capabilities

| Capability | Description |
|---|---|
| User Registration & Login | Patients can self-register; Doctors and Admins are seeded |
| Appointment Booking | Patients book appointments with any doctor |
| Appointment Lifecycle | Appointments go through states: Pending ? Confirmed ? Completed / Cancelled |
| Reviews | Patients leave reviews (rating + comment) on completed appointments |
| Admin Management | Admin manages departments, doctors, all appointments |
| Role-Based Views | Each role sees a different UI and has different permissions |

---

## 2. Technology Stack

| Component | Technology / Package | Version |
|---|---|---|
| Framework | ASP.NET Core MVC | .NET 10 |
| ORM | Entity Framework Core | 10.0.2 |
| Database Provider | Microsoft.EntityFrameworkCore.SqlServer | 10.0.2 |
| Auth | Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.2 |
| Identity UI | Microsoft.AspNetCore.Identity.UI | 10.0.2 |
| EF Diagnostics | Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore | 10.0.2 |
| EF Tools | Microsoft.EntityFrameworkCore.Tools | 10.0.2 |
| Scaffolding | Microsoft.VisualStudio.Web.CodeGeneration.Design | 10.0.2 |
| Frontend | Bootstrap 5 (bundled) + jQuery |  |

---

## 3. File Structure

```
HospitalWeb-master/
?
??? DOCUMENTATION.md                          ? This file
?
??? HospitalWeb/
    ??? HospitalWeb.csproj                    ? Project file (.NET 10, SDK-style)
    ??? Program.cs                            ? App entry point, DI, middleware pipeline
    ??? appsettings.json                      ? Connection strings, logging config
    ??? appsettings.Development.json          ? Dev-only overrides
    ?
    ??? Areas/
    ?   ??? Identity/
    ?       ??? Pages/
    ?           ??? Account/
    ?               ??? Register.cshtml.cs    ? Overridden register page (auto-assigns Patient role)
    ?
    ??? Controllers/
    ?   ??? HomeController.cs                 ? Home page, Error page (requires auth)
    ?   ??? AppointmentsController.cs         ? Full appointment CRUD + status management
    ?   ??? DoctorsController.cs              ? Doctor CRUD (Admin only)
    ?   ??? DepartmentsController.cs          ? Department CRUD (Admin only)
    ?   ??? PatientsController.cs             ? Patient CRUD (requires auth)
    ?   ??? ReviewsController.cs              ? Review CRUD (requires auth)
    ?
    ??? Data/
    ?   ??? ApplicationDbContext.cs           ? EF Core DbContext (extends IdentityDbContext)
    ?   ??? DbSeeder.cs                       ? Seeds roles, admin, doctors, patients, appointments
    ?   ??? Migrations/
    ?       ??? 00000000000000_CreateIdentitySchema.cs        ? ASP.NET Identity tables
    ?       ??? 20260205180036_InitialSetup.cs                ? Creates all app tables
    ?       ??? 20260205190139_AddedEmailToPatient.cs         ? Adds Email column to Patients
    ?       ??? 20260205212757_AddStatusColumnFixed.cs        ? Adds Status column to Appointments
    ?
    ??? Models/
    ?   ??? Appointment.cs                    ? Appointment entity + AppointmentStatus enum
    ?   ??? Departament.cs                    ? Department entity (class named "Department")
    ?   ??? Doctor.cs                         ? Doctor entity
    ?   ??? Patient.cs                        ? Patient entity
    ?   ??? Review.cs                         ? Review entity
    ?   ??? ErrorViewModel.cs                 ? Used by the Error view
    ?
    ??? Views/
        ??? _ViewImports.cshtml               ? Global usings, Tag Helpers
        ??? _ViewStart.cshtml                 ? Sets default layout
        ??? Shared/
        ?   ??? _Layout.cshtml                ? Master layout (navbar, footer)
        ?   ??? _LoginPartial.cshtml          ? Login/Logout nav component
        ?   ??? _ValidationScriptsPartial.cshtml
        ?   ??? Error.cshtml
        ??? Home/
        ?   ??? Index.cshtml                  ? Role-aware dashboard (4 scenarios)
        ?   ??? Privacy.cshtml
        ??? Appointments/
        ?   ??? Index.cshtml                  ? Role-filtered appointments list
        ?   ??? Create.cshtml                 ? Book an appointment
        ?   ??? Edit.cshtml                   ? Edit appointment (Admin only)
        ?   ??? Details.cshtml                ? View appointment details
        ?   ??? Delete.cshtml                 ? Delete confirmation (Admin only)
        ??? Doctors/
        ?   ??? Index.cshtml
        ?   ??? Create.cshtml
        ?   ??? Edit.cshtml
        ?   ??? Details.cshtml
        ?   ??? Delete.cshtml
        ??? Departments/
        ?   ??? Index.cshtml
        ?   ??? Create.cshtml
        ?   ??? Edit.cshtml
        ?   ??? Details.cshtml
        ?   ??? Delete.cshtml
        ??? Patients/
        ?   ??? Index.cshtml
        ?   ??? Create.cshtml
        ?   ??? Edit.cshtml
        ?   ??? Details.cshtml
        ?   ??? Delete.cshtml
        ??? Reviews/
            ??? Index.cshtml
            ??? Create.cshtml
            ??? Edit.cshtml
            ??? Details.cshtml
            ??? Delete.cshtml
```

---

## 4. Database Setup & Configuration

### Connection String (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=aspnet-HospitalWeb-94b06fe2-211d-4fc3-9e26-f1c0af0eb7f9;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

- **Server:** `(localdb)\mssqllocaldb` — SQL Server LocalDB (ships with Visual Studio)
- **Database name:** `aspnet-HospitalWeb-94b06fe2-211d-4fc3-9e26-f1c0af0eb7f9`
- **Auth:** Windows Trusted Connection (no username/password)
- **MultipleActiveResultSets:** `true` — required by EF Core in some query scenarios

> To use a full SQL Server instance, change the connection string to:
> ```
> Server=YOUR_SERVER;Database=HospitalWebDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;
> ```

### Registration in `Program.cs`

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
```

### Applying Migrations (First-Time Setup)

```bash
# From Package Manager Console or terminal in the project folder:
dotnet ef database update
```

This runs all 4 migrations in order and creates the complete database schema.

---

## 5. Data Models & Database Tables

### 5.1 `Departments` Table

**Model file:** `Models/Departament.cs`  
**C# class:** `Department`

| Column | SQL Type | Constraints | C# Property |
|---|---|---|---|
| `Id` | `int` | PK, IDENTITY(1,1), NOT NULL | `int Id` |
| `Name` | `nvarchar(50)` | NOT NULL, MaxLength=50, MinLength=3 | `string Name` |

**Navigation properties (not columns):**
- `ICollection<Doctor>? Doctors` — one department has many doctors

**Validation:**
- `Name` is required (`[Required]`)
- `Name` length: 3–50 characters (`[StringLength(50, MinimumLength = 3)]`)

---

### 5.2 `Doctors` Table

**Model file:** `Models/Doctor.cs`  
**C# class:** `Doctor`

| Column | SQL Type | Constraints | C# Property |
|---|---|---|---|
| `Id` | `int` | PK, IDENTITY(1,1), NOT NULL | `int Id` |
| `FullName` | `nvarchar(max)` | NOT NULL | `string FullName` |
| `Email` | `nvarchar(max)` | NOT NULL | `string Email` |
| `DepartmentId` | `int` | NOT NULL, FK ? Departments(Id) CASCADE | `int DepartmentId` |

**Navigation properties (not columns):**
- `Department? Department` — the department this doctor belongs to
- `ICollection<Appointment>? Appointments` — all appointments for this doctor

**Validation:**
- `FullName` is required (`[Required]`)
- `Email` is required and must be a valid email (`[Required]`, `[EmailAddress]`)
- `DepartmentId` must refer to a valid department

**Indexes:**
- `IX_Doctors_DepartmentId` on `DepartmentId`

**Foreign Key Behavior:**
- `FK_Doctors_Departments_DepartmentId` ? ON DELETE CASCADE  
  (deleting a department also deletes its doctors)

> **Note:** A doctor **cannot be deleted** if they have any appointments. This is enforced in `DoctorsController.DeleteConfirmed`.

---

### 5.3 `Patients` Table

**Model file:** `Models/Patient.cs`  
**C# class:** `Patient`

| Column | SQL Type | Constraints | C# Property |
|---|---|---|---|
| `Id` | `int` | PK, IDENTITY(1,1), NOT NULL | `int Id` |
| `FullName` | `nvarchar(max)` | NOT NULL | `string FullName` |
| `Email` | `nvarchar(max)` | NOT NULL | `string Email` |
| `PhoneNumber` | `nvarchar(max)` | NOT NULL | `string PhoneNumber` |
| `CNP` | `nvarchar(max)` | NOT NULL | `string CNP` |

**Navigation properties (not columns):**
- `ICollection<Appointment>? Appointments` — all appointments for this patient

**Validation:**
- `FullName` is required (`[Required]`)
- `Email` is required (`[Required]`)
- `PhoneNumber` is required and must be a valid phone (`[Required]`, `[Phone]`)
- `CNP` is required (`[Required]`) — Romanian personal identification number

> **Note:** `Email` was added in migration `20260205190139_AddedEmailToPatient`.  
> The `Email` field is used as the **link between the ASP.NET Identity user account and the Patient profile**. When a new user registers, a Patient profile is automatically created with their email as the identifier.

---

### 5.4 `Appointments` Table

**Model file:** `Models/Appointment.cs`  
**C# class:** `Appointment`

| Column | SQL Type | Constraints | C# Property |
|---|---|---|---|
| `Id` | `int` | PK, IDENTITY(1,1), NOT NULL | `int Id` |
| `AppointmentDate` | `datetime2` | NOT NULL | `DateTime AppointmentDate` |
| `Status` | `int` | NOT NULL, DEFAULT 0 | `AppointmentStatus Status` |
| `DoctorId` | `int` | NOT NULL, FK ? Doctors(Id) CASCADE | `int DoctorId` |
| `PatientId` | `int` | NOT NULL, FK ? Patients(Id) CASCADE | `int PatientId` |

**Navigation properties (not columns):**
- `Doctor? Doctor`
- `Patient? Patient`
- `Review? Review` — one-to-one, optional

**The `AppointmentStatus` Enum:**

```csharp
public enum AppointmentStatus
{
    Pending   = 0,  // Newly created, waiting for doctor confirmation (yellow badge)
    Confirmed = 1,  // Confirmed by the doctor (blue badge)
    Completed = 2,  // Marked as done by the doctor (green badge) — only these can get reviews
    Cancelled = 3   // Cancelled by the patient (red badge)
}
```

**Stored in the database as `int` (0, 1, 2, 3).**

**Indexes:**
- `IX_Appointments_DoctorId` on `DoctorId`
- `IX_Appointments_PatientId` on `PatientId`

**Foreign Key Behavior:**
- `FK_Appointments_Doctors_DoctorId` ? ON DELETE CASCADE
- `FK_Appointments_Patients_PatientId` ? ON DELETE CASCADE

> **Note:** `Status` column was added in migration `20260205212757_AddStatusColumnFixed`.

---

### 5.5 `Reviews` Table

**Model file:** `Models/Review.cs`  
**C# class:** `Review`

| Column | SQL Type | Constraints | C# Property |
|---|---|---|---|
| `Id` | `int` | PK, IDENTITY(1,1), NOT NULL | `int Id` |
| `Rating` | `int` | NOT NULL, Range 1–5 | `int Rating` |
| `Comment` | `nvarchar(500)` | NULLABLE, MaxLength=500 | `string? Comment` |
| `AppointmentId` | `int` | NOT NULL, FK ? Appointments(Id) CASCADE | `int AppointmentId` |

**Navigation properties (not columns):**
- `Appointment? Appointment`

**Validation:**
- `Rating` must be between 1 and 5 (`[Range(1, 5)]`)
- `Comment` is optional, max 500 characters

**Indexes:**
- `IX_Reviews_AppointmentId` on `AppointmentId` — **UNIQUE** (one review per appointment maximum)

**Foreign Key Behavior:**
- `FK_Reviews_Appointments_AppointmentId` ? ON DELETE CASCADE

**Business Rule:** Only appointments with `Status == Completed` can receive a review.

---

## 6. Entity Relationships (ERD)

```
Departments (1) ???????????? (N) Doctors
                                      ?
                                      ? (1)
                                      ?
Patients (1) ???????????????? (N) Appointments (1) ???????? (0..1) Reviews
                                      ?
                                   [Status: Pending | Confirmed | Completed | Cancelled]
```

### Relationship Summary

| Relationship | Type | FK Column | Cascade |
|---|---|---|---|
| Department ? Doctors | One-to-Many | `Doctors.DepartmentId` | CASCADE delete |
| Doctor ? Appointments | One-to-Many | `Appointments.DoctorId` | CASCADE delete |
| Patient ? Appointments | One-to-Many | `Appointments.PatientId` | CASCADE delete |
| Appointment ? Review | One-to-One | `Reviews.AppointmentId` | CASCADE delete |

---

## 7. EF Core Migrations

Migrations are located in `Data/Migrations/`. They are applied in chronological order.

### Migration 1: `00000000000000_CreateIdentitySchema`
Creates all ASP.NET Identity tables (see Section 8).

### Migration 2: `20260205180036_InitialSetup`
Creates the application-specific tables:
- `Departments` — with `Id` (PK) and `Name`
- `Patients` — with `Id`, `FullName`, `PhoneNumber`, `CNP`
- `Doctors` — with `Id`, `FullName`, `Email`, `DepartmentId` (FK)
- `Appointments` — with `Id`, `AppointmentDate`, `DoctorId` (FK), `PatientId` (FK)
- `Reviews` — with `Id`, `Rating`, `Comment`, `AppointmentId` (FK, unique)

### Migration 3: `20260205190139_AddedEmailToPatient`
Adds the `Email` column (`nvarchar(max)`, NOT NULL, default `""`) to the `Patients` table.

### Migration 4: `20260205212757_AddStatusColumnFixed`
Adds the `Status` column (`int`, NOT NULL, default `0`) to the `Appointments` table.

### Running Migrations

```bash
# Apply all pending migrations
dotnet ef database update

# Create a new migration (after model change)
dotnet ef migrations add YourMigrationName

# Rollback to a specific migration
dotnet ef database update MigrationName
```

---

## 8. Identity Tables (ASP.NET Core Identity)

These tables are created by migration `00000000000000_CreateIdentitySchema` and are managed entirely by ASP.NET Core Identity.

| Table | Purpose |
|---|---|
| `AspNetUsers` | Stores all user accounts (Id, UserName, Email, PasswordHash, etc.) |
| `AspNetRoles` | Stores role definitions (`Admin`, `Doctor`, `Patient`) |
| `AspNetUserRoles` | Junction table linking users to roles |
| `AspNetUserClaims` | Stores claims for users |
| `AspNetUserLogins` | Stores external login providers |
| `AspNetUserTokens` | Stores tokens (e.g., email confirmation, password reset) |
| `AspNetRoleClaims` | Stores claims associated with roles |

### Key `AspNetUsers` columns (relevant ones)

| Column | Description |
|---|---|
| `Id` | GUID string — primary key |
| `UserName` | Same as Email in this project |
| `Email` | User's email address |
| `NormalizedEmail` | Uppercase email for case-insensitive lookups |
| `PasswordHash` | Hashed password (ASP.NET Identity format) |
| `EmailConfirmed` | `true` if email is confirmed (seeded users have this set to `true`) |

### Identity Configuration (`Program.cs`)

```csharp
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)  // Email confirmation NOT required to sign in
    .AddRoles<IdentityRole>()                        // Enables role management
    .AddEntityFrameworkStores<ApplicationDbContext>();
```

---

## 9. Database Seeding

**File:** `Data/DbSeeder.cs`  
**Triggered:** On every application startup via `Program.cs` (only inserts if data doesn't exist yet).

### What Gets Seeded

#### Step 1 — Roles (always ensured)
Three roles are created if they don't exist:
- `Admin`
- `Doctor`
- `Patient`

#### Step 2 — Admin User
| Field | Value |
|---|---|
| Email / Username | `admin@hospital.com` |
| Password | `Parola123!` |
| Role | `Admin` |
| EmailConfirmed | `true` |

#### Step 3 — Departments (seeded if `Departments` table is empty)
10 departments are created:

| # | Name |
|---|---|
| 1 | Cardiologie |
| 2 | Neurologie |
| 3 | Ortopedie |
| 4 | Pediatrie |
| 5 | Dermatologie |
| 6 | Oftalmologie |
| 7 | Chirurgie Generala |
| 8 | Gastroenterologie |
| 9 | Endocrinologie |
| 10 | Psihiatrie |

#### Step 4 — Doctors (seeded if `Doctors` table is empty)
2 doctors are created per department = **20 doctors total**.

- First names pool: `Andrei`, `Maria`, `Elena`, `Ionut`, `Alexandru`, `Ioana`, `Mihai`, `Cristina`, `Sorin`, `Diana`
- Last names pool: `Popescu`, `Ionescu`, `Georgescu`, `Dumitrescu`, `Stan`, `Stancu`, `Gheorghe`, `Marin`, `Tudor`, `Dobre`
- Email format: `firstname.lastnameXXX@hospital.com` (XXX = random 3-digit number)
- Password: `Parola123!`
- Role: `Doctor`
- Name stored as: `"Dr. FirstName LastName"`

#### Step 5 — Patients (seeded if `Patients` table is empty)
**30 patients** are created.

- First names pool: `Ana`, `Dan`, `Vlad`, `Carmen`, `Adrian`, `Simona`, `Victor`, `Irina`, `George`, `Laura`
- Last names pool: `Munteanu`, `Popa`, `Rusu`, `Rotaru`, `Nistor`, `Sandu`, `Moldovan`, `Diaconu`, `Filip`, `Lazarescu`
- Email format: `pacient1@test.com`, `pacient2@test.com`, ..., `pacient30@test.com`
- Password: `Parola123!`
- Role: `Patient`
- PhoneNumber: `07` + 8 random digits
- CNP: `1` + 12 random digits

#### Step 6 — Appointments & Reviews (seeded if `Appointments` table is empty)
**90 appointments** total:

**50 past appointments (Completed):**
- Random doctor + patient combination
- Date: 1–60 days in the past, between 09:00–17:00
- Status: `Completed`
- 80% chance of having a `Review` (rating 1–5 + generated comment)

**40 future appointments:**
- Random doctor + patient combination
- Date: 1–30 days in the future, between 09:00–17:00
- Status: randomly `Pending` or `Confirmed` (50/50)
- No reviews

**Seeded review comments by rating:**

| Rating | Sample Comments |
|---|---|
| 4–5 (good) | "Excelent medic!", "Foarte multumit.", "Recomand cu incredere.", "A fost foarte atent.", "Profesionalism desavarsit." |
| 3 (average) | "A fost ok.", "Destul de bine.", "Acceptabil.", "Medic bun, dar se asteapta mult.", "Multumit." |
| 1–2 (bad) | "Nu mi-a placut.", "A intarziat.", "Prea grabit.", "Nu recomand.", "Se putea mai bine." |

---

## 10. Roles & Authorization

### Role Definitions

| Role | Who Has It | How Assigned |
|---|---|---|
| `Admin` | 1 user (`admin@hospital.com`) | Seeded in `DbSeeder` |
| `Doctor` | All seeded doctors | Seeded in `DbSeeder` |
| `Patient` | All self-registered users + seeded patients | Auto-assigned on `Register.cshtml.cs` + `DbSeeder` |

### Permission Matrix

| Action | Admin | Doctor | Patient |
|---|---|---|---|
| View home dashboard | ? | ? | ? |
| View all appointments | ? | ? | ? |
| View own appointments | ? | ? | ? |
| Create appointment | ? | ? | ? |
| Edit appointment | ? | ? | ? |
| Delete appointment | ? | ? | ? |
| Cancel appointment (own, future) | ? | ? | ? |
| Confirm appointment (`Pending` ? `Confirmed`) | ? | ? | ? |
| Complete appointment (`Confirmed` ? `Completed`) | ? | ? | ? |
| View doctors | ? | ? | ? |
| Create / Edit / Delete doctor | ? | ? | ? |
| View departments | ? | ? | ? |
| Create / Edit / Delete department | ? | ? | ? |
| View patients | ? | ? | ? |
| View reviews | ? | ? | ? |
| Create review | ? | ? | ? (only on own Completed appt) |
| Edit / Delete own review | ? | ? | ? |

---

## 11. Features & Business Logic

### 11.1 Authentication & Registration

- Login/Logout is handled by the default ASP.NET Core Identity Razor Pages (`/Identity/Account/Login`, `/Identity/Account/Register`)
- **Registration is customized** in `Areas/Identity/Pages/Account/Register.cshtml.cs`:
  - After a user registers, they are **automatically assigned the `Patient` role**
  - A `Patient` profile record is created with their email as `FullName` (placeholder), their email, empty `PhoneNumber`, and `CNP = "LIPS?"`
  - Email confirmation is **disabled** (`RequireConfirmedAccount = false`)
- The navbar hides all menu items on the Login and Register pages (checks the current URL path)

### 11.2 Role-Aware Home Dashboard

The `HomeController.Index` view shows a **different dashboard** based on the user's role:

| Scenario | Shown To | Content |
|---|---|---|
| Not logged in | Anonymous | Welcome message + Login + Register buttons |
| Admin | Admin role | Buttons: Manage Doctors, Manage Departments, All Appointments |
| Doctor | Doctor role | Greeting with email + "View My Schedule" button |
| Patient | Patient / any logged-in | Buttons: New Appointment, My History, View Reviews |

### 11.3 Appointment Lifecycle (State Machine)

```
[Created] ? Pending(0) ? Confirmed(1) ? Completed(2)
                    ?               ?
                   (Patient cancels)  (Doctor finalizes)
                    Cancelled(3)       Completed(2)
```

- **Pending:** Default status when any appointment is created
- **Confirmed:** Set by a Doctor or Admin via the `ChangeStatus` POST endpoint
- **Completed:** Set by a Doctor or Admin; only completed appointments allow reviews
- **Cancelled:** Set by a Patient via the `Cancel` POST endpoint (only if appointment is in the future and not already cancelled/completed)

### 11.4 Appointment Booking Validations

When a patient (or admin) books an appointment (`POST /Appointments/Create`):

| Validation | Rule |
|---|---|
| Date in past | Rejected — "Nu te po?i programa în trecut!" |
| Weekend | Rejected — "Clinica este închis? în weekend." |
| Outside working hours | Rejected — appointment must be between 09:00 and 16:59 |
| Doctor already booked | Rejected if another non-cancelled appointment exists at the same date/time with the same doctor |

For **patients** (non-Admin): The `PatientId` is resolved automatically from the logged-in user's email — they cannot pick a patient from a dropdown.  
For **Admin**: A dropdown of all patients is shown to allow booking on behalf of any patient.

### 11.5 Auto Patient Profile Creation

When a registered user (Patient role) does not yet have a `Patient` record and tries to book an appointment, the system automatically creates a minimal profile:
- `FullName` = their login email
- `Email` = their login email
- `PhoneNumber` = `"-"`
- `CNP` = `"-"`

This happens in both `GET /Appointments/Create` and `POST /Appointments/Create`.

### 11.6 Doctor Deletion Protection

A doctor **cannot be deleted** if there are any `Appointments` referencing their `DoctorId`. If such appointments exist, the delete action silently redirects back to the Doctor list instead of deleting. This prevents orphaned appointment records.

### 11.7 Reviews

- Reviews can only be created for appointments with `Status == Completed`
- Each appointment can have **at most one review** (enforced by a unique index on `Reviews.AppointmentId`)
- The appointment list shows:
  - A "? Recenzie" (yellow) button if the appointment is completed and has no review
  - A "?? Ad?ugat?" (green, disabled) indicator if a review already exists
- Patients can only edit/delete their **own** reviews
- Admins can edit/delete any review
- `Rating` must be 1–5; `Comment` is optional (max 500 chars)

### 11.8 Role-Filtered Appointment List

`GET /Appointments/Index` queries the database differently per role:

| Role | Filter Applied |
|---|---|
| Admin | No filter — sees all appointments |
| Doctor | Filters by `Doctor.Email == currentUserEmail` |
| Patient | Filters by `Patient.Email == currentUserEmail` |

Results are always ordered by `AppointmentDate` descending (newest first).

### 11.9 Appointment Details Access Control

- A **Patient** trying to view `Details` of an appointment that is not theirs gets a `401 Unauthorized`
- A **Doctor** trying to view `Details` of an appointment not assigned to them gets a `401 Unauthorized`
- **Admin** can view any appointment's details

---

## 12. Controllers Reference

### `HomeController`
- **Authorization:** `[Authorize]` — all actions require login
- `GET /` or `GET /Home/Index` ? Role-aware dashboard view

### `AppointmentsController`
- **Authorization:** `[Authorize]` at class level
- `GET  /Appointments` ? Filtered appointments list
- `GET  /Appointments/Create` ? Booking form
- `POST /Appointments/Create` ? Saves new appointment (Pending status)
- `GET  /Appointments/Details/{id}` ? Appointment detail view (access controlled)
- `GET  /Appointments/Edit/{id}` ? Edit form (Admin only)
- `POST /Appointments/Edit/{id}` ? Saves edit (Admin only)
- `GET  /Appointments/Delete/{id}` ? Delete confirmation (Admin only)
- `POST /Appointments/Delete/{id}` ? Deletes appointment (Admin only)
- `POST /Appointments/ChangeStatus` ? Changes status to Confirmed or Completed (Doctor/Admin)
- `POST /Appointments/Cancel/{id}` ? Cancels appointment (Patient, only future ones)

### `DoctorsController`
- **Authorization:** `[Authorize(Roles = "Admin")]` — Admin only for all actions
- Standard CRUD: `Index`, `Details`, `Create`, `Edit`, `Delete`
- Delete is blocked if doctor has any appointments

### `DepartmentsController`
- **Authorization:** `[Authorize(Roles = "Admin")]` — Admin only for all actions
- Standard CRUD: `Index`, `Details`, `Create`, `Edit`, `Delete`

### `PatientsController`
- **Authorization:** `[Authorize]` — any logged-in user
- Standard CRUD: `Index`, `Details`, `Create`, `Edit`, `Delete`

### `ReviewsController`
- **Authorization:** `[Authorize]` — any logged-in user
- `GET  /Reviews` ? All reviews list
- `GET  /Reviews/Create?appointmentId={id}` ? Review form pre-linked to appointment
- `POST /Reviews/Create` ? Saves review
- `GET  /Reviews/Edit/{id}` ? Edit form (own review or Admin)
- `POST /Reviews/Edit/{id}` ? Saves edit
- `GET  /Reviews/Delete/{id}` ? Delete confirmation (own review or Admin)
- `POST /Reviews/Delete/{id}` ? Deletes review

---

## 13. Views Reference

### Appointments Views
| View | Model | Notes |
|---|---|---|
| `Index.cshtml` | `IEnumerable<Appointment>` | Color-coded status badges; role-conditional columns and buttons |
| `Create.cshtml` | `Appointment` | Doctor dropdown shows "Name (Department)"; patient dropdown only for Admin |
| `Edit.cshtml` | `Appointment` | Admin only; shows all fields including Status dropdown |
| `Details.cshtml` | `Appointment` | Access-controlled per role |
| `Delete.cshtml` | `Appointment` | Admin only |

### Status Badge Colors
| Status | Bootstrap Class | Color |
|---|---|---|
| Pending | `bg-warning text-dark` | Yellow |
| Confirmed | `bg-primary` | Blue |
| Completed | `bg-success` | Green |
| Cancelled | `bg-danger` | Red |

---

## 14. Navigation & UI Behavior

### Navbar (`_Layout.cshtml`)

The navbar dynamically shows different links based on the logged-in user's role:

| Role | Visible Links |
|---|---|
| Not logged in / on Login-Register page | No menu items (empty) |
| Admin | Acas?, Program?ri, Doctori, Sec?ii, Recenzii |
| Doctor | Acas?, Programul Meu, Recenzii |
| Patient | Acas?, Program?rile Mele, Recenzii |

The menu is **completely hidden** when the current URL path contains `/account/login` or `/account/register`.

The `_LoginPartial` is always shown and provides the Login/Register or Logout links on the right side of the navbar.

---

## 15. How to Reproduce the Project from Scratch

Follow these steps exactly to set up and run HospitalWeb on a new machine.

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB (included with Visual Studio) **or** any SQL Server instance
- Visual Studio 2022+ (recommended) or VS Code with C# extension

### Step 1 — Clone / Copy the Project

Place the project at any path. The solution root is `HospitalWeb-master/`.

### Step 2 — Configure the Connection String

Edit `HospitalWeb/appsettings.json`. By default it uses LocalDB:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=aspnet-HospitalWeb-94b06fe2-211d-4fc3-9e26-f1c0af0eb7f9;Trusted_Connection=True;MultipleActiveResultSets=true"
```

If using a full SQL Server, replace with:

```json
"DefaultConnection": "Server=YOUR_SERVER_NAME;Database=HospitalWebDB;Trusted_Connection=True;MultipleActiveResultSets=true"
```

### Step 3 — Apply EF Core Migrations (Create the Database)

Open a terminal in the `HospitalWeb/` folder (where the `.csproj` is) and run:

```bash
dotnet ef database update
```

This creates the database and all tables by running all 4 migrations in order:
1. Identity schema (AspNet* tables)
2. App tables (Departments, Patients, Doctors, Appointments, Reviews)
3. Adds `Email` to Patients
4. Adds `Status` to Appointments

### Step 4 — Run the Application

```bash
dotnet run
```

Or press **F5** in Visual Studio.

On first startup, `DbSeeder.SeedRolesAndAdminAsync` runs automatically and populates:
- 3 roles (Admin, Doctor, Patient)
- 1 admin account
- 10 departments
- 20 doctors (2 per department) with login accounts
- 30 patients with login accounts
- 90 appointments (50 completed past + 40 future pending/confirmed)
- ~40 reviews on completed appointments

### Step 5 — Log In

| Account | Email | Password | Role |
|---|---|---|---|
| Admin | `admin@hospital.com` | `Parola123!` | Admin |
| Any Doctor | `firstname.lastnameXXX@hospital.com` | `Parola123!` | Doctor |
| Any Patient | `pacientN@test.com` (N = 1–30) | `Parola123!` | Patient |
| New User | Register at `/Identity/Account/Register` | Your choice (min 6 chars) | Patient (auto) |

### Step 6 — Recreating the Database (If Needed)

To drop and recreate the database from scratch:

```bash
# Drop the database
dotnet ef database drop --force

# Recreate it
dotnet ef database update
```

Then restart the application to trigger the seeder again.

### NuGet Packages (auto-restored on build)

```xml
<PackageReference Include="Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore" Version="10.0.2" />
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore"    Version="10.0.2" />
<PackageReference Include="Microsoft.AspNetCore.Identity.UI"                     Version="10.0.2" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer"              Version="10.0.2" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools"                  Version="10.0.2" />
<PackageReference Include="Microsoft.VisualStudio.Web.CodeGeneration.Design"     Version="10.0.2" />
```

---

*Documentation generated from source code — last updated based on migrations dated 2026-02-05.*
