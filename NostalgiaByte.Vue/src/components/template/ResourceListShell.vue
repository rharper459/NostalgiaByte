<script setup>
import ArcadeHeading from '../molecule/ArcadeHeading.vue'
import PixelButton from '../atom/PixelButton.vue'

defineProps({
  title: {
    type: String,
    required: true,
  },
  description: {
    type: String,
    default: '',
  },
  loading: {
    type: Boolean,
    default: false,
  },
  loadingText: {
    type: String,
    default: 'LOADING ARCHIVE...',
  },
  error: {
    type: String,
    default: null,
  },
  hasItems: {
    type: Boolean,
    default: false,
  },
  emptyTitle: {
    type: String,
    required: true,
  },
  emptyMessage: {
    type: String,
    default: '',
  },
  showRetry: {
    type: Boolean,
    default: false,
  },
  screenClass: {
    type: String,
    default: 'management-screen',
  },
})

const emit = defineEmits(['retry'])
</script>

<template>
  <div :class="['screen-frame', screenClass]">
    <ArcadeHeading
      label="HI-SCORES"
      :title="title"
      tone="green"
      :description="description"
    />

    <div class="management-toolbar">
      <slot name="toolbar" />
    </div>

    <div v-if="error" class="error-panel" role="alert">
      <strong>ARCHIVE ERROR</strong>
      <p>{{ error }}</p>
      <PixelButton v-if="showRetry" variant="secondary" @click="emit('retry')">RETRY</PixelButton>
    </div>

    <div v-if="loading" class="empty-panel" role="status">
      <strong>{{ loadingText }}</strong>
    </div>

    <slot v-else-if="hasItems" />

    <div v-else-if="!error" class="empty-panel">
      <strong>{{ emptyTitle }}</strong>
      <p v-if="emptyMessage">{{ emptyMessage }}</p>
    </div>
  </div>
</template>
