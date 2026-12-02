<script setup>
import PixelButton from '../atom/PixelButton.vue'
import PixelInput from '../atom/PixelInput.vue'

defineProps({
  modelValue: {
    type: String,
    default: '',
  },
  loading: {
    type: Boolean,
    default: false,
  },
  total: {
    type: Number,
    default: 0,
  },
  label: {
    type: String,
    default: 'Search the console catalog',
  },
})

defineEmits(['update:modelValue', 'refresh'])
</script>

<template>
  <div class="catalog-tools">
    <div class="catalog-total">
      <span>UNITS</span>
      <strong>{{ String(total).padStart(2, '0') }}</strong>
    </div>

    <PixelInput
      id="catalog-search"
      :model-value="modelValue"
      type="search"
      :label="label"
      placeholder="FILTER NAME / MAKER / YEAR"
      @update:model-value="$emit('update:modelValue', $event)"
    />

    <PixelButton
      variant="secondary"
      :disabled="loading"
      @click="$emit('refresh')"
    >
      {{ loading ? 'LOADING...' : 'SYNC' }}
    </PixelButton>
  </div>
</template>
