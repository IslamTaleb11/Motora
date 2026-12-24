# Database Changelog

This file records changes to the Motora SQL Server database schema and the scripts under `Database/Scripts/`. Because Motora is Database-First, every schema Pull Request must include a corresponding entry here.

## How to document schema changes

- Add a new entry at the top of the log for each change; do not rewrite or delete older entries.
- Use the format below. Keep entries factual and concise.
- Add the changelog entry in the same Pull Request as the SQL script change.
- Document all affected objects, not just the main change. For example, adding a table also requires documenting its primary key, indexes, foreign keys, defaults, and check constraints.
- Specify the script file(s) changed and the execution order. If a new script is added, use the next sequential number and state where it runs in the order.
- Mention compatibility or deployment considerations: nullable/default requirements for existing rows, backfills, dependent views/procedures/functions, and rollback or manual steps.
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

### Entry template

```markdown
## YYYY-MM-DD - Short descriptive title

- **PR / Issue:** #<number> (optional)
- **Scripts:** `Database/Scripts/<file>.sql`
- **Change type:** New table / New column / Relationship / Index / Constraint / Other
- **Summary:** What changed and why.
- **Tables and columns:** Exact names, types, nullability, defaults, and backfill notes.
- **Relationships and constraints:** Foreign keys, unique/check/default constraints, and index changes.
- **Dependencies and execution order:** Any scripts or objects that must run before/after this change.
- **Compatibility / rollback notes:** Impact on existing databases and how to apply or revert locally.
```

## Schema history

### 2026-12-24 - Initial database schema baseline

- **Scripts:** `Database/Scripts/01_CreateDatabase.sql`, `Database/Scripts/02_Tables.sql`, `Database/Scripts/03_ConstraintsAndIndexes.sql`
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
