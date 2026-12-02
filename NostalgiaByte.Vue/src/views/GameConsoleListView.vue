<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import Swal from 'sweetalert2'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import { useGameConsoles } from '../components/composables/useGameConsoles'
import GameConsoleTable from '../components/organism/GameConsoleTable.vue'
import SearchBar from '../components/molecule/SearchBar.vue'
import { useAuthStore } from '../stores/authStore'

const {
  items,
  manufacturers,
  loading,
  manufacturersLoading,
  error,
  manufacturerById,
  fetchGameConsoles,
  fetchManufacturers,
  deleteGameConsole,
} = useGameConsoles()
const authStore = useAuthStore()
const router = useRouter()
const searchTerm = ref('')
const isEditor = computed(() => authStore.hasRole('Editor'))

const filteredConsoles = computed(() => {
  const query = searchTerm.value.trim().toLowerCase()

  if (!query) return items.value

  return items.value.filter((gameConsole) => {
    const manufacturer = manufacturerById(gameConsole.manufacturerID)?.name ?? ''
    const year = gameConsole.releaseDate ? new Date(gameConsole.releaseDate).getUTCFullYear() : ''
    return [gameConsole.name, manufacturer, year, gameConsole.description]
      .some((value) => String(value ?? '').toLowerCase().includes(query))
  })
})

async function loadRecords() {
  try {
    await Promise.all([
      fetchGameConsoles(),
      fetchManufacturers(),
    ])
  } catch {
    return
  }
}

function editRecord(gameConsole) {
  router.push({ name: 'game-console-edit', params: { id: gameConsole.id } })
}

async function deleteRecord(gameConsole) {
  const result = await Swal.fire({
    title: 'DELETE RECORD?',
    text: `${gameConsole.name} will be removed from the archive.`,
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'DELETE',
    cancelButtonText: 'CANCEL',
    background: '#120824',
    color: '#f0f7f2',
    confirmButtonColor: '#ff4757',
    cancelButtonColor: '#26104a',
  })

  if (!result.isConfirmed) return

  try {
    await deleteGameConsole(gameConsole.id)
    await Swal.fire({
      title: 'RECORD DELETED',
      icon: 'success',
      timer: 1300,
      showConfirmButton: false,
      background: '#120824',
      color: '#f0f7f2',
    })
  } catch {
    return
  }
}

onMounted(loadRecords)

onMounted(() => {
  if (!authStore.user) {
    authStore.loadCurrentUser().catch(() => undefined)
  }
})
</script>

<template>
  <div class="screen-frame consoles-screen">
    <ArcadeHeading
      label="PUBLIC ARCHIVE"
      title="CONSOLES"
      tone="green"
      description="Browse the complete hardware archive."
    />

    <div class="management-toolbar">
      <SearchBar
        v-model="searchTerm"
        :loading="loading || manufacturersLoading"
        :total="items.length"
        @refresh="loadRecords"
      />
      <PixelButton v-if="isEditor" to="/consoles/new" variant="primary">ADD CONSOLE</PixelButton>
    </div>

    <div v-if="loading || manufacturersLoading" class="empty-panel" role="status">
      <strong>LOADING ARCHIVE...</strong>
    </div>

    <div v-else-if="error" class="error-panel" role="alert">
      <strong>ARCHIVE ERROR</strong>
      <p>{{ error }}</p>
    </div>

    <GameConsoleTable
      v-else-if="filteredConsoles.length"
      :consoles="filteredConsoles"
      :manufacturers="manufacturers"
      :busy="loading"
      :can-edit="isEditor"
      :can-delete="isEditor"
      @edit="editRecord"
      @delete="deleteRecord"
    />

    <div v-else class="empty-panel">
      <strong>{{ searchTerm ? 'NO MATCHING RECORDS' : 'NO CONSOLES FOUND' }}</strong>
      <p>{{ searchTerm ? 'TRY ANOTHER SEARCH TERM.' : 'ADD THE FIRST CONSOLE TO THE ARCHIVE.' }}</p>
    </div>
  </div>
</template>