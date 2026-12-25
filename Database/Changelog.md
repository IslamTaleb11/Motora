# Database Changelog

This file records changes to the Motora SQL Server database schema and the scripts under `Database/Scripts/`. Because Motora is Database-First, every schema Pull Request must include:

1. The corresponding incremental SQL update script under `Database/Scripts/Updates/`.
2. A changelog entry in this file.
3. Any necessary backend changes.

## Baseline and incremental updates

- **Baseline:** `Database/Scripts/Baseline/` contains the original exported Motora schema (`01_CreateDatabase.sql`, `02_Tables.sql`, `03_ConstraintsAndIndexes.sql`). It represents the original database state and is the starting point for every installation.
- **Incremental updates:** `Database/Scripts/Updates/` is reserved for numbered scripts such as `V001_<Description>.sql`. Each script represents one specific future schema change and, once version tracking is initialized, records its version in `dbo.DatabaseVersion`. No incremental update scripts are currently published.
- **Baseline is immutable:** Once published, baseline scripts must never be modified to introduce new schema changes. The baseline must continue to reproduce the original schema even as Motora adds tables, columns, indexes, or constraints. Problems discovered in the baseline are corrected with a new update script, not by silently editing the baseline.
- **Published updates are immutable:** Never modify or overwrite an update script that has already been published. If a correction is needed, publish a new numbered update script that references the original and document it with a new changelog entry.
- **Numbering:** Use `V###_ShortDescription.sql` with the next consecutive three-digit number, starting at `001` for the first published update (`V001`, `V002`, `V003`, ...). Never reuse, skip, or renumber published version numbers. Zero padding keeps files in numeric order when sorted.
- **Applying updates:** Fresh installations run all baseline scripts in order, then every published update in ascending version order. Existing installations query `dbo.DatabaseVersion` (once version tracking is initialized) and run only the missing higher-version update scripts. They must not recreate the database, rerun the baseline, or rerun already-applied updates. See [`README.md`](README.md) for the complete installation and update workflow.
- **Version tracking:** Developers initially run scripts manually in SSMS or with `sqlcmd`. Once version tracking is in use, each update script inserts its own row into `dbo.DatabaseVersion` in the same transaction as its schema change. SQL Server does not automatically track executed SQL files, and no migration framework or EF Core migrations are used. Automatic update execution may be added later. Do not insert version rows or invent history for updates that do not exist.
- **No invented history:** Do not insert version rows for scripts that were never published or applied. Do not add placeholder or illustrative schema changes to the repository.
- **Optional seed scripts:** `Database/Scripts/Seed/` contains non-schema, idempotent reference-data scripts. They are not versioned updates and do not change the schema; document them in the schema history as seed/reference data entries. Never include users, credentials, personal data, production data, or schema changes in seed scripts.

## How to document schema changes

- Add a new entry at the top of the schema history section for each schema change; do not rewrite or delete older entries.
- Use the format below. Keep entries factual and concise.
- Add the changelog entry in the same Pull Request as the SQL update script.
- Document all affected objects, not just the main change. For example, adding a table also requires documenting its primary key, indexes, foreign keys, defaults, and check constraints.
- Specify the update script file and version number. State dependencies and whether the script runs after a specific earlier version.
- Mention compatibility or recovery considerations: nullable/default requirements for existing rows, backfills, dependent views/procedures/functions, and rollback or manual steps.
- For corrections to previously published changes, create a new update script with the next version, document why the correction is needed, and reference the original version. Never rewrite or delete the original entry or script.
- Never include production data, personal information, credentials, connection strings, or `.bak` files in a changelog entry or script.
- Keep existing names, data types, constraints, and relationships unless the change explicitly requires modifying them. Do not introduce EF Core migrations.

### What to include for each change type

| Change | Document |
| --- | --- |
| New table | Table name, purpose, columns with data types/nullability/identity, primary key, unique constraints, foreign keys, indexes, and defaults. |
| New column | Table, column name, data type/length, nullability, default value, whether existing rows need a backfill, and whether the change is additive or breaking. |
| Changed/removed column | Old and new definition, reason, data-migration/backfill impact, and affected application code or scripts. |
| Relationship / foreign key | Child table and column(s), parent table and column(s), delete/update behavior, and whether the constraint is trusted/enabled. |
| Index | Index name, table, key columns and sort order, uniqueness, filter predicate if any, and the query or constraint need it supports. |
| Unique/check/default constraint | Constraint name if defined, table and column(s), exact expression, and behavior for existing rows. |
| View / stored procedure / function | Object name, parameters/columns, dependent objects, and execution order after the tables and constraints it needs. |
| Seed/reference data | Script name, purpose, and confirmation that it contains only non-sensitive reference data. |
| Version tracking | Table definition, columns, constraints, and how fresh and existing installations initialize it. |

### Entry template

```markdown
### YYYY-MM-DD - Short descriptive title

- **Version:** V### (omit for baseline or process-only entries)
- **PR / Issue:** #<number> (optional)
- **Scripts:** `Database/Scripts/Updates/V###_Description.sql`
- **Change type:** New table / New column / Relationship / Index / Constraint / Correction / Other
- **Summary:** What changed and why.
- **Tables and columns:** Exact names, types, nullability, defaults, and backfill notes.
- **Relationships and constraints:** Foreign keys, unique/check/default constraints, and index changes.
- **Dependencies and execution order:** Any scripts or objects that must run before/after this change.
- **Compatibility / rollback notes:** Impact on existing databases, initialization steps for fresh/existing installations, and how to recover or correct the change.
```

## Schema history

### 2026-12-25 - Add optional reference data seed script

- **Version:** Not a versioned schema update (seed/reference data only)
- **Scripts:** `Database/Scripts/Seed/SeedReferenceData.sql`
- **Change type:** Seed/reference data
- **Summary:** Added an optional, idempotent script for canonical, non-sensitive reference data required by the application. It inserts only missing rows and never updates or deletes existing data. It does not create admin users, passwords, or application data.
- **Tables and columns:**
  - `Roles`: inserts `1 Pending`, `2 Admin`, `3 Manager`, `4 Mechanic`, `5 Receptionist`, `6 Accountant` using `IDENTITY_INSERT`, matching `RoleEnum` IDs. Fails and rolls back if conflicting IDs/names already exist.
  - `VehicleTypes`: inserts `Car`, `Motorcycle`, `Van`, `Truck`, `Bus`.
  - `FuelTypes`: inserts `Petrol`, `Diesel`, `LPG`, `Hybrid`, `Electric`.
  - `PaymentMethods`: inserts `Cash`, `Bank Transfer`, `Credit Card`, `Debit Card`, `Mobile Payment`, `Cheque` with `IsActive = 1` and UTC `CreatedAt`.
  - `VehicleCompanies`: inserts 123 vehicle makes by unique `CompanyName`.
  - `VehicleModels`: inserts 180 models mapped to their make and vehicle type by name; existing `(CompanyId, ModelName)` pairs are skipped.
- **Relationships and constraints:** `VehicleModels.CompanyId` and `VehicleModels.VehicleTypeId` are resolved from the inserted or existing `VehicleCompanies` and `VehicleTypes` rows. Existing unique constraints and role foreign keys are respected; existing rows are never overwritten.
- **Dependencies and execution order:** Run after the baseline scripts and any published incremental updates. Optional for fresh installations; the schema does not depend on it. Not a version-tracking update and must not insert into `dbo.DatabaseVersion`.
- **Compatibility / rollback notes:** Re-runnable on local databases; wrapped in one transaction with `SET XACT_ABORT ON` and rollback on error. It contains no production data, personal information, credentials, or `.bak` files. To undo manually, remove only the seeded rows that are not referenced by application data.
- **Follow-up required:** The first verified admin account (`People`, `Users`, `Employees`) must still be created locally as documented in `Database/README.md`; feature reference data such as `PartBrands`, `PartCategories`, `InspectionItems`, `Services`, and `Suppliers` can be added through the app after admin login.

### 2026-12-24 - Initial database schema baseline

- **Scripts:** `Database/Scripts/Baseline/01_CreateDatabase.sql`, `Database/Scripts/Baseline/02_Tables.sql`, `Database/Scripts/Baseline/03_ConstraintsAndIndexes.sql`
- **Source:** Schema-only SSMS export of the Motora database.
- **Change type:** Initial baseline.
- **Summary:** Organized the exported schema into a portable, ordered set of scripts for new local SQL Server environments.
- **Objects included:**
  - 59 tables with 394 columns.
  - 59 primary keys and 39 unique constraints, defined inline with the tables.
  - 22 non-constraint indexes (8 unique) in `03_ConstraintsAndIndexes.sql`.
  - 61 default constraints, 83 foreign keys, and 62 check constraints in `03_ConstraintsAndIndexes.sql`.
  - No views, stored procedures, functions, or seed/reference data were present in the export.
- **Dependencies and execution order:** Run `01_CreateDatabase.sql`, then `02_Tables.sql`, then `03_ConstraintsAndIndexes.sql`. All foreign keys, indexes, defaults, and checks depend on the tables created in `02_Tables.sql`; there are no views, procedures, or functions with additional dependencies.
- **Notes:**
  - The original export used a hosting-specific database name, hardcoded local file paths, server-specific database options, and deployment-specific database users. Those were not included; `01_CreateDatabase.sql` creates a portable local `Motora` database using the instance defaults.
  - Unnamed primary keys, unique constraints, and default constraints from the export remain unnamed so SQL Server generates their names automatically.
  - The export contained no `INSERT` data, so no `07_SeedData.sql` or other seed script was created.
  - No production data, personal information, credentials, or `.bak` backup files are included.
