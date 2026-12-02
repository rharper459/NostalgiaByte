<script setup>
import ArcadeDeck from '../organism/ArcadeDeck.vue'
import ArcadeMarquee from '../organism/ArcadeMarquee.vue'

defineProps({
  loading: Boolean,
  error: Boolean,
})
</script>

<template>
  <div class="cabinet-shell">
    <ArcadeMarquee :loading="loading" :error="error" />

    <div class="cabinet-bezel">
      <main class="crt-screen">
        <slot />
      </main>
    </div>

    <ArcadeDeck />
  </div>
</template>