---
name: atomic-design
description: Guide Vue component structure and resource data flow in NostalgiaByte. Use when building components, views, or frontend resource workflows.
---

# Atomic Design

## Layers

Paths below are relative to `NostalgiaByte.Vue/src/`. Use existing components as working examples rather than copying a generic component blueprint.

| Layer | Location | Responsibility | Example |
| --- | --- | --- | --- |
| Atom | `components/atom/` | Reusable primitive with a single purpose | `PixelButton.vue` |
| Molecule | `components/molecule/` | Small combination of primitives and local UI state | `SearchBar.vue` |
| Organism | `components/organism/` | Domain section or substantial interaction | `ManufacturerTable.vue` |
| Template | `components/template/` | Shared layout and page structure | `ArcadeLayout.vue` |
| View | `views/` | Route-level composition and page behavior | `ManufacturerListView.vue` |

## Dependencies and data flow

- Direct component dependencies down the layers: atoms do not import molecules, organisms, templates, or views; molecules do not import organisms, templates, or views; organisms do not import templates or views; templates do not import views.
- Atoms and molecules receive data and emit events rather than importing resource composables, stores, or API wrappers. Reuse an existing molecule for a repeated compound control, or extract one when it removes real duplication.
- Views and organisms may use composables. Ordinary resource flows are `API wrapper -> resource composable -> view/organism -> molecule/atom`: the composable owns route-local resource data, lookups, loading, errors, and CRUD actions.
- Follow `components/composables/useManufacturers.js` and the shared client in `api/axios.js`. Reserve Pinia for shared session or cross-route state; introduce models only when they add useful normalization or domain behavior.

## Implementation and review

- Use Vue 3 Composition API with `<script setup>`, props, and emits. Match existing arcade styling, form validation, and loading, error, and empty states.
- When adding routes, check the router's actual guard and the home and header navigation. Keep public views accessible and protect Editor-only actions according to the existing contract.
- Run `npm run build --prefix NostalgiaByte.Vue`; no lint or test script is currently configured. Inspect affected routes at desktop and mobile sizes, including keyboard interaction and state changes.
