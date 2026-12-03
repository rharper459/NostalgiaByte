<script setup>
defineProps({
  label: { type: String, required: true },
  error: { type: String, default: '' },
  wide: Boolean,
})
</script>

<template>
  <label :class="['resource-form__field', { 'resource-form__field--wide': wide }]">
    <span>{{ label }}</span>
    <slot />
    <small v-if="error" class="field-error">{{ error }}</small>
  </label>
</template>