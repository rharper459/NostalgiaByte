---
agent: agent
description: Scaffold a complete Vue SPA module for a resource — API module, Pinia store, list view with DataTable, create/edit view with VeeValidate form, and router entries.
tools: [vscode, execute, read, agent, edit, search, web, browser, vscode.mermaid-chat-features/renderMermaidDiagram, ms-azuretools.vscode-containers/containerToolsConfig, todo]
---

# Scaffold Vue Resource Module

Scaffold a complete, wired-up front-end module for a resource that already has API endpoints in the .NET backend.

## Inputs needed

If not already provided in context, ask for:
- **Resource name** (singular PascalCase, e.g. `Client`, `Job`, `Invoice`)
- **API base path** (e.g. `/api/clients`)
- **Fields to display in the list view** — column names and which field is the unique identifier
- **Fields in the create/edit form** — field name, display label, type (text, number, select, date, checkbox), required/optional, validation rules
- **Required role** for route guards (e.g. `Administrator`)
- **Admin area or customer area?** (determines layout: `Administration/` vs root views)

## What to generate

### 1. Model class (`src/models/{Resource}.js`)
Plain JS class with all fields as constructor params and sensible defaults. Follow the pattern of existing models in that folder.

### 2. API module (`src/api/{resource}s.js`)
Export named async functions using the Axios instance from `@/api/axios.js`:
- `get{Resource}s()` → `GET {api-path}`
- `get{Resource}(id)` → `GET {api-path}/{id}`
- `create{Resource}(data)` → `POST {api-path}`
- `update{Resource}(id, data)` → `PUT {api-path}/{id}`
- `delete{Resource}(id)` → `DELETE {api-path}/{id}`

Never import `axios` directly. Never hardcode the base URL.

### 3. Pinia store (`src/store/{resource}Store.js`)
- `state`: `items: []`, `current: null`, `loading: false`, `error: null`
- Actions: `fetch{Resource}s`, `fetch{Resource}`, `create{Resource}`, `update{Resource}`, `delete{Resource}`
- Each action: sets `loading = true`, calls the API module function, handles errors by setting `error`, always sets `loading = false` in a finally block
- Getters: `{resource}ById` that takes an id param

### 4. List view (`src/views/{Area}/{Resource}sView.vue`)
- `<script setup>` with Composition API
- Uses `DataTable` organism from `src/components/organism/`
- Fetches data via the store action on `onMounted`
- Shows a loading state while `store.loading` is true
- Shows an error message if `store.error` is set
- Includes "Create new" button that navigates to the create route
- Includes per-row Edit and Delete buttons; Delete shows a SweetAlert2 confirmation before calling the store delete action
- Displays only the columns specified in the inputs

### 5. Create/Edit view (`src/views/{Area}/{Resource}FormView.vue`)
Single view that handles both create (no route param) and edit (`:id` route param):
- `<script setup>`
- Detects mode via `const isEdit = computed(() => !!route.params.id)`
- On edit mode: fetches the record via store and pre-populates form
- Form built with `useForm` from VeeValidate and a Yup schema matching the fields from inputs
- Each field uses the appropriate atom component (`Input`, `Select`, etc.)
- Submit calls `store.create{Resource}` or `store.update{Resource}` based on mode
- On success: navigate back to the list view with `router.push`
- On error: surface via SweetAlert2

### 6. Router entries (`src/router/index.js`)
Add inside the correct layout block (Admin or Customer) — do not replace existing routes:
```js
{
  path: '/{resource}s',
  name: '{Resource}List',
  component: () => import('@/views/{Area}/{Resource}sView.vue'),
  meta: { requiresAuth: true, roles: ['{RequiredRole}'] }
},
{
  path: '/{resource}s/new',
  name: '{Resource}Create',
  component: () => import('@/views/{Area}/{Resource}FormView.vue'),
  meta: { requiresAuth: true, roles: ['{RequiredRole}'] }
},
{
  path: '/{resource}s/:id/edit',
  name: '{Resource}Edit',
  component: () => import('@/views/{Area}/{Resource}FormView.vue'),
  meta: { requiresAuth: true, roles: ['{RequiredRole}'] }
}
```

## Quality checks before finishing
- Confirm the Axios instance from `@/api/axios.js` is used — not raw `axios`.
- Confirm all form fields have Yup validation matching the required/optional spec from inputs.
- Confirm `withCredentials` is not set manually — it is already on the shared instance.
- Confirm router entries have `meta.roles` matching the required role from inputs.
- Confirm `loading` and `error` states are handled in both views.
- Run `npm run lint` mentally — no unused imports, no `var`, no Options API.
