# Complaint Portal

A modern complaint management system built with **ASP.NET Core 8** (MVC) and **SQLite**. Students can submit and track complaints; admins can review, update statuses, and respond.

## Features

**Students**
- Register and log in (session-based auth, BCrypt hashing)
- Submit complaints (title, category, description)
- View personal complaints with live status badges
- See admin responses on complaint details

**Admins**
- Seeded admin account (`admin@complaintportal.com` / `Admin@123`)
- Dashboard with aggregated statistics (total, pending, in progress, resolved, rejected)
- Filter and search all complaints
- Update status and write responses

**UI/UX**
- Dark/light theme toggle (persisted to localStorage)
- Lucide icons throughout
- Responsive layout
- Real-time client-side search filtering
- Animated hero section with gradient background

## Tech Stack

| Layer         | Technology                              |
|---------------|-----------------------------------------|
| Backend       | ASP.NET Core 8 (MVC)                    |
| ORM           | Entity Framework Core 8                 |
| Database      | SQLite                                  |
| Auth          | Custom session-based (BCrypt passwords) |
| Frontend      | Bootstrap 5, jQuery, Lucide icons       |
| Font          | Inter (Google Fonts)                    |

## Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Setup

```bash
# Clone and navigate
git clone <repo-url>
cd ComplaintPortal/ComplaintPortal

# Restore dependencies
dotnet restore

# Create database and seed admin
dotnet ef database update

# Run
dotnet run
```

Navigate to `http://localhost:5066`.

### Seeded Admin

| Email                     | Password    |
|---------------------------|-------------|
| `admin@complaintportal.com` | `Admin@123` |

## Project Structure

```
ComplaintPortal/
├── Controllers/
│   ├── AccountController.cs    # Login, Register, Logout
│   ├── AdminController.cs      # Admin dashboard, respond
│   ├── StudentController.cs    # Student dashboard, submit, details
│   └── HomeController.cs       # Landing page, error
├── Models/
│   ├── User.cs                 # Student/Admin entity
│   ├── Complaint.cs            # Complaint entity
│   └── ViewModels/             # LoginVM, RegisterVM, ComplaintVM
├── Data/
│   └── AppDbContext.cs         # EF Core DbContext (SQLite)
├── Views/                      # Razor views per controller
├── Migrations/                 # EF Core migrations
├── wwwroot/
│   ├── css/site.css            # Full theme (light/dark, responsive)
│   └── js/site.js              # Theme toggle, toasts, Lucide init
└── Program.cs                  # App entry, DI, middleware
```

## Deploy

SQLite file (`ComplaintPortal.db`) runs anywhere. Free hosts:

- [Railway](https://railway.app) — set build command `dotnet publish`
- [Render](https://render.com) — select .NET runtime
- [Fly.io](https://fly.io) — free tier with 3 shared VMs
- [Azure App Service](https://azure.microsoft.com/en-us/products/app-service/) (F1 free tier)

## API Routes

| Method | Route                | Description            |
|--------|----------------------|------------------------|
| GET    | `/`                  | Landing page           |
| GET    | `/Account/Login`     | Login form             |
| POST   | `/Account/Login`     | Authenticate           |
| GET    | `/Account/Register`  | Registration form      |
| POST   | `/Account/Register`  | Create account         |
| GET    | `/Account/Logout`    | Sign out               |
| GET    | `/Student/Dashboard` | Student complaint list |
| GET    | `/Student/Submit`    | Complaint form         |
| POST   | `/Student/Submit`    | Create complaint       |
| GET    | `/Student/Details/{id}` | Complaint details   |
| GET    | `/Admin/Dashboard`   | All complaints (admin) |
| GET    | `/Admin/Respond/{id}` | Response form         |
| POST   | `/Admin/Respond/{id}` | Submit response       |
