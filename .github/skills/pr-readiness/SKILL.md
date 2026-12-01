---
name: pr-readiness
description: >
  Runs a structured pre-PR checklist for the JMAC solution — Vue lint, .NET tests,
  migration state, and authorization coverage. Use before raising a pull request
  on any branch that touches the API or SPA. Surfaces blockers before they reach CI.
---

# PR Readiness Check — JMAC

This skill walks through every gate that CI will enforce and the security reviewer will flag. Run this before pushing a PR branch. It will not fix issues for you — it surfaces them so you can fix them before wasting a CI run.

## Step 1 — Vue lint (zero-warning policy)

```bash
cd vue-client
npm run lint
```

**Pass condition:** exits with code 0 and zero warnings.

If it fails:
1. Run `npm run lint:fix` to auto-fix what it can.
2. Re-run `npm run lint` and resolve remaining issues manually.
3. Do not disable ESLint rules inline (`// eslint-disable`) without a comment explaining why — the reviewer will ask.

## Step 2 — .NET build

```bash
cd dotnet-api
dotnet build SapereWebAPI.sln --configuration Release
```

**Pass condition:** no errors, no warnings treated as errors.

A clean debug build is not sufficient — Release mode can expose unused variable warnings and null analysis differences.

## Step 3 — .NET tests

```bash
cd dotnet-api
dotnet test WebAPI.Tests/WebAPI.Tests.csproj --logger "console;verbosity=normal"
```

**Pass condition:** 0 failures, 0 errors. Skipped tests are acceptable only if they have `[Fact(Skip = "reason")]` with a legitimate reason — raise them in the PR description.

If a test fails that was already failing on `main`, note it in the PR but do not merge while tests are red.

## Step 4 — Migration state check

```bash
cd dotnet-api
dotnet ef migrations list --project DAL/DAL.csproj --startup-project SapereAPI/WebAPI.csproj
```

**Pass condition:** No migrations listed as pending.

If migrations are pending: apply them locally to confirm they work, then include the migration file in the PR. Never raise a PR with a migration that you have not applied to your local dev database and verified.

If your PR adds a new migration: open the generated `Up()` and `Down()` methods and confirm `Down()` correctly reverses `Up()`. EF generates incorrect rollback code for column renames — fix it manually.

## Step 5 — New files checklist

For every new file in the PR, confirm:

**New .NET controller?**
- [ ] Every action has `[Authorize(Policy = "...")]` — no bare `[Authorize]`, no role-based attributes.
- [ ] No action is missing an HTTP verb attribute (`[HttpGet]`, `[HttpPost]`, etc.).
- [ ] The controller is registered (DI container wiring is automatic via `[ApiController]`, but the service it injects must be registered in `ServiceCollectionExtensions.cs`).

**New .NET service or repository?**
- [ ] Interface and implementation are both present.
- [ ] Both are registered in `ServiceCollectionExtensions.cs`.
- [ ] All public methods are `async Task<T>` — no blocking `.Result` or `.Wait()`.

**New Vue view?**
- [ ] Route entry added in `src/router/index.js` with correct `meta.requiresAuth` and `meta.roles`.
- [ ] Component uses `<script setup>` — no Options API.
- [ ] API calls go through the store, not directly from the component.
- [ ] Error states are handled (not silently swallowed).

**New Vue API module?**
- [ ] Imports the Axios instance from `@/api/axios.js` — not raw `axios`.
- [ ] No hardcoded base URLs.

**New DTO or form?**
- [ ] Input DTOs have validation attributes (`[Required]`, `[MaxLength]`, `[EmailAddress]`).
- [ ] Vue forms use VeeValidate + Yup — no manual validation logic.

## Step 6 — PR description minimum bar

Before opening the PR, confirm your description includes:
- What the change does in one sentence.
- What to test manually (what route/endpoint to hit, what input to use).
- Whether a migration is included and what it changes.
- Any known gaps or things left for follow-up.

A PR with no description will be sent back.

## Summary output

After working through all steps, produce:

```
PR Readiness Summary
====================
Vue lint:         PASS / FAIL
.NET build:       PASS / FAIL
.NET tests:       PASS / FAIL (N failed)
Migration state:  PASS / FAIL (N pending)
New file checks:  PASS / FAIL (list issues)

Blockers: [list or "None — ready to push"]
```
