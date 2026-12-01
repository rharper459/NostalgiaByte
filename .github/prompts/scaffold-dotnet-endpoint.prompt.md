---
agent: agent
description: Scaffold a complete CRUD endpoint for a new resource in the JMAC .NET API — DAO entity, DAL repository, service, controller, DTOs, and authorization policy wiring.
tools: [vscode, execute, read, agent, edit, search, web, browser, vscode.mermaid-chat-features/renderMermaidDiagram, ms-azuretools.vscode-containers/containerToolsConfig, todo]
---

# Scaffold .NET API Endpoint

Scaffold a full, production-ready CRUD endpoint for a new resource in the JMAC .NET API.

## Inputs needed

If not already provided in context, ask for:
- **Resource name** (singular PascalCase, e.g. `Invoice`, `Job`, `Contact`)
- **Fields** — name, C# type, required/optional, any FK relationships
- **Required roles / permissions** — which permission claims gate each operation (default: `resource.read`, `resource.create`, `resource.update`, `resource.delete`)
- **Soft-delete or hard-delete?** (default: soft-delete with `DeletedAt` timestamp)

## What to generate

Generate files in this exact order:

### 1. DAO entity (`DAO/`)
Create `{Resource}.cs` inheriting from or following the pattern of existing entities in `DAO/`. Include:
- Primary key `int Id`
- All specified fields with correct nullability
- `CreatedAt` and `UpdatedAt` timestamps
- `DeletedAt` nullable DateTime for soft-delete (unless hard-delete was specified)

### 2. DAL repository (`DAL/Repositories/`)
Create `I{Resource}Repository.cs` interface and `{Resource}Repository.cs` implementation:
- `GetByIdAsync(int id)` — excludes soft-deleted records
- `GetAllAsync()` — excludes soft-deleted records, returns `IEnumerable`
- `CreateAsync({Resource} entity)`
- `UpdateAsync({Resource} entity)`
- `DeleteAsync(int id)` — sets `DeletedAt` on soft-delete, removes on hard-delete
- Inject `ApplicationDbContext` via constructor
- Use `AsNoTracking()` on read queries
- Use `EnableRetryOnFailure()` is already on the context — do not add it again here

### 3. Service (`SapereAPI/Services/`)
Create `I{Resource}Service.cs` interface and `{Resource}Service.cs` implementation:
- Mirror the repository operations but accept/return DTOs, not entities
- Inject `I{Resource}Repository` via constructor
- Map between entity and DTOs inside the service — not in the controller, not in the repo
- Throw `KeyNotFoundException` when a record is not found (the global exception handler converts this to 404)

### 4. DTOs (`SapereAPI/Contracts/{Resource}/`)
Create:
- `{Resource}Response.cs` — what clients receive
- `Create{Resource}Request.cs` — input for POST, with `[Required]` and validation attributes
- `Update{Resource}Request.cs` — input for PUT

### 5. Controller (`SapereAPI/Controllers/`)
Create `{Resource}sController.cs`:
- Route: `[Route("api/[controller]")]`
- `[ApiController]`
- Full CRUD: `GET /`, `GET /{id}`, `POST /`, `PUT /{id}`, `DELETE /{id}`
- Apply `[Authorize(Policy = "resource.action")]` to every action — use the actual permission strings from step 6
- Return correct HTTP status codes: `Ok()`, `Created()`, `NoContent()`, `NotFound()`, `BadRequest()`
- Inject `I{Resource}Service` via constructor

### 6. Permission policy wiring (`SapereAPI/Authorisation/`)
Add the four permission claims (`{resource}.read`, `{resource}.create`, `{resource}.update`, `{resource}.delete`) to the policy registration, following the exact pattern used by `client.*` or `user.*` policies already in that file.

### 7. Service registration
Add `I{Resource}Repository` → `{Resource}Repository` and `I{Resource}Service` → `{Resource}Service` to the DI container in `ServiceCollectionExtensions.cs`, following the existing registration pattern.

### 8. EF migration reminder
After generating the above, output a reminder:
```
Next step: add EF migration
cd DAL
dotnet ef migrations add Add{Resource}Table --startup-project ../SapereAPI
dotnet ef database update --startup-project ../SapereAPI
```

## Quality checks before finishing
- Confirm every controller action has an `[Authorize(Policy = "...")]` attribute — no unprotected actions.
- Confirm no `await` is missing on async calls.
- Confirm DTOs are in `Contracts/{Resource}/` and not mixed into the entity or repo files.
- Confirm soft-delete queries filter on `DeletedAt == null`.
