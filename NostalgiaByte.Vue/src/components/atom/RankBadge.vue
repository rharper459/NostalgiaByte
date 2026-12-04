<script setup>
import { computed } from 'vue'

const props = defineProps({
  rank: {
    type: Number,
    required: true,
  },
})

const tier = computed(() => {
  if (props.rank === 1) return 'gold'
  if (props.rank === 2) return 'silver'
  if (props.rank === 3) return 'bronze'
  return 'green'
})
</script>

<template>
  <span class="rank-badge" :class="`rank-badge--${tier}`">
    {{ rank }}
  </span>
</template>
