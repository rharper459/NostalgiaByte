<script setup>
defineProps({
  tone: {
    type: String,
    default: 'green',
    validator: (val) => ['green', 'gold', 'cyan'].includes(val),
  },
})
</script>

<template>
  <div class="pixel-divider" :class="`pixel-divider--${tone}`" aria-hidden="true" />
</template>
