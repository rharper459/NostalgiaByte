<script setup>
import { RouterLink } from 'vue-router'

defineProps({
  to: {
    type: [String, Object],
    default: null,
  },
  type: {
    type: String,
    default: 'button',
  },
  variant: {
    type: String,
    default: 'primary',
    validator: (val) => ['primary', 'secondary'].includes(val),
  },
  disabled: {
    type: Boolean,
    default: false,
  },
})
</script>

<template>
  <RouterLink
    v-if="to"
    :to="to"
    class="pixel-btn"
    :class="`pixel-btn--${variant}`"
  >
    <slot />
  </RouterLink>

  <button
    v-else
    :type="type"
    class="pixel-btn"
    :class="`pixel-btn--${variant}`"
    :disabled="disabled"
  >
    <slot />
  </button>
</template>
