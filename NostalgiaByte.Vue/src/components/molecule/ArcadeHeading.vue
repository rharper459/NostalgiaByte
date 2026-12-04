<script setup>
import PixelDivider from '../atom/PixelDivider.vue'

defineProps({
  label: { type: String, default: '' },
  title: { type: String, required: true },
  description: { type: String, default: '' },
  tone: {
    type: String,
    default: 'green',
    validator: (val) => ['green', 'gold', 'cyan'].includes(val),
  },
})
</script>

<template>
  <header class="arcade-heading">
    <div class="arcade-dots" aria-hidden="true">
      <span v-for="n in 8" :key="n" />
    </div>
    <p v-if="label" class="eyebrow">{{ label }}</p>
    <h1 :class="`arcade-title--${tone}`">
      <slot name="title">{{ title }}</slot>
    </h1>
    <PixelDivider :tone="tone" />
    <p v-if="description" class="heading-description">{{ description }}</p>
  </header>
</template>