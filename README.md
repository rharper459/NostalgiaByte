# NostalgiaByte

A small full-stack starter inspired by retro gaming consoles.

## Stack

- `NostalgiaByte.API`: .NET 10 Web API with application, domain, DAL and DAO projects, EF Core 10, and SQL Server. Controllers map HTTP contracts to application inputs and results; application services use repository interfaces implemented by the DAL.
- `NostalgiaByte.Vue`: Vue 3 SPA powered by Vite, Pinia, Vue Router,and Axios.

## Local prerequisites

- Git and access to the repository
- .NET 10 SDK
- Node.js 22.22 or later
- Docker Desktop with the Linux container engine running, if using the included SQL Server container

## Get the project

Clone the repository and switch to the handover branch:

```powershell
git clone https://github.com/rharper459/NostalgiaByte.git
cd NostalgiaByte
git switch Develop
```

The commands below use PowerShell and assume a fresh local development database. They download dependencies and create or update a SQL Server database. Do not point them at an existing or shared database without permission.

## Choose a database

The included Docker setup is optional. To use it, open a terminal at the repository root:

```powershell
cd NostalgiaByte.API
docker compose up -d
```

The first start downloads SQL Server. Wait for it to be ready before running the seed command; check `docker compose logs sqlserver` if the connection fails. After the container has been created, you can also start and stop `nostalgia-byte-sqlserver` from Docker Desktop's Containers view. `docker compose down` stops and removes the container without deleting the database volume.

Alternatively, use an existing SQL Server instance. Set the connection string in the PowerShell terminal that will run the seed and API commands:

```powershell
$env:ConnectionStrings__SqlServer = 'Server=your-server;Database=your-development-database;User Id=your-user;Password=your-password;TrustServerCertificate=True;MultipleActiveResultSets=True'
```

Replace the placeholders with your own development database details and appropriate TLS settings. This environment variable overrides the included Development connection string for that terminal and its child processes. Do not commit real credentials. The account needs the permissions required to create or update the database schema and seed data. Both seeding and normal API startup apply pending migrations, so obtain permission before using an existing or shared database.

## Run the API

From `NostalgiaByte.API`, after starting or configuring your database:

```powershell
dotnet run --project src/NostalgiaByte.Api -- seed --mode Minimal
dotnet run --project src/NostalgiaByte.Api --launch-profile http
```

The seed command uses the default `http` launch profile and its Development environment. It applies pending migrations and inserts demo data, then exits. Normal API startup also applies pending migrations, but does not seed data. Leave the API terminal running.

The API listens on `http://localhost:5080`. Check `http://localhost:5080/health` and `http://localhost:5080/api/game-consoles`. The starter catalog endpoints include:

- `GET /api/game-consoles`
- `GET /api/game-consoles/{id}`
- `POST /api/game-consoles`

The included SQL Server container binds port 1433 to localhost and stores its database in a Docker volume. The fixed container name and port must be available; changing the password in the Compose file does not reset an existing volume's SQL Server password.

The checked-in SQL Server and demo editor passwords are intentionally public, local-development examples, not secrets. Never reuse them for real data, shared systems, or deployed environments. The API's sample connection string is limited to Development; supply an appropriate connection string and real credentials through a secure configuration mechanism in other environments. Do not commit production credentials, private keys, or personal environment files. Treat any real secret already committed as exposed and rotate it, even if it is later removed from Git.

## API authentication

Console, manufacturer, and map-location reads are public. Creating, editing, and deleting require an authenticated user with the corresponding permission claim. The Development-only seed command creates `Editor` and `Reader` roles and a demo editor:

- Email: `editor@nostalgiabyte.local`
- Password: `NostalgiaByte-Dev-123!`

These credentials are for local evaluation only. Never use them in production. The seeder does not change an existing account's password or grant it the `Editor` role. If the configured account already exists without that role, seeding fails without modifying it.

Run `dotnet run --project src/NostalgiaByte.Api -- seed --mode Full --count 10` to add randomly generated read-only users until there are 10 users in total. The generated users share the development demo password and use `example.invalid` email addresses. Rerunning the command does not create more users once the requested total is reached. `--mode None` skips seeding; omitting `--mode` defaults to `Minimal`. Normal API startup does not seed users.

Both `Minimal` and `Full` also seed a catalogue of Nintendo, Sega and Sony consoles and headquarters. Seeding is insert-only: matching names, including soft-deleted records, are left unchanged. A deleted manufacturer is skipped, and an existing active primary location is preserved. Console release dates are the first regional launch; sales are worldwide reported totals or rounded milestones, including regional versions where noted. Switch sales are a snapshot as of 30 September 2026. Some headquarters coordinates are approximate, as stated in their descriptions. A missing discontinuation date means the exact date was not included, not necessarily that the console is still produced.

Sources include [Nintendo's lifetime hardware sales](https://www.nintendo.co.jp/ir/en/finance/hard_soft/), [Nintendo's company history](https://www.nintendo.co.jp/corporate/en/history/), [PlayStation history](https://www.playstation.com/en-us/playstation-history/), and console histories for [Dreamcast](https://en.wikipedia.org/wiki/Dreamcast), [Saturn](https://en.wikipedia.org/wiki/Sega_Saturn), [NES](https://en.wikipedia.org/wiki/Nintendo_Entertainment_System), [SNES](https://en.wikipedia.org/wiki/Super_Nintendo_Entertainment_System), [Wii U](https://en.wikipedia.org/wiki/Wii_U), [PlayStation](https://en.wikipedia.org/wiki/PlayStation_(console)) and [PlayStation 2](https://en.wikipedia.org/wiki/PlayStation_2).

The API uses an HttpOnly authentication cookie. Obtain an antiforgery token with `GET /api/auth/csrf`, send its `requestToken` in the `X-CSRF-TOKEN` header when posting email and password to `POST /api/auth/login`, then obtain a fresh token after signing in. Send that token on every POST, PUT, PATCH, or DELETE, including `POST /api/auth/logout`. `GET /api/auth/me` returns the signed-in user's roles and permissions. Login failure and unauthenticated access return 401; missing permissions return 403.

API errors use Problem Details. Invalid requests return 400 with field errors where available; missing records return 404; known uniqueness and resource conflicts return 409 with a stable `code`. Unexpected errors return a generic 500 response with a trace ID for server logs. An invalid antiforgery token returns 400 with code `antiforgery_invalid`. Console names must be unique among active records; a name may be reused after its record is soft-deleted.

The Vue app can use a same-origin API proxy or explicitly send credentials on cross-origin requests. The current development CORS policy allows `http://localhost:5173` only. Use HTTPS and a secure same-origin deployment outside local development. Logout clears the browser cookie; it does not revoke a copied cookie, which remains valid until its eight-hour expiry or a security-stamp change. Access revocation and permission changes are checked on each authenticated request.

## Run the Vue app

In a second terminal, from the repository root:

```powershell
cd NostalgiaByte.Vue
npm ci
npm run dev
```

Open `http://localhost:5173`, browse the catalogue, and sign in with the demo editor credentials above to try editing. Keep the API and Vue terminals running; stop each with Ctrl+C. The SPA defaults to `http://localhost:5080/api`. Set `VITE_API_BASE_URL` in a local `.env` file when the API runs elsewhere. See `.env.example` for the expected value. The API's CORS policy permits the default Vue origin only, so ensure port 5173 is available.

The map uses MapLibre GL JS and Stadia Maps' Alidade Smooth Dark vector style. Stadia permits keyless requests from `localhost` for development, subject to rate limits. For a deployed site, configure [Stadia domain authentication](https://docs.stadiamaps.com/authentication/) or set `VITE_MAP_STYLE_URL` to a compatible style URL with the appropriate authentication. Stadia's free plan is for non-commercial use; check its current limits and terms before deployment. Map attribution must remain visible. Manufacturer locations and names are loaded from the API; use the Locations page to manage records as an Editor.

## Run from VS Code

Open the cloned repository folder in VS Code. Use **Terminal > New Terminal** to start the database, run the seed command, and run `npm ci` in `NostalgiaByte.Vue`. With the included Docker connection, select **Terminal > Run Task > API + Vue: run together** to start both projects, or run the `API: run` and `Vue: dev` tasks separately. These tasks use `npm.cmd` and are configured for Windows. Stop them with **Terminal > Terminate Task**.

When using your own connection string, setting it in an integrated terminal does not automatically pass it to VS Code tasks. Run the API command in that same terminal instead, and use the `Vue: dev` task or a second terminal for Vue. Alternatively, configure the environment variable for the VS Code process before starting it.

## Add a migration

From `NostalgiaByte.API`:

```powershell
dotnet tool restore --tool-manifest dotnet-tools.json
$env:ConnectionStrings__SqlServer = 'Server=localhost,1433;Database=NostalgiaByteDb;User Id=sa;Password=NostalgiaByte_Dev_123!;TrustServerCertificate=True;MultipleActiveResultSets=True'
dotnet tool run dotnet-ef migrations add MigrationName --project src/NostalgiaByte.DAL --startup-project src/NostalgiaByte.Api --output-dir Migrations
```

The EF design-time factory reads `ConnectionStrings__SqlServer` from the environment, not the API settings file. Set it to the correct development connection before running EF commands; do not use the example against a shared database.

## Run API tests

From `NostalgiaByte.API`, run:

```powershell
dotnet test tests/NostalgiaByte.Api.Tests/NostalgiaByte.Api.Tests.csproj
```

The tests use xUnit and Moq and are organized under `tests/NostalgiaByte.Api.Tests` by boundary:

- `Application`: service behavior, business validation, and dependency composition.
- `Api`: request validation, controller mapping, exception handling, and HTTP error/antiforgery pipeline.
- `Data`: EF model configuration; this does not execute SQL or verify database constraints.

Service tests use mocked repositories, and error-pipeline tests use a temporary loopback HTTP server; none requires a database. To run one test class, add `--filter FullyQualifiedName~GameConsoleServiceTests`. If a running API locks Debug outputs on Windows, add `-c Release` to the test command.

When adding unit tests, place them with the boundary they exercise, name them for the method, scenario, and expected result, and keep each test focused on one behavior. Separate setup, the operation, and its checks with `// Arrange`, `// Act`, and `// Assert` comments; use `// Act and Assert` when asserting an exception invokes the operation. Extract small setup helpers when they make scenarios clearer, and keep mocks and state isolated between tests. Cover the intended result, relevant failures and boundaries; verify rejected writes are not persisted. Use theories for related cases, assert observable results or meaningful interactions, and keep unit tests independent of the database, network, and system clock. Data annotations and domain services have separate responsibilities, so test each at its own boundary. The loopback pipeline tests exercise middleware with probe endpoints, not the complete application. Database constraints, full endpoint behavior, authentication and authorization require separate integration tests rather than mocked unit tests. See [Microsoft's unit testing best practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices).

## Run Vue tests

From `NostalgiaByte.Vue`, run `npm test` for the shared API error parser tests. Name tests for the function, scenario, and expected result, with separate cases for successful parsing and failures. The current suite does not exercise Vue components or browser workflows.

## Assumptions and trade-offs

- **Authentication and session handling**: The API uses an `HttpOnly` authentication cookie paired with an antiforgery token (`X-CSRF-TOKEN`) instead of stateless JWTs in `localStorage`. This simplifies browser session management and reduces XSS token-exposure risk, at the cost of requiring CSRF token handling on state-changing requests and same-origin or explicit CORS credential configuration. Logout clears the browser cookie rather than maintaining a server-side revocation list, so a copied cookie remains valid until its eight-hour expiry or a security-stamp change.
- **Startup migrations and seeding**: Normal API startup applies pending EF Core migrations automatically to keep local setup simple. In a multi-instance or production deployment, migrations would typically be separated into a dedicated release step. Seeded accounts, connection strings, and demo passwords are strictly for local development, and seeded console/headquarters data uses curated historical approximations (for example, approximate coordinates and rounded sales milestones).
- **Soft deletes**: Consoles and related records use soft deletion rather than hard deletion, with uniqueness enforced only among active records so names can be reused after deletion.
- **Separate manufacturer locations entity**: Rather than storing a single latitude/longitude pair directly on `Manufacturer`, headquarters are modeled as a separate `ManufacturerLocation` entity (`IsPrimary`, `ValidFromDate`, `ValidToDate`). This adds an extra table, API resource, and management views compared to the minimal Option A brief, in exchange for supporting manufacturers with multiple or historical headquarters over time.
- **Testing scope**: API tests use xUnit and Moq against mocked repositories and a temporary loopback HTTP server for pipeline checks, rather than running against a live SQL Server instance. Similarly, the Vue test suite currently covers the shared API error parser rather than component or end-to-end browser tests, and there is no dedicated lint script yet. This keeps test execution fast and dependency-free, while leaving database constraints and full-stack flows to manual or future integration testing.
- **Map tiles and styling**: Manufacturer locations use MapLibre GL JS with Stadia Maps' `Alidade Smooth Dark` vector style, relying on Stadia's keyless `localhost` allowance for local development. Deploying to a live domain requires configuring Stadia authentication or providing a custom `VITE_MAP_STYLE_URL`.

## How AI was used

- **Tools**: GitHub Copilot in VS Code (chat and agent mode), guided by repository instructions in [AGENTS.md](AGENTS.md) and workspace skills.
- **What it was used for**:
  - Scaffolding and iterating on the layered .NET API (`Api`, `Application`, `DAL`, `DAO`) and Vue 3 SPA components, composables, and views.
  - Generating boilerplate for contracts, EF Core configurations, seed data, xUnit/Moq unit tests, and initial documentation drafts.
  - Assisting with refactoring, debugging, and database migration/seeding workflows.
- **What was verified or adjusted manually**:
  - Reviewed generated code for adherence to layer boundaries, authorization policies (`Editor` vs `Reader` permissions and router guards), and Problem Details error contracts.
  - Executed `dotnet build`, `dotnet test`, `npm run build`, and `npm test` locally, and manually verified API endpoints, EF Core migrations, database seeding, and UI flows in the browser.
  - Adjusted validation rules, edge-case handling, security caveats, and documentation accuracy (including local setup instructions and seeded data notes).
