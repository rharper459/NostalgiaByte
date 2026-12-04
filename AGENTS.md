# NostalgiaByte Agent Guide

- Start with the [README](README.md) for prerequisites, local startup, authentication, seeding, migrations, and map configuration. Normal API startup applies pending migrations; database resets and seed commands change data. Obtain authorization before changing a database.
- The API is split into `NostalgiaByte.Api` (HTTP, services, authorization), `NostalgiaByte.DAL` (EF Core and repositories), and `NostalgiaByte.DAO` (entities). Follow an existing resource across these layers when changing its contract.
- Vue resource data flows through API wrappers and route-local composables; Pinia is for shared session state. Follow the [atomic design skill](.github/skills/atomic-design/SKILL.md) and existing resource modules.
- Public catalog routes remain readable without login. For editor-only routes, follow the `requiresEditor` guard in [the router](NostalgiaByte.Vue/src/router/index.js); server-side permission policies remain authoritative.
- When adding a user-facing route, check both [the home menu](NostalgiaByte.Vue/src/views/HomeView.vue) and [the header navigation](NostalgiaByte.Vue/src/components/organism/ArcadeMarquee.vue) for appropriate links.
- Validate Vue changes with `npm run build` and `npm test` in `NostalgiaByte.Vue`; there is currently no lint script. Validate API changes with `dotnet build` in `NostalgiaByte.API`, and run relevant tests when available.
