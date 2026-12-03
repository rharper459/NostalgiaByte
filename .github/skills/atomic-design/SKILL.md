---
name: atomic-design
description: Guide reusable Vue components, views, and resource data flow in NostalgiaByte. Use when building or refactoring frontend components, forms, tables, or resource workflows.
---

# Atomic Design

## Layers

Paths below are relative to `NostalgiaByte.Vue/src/`. Use existing components as working examples rather than copying a generic component blueprint.

| Layer | Location | Responsibility | Example |
| --- | --- | --- | --- |
| Atom | `components/atom/` | Reusable primitive with a single purpose | `PixelButton.vue` |
| Molecule | `components/molecule/` | Small combination of primitives and local UI state | `SearchBar.vue` |
| Organism | `components/organism/` | Reusable substantial interaction or domain section | `DataTable.vue` |
| Template | `components/template/` | Shared layout and page structure | `ArcadeLayout.vue` |
| View | `views/` | Route-level composition and page behavior | `ManufacturerListView.vue` |

## Dependencies and data flow

- Direct component dependencies down the layers: atoms do not import molecules, organisms, templates, or views; molecules do not import organisms, templates, or views; organisms do not import templates or views; templates do not import views.
- Atoms and molecules receive data and emit events rather than importing resource composables, stores, or API wrappers. Reuse an existing molecule for a repeated compound control, or extract one when it removes real duplication.
- Views and organisms may use composables. Ordinary resource flows are `API wrapper -> resource composable -> view/organism -> molecule/atom`: the composable owns route-local resource data, lookups, loading, errors, and CRUD actions.
- Follow `components/composables/useManufacturers.js` and the shared client in `api/axios.js`. Reserve Pinia for shared session or cross-route state; introduce models only when they add useful normalization or domain behavior.

## Reusable component design

- Before creating a component, inspect existing atoms, molecules, and organisms for a suitable reusable component. Prefer composing it directly in the view over adding a resource-specific wrapper that only supplies props or slots.
- Design shared components around presentation and interaction, not a particular resource. Expose data and behavior through focused props, events, and scoped slots; keep resource-specific data, permissions, formatting, validation, and CRUD actions in the owning view or resource-specific form/composable.
- Extend a shared component when multiple uses need the same capability, without hardcoding a resource or breaking existing consumers. Create a specialized component when it owns meaningful domain behavior or the shared interface would otherwise become needlessly complex.
- For tabular lists, use `components/organism/DataTable.vue` directly. Define columns in the view with `key`, `label`, `sortLabel`, and `value`; use `sortValue` when sorting differs from display and `sortable: false` for non-sortable columns. Pass `items`, `columns`, `defaultSort`, and an accessible `label`; use `cell-{key}` and `actions` scoped slots for custom content. Configure row selection, keys, busy state, and presentation using the existing props and `select` event.
- For forms, compose `FormField.vue` and `FormActions.vue` where their behavior fits; supply labels, errors, mode, and loading state as props. Keep field controls in slots and domain validation in the form. Reuse other shared controls such as `PixelButton.vue`, `PixelInput.vue`, and `DisabledActionTooltip.vue` when appropriate.

## Implementation and review

- Use Vue 3 Composition API with `<script setup>`, props, and emits. Match existing arcade styling, form validation, and loading, error, and empty states.
- When adding routes, check the router's actual guard and the home and header navigation. Keep public views accessible and protect Editor-only actions according to the existing contract.
- Check existing consumers when changing shared component props or behavior. Run `npm run build --prefix NostalgiaByte.Vue`; no lint or test script is currently configured. Inspect affected routes at desktop and mobile sizes, including sorting, keyboard interaction, validation, loading, permissions, and state changes where relevant.
