<script setup>
defineProps({
  label: { type: String, required: true },
  error: { type: String, default: '' },
  wide: Boolean,
  inline: Boolean,
})
</script>

<template>
  <label :class="['resource-form__field', { 'resource-form__field--wide': wide, 'resource-form__field--inline': inline }]">
    <span>{{ label }}</span>
    <slot />
    <small v-if="error" class="field-error">{{ error }}</small>
  </label>
</template>