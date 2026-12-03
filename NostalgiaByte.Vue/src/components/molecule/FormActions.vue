<script setup>
import PixelButton from '../atom/PixelButton.vue'

defineProps({
  loading: Boolean,
  mode: { type: String, default: 'create' },
})

defineEmits(['cancel'])
</script>

<template>
  <div class="resource-form__actions">
    <PixelButton type="submit" variant="primary" :disabled="loading">
      {{ loading ? 'SAVING...' : mode === 'edit' ? 'UPDATE RECORD' : 'ADD RECORD' }}
    </PixelButton>
    <PixelButton type="button" variant="secondary" :disabled="loading" @click="$emit('cancel')">CANCEL</PixelButton>
  </div>
</template>