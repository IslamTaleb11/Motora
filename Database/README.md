# Motora Database

Motora follows a **Database-First** approach. The SQL Server scripts in this folder are the source of truth for the database schema; Entity Framework Core migrations are not used.

Database changes use a **Baseline + Incremental SQL Updates** workflow:

- **`Scripts/Baseline/`** contains the original exported Motora database schema. It represents the initial database state and is immutable once published.
- **`Scripts/Updates/`** contains numbered incremental update scripts, one per schema change, applied in ascending version order.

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
    └── Updates/
        └── V001_CreateDatabaseVersion.sql
```

`Updates/` currently contains only `V001_CreateDatabaseVersion.sql`, which creates the version-tracking table. Do not create placeholder update files. Future schema changes are added as `V002_<Description>.sql`, `V003_<Description>.sql`, and so on.

## Baseline vs. incremental updates

### Baseline

The baseline scripts create the original Motora schema: tables, columns, primary keys, unique constraints, indexes, default constraints, foreign keys, and check constraints from the exported schema. They were organized from a schema-only SSMS export and preserve the exported object definitions.

**Critical rule: once the baseline is published, never modify its contents for future schema changes.** The baseline always represents the original database state. For example, the baseline contains 59 tables and must continue to represent those 59 tables even after Motora grows to 60 or more tables; new tables are added by incremental updates, not by editing the baseline.

If a problem is discovered in the baseline after publication, correct it with a new incremental update script instead of silently changing the baseline.

### Incremental updates

Every future database schema change must be represented by a new file under `Scripts/Updates/`:

```text
Updates/
├── V001_CreateDatabaseVersion.sql
├── V002_<ShortDescription>.sql
├── V003_<ShortDescription>.sql
└── V004_<ShortDescription>.sql
```

Each update file must:

- Use the next sequential three-digit version number and a short, descriptive name, for example `V002_AddVehicleRegistrationNumber.sql`.
- Contain only the SQL statements required for that specific change, plus the transaction handling and `DatabaseVersion` record described below.
- Be applied after all earlier updates in numeric order.
- Record its own version in `dbo.DatabaseVersion` in the same transaction as the schema change.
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
| Seed/reference data | 0 rows | No seed script exists |
| Version tracking | 1 table | `Scripts/Updates/V001_CreateDatabaseVersion.sql` |

The export leaves some constraints unnamed (11 primary keys, 2 unique constraints, and 4 default constraints). They are preserved as unnamed in the baseline scripts, so SQL Server generates their names automatically when the scripts are executed.

## SQL Server requirements

- **SQL Server 2019 or later** (SQL Server 2022 or later recommended; the source database used compatibility level 160).
- SQL Server Express, Developer, Standard, or Enterprise editions are supported.
- The scripts use the instance's default data and log file locations. No hardcoded paths or instance names are required.

## Required tools

- A local SQL Server instance.
- **SQL Server Management Studio (SSMS)** to execute the scripts.
- Optional: `sqlcmd` if you prefer to run scripts from a terminal.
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
V001
   ↓
V002
   ↓
V003
   ↓
Ready to run Motora
```

The example lists `V002` and `V003` to show where future updates fit. The repository currently contains only `V001_CreateDatabaseVersion.sql`; apply every file present in `Updates/` in ascending numeric order.

### Step-by-step setup with SSMS

1. Clone the repository.
2. Open SQL Server Management Studio and connect to your local SQL Server instance (for example `.\SQLEXPRESS` or `localhost`).
3. Verify that a `Motora` database does not already exist. If it does and you intend a fresh install, drop or rename it, or update the database name in the baseline and update scripts as described below.
4. Execute the baseline scripts in this exact order, opening each file and running it with **F5**:
   1. `Scripts/Baseline/01_CreateDatabase.sql` — creates the `Motora` database and switches to it.
   2. `Scripts/Baseline/02_Tables.sql` — creates all 59 baseline tables, including identity columns, inline primary keys, and inline unique constraints.
   3. `Scripts/Baseline/03_ConstraintsAndIndexes.sql` — creates the non-constraint indexes, default constraints, foreign keys, and check constraints.
5. Execute every incremental script in `Scripts/Updates/` in ascending version order:
   1. `Scripts/Updates/V001_CreateDatabaseVersion.sql` — creates `dbo.DatabaseVersion` and records version 1.
   2. Any future `V002_...sql`, `V003_...sql`, ... files in numeric order.
6. Verify the schema and version:
   - In Object Explorer, `Motora` should show the 59 baseline tables plus `dbo.DatabaseVersion`.
   - Run:

     ```sql
     USE [Motora];
     SELECT Version, Description, AppliedAt
     FROM dbo.DatabaseVersion
     ORDER BY Version;
     ```

7. Configure your own local backend connection string as described in [Backend connection string](#backend-connection-string).
8. Build and run the backend as described in [Run the backend](#run-the-backend).

The baseline scripts create and target the database name `Motora`; the update script also uses `USE [Motora]`. If you choose a different local database name, update `[Motora]` consistently in every baseline and update script before running them.

The baseline scripts and update scripts are not general-purpose idempotent installers. Always run them in the documented order against the intended database.

### Optional: execute from a terminal with `sqlcmd`

From the repository root, run the files in order:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Baseline\01_CreateDatabase.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Baseline\02_Tables.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Baseline\03_ConstraintsAndIndexes.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\Updates\V001_CreateDatabaseVersion.sql
```

Then run any additional update scripts in `Updates/` in ascending version order. Adjust `-S ".\SQLEXPRESS"` to match your local instance. The `-E` flag uses Windows authentication; use `-U` and `-P` for SQL Server authentication.

## Updating an existing developer database

An existing developer already has an older Motora database and must not rebuild it. Updates are applied incrementally.

### Check the currently applied versions

If the database was created before `DatabaseVersion` existed, it has the baseline schema but no version table. Apply `V001_CreateDatabaseVersion.sql` once to create the tracking table and record version 1. Do not recreate the database or rerun the baseline scripts.

Once `dbo.DatabaseVersion` exists, query it:

```sql
USE [Motora];
SELECT Version, Description, AppliedAt
FROM dbo.DatabaseVersion
ORDER BY Version;
```

Compare the highest applied version with the files in `Scripts/Updates/`, then execute only the missing update scripts with higher version numbers, in ascending order.

### Example

Suppose your `DatabaseVersion` table contains versions 1, 2, and 3, and the repository releases `V004_AddSupplierPaymentTerms.sql` later:

- Execute **only** `V004_AddSupplierPaymentTerms.sql`.
- Do **not** recreate the database.
- Do **not** execute the baseline scripts again.
- Do **not** execute `V001`, `V002`, or `V003` again.

The update script performs its schema change and inserts version 4 into `dbo.DatabaseVersion` in the same transaction.

### Transaction handling and failure recovery

- Back up your local development database before applying updates. Do not commit backup files, production data, or credentials to the repository.
- Update scripts use `SET XACT_ABORT ON` and wrap the schema change and `DatabaseVersion` insert in one transaction. This keeps the schema change and version record together.
- If a statement fails, the transaction rolls back (including the version insert). Investigate the error, correct the local cause, and run the script again only after the failed transaction has rolled back.
- Do not manually insert a version row for a script that did not complete successfully.
- If a published update script itself has a defect, do not edit it or rewrite history. Publish a new numbered corrective update and document it in the changelog.

## Database version tracking

`dbo.DatabaseVersion` is a simple table created by `V001_CreateDatabaseVersion.sql`:

| Column | Type | Purpose |
| --- | --- | --- |
| `Version` | `INT NOT NULL PRIMARY KEY` | Numeric version of the applied update script (for example, `V002` records `2`). |
| `Description` | `NVARCHAR(255) NOT NULL` | Short description of the update. |
| `AppliedAt` | `DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()` | UTC timestamp when the version row was recorded. |

How it works:

- Each update script inserts its own row into `dbo.DatabaseVersion` as part of the same transaction as its schema change.
- After `V001` executes successfully, version `1` is recorded.
- After `V002` executes successfully, version `2` is recorded.
- After `V003` executes successfully, version `3` is recorded.
- Developers can query the table to see which updates have already been applied and when.

SQL Server does **not** automatically discover or track SQL files executed from SSMS. The version table is updated only because each update script explicitly writes its version row. Initially, updates are executed manually in SSMS (or with `sqlcmd`), and the script records successful execution. A small runner that discovers `Updates/*.sql`, compares filenames with `DatabaseVersion`, and executes only pending scripts can be added later; no migration framework or EF Core migrations are introduced now.

### Initializing version tracking

- **Fresh installation:** run all baseline scripts, then run `V001_CreateDatabaseVersion.sql` and every later update in order. `V001` creates `dbo.DatabaseVersion` and records version 1.
- **Existing installation from the original baseline:** apply `V001_CreateDatabaseVersion.sql` once. It creates `dbo.DatabaseVersion` and records version 1 without touching the existing tables. Do not rerun the baseline.
- **Existing installation with manual untracked changes:** treat those changes as local drift, review them against the published updates, and reconcile them before applying pending updates. Do not invent version history or insert version rows for scripts that were never published and applied.
- **Version 0 / baseline:** the baseline is not an incremental update and is not stored as a version row. `DatabaseVersion` tracks incremental update scripts only; every installation is expected to have the baseline before applying updates.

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
dotnet build Backend/Motora.slnx
dotnet run --project Backend/PresentationLayer/PresentationLayer/PresentationLayer.csproj
```

The HTTP launch profile listens on `http://localhost:5267` and exposes Swagger in Development. For the frontend setup, see the [root README](../README.md#local-development).

## Initial and reference data

The baseline export contains schema definitions only; it includes no `INSERT` statements. Therefore:

- Running the baseline and `V001` creates the database schema and version table, but no application rows.
- Categories such as roles, payment methods, vehicle types, fuel types, or other reference records are not seeded by the scripts.
- A fresh database needs at least the `Roles` rows (`1 Pending`, `2 Admin`, `3 Manager`, `4 Mechanic`, `5 Receptionist`, `6 Accountant`) and an initial admin user before registration, login, and full workflows work.
- Do not copy production data or personal information into this repository.
- If the project later adopts canonical, non-sensitive seed/reference data, add it through a new numbered update script or a separately reviewed seed script, and document it in [Changelog.md](Changelog.md).

## Contributor workflow

Every database-related Pull Request must include:

1. The corresponding SQL update script under `Database/Scripts/Updates/`.
2. A changelog entry in `Database/Changelog.md`.
3. Any necessary backend changes (entities, `AppDbContext`, DTOs, validation, or API contracts).

Example: a contributor wants to add a new column to `Vehicles`. They must:

1. Modify their local database (or a disposable test database) to develop and verify the change.
2. Create a new incremental SQL script using the next available version number, for example `V002_AddVehicleRegistrationNumber.sql` (illustrative only; do not add it unless the column is actually requested). Include only the statements for that change, the transaction wrapper, and the `DatabaseVersion` insert.
3. Add the corresponding changelog entry.
4. Update backend code if required.
5. Test the SQL script against a database created from the baseline and all previous updates, and also verify the full fresh-install chain from baseline through the new update.
6. Submit a Pull Request targeting the `V1` branch.

The contributor must **never** modify the published baseline to introduce a new feature. Never modify an already-published update script either; correct it with a new version.

### Writing a new update script

Use the next consecutive version number and create `Database/Scripts/Updates/V###_<ShortDescription>.sql`. Do not reuse, skip, or renumber published versions. The next available version after the current repository state (`V001`) is `V002`.

Use this structure so the change and its version record succeed or fail together:

```sql
USE [Motora];
GO

SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    -- SQL statements for this specific schema change.

    INSERT INTO dbo.DatabaseVersion (Version, Description)
    VALUES (2, N'Short description of the change');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
```

Replace the example version `2` and description with the actual next version, and ensure the `Version` value matches the `V###` filename. If a change needs multiple batches, keep dependent statements in the correct order and ensure the version insert still runs only after all statements succeed; avoid leaving partial changes uncommitted or recording a version before the schema is complete.

## Changelog rules

- Every schema change must be recorded in [`Changelog.md`](Changelog.md).
- Add new entries at the top of the schema history; never delete or rewrite historical entries.
- Document the update script name and version, affected tables/columns/relationships/indexes/constraints, dependencies, compatibility notes, and rollback/recovery notes.
- A correction to a previously published update is a new update script with a new version and a new changelog entry that references the original.
- Do not introduce EF Core migrations; the SQL scripts remain the source of truth.

## Security and repository rules

- Never include production data, personal information, credentials, connection strings, environment files, or `.bak` backups in scripts, changelog entries, or commits.
- Preserve existing naming conventions, data types, constraints, and relationships unless an approved change requires modifying them.
- Pull Requests must target the `V1` branch and be reviewed and approved before merging.
