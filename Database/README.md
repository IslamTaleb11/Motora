# Motora Database

Motora follows a **Database-First** approach. The SQL Server scripts in this folder are the source of truth for the database schema; Entity Framework Core migrations are not used.

Database changes use a **Baseline + Incremental SQL Updates** workflow:

- **`Scripts/Baseline/`** contains the original exported Motora database schema. It represents the initial database state and is immutable once published.
- **`Scripts/Updates/`** is reserved for numbered incremental update scripts, one per future schema change, applied in ascending version order. No incremental update scripts are published yet.
- **`Scripts/Seed/`** contains optional, idempotent reference-data seed scripts. They do not change the schema and are not version-tracked updates.

No production data, personal information, credentials, connection strings, or `.bak` backups are stored in this folder.

## Folder structure

```text
Database/
├── README.md
├── Changelog.md
└── Scripts/
    ├── Baseline/
    │   ├── 01_CreateDatabase.sql
    │   ├── 02_Tables.sql
    │   └── 03_ConstraintsAndIndexes.sql
    ├── Seed/
    │   └── SeedReferenceData.sql
    └── Updates/
        └── .gitkeep
```

`Updates/` currently contains no SQL update scripts; `.gitkeep` only keeps the folder in Git. Do not create placeholder updates. Future schema changes are added as `V001_<Description>.sql`, `V002_<Description>.sql`, and so on.

`Seed/SeedReferenceData.sql` is optional. It inserts canonical, non-sensitive reference rows (roles, vehicle lookups, and default payment methods) that the application expects, but it does not create users or admin accounts. It never modifies the baseline schema.

## Baseline vs. incremental updates

### Baseline

The baseline scripts create the original Motora schema: tables, columns, primary keys, unique constraints, indexes, default constraints, foreign keys, and check constraints from the exported schema. They were organized from a schema-only SSMS export and preserve the exported object definitions.

**Critical rule: once the baseline is published, never modify its contents for future schema changes.** The baseline always represents the original database state. For example, the baseline contains 59 tables and must continue to represent those 59 tables even after Motora grows to 60 or more tables; new tables are added by incremental updates, not by editing the baseline.

If a problem is discovered in the baseline after publication, correct it with a new incremental update script instead of silently changing the baseline.

### Incremental updates

Every future database schema change must be represented by a new file under `Scripts/Updates/`:

```text
Updates/
├── V001_<ShortDescription>.sql
├── V002_<ShortDescription>.sql
├── V003_<ShortDescription>.sql
└── V004_<ShortDescription>.sql
```

Each update file must:

- Use the next sequential three-digit version number and a short, descriptive name, for example `V001_AddVehicleRegistrationNumber.sql`.
- Contain only the SQL statements required for that specific change, plus the transaction handling and version-tracking record described below.
- Be applied after all earlier updates in numeric order.
- Never be modified or overwritten after publication. If a correction is needed, publish a new numbered update.

Do not add illustrative or placeholder changes to the real database. Add an update file only when a corresponding schema change is actually requested and reviewed.

## Baseline object summary

| Object type | Count | Location |
| --- | ---: | --- |
| Tables | 59 | `Scripts/Baseline/02_Tables.sql` |
| Columns | 394 | `Scripts/Baseline/02_Tables.sql` |
| Primary keys | 59 | `Scripts/Baseline/02_Tables.sql` (inline with tables) |
| Unique constraints | 39 | `Scripts/Baseline/02_Tables.sql` (inline with tables) |
| Non-constraint indexes | 22 (8 unique) | `Scripts/Baseline/03_ConstraintsAndIndexes.sql` |
| Default constraints | 61 | `Scripts/Baseline/03_ConstraintsAndIndexes.sql` |
| Foreign keys | 83 | `Scripts/Baseline/03_ConstraintsAndIndexes.sql` |
| Check constraints | 62 | `Scripts/Baseline/03_ConstraintsAndIndexes.sql` |
| Views | 0 | Not present in the source export |
| Stored procedures | 0 | Not present in the source export |
| Functions | 0 | Not present in the source export |
| Triggers | 0 | Not present in the source export |
| Seed/reference data in baseline | 0 rows | Baseline scripts contain no `INSERT` statements; the optional `Scripts/Seed/SeedReferenceData.sql` seeds canonical reference rows separately |

The export leaves some constraints unnamed (11 primary keys, 2 unique constraints, and 4 default constraints). They are preserved as unnamed in the baseline scripts, so SQL Server generates their names automatically when the scripts are executed.

## SQL Server requirements

- **SQL Server 2019 or later** (SQL Server 2022 or later recommended; the source database used compatibility level 160).
- SQL Server Express, Developer, Standard, or Enterprise editions are supported.
- The scripts use the instance's default data and log file locations. No hardcoded paths or instance names are required.

## Required tools

- A local SQL Server instance.
- **SQL Server Management Studio (SSMS)** and/or **`sqlcmd`** to execute the scripts.
- For running the backend after the database is ready: the [.NET SDK required by the backend](../README.md#prerequisites).

## Fresh installation (new developer)

A developer installing Motora for the first time must run the baseline once, then every incremental update in ascending version order:

```text
Fresh installation:

Baseline
   ↓
01_CreateDatabase.sql
   ↓
02_Tables.sql
   ↓
03_ConstraintsAndIndexes.sql
   ↓
Updates
   ↓
Every file in Scripts/Updates/ in ascending version order
   ↓
Optional reference data seed
   ↓
Scripts/Seed/SeedReferenceData.sql (recommended)
   ↓
Create the first admin account (see Initial and reference data)
   ↓
Ready to run Motora
```

The repository currently has no incremental update scripts. When update scripts are published under `Updates/`, apply every file in ascending numeric order after the baseline.

### Step-by-step setup with SSMS

1. Clone the repository.
2. Open SQL Server Management Studio and connect to your local SQL Server instance (for example `.\SQLEXPRESS` or `localhost`).
3. Verify that a `Motora` database does not already exist. If it does and you intend a fresh install, drop or rename it, or update the database name in the scripts as described below.
4. Execute the baseline scripts in this exact order, opening each file and running it with **F5**:
   1. `Scripts/Baseline/01_CreateDatabase.sql` — creates the `Motora` database and switches to it.
   2. `Scripts/Baseline/02_Tables.sql` — creates all 59 baseline tables, including identity columns, inline primary keys, and inline unique constraints.
   3. `Scripts/Baseline/03_ConstraintsAndIndexes.sql` — creates the non-constraint indexes, default constraints, foreign keys, and check constraints.
5. Execute every incremental script in `Scripts/Updates/` in ascending version order. No update scripts currently exist; when they are added, run each one in numeric order.
6. Optional but recommended: execute `Scripts/Seed/SeedReferenceData.sql` to insert the canonical roles, vehicle lookups, and default payment methods. If you skip it, you must populate the required tables manually as described in [Initial and reference data](#initial-and-reference-data).
7. Verify the schema:
   - In Object Explorer, `Motora` should show the 59 baseline tables.
   - If any update scripts exist, verify the objects added or changed by each update.
8. Configure and run the backend and frontend as described in the [root README](../README.md#installation-and-configuration). New users cannot register until the backend's Brevo email settings are configured; see [Initial and reference data](#initial-and-reference-data).
9. Once the application is running, create and verify the first admin account as described in [Initial and reference data](#initial-and-reference-data). The baseline and seed script do not create any user accounts.

The baseline scripts create and target the database name `Motora`. If you choose a different local database name, update `[Motora]` consistently in every baseline, seed, and update script before running them.

The baseline and update scripts are not general-purpose idempotent installers. Always run them in the documented order against the intended database. The optional seed script is idempotent and only inserts missing reference rows; it is safe to rerun, but it does not manage schema changes.

### Optional: execute from a terminal with `sqlcmd`

From the repository root, run the baseline files in order:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Baseline\01_CreateDatabase.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Baseline\02_Tables.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Baseline\03_ConstraintsAndIndexes.sql
```

Then run any update scripts in `Database\Scripts\Updates\` in ascending version order, and optionally seed the reference data:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Seed\SeedReferenceData.sql
```

Adjust `-S ".\SQLEXPRESS"` to match your local instance. The `-E` flag uses Windows authentication; use `-U` and `-P` for SQL Server authentication. After the scripts complete, configure and start the backend and frontend as described in the [root README](../README.md#installation-and-configuration), then create the first admin account using the steps in [Initial and reference data](#initial-and-reference-data).

## Updating an existing developer database

An existing developer already has an older Motora database and must not rebuild it. Updates are applied incrementally.

No incremental update scripts are currently published, so an existing database created from the baseline has no pending update scripts yet. The workflow below applies as soon as updates are added.

### Check the currently applied versions

Version tracking is planned through a simple `dbo.DatabaseVersion` table, but the baseline does not create this table and no version rows exist yet. Do not insert rows or invent version history for updates that were never published and applied.

When version tracking is introduced with a future update, query it to see applied versions:

```sql
USE [Motora];
SELECT Version, Description, AppliedAt
FROM dbo.DatabaseVersion
ORDER BY Version;
```

Compare the highest applied version with the files in `Scripts/Updates/`, then execute only the missing update scripts with higher version numbers, in ascending order. A database that predates version tracking must not be recreated or reinitialized by rerunning the baseline; follow the initialization instructions published with the update that introduces tracking.

### Example

Suppose your `DatabaseVersion` table contains versions 1, 2, and 3, and the repository releases `V004_AddSupplierPaymentTerms.sql` later:

- Execute **only** `V004_AddSupplierPaymentTerms.sql`.
- Do **not** recreate the database.
- Do **not** execute the baseline scripts again.
- Do **not** execute previously applied updates again.

The update script performs its schema change and inserts version 4 into `dbo.DatabaseVersion` in the same transaction.

### Transaction handling and failure recovery

- Back up your local development database before applying updates. Do not commit backup files, production data, or credentials to the repository.
- Update scripts use `SET XACT_ABORT ON` and wrap the schema change and version insert in one transaction. This keeps the schema change and version record together.
- If a statement fails, the transaction rolls back (including the version insert). Investigate the error, correct the local cause, and run the script again only after the failed transaction has rolled back.
- Do not manually insert a version row for a script that did not complete successfully.
- If a published update script itself has a defect, do not edit it or rewrite history. Publish a new numbered corrective update and document it in the changelog.

## Database version tracking

The intended workflow uses a simple `dbo.DatabaseVersion` table:

| Column | Type | Purpose |
| --- | --- | --- |
| `Version` | `INT NOT NULL PRIMARY KEY` | Numeric version of the applied update script (for example, `V004` records `4`). |
| `Description` | `NVARCHAR(255) NOT NULL` | Short description of the update. |
| `AppliedAt` | `DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()` | UTC timestamp when the version row was recorded. |

How it works once tracking is in use:

- Each update script inserts its own row into `dbo.DatabaseVersion` as part of the same transaction as its schema change.
- After `V001` executes successfully, version `1` is recorded.
- After `V002` executes successfully, version `2` is recorded.
- After `V003` executes successfully, version `3` is recorded.
- Developers can query the table to see which updates have already been applied and when.

SQL Server does **not** automatically discover or track SQL files executed from SSMS. The version table is updated only because each update script explicitly writes its version row. Initially, updates are executed manually in SSMS (or with `sqlcmd`), and the script records successful execution. A small runner that discovers `Updates/*.sql`, compares filenames with `DatabaseVersion`, and executes only pending scripts can be added later; no migration framework or EF Core migrations are introduced now.

### Current status and initialization

- **Current repository state:** `Updates/` contains no SQL scripts, and the baseline does not create `dbo.DatabaseVersion`. Existing and fresh baseline databases are identical, with no version rows.
- **Fresh installations:** run all baseline scripts, then every published incremental update in order. Do not invent version rows for updates that do not exist.
- **Existing baseline installations:** do not rerun the baseline or recreate the database. Apply only published incremental updates as they are released.
- **Future initialization:** when the first real incremental update is added, include explicit instructions (and SQL statements as appropriate) for initializing `dbo.DatabaseVersion` on both fresh and existing baseline installations as part of that approved change.
- **Version 0 / baseline:** the baseline is not an incremental update and is not stored as a version row.

## Backend connection string

After the database is created and all current updates are applied, configure the backend's `DefaultConnection` connection string. Do not commit real credentials to tracked files such as `appsettings.json` or `appsettings.Development.json`.

Example for a local SQL Server Express instance using Windows authentication:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost\SQLEXPRESS;Database=Motora;Trusted_Connection=True;TrustServerCertificate=True;"
```

If you use SQL Server authentication, use placeholders and keep your real credentials local:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=<server>;Database=Motora;User Id=<user>;Password=<password>;TrustServerCertificate=True;"
```

You can also use the equivalent JSON configuration shape with the literal backslash escaped:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=Motora;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

The backend reads `ConnectionStrings:DefaultConnection` in `Backend/PresentationLayer/PresentationLayer/Program.cs` and configures EF Core SQL Server from it. It does not apply EF Core migrations or create/update the schema automatically.

## Run the backend

From the repository root:

```powershell
dotnet build Backend/PresentationLayer/PresentationLayer/PresentationLayer.csproj
dotnet run --project Backend/PresentationLayer/PresentationLayer/PresentationLayer.csproj --launch-profile http
```

Building the startup project directly works with the .NET 8 SDK. `Backend/Motora.slnx` is the Visual Studio solution, but its `.slnx` CLI format requires .NET SDK 9.0.200 or later.

The HTTP launch profile sets `ASPNETCORE_ENVIRONMENT=Development`, listens on `http://localhost:5267`, and exposes Swagger at `/swagger`. For the full local setup including required JWT, email, and frontend configuration, see the [root README](../README.md#installation-and-configuration).

## Initial and reference data

The baseline export contains schema definitions only; it includes no `INSERT` statements. Running the baseline creates all 59 tables and constraints, but **no application rows**, and the optional seed script does not create users or admin accounts. A fresh installation must prepare the data below before the related features work.

### Seeded by the optional seed script

Run `Scripts/Seed/SeedReferenceData.sql` after the baseline (and any pending updates). It is transactional and idempotent: it inserts only missing rows and never updates or deletes existing rows.

| Table | Rows seeded | Notes |
| --- | ---: | --- |
| `Roles` | 6 | Exact IDs required by `RoleEnum`: `1 Pending`, `2 Admin`, `3 Manager`, `4 Mechanic`, `5 Receptionist`, `6 Accountant`. |
| `VehicleTypes` | 5 | `Car`, `Motorcycle`, `Van`, `Truck`, `Bus`. |
| `FuelTypes` | 5 | `Petrol`, `Diesel`, `LPG`, `Hybrid`, `Electric`. |
| `PaymentMethods` | 6 | `Cash`, `Bank Transfer`, `Credit Card`, `Debit Card`, `Mobile Payment`, `Cheque`. |
| `VehicleCompanies` | 123 | Canonical vehicle makes. |
| `VehicleModels` | 180 | Models mapped to their make and vehicle type. |

If you do not run the seed script, populate at least the six `Roles` rows and the vehicle lookup tables (`VehicleTypes`, `VehicleCompanies`, `VehicleModels`, `FuelTypes`) manually before using registration, login, or vehicle features. `VehicleModels` requires valid `CompanyId` and `VehicleTypeId` values.

### Required manually: first admin account

Neither the baseline nor the seed script creates a login. Registration creates an employee with `RoleId = 1 (Pending)`, and login requires an `Employees` row with a valid role plus a verified email (`Users.EmailVerifiedAt`). No API can bootstrap the first admin, so initialize it locally:

1. Configure the backend's Brevo settings (`BrevoSettings:ApiKey` or `BREVO_API_KEY`, `BrevoSettings:SenderEmail`, and a verified sender in Brevo) as described in the [root README](../README.md#3-configure-the-backend), then start the backend and frontend. Initial registration sends its verification email through Brevo inside the registration transaction; if Brevo is not configured or rejects the message, registration fails and rolls back without creating a user. The SMTP fallback is not used for initial registration.
2. With `Roles` populated and the app running, register the first user through the app or registration endpoint. This creates rows in `People`, `Users`, and `Employees`. Verify the email using the link sent by Brevo. If registration succeeded but the email did not arrive, mark it verified locally with the SQL below.
3. Sign in once to confirm the account works. New accounts have the `Pending` role (no permissions), so promote the employee to Admin (`RoleId = 2`) in SQL:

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

Replace `admin@example.com` with the email you registered. The first update is a local fallback for confirming the email manually. After the SQL updates, sign out and sign back in so the new JWT contains the `Admin` role and permissions. Use this only for local setup and never commit real credentials or personal data.

If you cannot configure Brevo, registration cannot create the first account. You would need to insert the `People`, `Users`, and `Employees` rows directly in SQL using a BCrypt password hash generated with the same `BCrypt.Net-Next` library used by `PasswordHasher`; no precomputed admin credentials or default password are provided in this repository.

### Feature reference data (admin can add after login)

These tables are not needed to boot or sign in, and their original data is test/placeholder data rather than canonical reference data. The admin can create records through the app's management screens/CRUD APIs after logging in; dependent features show empty states or disable saving until records exist.

| Table | Needed for |
| --- | --- |
| `PartBrands`, `PartCategories` | Creating and managing parts |
| `InspectionItems` | Vehicle inspections |
| `Services` | Repair orders and service selection |
| `Suppliers` | Parts purchases and supplier parts |

`PaymentMethods` is included in the optional seed script; if you skip that script, create payment methods through the app before using payments or payroll payments.

### Optional and fully transaction-generated tables

- `GeneralSettings` is optional: when empty, the backend falls back to `Africa/Algiers`, `dd/MM/yyyy`, `24h`, `USD`, and `km`; saving settings through the app creates the row.
- The remaining 44 tables are transactional/user-generated (customers, vehicles, appointments, check-ins, inspections, repair orders, parts/stock, payroll, payments, tokens, etc.) and need no seed rows.

Do not copy production data or personal information into this repository. If canonical, non-sensitive seed/reference data changes later, update the seed script or add a reviewed script under `Scripts/Seed/` and document it in [Changelog.md](Changelog.md); schema changes still require a numbered update script under `Scripts/Updates/`.

## Contributor workflow

Every database-related Pull Request must include:

1. The corresponding SQL update script under `Database/Scripts/Updates/`.
2. A changelog entry in `Database/Changelog.md`.
3. Any necessary backend changes (entities, `AppDbContext`, DTOs, validation, or API contracts).

Example: a contributor wants to add a new column to `Vehicles`. They must:

1. Modify their local database (or a disposable test database) to develop and verify the change.
2. Create a new incremental SQL script using the next available version number, for example `V001_AddVehicleRegistrationNumber.sql` (illustrative only; do not add it unless the column is actually requested). Include only the statements for that change, the transaction wrapper, and the version-tracking record once `dbo.DatabaseVersion` is initialized.
3. Add the corresponding changelog entry.
4. Update backend code if required.
5. Test the SQL script against a database created from the baseline and all previous updates, and also verify the full fresh-install chain from baseline through the new update.
6. Submit a Pull Request targeting the `V1` branch.

The contributor must **never** modify the published baseline to introduce a new feature. Never modify an already-published update script either; correct it with a new version.

### Writing a new update script

Use the next consecutive version number and create `Database/Scripts/Updates/V###_<ShortDescription>.sql`. Do not reuse, skip, or renumber published versions. There are currently no published update scripts, so the first real incremental change starts at `V001`.

Use this structure so the change and its version record succeed or fail together once `dbo.DatabaseVersion` exists:

```sql
USE [Motora];
GO

SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    -- SQL statements for this specific schema change.

    INSERT INTO dbo.DatabaseVersion (Version, Description)
    VALUES (1, N'Short description of the change');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
```

Replace the example version `1` and description with the actual next version, and ensure the `Version` value matches the `V###` filename. If version tracking has not been initialized yet, the approved update that introduces it must also create/initialize `dbo.DatabaseVersion` before the insert. If a change needs multiple batches, keep dependent statements in the correct order and ensure the version insert still runs only after all statements succeed; avoid leaving partial changes uncommitted or recording a version before the schema is complete.

## Changelog rules

- Every schema change must be recorded in [`Changelog.md`](Changelog.md).
- Add new entries at the top of the schema history; never delete or rewrite historical entries.
- Document the update script name and version, affected tables/columns/relationships/indexes/constraints, dependencies, compatibility notes, and rollback/recovery notes.
- A correction to a previously published update is a new update script with a new version and a new changelog entry that references the original.
- Do not introduce EF Core migrations; the SQL scripts remain the source of truth.

## Security and repository rules

- Never include production data, personal information, credentials, connection strings, environment files, or `.bak` backups in scripts, changelog entries, or commits.
- Keep seed/reference data scripts under `Database/Scripts/Seed/`, idempotent and transactional, with no users, credentials, or production data. Document seed scripts in `Changelog.md`; do not use them for schema changes.
- Preserve existing naming conventions, data types, constraints, and relationships unless an approved change requires modifying them.
- Pull Requests must target the `V1` branch and be reviewed and approved before merging.
