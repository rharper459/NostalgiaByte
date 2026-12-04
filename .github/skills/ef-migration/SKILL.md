---
name: ef-migration
description: Guide EF Core migrations for NostalgiaByte's SQL Server database. Use when adding or changing persisted entities, creating migrations, or investigating migration issues.
---

# EF Core Migrations

The DAL project owns migrations in `NostalgiaByte.API/src/NostalgiaByte.DAL/Migrations/`; the startup project is `NostalgiaByte.API/src/NostalgiaByte.Api/`. Use the local EF tool and commands in the [README](../../../README.md#add-a-migration).

## Inspect and create

Inspect the model, existing migration files and snapshot, and intended target database. Preserve migrations that may have been shared or applied. Do not assume unapplied migrations must be applied before generating another.

From `NostalgiaByte.API`, use the local tool to inspect migration files without connecting to a database:

```sh
dotnet tool run dotnet-ef migrations list --no-connect --project src/NostalgiaByte.DAL --startup-project src/NostalgiaByte.Api
```

To check applied versus pending migrations, omit `--no-connect` only after identifying the intended database and confirming that connecting to it is appropriate.

Use a descriptive PascalCase name such as `AddManufacturerWebsite`; restore the local tool if needed and create the migration using the README command. Review `Up`, `Down`, and the snapshot for data loss, reversibility, renames, nullability, defaults, indexes, and relationships. Plan explicit data migration where existing rows need transformation.

## Apply, verify, and roll back

Database updates, rollbacks, resets, and seeding can change or destroy data. Obtain explicit authorization for the target database before running them; never assume a development database may be reset. Normal API startup also applies pending migrations.

- When authorized, apply using the README's `database update` command. Prefer verifying upgrades and, where practical, rollback against an isolated database. Check affected seeders and repeatability when changing seeded data.
- To roll back, use `dotnet tool run dotnet-ef database update PreviousMigrationName --project src/NostalgiaByte.DAL --startup-project src/NostalgiaByte.Api` from `NostalgiaByte.API`, only after assessing data loss and obtaining authorization.
- Do not remove or rewrite a migration already applied to a shared database; create a new corrective migration instead. For an unshared, unapplied last migration, review the target and use `dotnet tool run dotnet-ef migrations remove --project src/NostalgiaByte.DAL --startup-project src/NostalgiaByte.Api` only when appropriate.
- Report commands, target, results, and unverified behavior. For destructive changes, confirm data has been backed up or migrated before applying.

## Troubleshooting

- Missing provider or startup errors: verify both project arguments, the SQL Server connection configuration, local tool, and SDK. Avoid exposing connection-string secrets.
- Existing table or unexpected pending migrations: compare the migration files and target database's migration history; investigate the discrepancy rather than resetting or editing history automatically.
