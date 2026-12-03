<script setup>
import ArcadeHeading from '../molecule/ArcadeHeading.vue'

defineProps({
  title: {
    type: String,
    required: true,
  },
  description: {
    type: String,
    default: '',
  },
  ready: {
    type: Boolean,
    required: true,
  },
  loading: {
    type: Boolean,
    default: false,
  },
  error: {
    type: String,
    default: null,
  },
})
</script>

<template>
  <div class="screen-frame management-screen">
    <ArcadeHeading
      label="EDITOR MODE"
      :title="title"
      tone="cyan"
      :description="description"
    />

    <div v-if="!ready && error" class="error-panel" role="alert">
      <strong>COULD NOT LOAD RECORD</strong>
      <p>{{ error }}</p>
    </div>

    <div v-else-if="!ready || loading" class="empty-panel" role="status">
      <strong>LOADING FORM...</strong>
    </div>

    <div v-if="ready && error" class="error-panel" role="alert">
      <strong>COULD NOT SAVE RECORD</strong>
      <p>{{ error }}</p>
    </div>

    <slot v-if="ready" />
  </div>
</template>
