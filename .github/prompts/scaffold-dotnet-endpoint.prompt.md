---
agent: agent
description: Scaffold a NostalgiaByte API resource using the existing entity, repository, service, controller, and authorization patterns.
---

# Scaffold .NET API Endpoint

Ask for the resource name, fields, relationships, validation rules, access requirements, and deletion behavior if they are not clear. Treat existing catalog reads as public and mutations as permission-protected unless the request specifies otherwise.

Follow the manufacturer resource as a starting point; adapt it to the requested contract rather than assuming every resource needs identical CRUD operations.

1. Add the entity in `NostalgiaByte.API/src/NostalgiaByte.DAO/` and EF configuration in `NostalgiaByte.API/src/NostalgiaByte.DAL/Configurations/`. Follow the existing UTC timestamp and soft-delete conventions when applicable.
2. Add repository interface and implementation in `NostalgiaByte.API/src/NostalgiaByte.DAL/Repositories/`. Use cancellation tokens, exclude soft-deleted records where appropriate, and use no-tracking reads; add read models when needed.
3. Add validated request and response contracts under `NostalgiaByte.API/src/NostalgiaByte.Api/Contracts/`, plus a service interface and implementation in `Services/` to map data and implement resource rules.
4. Add the controller in `Controllers/`. Follow existing status codes and handle missing records explicitly, as `ManufacturersController` does; do not assume a global exception handler maps them to 404.
5. Add permission policies under `Authorization/`, register them and the service in `Program.cs`, and register the repository in DAL `DependencyInjection.cs`. Apply policies to mutations and preserve public reads unless requirements say otherwise. Update the development Editor role's claims in `Seeders/IdentitySeeder.cs` when new permissions are required.
6. When the data model changes, follow the `ef-migration` skill and the repository README. Do not apply migrations, seed, or reset a database without authorization.

Build the API, run relevant tests if available, and check authorization, validation, missing-record behavior, and CSRF handling for mutations. Report any checks that could not be run.
