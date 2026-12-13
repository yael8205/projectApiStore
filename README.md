# 📦 Wholesale Management System: Full-Stack Web Application

An end-to-end web system for wholesale management, built with an **Angular 18** client and an **ASP.NET Core Web API** server. The system includes secure authentication with role-based authorization, full CRUD operations through a RESTful API, and a data layer built with **Entity Framework Core (Code First)**.

## 📑 Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [Technical Highlights](#technical-highlights)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Architecture](#architecture)
- [API Reference](#api-reference)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Access Control](#access-control)
- [Author](#author)

## Overview

This project is a complete wholesale management system covering both the client and the server. Users sign in and get access to the system according to their role, while the API handles business logic, validation and data persistence.

<!-- ADD 1-2 sentences about what the system manages, e.g. products, customers, orders -->

## Key Features

### Client (Angular 18)

- Routing between the main pages of the application
- Dedicated Angular services for communication with the API
- Forms with client-side validation
- Login flow with JWT handling
- Role-based UI: available screens and actions depend on the user's role

### Server (ASP.NET Core Web API)

- RESTful API with full CRUD operations
- Authentication and authorization using **JWT** and **roles**
- Data access with **Entity Framework Core** using the **Code First** approach
- **Dependency Injection** throughout the application

<!-- ADD the real features of your system, e.g. product management, order management, customer management -->

## Technical Highlights

- **End-to-end ownership:** The same project covers the Angular client, the REST API and the database layer.
- **Secure by design:** JWT authentication and role-based authorization protect the API endpoints.
- **Code First database:** The schema is defined in C# models and managed through EF Core migrations.
- **Clean separation of concerns:** Angular services on the client and Dependency Injection on the server keep the code modular and testable.

## Tech Stack

| Layer | Technologies |
|-------|--------------|
| Frontend | Angular 18 (Routing, Services, Forms, Validation) |
| Backend | ASP.NET Core Web API, C#, REST |
| Data | Entity Framework Core (Code First), SQL Server |
| Security | JWT, Role-based authorization |

## Project Structure

```
<repository-root>/
├── <client-folder>/        # Angular application
│   └── src/app/
│       ├── components/
│       ├── services/
│       └── app.routes.ts
│
└── <server-folder>/        # ASP.NET Core Web API
    ├── Controllers/
    ├── Models/
    ├── Data/               # DbContext and migrations
    └── Program.cs
```

<!-- Replace the folder names above with the real structure of your repository -->

## Architecture

```
┌──────────────────┐      HTTP / JSON (REST)      ┌────────────────────┐
│  Angular Client  │ ───────────────────────────▶ │  ASP.NET Core API  │
│ (Services+Router)│ ◀─────────────────────────── │    (JWT + Roles)   │
└──────────────────┘                              └─────────┬──────────┘
                                                            │ EF Core
                                                            ▼
                                                  ┌────────────────────┐
                                                  │    SQL Server      │
                                                  └────────────────────┘
```

## API Reference

<!-- Fill in your real endpoints. Example format: -->

| Method | Endpoint | Description | Access |
|--------|----------|-------------|--------|
| POST | `/api/auth/login` | Authenticate and receive a JWT | Public |
| GET | `/api/<resource>` | List items | Authenticated |
| POST | `/api/<resource>` | Create an item | Role-based |
| PUT | `/api/<resource>/{id}` | Update an item | Role-based |
| DELETE | `/api/<resource>/{id}` | Delete an item | Role-based |

> Protected endpoints require an `Authorization: Bearer <token>` header.

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (the version used by the project)
- [Node.js](https://nodejs.org/) 18 or later and the Angular CLI (`npm install -g @angular/cli`)
- SQL Server (local or remote)

### Server

```bash
cd <server-folder>
dotnet restore
dotnet ef database update
dotnet run
```

### Client

```bash
cd <client-folder>
npm install
ng serve
```

The client runs at `http://localhost:4200`.

## Configuration

Set the database connection string and the JWT settings in `appsettings.json` (or in user secrets):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "<your SQL Server connection string>"
  },
  "Jwt": {
    "Key": "<a long, unique secret key>"
  }
}
```

<!-- Make sure the key names match your appsettings.json. Never commit real secrets. -->

## Access Control

| Role | Permissions |
|------|-------------|
| <Role 1> | <what this role can do> |
| <Role 2> | <what this role can do> |

## Author

Developed by **Yael Segal** ([yael8205](https://github.com/yael8205)).
