# Traffic Violation Ticket System

A graduation project built with **ASP.NET Core MVC** using a **Clean Architecture** approach.

## Features

- 🚦 **Dashboard** — Overview statistics (total tickets, paid/unpaid, fine collection rates)
- 🎫 **Tickets Management** — Issue, view, update, and delete traffic violation tickets
- 👤 **Drivers** — Register and manage drivers (license info, demerit points history)
- 🚗 **Vehicles** — Register and manage vehicles linked to their owners
- ⚠️ **Violation Types** — Configure violation categories with fine amounts and demerit points
- 👮 **Officers** — Manage traffic officers who issue tickets
- ✅ **Mark as Paid** — One-click payment status update for tickets
- 🔍 **Search** — Search drivers by name, license number, or national ID

## Architecture (Clean MVC)

```
src/
├── TrafficViolationTicketSystem.Domain       # Entities & Enums
├── TrafficViolationTicketSystem.Application  # Interfaces & Services
├── TrafficViolationTicketSystem.Infrastructure # EF Core, Repositories, UnitOfWork
└── TrafficViolationTicketSystem.Web          # ASP.NET Core MVC (Controllers & Views)
```

## Tech Stack

- **ASP.NET Core 8 MVC**
- **Entity Framework Core 8** with SQLite
- **Bootstrap 5** for the UI
- **Repository Pattern** + **Unit of Work**
- **Seed Data** for violation types and officers

## Getting Started

```bash
# Restore and build
dotnet build

# Run the web application
cd src/TrafficViolationTicketSystem.Web
dotnet run
```

The database is created automatically on first run with seed data (10 violation types, 3 officers).

a graduasion project focus on traffic violatios 
