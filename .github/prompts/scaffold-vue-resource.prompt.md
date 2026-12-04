---
agent: agent
description: Scaffold a complete Vue SPA module for a resource — API module, resource composable, list view, create/edit view, and router entries.
tools: [vscode, execute, read, agent, edit, search, web, browser, vscode.mermaid-chat-features/renderMermaidDiagram, ms-azuretools.vscode-containers/containerToolsConfig, todo]
---

# Scaffold Vue Resource Module

Scaffold a complete, wired-up front-end module for a resource that already has API endpoints in the .NET backend.
Follow the `atomic-design` skill and inspect existing shared components before introducing new ones.

## Inputs needed

If not already provided in context, ask for:

- **Resource name** (singular PascalCase, e.g. `Client`, `Job`, `Invoice`)
- **API base path** (e.g. `/api/clients`)
- **Fields to display in the list view** — column names and which field is the unique identifier
- **Fields in the create/edit form** — field name, display label, type (text, number, select, date, checkbox), required/optional, validation rules
- **Access requirements** for reads and mutations; follow the existing public-read and Editor-write convention unless specified otherwise.

## What to generate

### 1. API module (`src/api/{resource}s.js`)

Export named async functions using the Axios instance from `@/api/axios.js`:

- `get{Resource}s()` → `GET {api-path}`
- `get{Resource}(id)` → `GET {api-path}/{id}`
- `create{Resource}(data)` → `POST {api-path}`
- `update{Resource}(id, data)` → `PUT {api-path}/{id}`
- `delete{Resource}(id)` → `DELETE {api-path}/{id}`

Never import `axios` directly. Never hardcode the base URL.

### 2. Resource composable (`src/components/composables/use{Resource}s.js`)

Follow the existing `useManufacturers` pattern for route-local resource state. The composable should:

- Own `ref` state for the collection, lookup data, loading flags, and error messages.
- Expose `fetch{Resource}s`, `fetch{Resource}`, `create{Resource}`, `update{Resource}`, and `delete{Resource}` actions.
- Call the API module rather than importing Axios directly.
- Handle errors in one place and always reset loading flags in `finally` blocks.
- Return lookup helpers and a default form object when the resource needs them.

Do not create a Pinia store for an ordinary CRUD resource unless its state must be shared across unrelated routes or survive route changes. Keep Pinia for global concerns such as authentication and session state. A model class is optional and should only be added when response normalization or domain behavior cannot remain in the composable.

### 3. List view (`src/views/{Resource}ListView.vue`)

- `<script setup>` with Composition API
- Uses `src/components/organism/DataTable.vue` directly, defining the resource's columns, display/sort accessors, and default sort in the view. Provide its accessible label and use scoped cell and actions slots for resource-specific content.
- Configure row selection, busy state, row keys, and action visibility using the table's existing props and events. Extend the shared table for a generally reusable missing capability instead of creating a resource-specific table wrapper.
- Creates the resource composable and fetches data on `onMounted`
- Shows a loading state while the composable loading ref is true
- Shows an error message if the composable error ref is set
- Includes "Create new" button that navigates to the create route
- Includes per-row Edit and Delete buttons; Delete shows a SweetAlert2 confirmation before calling the composable delete action
- Displays only the columns specified in the inputs

### 4. Create/Edit view (`src/views/{Resource}FormView.vue`)

Single view that handles both create (no route param) and edit (`:id` route param):

- `<script setup>`
- Detects mode via `const isEdit = computed(() => !!route.params.id)`
- On edit mode: fetches the record via the composable and pre-populates form
- Form validation follows the existing project convention and matches the backend field rules
- Compose existing shared controls, including `FormField`, `FormActions`, `PixelInput`, and `PixelButton` where appropriate. Keep resource-specific validation and submission behavior in the form or view rather than duplicating common field and action markup.
- Submit calls `create{Resource}` or `update{Resource}` from the composable based on mode
- On success: navigate back to the list view with `router.push`
- On error: surface via SweetAlert2

### 5. Router entries (`src/router/index.js`)

Add routes alongside existing resource routes without replacing them. Keep public list routes unguarded where appropriate; set `meta.requiresEditor: true` on Editor-only create and edit routes. The current guard does not enforce `requiresAuth` or `roles` alone. Match the backend permission policy and extend the guard if different access rules are required.

Check `src/views/HomeView.vue` and `src/components/organism/ArcadeMarquee.vue` for appropriate navigation links to any new user-facing screen.

## Quality checks before finishing

- Confirm the Axios instance from `@/api/axios.js` is used — not raw `axios`.
- Confirm all form fields have validation matching the required/optional spec from inputs and the backend contract.
- Confirm `withCredentials` is not set manually — it is already on the shared instance.
- Confirm guarded routes use metadata actually enforced by the router and that backend policies remain authoritative.
- Confirm `loading` and `error` states are handled in both views.
- Check that existing reusable components are used directly where suitable and that shared-component changes preserve existing consumers.
- Exercise relevant list and form states, sorting, permissions, keyboard interaction, and desktop/mobile layouts.
- Run the project-provided lint command when available, then run the production build.
- Check for unused imports, unnecessary Pinia resource stores, and Options API code.
