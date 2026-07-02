# Dynamic Form System

A backend-configurable form engine built on .NET 10 / ASP.NET Core. Every field — label, input type, validation rule, default value, dropdown options — is driven by database configuration and fetched by the frontend at runtime. Adding or changing a field requires only a config/DB change, never a frontend redeploy.

- [ ] **Auto-migrate on startup.** Migrations were run manually during development. Add the snippet below to `Program.cs` so a fresh clone gets its schema automatically — otherwise the evaluator's database will be empty.
- [ ] **Check the connection string key name.** `docker-compose.yml` overrides `ConnectionStrings:DefaultConnection`. If your `appsettings.json` uses a different key, update that line in `docker-compose.yml` to match.
- [ ] **Check for `dotnet user-secrets`.** If the JWT signing key or connection string live in user-secrets rather than `appsettings.json`, they won't be in the repo or the Docker image at all. Move any value the app needs at runtime into `appsettings.json` (fine for a take-home eval) or add it as an environment variable in `docker-compose.yml`.
- [ ] **Note your login flow** in the [Authentication](#authentication) section below — how the evaluator gets a JWT (seeded user vs. register endpoint).

## Tech Stack

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core 10 (SQL Server provider)
- JWT Bearer authentication, passwords hashed with BCrypt.Net
- Swagger / OpenAPI via Swashbuckle
- Vanilla HTML/CSS/JS frontend, served from `wwwroot` by the API itself
- SQL Server 2022 (via Docker) — no local install needed


## Quick Start (Docker — recommended)

**Prerequisites:** [Docker Desktop](https://www.docker.com/products/docker-desktop/) and Git. Nothing else — no .NET SDK, no SQL Server, no Node.

```bash
git clone https://github.com/saurav-ashu/DynamicFormSystem.git
cd DynamicFormSystem
docker compose up --build
```

## Use credentials
Username - admin

Password - Admin@123

First run takes ~30–60 seconds (SQL Server initializing + API building). Once it's up:

| What | URL |
|---|---|
| App (dynamic form) | http://localhost:8080 |
| Swagger UI | http://localhost:8080/swagger |

To stop:
```bash
docker compose down
```
To stop **and** wipe the database (fresh start next time):
```bash
docker compose down -v
```

### What's running

| Service | Container name | Port | Purpose |
|---|---|---|---|
| `api` | dynamicform-api | 8080 | Web API + static frontend (wwwroot) |
| `sqlserver` | dynamicform-sqlserver | 1433 | SQL Server 2022, Developer edition |

The two containers share a Docker network; the API connects to the database using the hostname `sqlserver`, not `localhost`. Data persists in a named volume (`sqlserver-data`) across restarts, until you run `down -v`.

---

## Authentication

Protected routes require a JWT bearer token.

<!-- TODO: fill in however your app actually issues the first token, e.g.: -->
1. `POST /api/auth/register` with a username/password to create a user, **or** use the seeded account: `[username] / [password]`
2. `POST /api/auth/login` to receive a token
3. In Swagger, click **Authorize** and paste `Bearer <token>`

---

## API Overview

Full request/response schemas are in Swagger (`/swagger`). Summary:

### `GET /api/form-config`
Returns the field definitions for a form — type, label, validation rules, default values, dropdown options, display order.

### `POST /api/form-submit`
Accepts submitted values keyed by field id. Validates server-side against the same rules the config exposes. Returns `200` with a record id on success, or `400` with a structured list of field-level errors.

---

## Database Schema

<!-- TODO: adjust table/column names below to match your actual Data/Entities classes if they differ -->

| Table | Purpose |
|---|---|
| `FormDefinitions` | One row per form (id, title, version) |
| `FormFields` | Field definitions per form: label, type, order, required flag, default value |
| `FieldOptions` | Dropdown options, linked to a field |
| `FieldValidationRules` | Validation rules (maxLength, regex, etc.), linked to a field |
| `FormSubmissions` | Submitted form data |

Migrations live in `DynamicFormSystem.Api/Data/Migrations`.

---

## Project Structure

```
DynamicFormSystem.sln
└── DynamicFormSystem.Api/
    ├── Controllers/       # API endpoints
    ├── Data/
    │   ├── Entities/       # EF Core entity classes
    │   ├── AppDbContext.cs
    │   └── Migrations/
    ├── DTOs/               # Request/response models
    ├── Services/           # Business logic
    ├── Validation/         # Server-side validation rules
    ├── wwwroot/            # Frontend (HTML/CSS/JS)
    ├── Dockerfile
    └── DynamicFormSystem.Api.csproj
├── docker-compose.yml
└── README.md
```

---

## Running Without Docker (alternative)

If you'd rather run it directly, you'll need the .NET 10 SDK and a SQL Server instance.

```bash
cd DynamicFormSystem.Api
dotnet restore

# Point ConnectionStrings:DefaultConnection in appsettings.json (or
# appsettings.Development.json) at your SQL Server instance, then:
dotnet ef database update

dotnet run
```
The app listens on the port shown in the console output (check `launchSettings.json`).

---

## Troubleshooting

- **Port already in use (8080 or 1433):** something else on your machine is using it. Either stop that process, or change the left-hand side of the port mapping in `docker-compose.yml` (e.g. `"8081:8080"`) and connect on the new port.
- **`sqlserver` container unhealthy / API can't connect:** check `docker compose logs sqlserver`. SQL Server occasionally needs longer than the default healthcheck window on first pull — rerun `docker compose up` once the image has finished downloading.
- **`docker: command not found`:** Docker Desktop isn't installed, or isn't running. Open the Docker Desktop app and wait for it to say "running" before retrying.
- **Windows users:** Docker Desktop requires WSL2. If prompted, follow Docker's setup wizard to enable it — it's a one-time step.

---

## Evaluation Checklist Mapping

| Requirement | Where |
|---|---|
| Fully dynamic form, zero hardcoded fields | `wwwroot/` fetches `GET /api/form-config` and renders from it |
| SQL schema with versioning | `Data/Entities/`, `Data/Migrations/` |
| Server + client validation | `Validation/`, plus inline JS validation in `wwwroot/` |
| JWT-protected routes | `Services/` (auth), `[Authorize]` attributes in `Controllers/` |
| Swagger/OpenAPI | `/swagger` once running |
| Runs locally in <15 min | `docker compose up --build` |
