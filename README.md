# Motora

Motora is a workshop management platform for automotive repair businesses. It centralizes customer and vehicle records, appointments, vehicle check-ins, inspections, repair orders and amendments, technician work sessions and additional hours, invoicing and customer payments, parts and inventory, suppliers and purchases, employees, compensation, payroll, and reporting.

This repository is a monorepo containing the independently deployed Motora backend and frontend:

- **Backend** — containerized ASP.NET Core 8 Web API deployed to the existing Azure App Service.
- **Frontend** — Vue 3 single-page application deployed to Vercel.

## Demo

Watch a short walkthrough of the Motora application:

https://github.com/user-attachments/assets/3e70f9e4-a5e7-4efb-858e-084fd36973d8

## Project overview

| Area | Directory | Runtime / platform |
| --- | --- | --- |
| REST API | `Backend/` | .NET 8, Docker, Azure App Service (`motora-api`) |
| Web application | `Frontend/` | Vue 3, Vite, Vercel |
| Database schema | `Database/` | SQL Server scripts (Database-First) |
| CI/CD (backend) | `.github/workflows/azure-deploy.yml` | GitHub Actions, GHCR, Azure Web Apps Deploy |
| CI/CD (frontend) | Vercel Git integration | Vercel (project root: `Frontend/`) |

## Architecture

```text
                         ┌─────────────────────────────┐
                         │        Browser / PWA        │
                         └──────────────┬──────────────┘
                                        │ HTTPS
                                        ▼
                  ┌──────────────────────────────────────────┐
                  │ Vercel — Frontend/ (Vue 3 + Vite SPA)    │
                  │ https://motora.software                  │
                  │ https://www.motora.software              │
                  └──────────────────┬───────────────────────┘
                                     │ REST /api/*  (JWT Bearer)
                                     ▼
                  ┌──────────────────────────────────────────┐
                  │ Azure App Service — motora-api           │
                  │ Container: ghcr.io/islamtaleb11/         │
                  │            motora-api:<commit-sha>       │
                  │                                          │
                  │ PresentationLayer  (Controllers, API)    │
                  │ BusinessLayer      (Services, RBAC)      │
                  │ DataAccessLayer    (EF Core, Repositories)│
                  │ Shared             (Enums, shared types) │
                  └───────┬──────────────┬─────────────┬─────┘
                          │              │             │
                          ▼              ▼             ▼
                   SQL Server      Azure Blob      Brevo API /
                   (EF Core)       Storage         SMTP fallback
```

The backend follows a layered architecture:

- **PresentationLayer** — thin ASP.NET Core controllers, authentication/authorization configuration, middleware, Swagger.
- **BusinessLayer** — services, DTOs, authorization policies/permissions, email, blob storage integration.
- **DataAccessLayer** — EF Core `AppDbContext`, entities, repositories.
- **Shared** — shared enums and models.

## Technology stack

### Backend

- ASP.NET Core 8 Web API (`net8.0`)
- Entity Framework Core 8 with SQL Server
- JWT Bearer authentication with role/permission claims
- Permission-based authorization policies (RBAC)
- Swagger / OpenAPI (`Swashbuckle.AspNetCore`)
- BCrypt password hashing
- Brevo HTTP API for email with MailKit/SMTP fallback
- Azure Blob Storage for vehicle damage images (`Azure.Storage.Blobs`)

### Frontend

- Vue 3 (`<script setup>` SFCs)
- Vite 8
- Vue Router 4
- Pinia
- Axios
- Tailwind CSS 4
- npm (`package-lock.json` committed)

## Database

Motora follows a **Database-First** approach. The original schema is stored as an immutable baseline in [`Database/Scripts/Baseline/`](Database/Scripts/Baseline), and every future schema change is a numbered incremental update in [`Database/Scripts/Updates/`](Database/Scripts/Updates). Together they are the source of truth for the schema; EF Core migrations are not used. The baseline creates the `Motora` database with 59 tables, indexes, foreign keys, default constraints, and check constraints. An optional, idempotent script in [`Database/Scripts/Seed/SeedReferenceData.sql`](Database/Scripts/Seed/SeedReferenceData.sql) seeds canonical roles, vehicle lookups, and default payment methods; the baseline and update scripts remain schema-only.

### Database configuration

1. Install SQL Server 2019 or later (SQL Server 2022+ recommended) and connect with SSMS (or `sqlcmd`).

2. From the repository root, execute all baseline scripts in order, then every update script in `Database/Scripts/Updates/` in ascending version order (or run them in SSMS):

   ```powershell
   sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Baseline\01_CreateDatabase.sql
   sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Baseline\02_Tables.sql
   sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Baseline\03_ConstraintsAndIndexes.sql
   ```

   The `Updates/` folder currently has no SQL scripts. Run any future `Database\Scripts\Updates\V*.sql` files in ascending version order after the baseline. Then, optionally but recommended, seed the canonical reference data:

   ```powershell
   sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Seed\SeedReferenceData.sql
   ```

   Adjust `-S ".\SQLEXPRESS"` to match your SQL Server instance. The scripts target the database name `Motora`; if you choose a different local name, update `[Motora]` consistently in all baseline, seed, and update scripts before running them.

   Existing developers updating an older database must run only the missing update scripts and never rerun the baseline or already-applied updates.

3. Configure the backend connection string through `ConnectionStrings:DefaultConnection`. For local SQL Server Express with Windows authentication:

   ```powershell
   $env:ConnectionStrings__DefaultConnection = "Server=localhost\SQLEXPRESS;Database=Motora;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

   For SQL Server authentication, use placeholders and keep real credentials local:

   ```powershell
   $env:ConnectionStrings__DefaultConnection = "Server=<server>;Database=Motora;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
   ```

   `appsettings.json` includes a commented local connection-string example. The backend reads `ConnectionStrings:DefaultConnection` in `Backend/PresentationLayer/PresentationLayer/Program.cs` and does not run EF Core migrations or create the schema automatically. Do not commit real credentials to `appsettings*.json` or any tracked file.

The baseline scripts contain **schema only** (no seed/reference data). The optional seed script inserts the six `Roles` rows (`1 Pending`, `2 Admin`, `3 Manager`, `4 Mechanic`, `5 Receptionist`, `6 Accountant`), vehicle types, fuel types, default payment methods, vehicle companies, and vehicle models. It does **not** create an admin user. Before using registration, login, or features that depend on reference data, follow the [Initial and reference data](Database/README.md#initial-and-reference-data) steps in [`Database/README.md`](Database/README.md), including creating the first verified admin account. Tables such as part brands/categories, inspection items, services, and suppliers can be added through the app after admin login.

The baseline is immutable once published; never edit it for new features. Each future schema change must be a new `V###_Description.sql` update in `Database/Scripts/Updates/` with a matching entry in [`Database/Changelog.md`](Database/Changelog.md). See [`Database/README.md`](Database/README.md) for full SSMS setup steps, the fresh-install and existing-developer update workflows, version tracking, transaction/failure guidance, initial/reference data guidance, and the contributor workflow. The database folder contains no production data, credentials, or backup files.

## Repository structure

```text
Motora/
├── Database/
│   ├── README.md
│   ├── Changelog.md
│   └── Scripts/
│       ├── Baseline/
│       │   ├── 01_CreateDatabase.sql
│       │   ├── 02_Tables.sql
│       │   └── 03_ConstraintsAndIndexes.sql
│       ├── Seed/
│       │   └── SeedReferenceData.sql
│       └── Updates/
│           └── .gitkeep
├── Backend/
│   ├── Motora.slnx
│   ├── BusinessLayer/
│   ├── DataAccessLayer/
│   ├── PresentationLayer/
│   │   └── PresentationLayer/
│   │       ├── Controllers/
│   │       ├── Middleware/
│   │       ├── Program.cs
│   │       ├── appsettings.json
│   │       └── appsettings.Development.json
│   ├── Shared/
│   ├── Dockerfile
│   ├── .dockerignore
│   ├── motora.sql
│   └── BusinessLayer/Motora-Schema.sql
├── Frontend/
│   ├── src/
│   ├── public/
│   ├── package.json
│   ├── package-lock.json
│   ├── vite.config.js
│   ├── vercel.json
│   └── .env.example
├── .github/
│   └── workflows/
│       └── azure-deploy.yml
├── README.md
├── LICENSE
└── .gitignore
```

## Local development

### Prerequisites

- .NET SDK capable of building `net8.0` projects (the Docker image uses `mcr.microsoft.com/dotnet/sdk:8.0`)
- SQL Server 2019 or later for the backend database (SQL Server 2022+ recommended; see [`Database/README.md`](Database/README.md))
- Node.js and npm for the frontend
- Docker (optional, for container builds)

### Backend setup

1. Configure backend settings locally using environment variables or ASP.NET Core user secrets. Do not commit secrets to `appsettings*.json`.

   Minimum required for local development:

   ```powershell
   $env:ConnectionStrings__DefaultConnection = "Server=localhost\SQLEXPRESS;Database=Motora;Trusted_Connection=True;TrustServerCertificate=True;"
   $env:JwtOptions__SecurityKey = "<strong-random-signing-key>"
   $env:FrontendUrl = "http://localhost:5173"
   ```

   `appsettings.Development.json` sets `FrontendUrl` to `http://localhost:5173`. See [Database configuration](#database-configuration) for SQL Server authentication and the database setup steps.

2. Prepare the database by following [`Database/README.md`](Database/README.md): execute all scripts in `Database/Scripts/Baseline/` in order, then every script in `Database/Scripts/Updates/` in ascending version order. Optionally run `Database/Scripts/Seed/SeedReferenceData.sql` for canonical reference data, then create the first verified admin account as described in [Initial and reference data](Database/README.md#initial-and-reference-data).

3. Build and run the API:

   ```powershell
   dotnet build Backend/Motora.slnx
   dotnet run --project Backend/PresentationLayer/PresentationLayer/PresentationLayer.csproj
   ```

   The HTTP launch profile listens on `http://localhost:5267` and exposes Swagger in Development.

### Frontend setup

1. Install dependencies:

   ```bash
   cd Frontend
   npm ci
   ```

2. Create `Frontend/.env` from `Frontend/.env.example`:

   ```env
   VITE_API_URL=https://<your-backend-host>
   ```

   In development, Vite proxies `/api` to `VITE_API_URL` (see `Frontend/vite.config.js`). In production builds, Axios requests `${VITE_API_URL}/api` directly.

3. Start the dev server:

   ```bash
   npm run dev
   ```

   The app runs at `http://localhost:5173`.

4. Create a production build:

   ```bash
   npm run build
   ```

   Output is written to `Frontend/dist`.

## Environment variables

Use placeholders below when configuring environments. Real credentials belong only in local untracked `.env` files or the hosting platform's configuration/secrets.

### Backend (Azure App Service application settings)

ASP.NET Core maps double-underscore environment variables to configuration sections (`Section__Key`).

| Variable | Required | Purpose |
| --- | --- | --- |
| `ConnectionStrings__DefaultConnection` | Yes | SQL Server connection string used by EF Core. |
| `JwtOptions__SecurityKey` | Yes | Symmetric signing key for access tokens. |
| `JwtOptions__Issuer` | No | JWT issuer (default `Motora`; set in `appsettings.json`). |
| `JwtOptions__Audience` | No | JWT audience (default `Motora`; set in `appsettings.json`). |
| `JwtOptions__ExpiresInMinutes` | No | Access-token lifetime in minutes (default `15`). |
| `JwtOptions__RefreshTokenExpiresInMinutes` | No | Refresh-token lifetime in minutes (default `10080`). |
| `FrontendUrl` | Yes | Frontend origin used for CORS and email links, e.g. `https://motora.software`. |
| `BREVO_API_KEY` or `BrevoSettings__ApiKey` | Email | Brevo API key for transactional email. |
| `BrevoSettings__SenderEmail` | Email | Brevo sender email address. |
| `BrevoSettings__SenderName` | Email | Brevo sender display name. |
| `BrevoSettings__ApiUrl` | No | Brevo send endpoint (default `https://api.brevo.com/v3/smtp/email`). |
| `SmtpSettings__Host` | Fallback | SMTP host when Brevo API is not configured. |
| `SmtpSettings__Port` | Fallback | SMTP port (default `587`). |
| `SmtpSettings__Username` | Fallback | SMTP username. |
| `SmtpSettings__Password` | Fallback | SMTP password. |
| `SmtpSettings__FromEmail` | Fallback | SMTP sender email. |
| `SmtpSettings__FromName` | Fallback | SMTP sender name. |
| `Storage__Azure__ConnectionString` | Optional | Azure Blob Storage connection string for damage photos. |
| `Storage__Azure__ContainerName` | Optional | Private blob container name (default in `appsettings.json`: `vehicle-damage`). |
| `Storage__Azure__SasExpiryMinutes` | Optional | Lifetime of read SAS URLs in minutes (default `120`). |
| `ASPNETCORE_ENVIRONMENT` | Container | Runtime environment (`Production` set by Docker image). |
| `PORT` | Container | Runtime listening port consumed by the Docker entrypoint (defaults to `8080`). |

CORS allows `FrontendUrl`, `https://motora.software`, and `https://www.motora.software`.

### Frontend (Vercel environment variables)

| Variable | Required | Purpose |
| --- | --- | --- |
| `VITE_API_URL` | Yes (production) | Public backend origin without `/api`, e.g. `https://<your-backend-host>`. Injected at build time. Contains no secrets. |

Do not put server-side credentials in frontend environment variables; `VITE_*` values are exposed to browsers.

## Docker

The backend Dockerfile lives in `Backend/Dockerfile` and expects the build context to be `Backend/`:

```bash
docker build -f Backend/Dockerfile -t motora-api Backend
docker run --rm -p 8080:8080 --env-file .env motora-api
```

The container:

- Uses `mcr.microsoft.com/dotnet/sdk:8.0` for build and `mcr.microsoft.com/dotnet/aspnet:8.0` for runtime.
- Publishes `PresentationLayer/PresentationLayer/PresentationLayer.csproj`.
- Sets `ASPNETCORE_ENVIRONMENT=Production`.
- Exposes port `8080`.
- Starts with `dotnet PresentationLayer.dll --urls http://0.0.0.0:${PORT:-8080}`.

## Deployment architecture

### Backend — Azure App Service via GitHub Actions

`.github/workflows/azure-deploy.yml` runs only when files under `Backend/**` or the workflow file itself change on the `V1` branch (also manually dispatchable). It:

1. Builds the Docker image with build context `Backend/` and Dockerfile `Backend/Dockerfile`.
2. Pushes `ghcr.io/islamtaleb11/motora-api:${{ github.sha }}` to GitHub Container Registry using `GITHUB_TOKEN`.
3. Deploys that image to the existing Azure App Service `motora-api` using `AZURE_WEBAPP_PUBLISH_PROFILE`.

No Azure resources are created or modified by the workflow.

### Frontend — Vercel

Vercel deploys `Frontend/` independently from Azure:

- Vercel project **Root Directory**: `Frontend/`
- Framework preset: Vite (detected from `package.json`)
- Build command: `npm run build`
- Output directory: `dist`
- `Frontend/vercel.json` preserves SPA rewrites.
- Environment variable `VITE_API_URL` must point to the existing Azure backend origin.
- Existing custom domains (`motora.software`, `www.motora.software`) remain configured in the Vercel project.

Pushing documentation-only changes does not trigger the Azure workflow.

## GitHub configuration

### Required GitHub Secrets

| Secret | Used by |
| --- | --- |
| `AZURE_WEBAPP_PUBLISH_PROFILE` | Azure App Service deployment (`motora-api`) |

`GITHUB_TOKEN` is provided automatically by GitHub Actions and is used with `packages: write` to push to GHCR.

### Required Vercel configuration

- Root Directory: `Frontend/`
- Environment variable: `VITE_API_URL=https://<your-backend-host>`
- Custom domains: `motora.software` and `www.motora.software`

## Security notes

- `.env` and `.env.*` are ignored by Git; only `.env.example` templates are tracked.
- Never commit database passwords, JWT signing keys, Brevo keys, SMTP passwords, Azure credentials, storage connection strings, or publish profiles.
- Production secrets stay in Azure App Service application settings and GitHub Secrets.
- The frontend only receives public build-time configuration (`VITE_API_URL`).

## Contributing

Contributions are welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) for setup instructions, branch and commit conventions, coding guidelines, testing requirements, security rules, and the Pull Request review process. All Pull Requests should target the `V1` branch and must be reviewed and approved by a maintainer before merging.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE).
