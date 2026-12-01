---
name: atomic-design
description: >
  Guides the atomic design component creation, routing, and directory organization
  in Fintrack-Vue. Use when building new UI components, refactoring layout structures,
  or ensuring proper layer-by-layer dependency validation.
---

# Atomic Design Guidelines — Fintrack-Vue

## 1. Classification & Folder Structure

All frontend components live inside `Fintrack-Vue/src/components/` and are strictly partitioned into one of four levels. Route-level containers live in `Fintrack-Vue/src/views/`.

| Level        | Directory                  | Intent & Characteristics                                                                                                                                                                    | Examples                                                                                                         |
| :----------- | :------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | :--------------------------------------------------------------------------------------------------------------- |
| **Atom**     | `src/components/atom/`     | Fundamental HTML-like elements. Single action or semantic representation. No dependencies on molecules, organisms, or views. Standardized styling and state.                                | `Button.vue`, `Input.vue`, `Label.vue`, `ToggleSwitch.vue`, `Tabs.vue`, `Divider.vue`                            |
| **Molecule** | `src/components/molecule/` | Multi-atom combinations forming simple functional units. Usually stateless or manages self-contained local state (e.g. dropdown open/close). Does not contain organisms.                    | `PasswordInput.vue`, `DropdownMenu.vue`, `Pagination.vue`, `CheckboxGroup.vue`, `SectionHeader.vue`              |
| **Organism** | `src/components/organism/` | Robust, distinct section of an interface containing multiple atoms, molecules, or other organisms. Connected to domain workflows, may consume state (Pinia stores), or call API services.   | `LoginForm.vue`, `DataTable.vue`, `DocumentExplorer.vue`, `PermissionMatrix.vue`, `AuthenticatorSetupDialog.vue` |
| **Template** | `src/components/template/` | Structural layout shells organizing organisms/molecules/atoms into full-page grids/slots. Focuses exclusively on grid systems, responsiveness, headers, sidebars, and placeholders (slots). | `AuthLayerTemplate.vue`                                                                                          |
| **View**     | `src/views/`               | Top-level route pages loaded via the Vue router (`src/router/index.js`). They aggregate template shells, fetch data, instigate actions on store domains, and inject props.                  | `Login.vue`, `TwoFactorAuth.vue`, `Customer/Index.vue`, `Administration/UsersList.vue`                           |

---

## 2. Dependency Rules & Architectural Boundaries

To prevent cyclical dependency loops and spaghetti dependencies, respect the following strict boundaries:

1. **Downward Imports Only**:
   - An **Atom** may only import utility methods (e.g. date formatter) or third-party primitives (e.g. icons, headlessui primitives). It **cannot** import molecules or organisms.
   - A **Molecule** may import **Atoms** or other helper primitives. It **cannot** import other molecules (except in very simple structural nesting), organisms, or views.
   - An **Organism** may import **Atoms** and **Molecules** to assemble a full module. It **cannot** import templates or views.
   - A **Template** may import **Atoms**, **Molecules**, or **Organisms** to build the shell framework. It **cannot** import views.
   - A **View** imports a **Template** and feeds it appropriate **Organisms**, handling domain logic and page-level variables.
2. **Bypassing Restraints**:
   - Do not bypass molecules by manually styling an atom inside an organism. For instance, if you need a "Search Input Field" which combines a Label, an Input, and an SVG Search Icon, first create it as a molecule under `src/components/molecule/SearchField.vue`, then import it into your Organism `src/components/organism/DataTable.vue`.
3. **Stores and APIs**:
   - Pinia stores and API wrapper calls from `src/api/` should be restricted to **Views** and **Organisms**. Atoms and Molecules must rely entirely on Vue Props & Emit boundaries to maintain high reusability.

---

## 3. Standard Component Blueprint

All components in Fintrack-Vue must be built using the **Vue 3 Composition API** in `<script setup>` syntax.

### Atom Example (`src/components/atom/BaseButton.vue`)

```vue
<script setup>
import { computed } from "vue";

const props = defineProps({
  type: {
    type: String,
    default: "button",
  },
  variant: {
    type: String,
    default: "primary",
    validator: (val) => ["primary", "secondary", "danger"].includes(val),
  },
  disabled: {
    type: Boolean,
    default: false,
  },
});

const buttonClasses = computed(() => {
  const base =
    "px-4 py-2 rounded-md font-medium text-sm transition-all focus:outline-none focus:ring-2 focus:ring-offset-2";
  const variants = {
    primary: "bg-blue-600 hover:bg-blue-700 text-white focus:ring-blue-500",
    secondary:
      "bg-gray-100 hover:bg-gray-200 text-gray-800 focus:ring-gray-500",
    danger: "bg-red-600 hover:bg-red-700 text-white focus:ring-red-500",
  };
  return `${base} ${variants[props.variant]} ${props.disabled ? "opacity-50 cursor-not-allowed" : ""}`;
});
</script>

<template>
  <button :type="type" :class="buttonClasses" :disabled="disabled">
    <slot />
  </button>
</template>
```

### Molecule Example (`src/components/molecule/FormField.vue`)

Uses atoms like labels and inputs to form a compound validator-ready field (VeeValidate integrated).

```vue
<script setup>
import { useField } from "vee-validate";
import BaseLabel from "@/components/atom/BaseLabel.vue";
import BaseInput from "@/components/atom/BaseInput.vue";
import ErrorMessage from "@/components/atom/ErrorMessage.vue";

const props = defineProps({
  name: {
    type: String,
    required: true,
  },
  label: {
    type: String,
    required: true,
  },
  type: {
    type: String,
    default: "text",
  },
  placeholder: {
    type: String,
    default: "",
  },
});

const { value, errorMessage, handleChange, handleBlur } = useField(
  () => props.name,
);
</script>

<template>
  <div class="flex flex-col gap-1.5 w-full mb-4">
    <BaseLabel :for="name">{{ label }}</BaseLabel>
    <BaseInput
      :id="name"
      :type="type"
      :placeholder="placeholder"
      :model-value="value"
      :has-error="!!errorMessage"
      @update:model-value="handleChange"
      @blur="handleBlur"
    />
    <ErrorMessage v-if="errorMessage">{{ errorMessage }}</ErrorMessage>
  </div>
</template>
```

---

## 4. UI Review & Testing Workflow

When developing or refactoring, verify visual integration via:

1. **Linter Check**: Run the command to ensure zero linter warnings.
   ```bash
   npm run lint --prefix Fintrack-Vue
   ```
2. **Build Test**: Run to verify there are no TSC or compiler breakages.
   ```bash
   npm run build --prefix Fintrack-Vue
   ```
3. **Manual Validation**: Load the path locally via Vite workspace server to inspect layout margins, color schemes, and states under `index.html`.
