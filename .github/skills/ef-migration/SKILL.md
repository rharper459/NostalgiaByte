---
name: ef-migration
description: >
  Guides the complete EF Core migration workflow for the JMAC DAL project —
  creating, applying, verifying, and rolling back migrations against the MySQL
  database. Use when asked to add a column, create a table, rename a field,
  or fix a migration issue.
---

# EF Core Migration — JMAC

This skill handles all EF Core migration tasks in the JMAC solution. Migrations live in `DAL/Migrations/`. The startup project is `SapereAPI/WebAPI.csproj`. MySQL is the target database via Pomelo.

## Before doing anything — check current state

Run this first to see what is pending:
```bash
cd dotnet-api
dotnet ef migrations list --project DAL/DAL.csproj --startup-project SapereAPI/WebAPI.csproj
```

If there are existing unapplied migrations, apply them before creating a new one. Never create a migration on top of unapplied ones — the schema state will be wrong.

## Creating a migration

```bash
dotnet ef migrations add {MigrationName} \
  --project DAL/DAL.csproj \
  --startup-project SapereAPI/WebAPI.csproj
```

**Naming convention:** Use PascalCase, describe the change specifically.
- `AddInvoiceTable` ✓
- `AddClientPhoneColumn` ✓
- `Migration1` ✗
- `Update` ✗

After creating, always open and review the generated `Up()` and `Down()` methods before applying. Check:
- Does `Down()` correctly reverse `Up()`? EF sometimes generates incorrect rollback code for column renames.
- Are nullable columns defined correctly? MySQL is strict about `NOT NULL` defaults.
- Does the migration touch any existing data? If yes, add a `migrationBuilder.Sql()` call to handle data migration before altering the column.

## Applying to development database

```bash
dotnet ef database update \
  --project DAL/DAL.csproj \
  --startup-project SapereAPI/WebAPI.csproj
```

In Development, the API also auto-applies pending migrations on startup — but always apply explicitly during development so you see any errors immediately rather than at startup.

## Rolling back

To roll back to a specific migration:
```bash
dotnet ef database update {PreviousMigrationName} \
  --project DAL/DAL.csproj \
  --startup-project SapereAPI/WebAPI.csproj
```

To remove the last migration from disk (only if it has NOT been applied to the database yet):
```bash
dotnet ef migrations remove \
  --project DAL/DAL.csproj \
  --startup-project SapereAPI/WebAPI.csproj
```

**Never `migrations remove` a migration that has already been applied to any shared or production database.** Create a new reversing migration instead.

## Seed data awareness

After adding a migration that modifies a table that the seeder populates (`seed --mode Minimal` or `Full`), check `SapereAPI/` for the seeder class and update it to match the new schema. Seeding will fail on a clean database reset if entity constructors or required fields change.

## Production rules
- Production refuses to start if there are pending migrations — never deploy with unapplied migrations.
- Production migrations must be reviewed and approved in a PR before merging to the deploy branch.
- If a migration is destructive (drops a column or table), confirm data has been archived or migrated before applying.

## Troubleshooting

**"No database provider has been configured"** — you are running the EF command from the wrong project. Always specify both `--project` (DAL) and `--startup-project` (SapereAPI).

**"An error occurred while accessing the IWebHost"** — the API cannot start. Usually a missing environment variable or Docker service not running. Start MySQL, smtp4dev, and Azurite containers first.

**"Table already exists"** — the migration was already applied manually or the database was seeded from a different state. Run `dotnet ef migrations list` to compare applied vs file state.
