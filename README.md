# HotelFlow — Hotel Management REST API

HotelFlow is a hotel management backend API built with **C# and ASP.NET Core Web API (.NET 10)**. It models core hotel operations including room and guest management, reservations, staff authentication, role-based authorization, and room cleaning workflows.

**Project status:** Portfolio project under active development.

## Features

### Room management
- List rooms and retrieve a room by ID.
- Create and update room records.
- Update room status.
- Complete a cleaning workflow and return a room to the available state, subject to validation.

### Guest management
- List guests and retrieve a guest by ID.
- Create guest records.

### Reservation management
- List reservations and retrieve a reservation by ID.
- Create reservations after validating guest, room, date range, room status, and overlapping active reservations.
- Update reservation status with transition checks.
- Check guests in and out.
- On check-out, move the room to the cleaning state.

### Authentication and authorization
- ASP.NET Core Identity for staff accounts and role management.
- JWT Bearer authentication.
- Role-based access for **Admin**, **Reception**, and **Housekeeping**.
- Admin-only staff creation for Reception and Housekeeping roles.
- An authenticated current-user endpoint.
- Password policy requiring at least 12 characters, uppercase and lowercase letters, a digit, and a non-alphanumeric character.
- Development-only Swagger UI with Bearer token authorization support.

## Technology stack
- C#
- .NET 10 / ASP.NET Core Web API
- Entity Framework Core 10
- Microsoft SQL Server
- ASP.NET Core Identity
- JWT Bearer Authentication
- Swagger / OpenAPI

## Role overview
| Role | Main permissions |
|---|---|
| Admin | Manage rooms, guests, reservations, and staff |
| Reception | Create rooms, guests, and reservations; manage reservation status and check-in/check-out |
| Housekeeping | View rooms and manage room status and cleaning completion |

Authorization is enforced through controller and action-level authorization attributes.

## Main API areas
| Area | Purpose |
|---|---|
| /api/Auth | Staff login, staff creation, current-user information |
| /api/Rooms | Room listing, creation, update, status and cleaning workflow |
| /api/Guests | Guest listing, retrieval and creation |
| /api/Reservations | Reservation listing, creation, status updates, check-in and check-out |

## Getting started

### Prerequisites
- .NET 10 SDK
- Microsoft SQL Server
- Git
- EF Core CLI (for database migrations)

### 1. Clone the repository

    git clone https://github.com/HelinBora/HotelFlow.git
    cd HotelFlow

### 2. Configure secrets
Configure these values through .NET User Secrets or environment variables:

- ConnectionStrings:DefaultConnection
- Jwt:Key
- Jwt:Issuer
- Jwt:Audience
- AdminUser:Email
- AdminUser:Password

Do not commit database credentials, administrator passwords, JWT signing keys, or real access tokens.

### 3. Apply database migrations

    dotnet ef database update --project HotelFlow.API

### 4. Run the API

    dotnet run --project HotelFlow.API

In the current local launch configuration, Swagger UI is available at http://localhost:5043/swagger. The address may differ depending on the launch profile.

## Authentication flow
1. Send a POST request to /api/Auth/login with staff credentials.
2. Copy the returned accessToken.
3. In Swagger UI, select **Authorize** and provide the Bearer token.
4. Call endpoints permitted for the authenticated user's role.

The initial Admin account and the three roles are seeded from configuration at application startup. Set the initial administrator credentials securely before running the application.

## Reservation workflow
A reservation request validates that the guest and room exist, the check-out date is later than the check-in date, the selected room is not in maintenance, and no overlapping Pending, Confirmed, or CheckedIn reservation exists for the same room.

Check-in requires a confirmed reservation, a valid stay date, and an available room. Check-out marks the reservation as completed and moves the room into cleaning. Housekeeping can complete cleaning to make the room available again.

## Current development notes
The repository contains API controllers, DTOs, an Entity Framework Core data context, migrations, Identity seeding, and JWT configuration.

Further development and hardening areas include automated integration tests, concurrency-safe reservation creation, richer validation and error handling, deployment configuration, and operational documentation.

**Developer:** [Helin Bora](https://github.com/HelinBora)  
**Repository:** [HelinBora/HotelFlow](https://github.com/HelinBora/HotelFlow)