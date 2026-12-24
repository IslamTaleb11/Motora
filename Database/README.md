# Motora Database

Motora follows a **Database-First** approach. The SQL Server scripts in this folder are the source of truth for the database schema; EF Core migrations are not used. The scripts were organized from a schema-only SSMS export of the Motora database and preserve the exported table, column, key, foreign key, index, default, and check constraint definitions.

No production data, personal information, credentials, connection strings, or `.bak` backups are stored in this folder.

## Database object summary

| Object type | Count | Location |
| --- | ---: | --- |
| Tables | 59 | `Scripts/02_Tables.sql` |
| Columns | 394 | `Scripts/02_Tables.sql` |
| Primary keys | 59 | `Scripts/02_Tables.sql` (inline with tables) |
| Unique constraints | 39 | `Scripts/02_Tables.sql` (inline with tables) |
| Non-constraint indexes | 22 (8 unique) | `Scripts/03_ConstraintsAndIndexes.sql` |
| Default constraints | 61 | `Scripts/03_ConstraintsAndIndexes.sql` |
| Foreign keys | 83 | `Scripts/03_ConstraintsAndIndexes.sql` |
| Check constraints | 62 | `Scripts/03_ConstraintsAndIndexes.sql` |
| Views | 0 | No script created |
| Stored procedures | 0 | No script created |
| Functions | 0 | No script created |
| Seed/reference data | 0 rows | No `07_SeedData.sql` created |

The export leaves some constraints unnamed (11 primary keys, 2 unique constraints, and 4 default constraints). They are preserved as unnamed in the scripts, so SQL Server generates their names automatically when the scripts are executed.

## SQL Server requirements

- **SQL Server 2019 or later** (SQL Server 2022 or later recommended; the source database used compatibility level 160).
- SQL Server Express, Developer, Standard, or Enterprise editions are supported.
- The scripts use the instance's default data and log file locations. No hardcoded paths or instance names are required.

## Required tools

- A local SQL Server instance.
- **SQL Server Management Studio (SSMS)** to execute the scripts.
- Optional: `sqlcmd` if you prefer to run the scripts from a terminal.
- For running the backend after the database is ready: the [.NET SDK required by the backend](../README.md#prerequisites).

## Script execution order

Execute the files in `Scripts/` in numeric order. Do not rename or reorder them.

| Order | File | Purpose |
| ---: | --- | --- |
| 1 | `Scripts/01_CreateDatabase.sql` | Creates the `Motora` database using the SQL Server default file locations and switches to it. |
| 2 | `Scripts/02_Tables.sql` | Creates all 59 tables, including identity columns, inline primary keys, and inline unique constraints. |
| 3 | `Scripts/03_ConstraintsAndIndexes.sql` | Creates the non-constraint indexes, default constraints, foreign keys, and check constraints. |

`02_Tables.sql` must run before `03_ConstraintsAndIndexes.sql`; the indexes and constraints reference tables created in `02_Tables.sql`. Foreign keys are added after all tables exist, so table creation order is not dependency-sensitive. There are no dependent views, stored procedures, or functions.

The scripts create and target the database name `Motora`. If you want a different local database name, update `[Motora]` consistently in `01_CreateDatabase.sql`, `02_Tables.sql`, and `03_ConstraintsAndIndexes.sql` before running them.

The scripts are intended for a fresh database and are not idempotent. Running them again against the same database will fail on existing objects.

## Step-by-step setup with SSMS

1. Open SSMS and connect to your local SQL Server instance (for example `.\SQLEXPRESS` or `localhost`).
2. In Object Explorer, verify that a `Motora` database does not already exist. If it does, either drop/recreate it or change the database name in all three scripts as described above.
3. Open `Scripts/01_CreateDatabase.sql` and execute it with **F5**. Refresh the Databases node to confirm `Motora` was created.
4. Open `Scripts/02_Tables.sql` and execute it. The script includes `USE [Motora]`, so verify the query window is connected to `Motora`.
5. Open `Scripts/03_ConstraintsAndIndexes.sql` and execute it.
6. Refresh the `Motora` database in Object Explorer. Under **Tables**, you should see 59 tables.

### Optional: execute from a terminal with `sqlcmd`

From the repository root, run the files in order:

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\01_CreateDatabase.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\02_Tables.sql
sqlcmd -S ".\SQLEXPRESS" -E -C -f 65001 -i Database\Scripts\03_ConstraintsAndIndexes.sql
```

Adjust `-S ".\SQLEXPRESS"` to match your local instance. The `-E` flag uses Windows authentication; use the `-U` and `-P` options for SQL Server authentication instead.

## Backend connection string

After the database is created, configure the backend's `DefaultConnection` connection string. Do not commit real credentials to tracked files such as `appsettings.json` or `appsettings.Development.json`.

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

The backend reads `ConnectionStrings:DefaultConnection` in `Backend/PresentationLayer/PresentationLayer/Program.cs` and configures EF Core SQL Server from it. It does not apply EF Core migrations or create the schema automatically.

For the remaining backend and frontend setup steps, see the [root README](../README.md#local-development).

## Initial and reference data

The attached SSMS export contains schema definitions only; it includes no `INSERT` statements. Therefore:

- The database created by `01_CreateDatabase.sql` through `03_ConstraintsAndIndexes.sql` contains the schema for the same database structure, but no application rows.
- Categories such as roles, payment methods, vehicle types, fuel types, or other reference records are not seeded by the scripts.
- Do not copy production data or personal information into this repository.
- If the project later adopts canonical, non-sensitive seed/reference data, add it as `Scripts/07_SeedData.sql` after review and document it in [Changelog.md](Changelog.md). Until then, create only the local data you need for development.

## Contributing database changes

Database scripts are the source of truth, not EF Core migrations.

1. Discuss or open an issue before making a schema change so the data model and compatibility impact can be reviewed.
2. Update the relevant script under `Database/Scripts/` directly (or add the next numbered script if a new object category is introduced) rather than generating EF Core migrations.
3. Preserve existing object names, data types, constraints, and relationships unless the change explicitly requires otherwise. Do not silently modify or remove existing objects to make a script run.
4. Add an entry for every schema change in [Changelog.md](Changelog.md), including tables, columns, relationships/foreign keys, indexes, and constraints.
5. Test from a fresh database: run `01_CreateDatabase.sql`, `02_Tables.sql`, and `03_ConstraintsAndIndexes.sql` in order and verify the result in SSMS.
6. If a change affects the backend entities, `AppDbContext`, DTO validation, or API contracts, update those in the same Pull Request and describe any required local database changes.
7. Never commit production data, personal information, credentials, connection strings, environment files, or database backups. Pull Requests must target the `V1` branch and be reviewed and approved before merging.
