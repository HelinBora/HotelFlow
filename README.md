\# HotelFlow — Hotel Management REST API



HotelFlow is a backend-focused hotel management API built with ASP.NET Core. It provides room and guest management, reservation workflows, staff authentication, and role-based authorization.



\## Features



\- \*\*Room management:\*\* Create, list, retrieve, and update rooms.

\- \*\*Guest management:\*\* Manage guest records.

\- \*\*Reservation management:\*\* Create reservations and manage reservation statuses.

\- \*\*Availability validation:\*\* Prevent overlapping reservations for the same room.

\- \*\*Check-in and check-out:\*\* Support reservation lifecycle operations.

\- \*\*Room cleaning workflow:\*\* Update room status after cleaning.

\- \*\*Authentication:\*\* JWT-based staff login.

\- \*\*Authorization:\*\* Role-based access for Admin, Reception, and Housekeeping.

\- \*\*API documentation:\*\* Swagger UI with JWT authorization support.



\## Tech Stack



\- C#

\- .NET 10 / ASP.NET Core Web API

\- Entity Framework Core

\- Microsoft SQL Server

\- ASP.NET Core Identity

\- JWT Bearer Authentication

\- Swagger / OpenAPI



\## Roles and Permissions



| Role | Main permissions |

|---|---|

| Admin | Manage rooms, guests, reservations, and staff |

| Reception | Handle guest and reservation operations; access room information |

| Housekeeping | View rooms and manage cleaning-related room statuses |



Authorization is enforced through API policies and role attributes.



\## Getting Started



\### Prerequisites



\- .NET 10 SDK

\- Microsoft SQL Server

\- Git



\### Setup



1\. Clone the repository:



&#x20;  ```bash

&#x20;  git clone https://github.com/HelinBora/HotelFlow.git

&#x20;  cd HotelFlow

&#x20;  ```



2\. Configure the database connection string and JWT settings using .NET User Secrets or environment variables. Do not commit credentials or signing keys.



3\. Apply the Entity Framework Core migrations, if they are not applied automatically by the application:



&#x20;  ```bash

&#x20;  dotnet ef database update --project HotelFlow.API

&#x20;  ```



4\. Run the API:



&#x20;  ```bash

&#x20;  dotnet run --project HotelFlow.API

&#x20;  ```



5\. Open Swagger UI at the local URL shown in the application output, typically:



&#x20;  `http://localhost:5043/swagger`



\## Authentication



1\. Send a `POST` request to `/api/Auth/login` with staff credentials.

2\. Copy the `accessToken` returned by the API.

3\. Click \*\*Authorize\*\* in Swagger UI and enter the token.

4\. Call the endpoints allowed for the authenticated user's role.



Never publish real passwords, access tokens, or JWT signing keys.



\## Main API Areas



| Area | Purpose |

|---|---|

| `/api/Auth` | Staff login, staff management, and current-user information |

| `/api/Rooms` | Room listing and room management |

| `/api/Guests` | Guest management |

| `/api/Reservations` | Reservation creation and lifecycle operations |



See the Swagger documentation for the available operations and request schemas.



\## Project Goals



This project demonstrates practical backend development skills, including REST API design, relational data access, authentication, authorization, validation, and reservation conflict handling.



\## Status



Portfolio project — under active development.



