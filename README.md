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

## Installation and configuration

Follow these steps in order to run Motora locally. Commands are written for Windows PowerShell with SQL Server Express and Windows authentication. On macOS/Linux, use your SQL Server instance and `export NAME="value"` instead of `$env:NAME = "value"`.

### Prerequisites

- **Git** to clone the repository.
- **SQL Server 2019 or later** (Express, Developer, Standard, or Enterprise; SQL Server 2022+ recommended) and **SQL Server Management Studio (SSMS)** and/or **`sqlcmd`**.
- **.NET 8 SDK** (`dotnet --version` reports `8.0.x`) to build and run the `net8.0` backend.
- **Node.js `^20.19.0 || >=22.12.0`** and npm for the frontend (required by Vite 8). Verify with `node --version` and `npm --version`.
- **Brevo account with an API key and a verified sender email** for the first account's verification email. Registration calls Brevo inside its database transaction and rolls back if delivery fails, so configure Brevo before registering (see [Step 3](#3-configure-the-backend) and [Step 6](#6-create-and-verify-the-first-admin-account)).
- **Optional:** Docker Desktop for container builds.
- **Optional:** an Azure Storage account and connection string for vehicle damage photos. The API runs without it.

> **Note:** `Backend/Motora.slnx` is the Visual Studio solution, but the `.slnx` CLI format requires .NET SDK 9.0.200 or later. The commands below build `PresentationLayer.csproj` directly and work with the .NET 8 SDK.

### 1. Clone the repository

```powershell
git clone https://github.com/IslamTaleb11/Motora.git
cd Motora
git checkout V1
```

### 2. Create and configure the database

Motora uses SQL Server **Database-First**: the SQL scripts are the schema source of truth, and the backend does not run EF Core migrations or create the schema automatically. In this step you will check SQL Server, run the baseline scripts, seed the reference data, and verify the result.

You can do this step with **SSMS** (graphical tool) **or** **`sqlcmd`** (command line). Both run the same SQL scripts in the same order. You do **not** need both; pick whichever you are more comfortable with.

#### 2.1 Make sure SQL Server is running

Install SQL Server 2019 or later (Express or Developer is fine for local development). Then open **PowerShell** and check which local SQL Server services exist and whether they are running:

```powershell
Get-Service *SQL* | Format-Table Name, Status
```

- `MSSQL$SQLEXPRESS` with `Status = Running` means the SQL Server Express instance is available at `.\SQLEXPRESS`.
- `MSSQLSERVER` with `Status = Running` means a default SQL Server instance is available at `.` or `localhost`.
- If the service exists but is stopped, start it from **Services** (`services.msc`) or run `Start-Service 'MSSQL$SQLEXPRESS'` in an **Administrator** PowerShell window.
- If no SQL Server service is listed, install SQL Server first and reopen PowerShell.

Next, make sure you have at least one of the two tools used below:

- **SSMS:** open **SQL Server Management Studio** from the Start menu. If it is not installed, install it from Microsoft's official page: <https://learn.microsoft.com/en-us/ssms/install/install>.
- **`sqlcmd`:** in PowerShell run `sqlcmd -?`. If the command is not recognized, either install Microsoft's `sqlcmd` utility or use SSMS for this step.

#### 2.2 Open the project files

**With `sqlcmd`:** the commands use relative paths such as `Database\Scripts\...`, so run them from the folder that contains `README.md` and the `Database`, `Backend`, and `Frontend` folders. For example:

```powershell
cd C:\path\to\Motora
Get-ChildItem
Test-Path Database\Scripts\Baseline\01_CreateDatabase.sql
```

`Test-Path` must print `True`. Do not run the commands from inside the `Frontend` folder.

**With SSMS:** no terminal setup is needed. Whenever a script path is mentioned below, use **File > Open > File** in SSMS and browse to that file inside your cloned `Motora` folder.

#### 2.3 Test the SQL Server connection

Before creating anything, confirm that your tool can connect to SQL Server.

**With `sqlcmd`:** for SQL Server Express with Windows authentication, run:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -Q "SELECT @@VERSION"
```

This prints the SQL Server version. If it fails, check that the service is running and use the right instance name:

- Use `-S "."` instead of `-S ".\SQLEXPRESS"` when connecting to a default instance.
- If your instance has a different name, replace `.\SQLEXPRESS` in every command in this step.
- For SQL Server authentication, replace `-E` with `-U <user> -P "<password>"`.
- `-S` is the server/instance, `-E` uses your Windows login, and `-C` trusts the local server certificate. The script commands below also use `-f 65001` (read files as UTF-8), `-b` (stop and return an error if the script fails), and `-i <file>` (run a script file).

**With SSMS:**

1. In the **Connect to Server** window, set **Server type** to **Database Engine**.
2. Enter the **Server name**: `.\SQLEXPRESS` for SQL Server Express, or `.` / `localhost` for a default instance.
3. Choose **Windows Authentication**, or choose **SQL Server Authentication** and enter your login and password.
4. Click **Connect**. If SSMS shows a certificate warning for your local server, allow/trust the certificate. When connected, your server appears in **Object Explorer** (if it is hidden, choose **View > Object Explorer**).

#### 2.4 Run the baseline scripts

The baseline consists of three scripts that must run **in this order**:

- `01_CreateDatabase.sql` creates the `Motora` database.
- `02_Tables.sql` creates the 59 baseline tables.
- `03_ConstraintsAndIndexes.sql` adds indexes, foreign keys, default constraints, and check constraints.

**With `sqlcmd`:** from the repository root, run these commands one at a time, and wait for each to finish without errors before starting the next:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -b -i Database\Scripts\Baseline\01_CreateDatabase.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -b -i Database\Scripts\Baseline\02_Tables.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -b -i Database\Scripts\Baseline\03_ConstraintsAndIndexes.sql
```

**With SSMS:**

1. With your server connected in **Object Explorer**, choose **File > Open > File** and open `Database\Scripts\Baseline\01_CreateDatabase.sql` from your cloned `Motora` folder.
2. If the query window is not connected, click **Connect** and connect to your instance (for example `.\SQLEXPRESS`).
3. Press **F5** (or click **Execute**). Wait for the script to finish and check the **Messages** tab for errors.
4. Repeat steps 1–3 for `02_Tables.sql` and then `03_ConstraintsAndIndexes.sql` in that order.
5. In **Object Explorer**, expand **Databases** and `Motora` > **Tables** to confirm the database and tables exist. If `Motora` is not listed, right-click **Databases** and choose **Refresh**.

Each baseline script includes `USE [Motora];`, so you do not need to select the database manually in SSMS. Do not skip `01_CreateDatabase.sql`, and do not continue to the next script if one reports an error.

#### 2.5 Apply incremental updates

Next, apply any published incremental updates in ascending version order. `Database/Scripts/Updates/` currently contains no update scripts, so there is nothing to run today.

**With `sqlcmd`:** this loop prints nothing and does nothing until update scripts exist (that is normal):

```powershell
Get-ChildItem Database\Scripts\Updates\V*.sql |
    Sort-Object Name |
    ForEach-Object {
        sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -b -i $_.FullName
    }
```

**With SSMS:** when update scripts are added later, open each `V###_*.sql` file in `Database\Scripts\Updates\` in ascending filename order with **File > Open > File** and press **F5** for each, just like the baseline scripts. Do not run anything from that folder today.

#### 2.6 Seed the reference data (recommended)

The optional seed script fills the canonical lookup data.

**With `sqlcmd`:** run this from the repository root:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -b -i Database\Scripts\Seed\SeedReferenceData.sql
```

**With SSMS:** open `Database\Scripts\Seed\SeedReferenceData.sql` with **File > Open > File**, make sure the query window is connected to your instance, and press **F5**. Check the **Messages** tab for errors.

The seed script is transactional and idempotent. It inserts only missing reference rows and is safe to rerun:

| Table | Rows seeded |
| --- | ---: |
| `Roles` | 6 (`1 Pending`, `2 Admin`, `3 Manager`, `4 Mechanic`, `5 Receptionist`, `6 Accountant`) |
| `VehicleTypes` | 5 |
| `FuelTypes` | 5 |
| `PaymentMethods` | 6 |
| `VehicleCompanies` | 123 |
| `VehicleModels` | 180 |

#### 2.7 Verify the database

The result should show 59 tables and 6 roles (or 0 roles if you skipped the seed step).

**With `sqlcmd`:** run this from the repository root:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -d Motora -Q "SET NOCOUNT ON; SELECT COUNT(*) AS TablesCount FROM sys.tables; SELECT COUNT(*) AS RolesCount FROM dbo.Roles;"
```

**With SSMS:** open a new query window connected to your instance (right-click your server in **Object Explorer** and choose **New Query**), paste this into the editor, and press **F5**:

```sql
USE [Motora];
SET NOCOUNT ON;
SELECT COUNT(*) AS TablesCount FROM sys.tables;
SELECT COUNT(*) AS RolesCount FROM dbo.Roles;
```

Read the values in the **Results** pane: `TablesCount` should be `59` and `RolesCount` should be `6` (or `0` if you skipped the seed step).

#### 2.8 Before moving on

- The baseline and seed scripts create **no user accounts** and no admin password. If you skip the seed script, populate the required lookup tables manually as described in [`Database/README.md`](Database/README.md#initial-and-reference-data).
- The scripts create and target the database name `[Motora]`. If you choose a different local database name, update `[Motora]` consistently in every baseline, seed, and update script before running them.
- Do **not** rerun `01_CreateDatabase.sql` when the `Motora` database already exists; it will fail. If you already have an older developer database with data you want to keep, follow the incremental update workflow in [`Database/README.md`](Database/README.md) instead of rerunning the baseline. For a throwaway local database only, delete the `Motora` database (right-click it in SSMS **Object Explorer** and choose **Delete**, or run `sqlcmd -S ".\SQLEXPRESS" -E -C -Q "DROP DATABASE [Motora];"`) and start again from `01_CreateDatabase.sql`.

### 3. Configure the backend

The backend reads settings from ASP.NET Core configuration. Environment variables override values in `appsettings.json` and `appsettings.Development.json`, so the same setting names work locally and on a deployed server, but they are configured in different places:

| Where the backend runs | Where to set the values |
| --- | --- |
| Local development on your machine | Environment variables in the **same PowerShell terminal** where you run `dotnet run` (commands below) |
| Deployed Azure App Service | The App Service's own environment variables / application settings (`Settings > Environment variables` in the Azure portal) |
| Docker container | `--env-file` or `-e` options on `docker run` (see [Docker](#docker)) |

The commands in this step configure your **local** backend. Open a PowerShell terminal at the repository root and set the variables there. PowerShell `$env:` values exist only for that terminal session, so they are not saved to the repository and must be set again if you open a new terminal.

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost\SQLEXPRESS;Database=Motora;Trusted_Connection=True;TrustServerCertificate=True;"
$env:FrontendUrl = "http://localhost:5173"

$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$keyBytes = New-Object byte[] 64
$rng.GetBytes($keyBytes)
$env:JwtOptions__SecurityKey = [Convert]::ToBase64String($keyBytes)
```

For SQL Server authentication, use placeholders and keep the real credentials local:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost\SQLEXPRESS;Database=Motora;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
```

`JwtOptions__SecurityKey` signs access tokens. The command above generates a new random key each session; you can also reuse a strong key stored in your local password manager. Never commit real keys or credentials to `appsettings*.json` or any tracked file.

If you do not want to retype local values in every new terminal, you can optionally save the same names as Windows user environment variables (search **Edit the system environment variables** in the Start menu, then reopen PowerShell). This stores them in your Windows user profile, so do it only on your own machine. Keeping the per-session `$env:` commands above is the recommended local approach.

Registration verification emails are sent through **Brevo** only. Configure these values before registering the first account:

```powershell
$env:BrevoSettings__ApiKey = "<brevo-api-key>"
$env:BrevoSettings__SenderEmail = "<verified-sender@example.com>"
$env:BrevoSettings__SenderName = "Motora"
$env:SmtpSettings__FromEmail = "<verified-sender@example.com>"
$env:SmtpSettings__FromName = "Motora"
```

- The sender email must be verified in Brevo.
- `BREVO_API_KEY` is accepted as a fallback for `BrevoSettings__ApiKey`.
- Registration calls Brevo before committing; if the key is missing or invalid, or Brevo rejects the sender, registration fails with an error and rolls back, leaving no user rows.
- `SmtpSettings__FromEmail` and `SmtpSettings__FromName` are used by password-reset and resend-verification emails when the Brevo key is configured. SMTP fallback settings (`SmtpSettings__Host`, `SmtpSettings__Port`, `SmtpSettings__Username`, `SmtpSettings__Password`) can be used for those emails, but they are **not** used by initial registration.

**Optional — Azure Blob Storage for damage photos.** The API starts without storage configured, but photo upload and read operations require it:

```powershell
$env:Storage__Azure__ConnectionString = "<azure-storage-connection-string>"
$env:Storage__Azure__ContainerName = "vehicle-damage"
$env:Storage__Azure__SasExpiryMinutes = "120"
```

Use an account-key based connection string so time-limited read SAS URLs can be generated. The private container is created on first use if it does not exist. See the [backend environment variables](#backend-environment-variables) table for defaults.

**For the deployed server:** Local PowerShell variables do **not** configure Azure. In the existing Azure App Service, add the same variable names and values under **Settings > Environment variables** (application settings) and save/restart the app. The deployed server runs with `ASPNETCORE_ENVIRONMENT=Production`, so it uses the server environment variables and the tracked `appsettings.json` defaults, not `appsettings.Development.json`. Keep production secrets only in Azure App Service settings, never in this repository.

### 4. Build and start the backend

From the repository root in the terminal where you set the backend variables:

```powershell
dotnet build Backend/PresentationLayer/PresentationLayer/PresentationLayer.csproj
dotnet run --project Backend/PresentationLayer/PresentationLayer/PresentationLayer.csproj --launch-profile http
```

The `http` launch profile sets `ASPNETCORE_ENVIRONMENT=Development` and listens on `http://localhost:5267`. Swagger is available in Development at `http://localhost:5267/swagger`. Leave this terminal running while you set up and use the frontend.

### 5. Configure and start the frontend

Open a second terminal and run:

```powershell
cd Frontend
npm ci
Copy-Item .env.example .env
```

Set `Frontend/.env` to the local backend origin:

```env
VITE_API_URL=http://localhost:5267
```

Use the backend origin only — no trailing slash and no `/api` path; Axios and the Vite proxy add `/api` themselves. In development, Vite proxies `/api` requests to `VITE_API_URL`, avoiding browser CORS. In a production build, Axios calls `${VITE_API_URL}/api` directly. `VITE_API_URL` is a public build-time value; never put secrets in `Frontend/.env` or any `VITE_*` variable. Restart the dev server after changing `.env`.

Start the Vite dev server:

```powershell
npm run dev
```

Open `http://localhost:5173`. To verify a production build, run `npm run build`; the output is written to `Frontend/dist`.

### 6. Create and verify the first admin account

With both the backend and frontend running:

1. Open `http://localhost:5173/register` and register the first account. The password must be at least 8 characters and contain uppercase and lowercase letters, a digit, and a special character.
2. Brevo sends a verification email. Open the link in that email; it loads `/verify-email` and confirms your address. Then sign in at `http://localhost:5173/login`.
3. New registrations receive the `Pending` role (`RoleId = 1`), which has no permissions. Promote the first user to `Admin` (`RoleId = 2`) locally with SSMS or `sqlcmd`:

   ```sql
   USE [Motora];

   UPDATE u
   SET EmailVerifiedAt = COALESCE(u.EmailVerifiedAt, SYSUTCDATETIME())
   FROM dbo.Users AS u
   WHERE u.Email = N'admin@example.com';

   UPDATE e
   SET RoleId = 2
   FROM dbo.Employees AS e
   INNER JOIN dbo.Users AS u ON u.Id = e.UserId
   WHERE u.Email = N'admin@example.com';
   ```

   Replace `admin@example.com` with the email you registered. The first statement also marks the email verified if the message did not arrive; use it only for local setup and never commit real emails or credentials.
4. Sign out and sign back in. The new access token contains the `Admin` role and permissions, so admin screens such as `/employees` and reference-data management become available.

No user accounts, passwords, or default admin credentials are committed to the repository. Use the admin account to create feature reference records that are not part of the optional seed script (for example part brands/categories, inspection items, services, and suppliers) through the app. See [`Database/README.md`](Database/README.md#initial-and-reference-data) for details.

### 7. Verify the installation

- `http://localhost:5267/swagger` loads the Swagger UI.
- `http://localhost:5173` loads the frontend, and browser network requests to `/api/*` reach the backend on port `5267`.
- The first account can register, verify its email, and sign in; after the SQL promotion and a fresh sign-in, admin-only screens load.

### Troubleshooting

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| Backend exits with `FrontendUrl is not configured` | `FrontendUrl` is missing from that terminal's configuration | Set `$env:FrontendUrl = "http://localhost:5173"` in the backend terminal and restart. |
| Authentication fails, or the backend reports a missing `JwtOptions:SecurityKey` | `JwtOptions__SecurityKey` is not set in the backend terminal | Set a strong random key in the same terminal and restart the backend. |
| Backend cannot connect to SQL Server or returns database errors | Wrong instance/credentials, missing database, or connection string not set in the backend terminal | Test with `sqlcmd -S ".\SQLEXPRESS" -E -C -d Motora -Q "SELECT 1"`, use the matching connection string in the same terminal, and restart. |
| Registration returns HTTP 500 and creates no rows | Brevo API key is missing/invalid, or the sender is not verified/rejected | Set `BrevoSettings__ApiKey` and `BrevoSettings__SenderEmail` in the backend terminal, verify the sender in Brevo, check the backend console, and retry. Failed registrations roll back. |
| Registration succeeds but the verification email does not arrive | Email filtered as spam, or sender delivery problem in Brevo | Check Brevo's delivery log and spam; if needed, mark `Users.EmailVerifiedAt` and promote the user with the SQL in [Step 6](#6-create-and-verify-the-first-admin-account), then sign in. |
| Login says `Please verify your email first` | The account's `Users.EmailVerifiedAt` is still `NULL` | Click the verification link, or set `EmailVerifiedAt` with the SQL in Step 6, then sign in again. |
| API returns `403 Email not verified` or permissions are missing after promotion | The existing token was issued before verification/promotion | Sign out and sign back in to get a fresh token; confirm the SQL updates affected the user's row. |
| Frontend cannot reach the API, or requests go to the hosted Azure backend | `VITE_API_URL` is not set to the local backend, or the dev server was not restarted | Set `VITE_API_URL=http://localhost:5267` in `Frontend/.env`, restart `npm run dev`, and keep the backend running. |
| `429 Too Many Requests` during auth requests | Authentication rate limits were hit | Wait and retry; avoid repeated rapid login, registration, or resend attempts. |
| `dotnet build Backend/Motora.slnx` fails with `MSB4068` or unrecognized `<Solution>` | The `.slnx` format is not supported by .NET 8 SDK | Use the `dotnet build` command targeting `PresentationLayer.csproj` from Step 4, or install .NET SDK 9.0.200 or later. |
| `npm ci` reports an unsupported Node.js version | Node.js is older than Vite 8 requires | Install Node.js `^20.19.0 || >=22.12.0`, reopen the terminal, and rerun `npm ci`. |

### Configuration reference

These tables list the settings used by the backend and frontend. Real credentials, keys, and connection strings belong only in untracked local configuration, environment variables, or hosting platform secrets.

#### Backend environment variables

ASP.NET Core maps double-underscore environment variables to configuration sections (`Section__Key`). Values from environment variables override `appsettings.json` and `appsettings.Development.json`. Set them in the same terminal as `dotnet run` for local development, in **Azure App Service > Settings > Environment variables** for the deployed server, or with `--env-file` / `-e` for Docker.

| Variable | Required | Purpose |
| --- | --- | --- |
| `ConnectionStrings__DefaultConnection` | Yes | SQL Server connection string used by EF Core. |
| `JwtOptions__SecurityKey` | Yes | Symmetric signing key for JWT access tokens (HMAC SHA-256). Use a long random value; never commit it. |
| `JwtOptions__Issuer` | No | JWT issuer (default `Motora`). |
| `JwtOptions__Audience` | No | JWT audience (default `Motora`). |
| `JwtOptions__ExpiresInMinutes` | No | Access-token lifetime in minutes (default `15`). |
| `JwtOptions__RefreshTokenExpiresInMinutes` | No | Refresh-token lifetime in minutes (default `10080`, seven days). |
| `FrontendUrl` | Yes | Frontend origin used for CORS and links in emails. Local Development default is `http://localhost:5173` (from `appsettings.Development.json`); the base default is `https://www.motora.software`. |
| `BrevoSettings__ApiKey` or `BREVO_API_KEY` | Required for registration | Brevo API key used for registration verification emails and password-reset/resend emails. `BREVO_API_KEY` is the flat environment-variable fallback. |
| `BrevoSettings__SenderEmail` | Required with Brevo | Verified Brevo sender email used for registration verification emails. Override the tracked default with your own verified sender. |
| `BrevoSettings__SenderName` | No | Sender display name for registration verification emails (default `Motora`). |
| `SmtpSettings__FromEmail` | Recommended with Brevo | Sender email used by password-reset/resend emails (both Brevo HTTP and SMTP paths). Set it to your verified sender. |
| `SmtpSettings__FromName` | No | Sender display name for password-reset/resend emails (default `Motora`). |
| `BrevoSettings__ApiUrl` | No | Brevo endpoint override used by password-reset/resend emails (default `https://api.brevo.com/v3/smtp/email`). |
| `SmtpSettings__Host` | Optional fallback | SMTP host for password-reset/resend emails when no Brevo API key is configured. Not used by initial registration. |
| `SmtpSettings__Port` | Optional fallback | SMTP port (default `587`, STARTTLS). |
| `SmtpSettings__Username` | Optional fallback | SMTP username. |
| `SmtpSettings__Password` | Optional fallback | SMTP password. |
| `Storage__Azure__ConnectionString` | Optional | Azure Storage connection string for vehicle damage photos. The API runs without it, but photo operations require it. |
| `Storage__Azure__ContainerName` | Optional | Private blob container name (default `vehicle-damage`). |
| `Storage__Azure__SasExpiryMinutes` | Optional | Lifetime of read SAS URLs in minutes (default `120`). |
| `ASPNETCORE_ENVIRONMENT` | Launch/container | `Development` enables Swagger and the local development settings. The local launch profiles set `Development`; the Docker image sets `Production`. |
| `PORT` | Container | Container listening port consumed by the Docker entrypoint (default `8080`). |

CORS allows `FrontendUrl`, `https://motora.software`, and `https://www.motora.software`.

#### Frontend environment variables

| Variable | Required | Purpose |
| --- | --- | --- |
| `VITE_API_URL` | Yes for local/production configuration | Public backend origin without `/api`, for example `http://localhost:5267` locally or `https://<your-backend-host>` in production. Injected at build time. Contains no secrets. |

Do not put server-side credentials in frontend environment variables; `VITE_*` values are exposed to browsers.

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
├── CONTRIBUTING.md
├── LICENSE
└── .gitignore
```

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

Motora follows a **Database-First** approach. The original schema is stored as an immutable baseline in [`Database/Scripts/Baseline/`](Database/Scripts/Baseline), and every future schema change is a numbered incremental update in [`Database/Scripts/Updates/`](Database/Scripts/Updates). Together they are the source of truth for the schema; EF Core migrations are not used.

- **`Scripts/Baseline/`** creates the `Motora` database schema: 59 tables, indexes, foreign keys, default constraints, and check constraints.
- **`Scripts/Updates/`** is reserved for numbered incremental scripts such as `V001_<Description>.sql`. There are currently no published update scripts.
- **`Scripts/Seed/SeedReferenceData.sql`** is an optional, transactional, idempotent script that seeds canonical reference rows (roles, vehicle lookups, and default payment methods). It does not create users or admin accounts and does not change the schema.

The baseline is immutable once published; never edit it for new features. Each future schema change must be a new numbered update in `Database/Scripts/Updates/` with a matching entry in [`Database/Changelog.md`](Database/Changelog.md). See [`Database/README.md`](Database/README.md) for full setup steps, the existing-developer update workflow, version tracking, transaction/failure guidance, initial/reference data guidance, and contributor rules. The database folder contains no production data, credentials, or backup files.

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
- No user accounts, admin passwords, or production data are included in the repository or SQL scripts.

## Contributing

Contributions are welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) for setup instructions, branch and commit conventions, coding guidelines, testing requirements, security rules, and the Pull Request review process. All Pull Requests should target the `V1` branch and must be reviewed and approved by a maintainer before merging.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE).
