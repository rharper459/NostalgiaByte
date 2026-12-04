<script setup>
defineOptions({ inheritAttrs: false })

defineProps({
  id: {
    type: String,
    default: undefined,
  },
  modelValue: {
    type: [String, Number],
    default: '',
  },
  type: {
    type: String,
    default: 'text',
  },
  placeholder: {
    type: String,
    default: '',
  },
  label: {
    type: String,
    default: '',
  },
})

defineEmits(['update:modelValue'])
</script>

<template>
  <label v-if="label" class="sr-only" :for="id">{{ label }}</label>
  <input
    v-bind="$attrs"
    :id="id"
    class="pixel-input"
    :type="type"
    :value="modelValue"
    :placeholder="placeholder"
    @input="$emit('update:modelValue', $event.target.value)"
  >
</template>
