<script setup>
import { computed, onMounted } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import { useAuthStore } from '../../stores/authStore'

const authStore = useAuthStore()
const route = useRoute()

const statusLink = computed(() => authStore.user
  ? { name: 'consoles' }
  : { name: 'login', query: { redirect: route.fullPath } })

const statusLabel = computed(() => authStore.user ? 'ADMIN' : 'SIGN IN')

onMounted(() => {
  if (!authStore.user) {
    authStore.loadCurrentUser().catch(() => undefined)
  }
})

defineProps({
  loading: Boolean,
  error: Boolean,
})
</script>

<template>
  <header class="cabinet-marquee">
    <RouterLink class="brand" to="/" aria-label="NostalgiaByte home">
      <span class="brand-title">NOSTALGIA<span>BYTE</span></span>
    </RouterLink>

    <nav class="site-nav" aria-label="Primary navigation">
      <RouterLink to="/">HOME</RouterLink>
      <RouterLink to="/consoles">CONSOLES</RouterLink>
      <RouterLink to="/manufacturers">MANUFACTURERS</RouterLink>
      <RouterLink to="/map">MAP</RouterLink>
    </nav>

    <RouterLink
      :to="statusLink"
      class="system-status"
      :class="{ 'is-loading': loading, 'is-error': error, 'is-authenticated': authStore.user }"
      :aria-label="authStore.user ? 'Open console administration' : 'Sign in to manage consoles'"
    >
      <span class="status-light" aria-hidden="true" />
      {{ loading ? 'SYNC' : error ? 'ERR' : statusLabel }}
    </RouterLink>
  </header>
</template>
