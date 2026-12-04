import { computed, onMounted } from 'vue'
import { useAuthStore } from '@/stores/authStore.js'

export function useEditorSession() {
  const authStore = useAuthStore()
  const isEditor = computed(() => authStore.hasRole('Editor'))

  onMounted(() => {
    if (!authStore.user) {
      authStore.loadCurrentUser().catch(() => undefined)
    }
  })

  return { authStore, isEditor }
}
