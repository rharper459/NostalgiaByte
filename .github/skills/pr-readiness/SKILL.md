---
name: pr-readiness
description: Check NostalgiaByte changes for pull request readiness, including builds, available tests, authorization, migrations, and UI navigation. Use before opening a PR touching the API or Vue app.
---

# PR Readiness

Review the changed files and run the checks relevant to the change; report pass, fail, and unavailable checks without claiming nonexistent CI gates.

## Build and tests

1. Run `npm run build` in `NostalgiaByte.Vue` for frontend changes. There is currently no lint or test script; report that gap instead of inventing one. Check UI loading, error, empty, responsive, navigation, and permission states as applicable.
2. Run `dotnet build` in `NostalgiaByte.API` for API changes; run relevant tests if test projects exist, otherwise report the gap. Record failures and skipped checks without attributing them to CI without evidence.

## Changed-file checklist

- Controllers: check HTTP verbs, status codes, input validation, and the intended public-read versus permission-protected mutation contract. Verify CSRF handling for mutations.
- Services and repositories: check interface and dependency registration, asynchronous calls, cancellation, and soft-delete filtering where applicable.
- Views and routes: use the guard enforced by `src/router/index.js` for Editor-only routes. Check home and header navigation for appropriate links and verify loading and error states.
- API modules and forms: use the shared Axios client, align form validation with API contracts, and avoid hardcoded API base URLs.
- Migrations: review generated operations and snapshot for compatibility and data loss. Do not apply, reset, roll back, or seed a database without explicit authorization. Normal API startup applies migrations; consult the `ef-migration` skill before database verification.

## Report

Summarize each relevant build, test, authorization, UI, and migration check as pass, fail, or not run, with blockers and reasons. The PR description should state the change, validation, migrations, and known gaps. Do not push or open a PR without the user's request.
