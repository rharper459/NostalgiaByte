<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import ResourceListShell from '../components/template/ResourceListShell.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import { useEditorSession } from '../components/composables/useEditorSession'
import { useGameConsoles } from '../components/composables/useGameConsoles'
import { useConfirmDelete } from '../components/composables/useConfirmDelete'
import DataTable from '../components/organism/DataTable.vue'
import SearchBar from '../components/molecule/SearchBar.vue'
import { formatUtcYear } from '../utils/dates'
import { formatNumber } from '../utils/numbers'

const {
  items,
  loading,
  manufacturersLoading,
  error,
  manufacturerById,
  fetchGameConsoles,
  fetchManufacturers,
  deleteGameConsole,
} = useGameConsoles()
const { confirmDelete } = useConfirmDelete()
const { isEditor } = useEditorSession()
const router = useRouter()
const searchTerm = ref('')
const columns = [
  { key: 'name', label: 'CONSOLE', sortLabel: 'Sort by console name', value: (item) => item.name, sortValue: (item) => item.name },
  { key: 'manufacturer', label: 'MAKER', sortLabel: 'Sort by manufacturer', value: (item) => manufacturerById(item.manufacturerId)?.name ?? `MAKER #${item.manufacturerId}`, sortValue: (item) => manufacturerById(item.manufacturerId)?.name ?? `MAKER #${item.manufacturerId}` },
  { key: 'releaseYear', label: 'YEAR', sortLabel: 'Sort by release year', value: (item) => formatUtcYear(item.releaseDate), sortValue: (item) => item.releaseDate ? new Date(item.releaseDate).getTime() : null },
  { key: 'consoleGeneration', label: 'GEN', sortLabel: 'Sort by console generation', value: (item) => item.consoleGeneration, sortValue: (item) => item.consoleGeneration },
  { key: 'unitsSold', label: 'UNITS', sortLabel: 'Sort by units sold', value: (item) => formatNumber(item.unitsSold), sortValue: (item) => Number(item.unitsSold) || 0 },
  { key: 'status', label: 'STATUS', sortLabel: 'Sort by status', sortValue: (item) => item.isDiscontinued ? 'offline' : 'active' },
]

const filteredConsoles = computed(() => {
  const query = searchTerm.value.trim().toLowerCase()

  if (!query) return items.value

  return items.value.filter((gameConsole) => {
    const manufacturer = manufacturerById(gameConsole.manufacturerId)?.name ?? ''
    const year = formatUtcYear(gameConsole.releaseDate, '')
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

function deleteRecord(gameConsole) {
  return confirmDelete(gameConsole.name, () => deleteGameConsole(gameConsole.id))
}

onMounted(loadRecords)
</script>

<template>
  <ResourceListShell
    title="CONSOLES"
    description="Browse the complete hardware archive."
    screen-class="consoles-screen"
    :loading="loading || manufacturersLoading"
    :error="error"
    :has-items="filteredConsoles.length > 0"
    :empty-title="searchTerm ? 'NO MATCHING RECORDS' : 'NO CONSOLES FOUND'"
    :empty-message="searchTerm ? 'TRY ANOTHER SEARCH TERM.' : 'ADD THE FIRST CONSOLE TO THE ARCHIVE.'"
  >
    <template #toolbar>
      <SearchBar
        v-model="searchTerm"
        :loading="loading || manufacturersLoading"
        :total="items.length"
        @refresh="loadRecords"
      />
      <PixelButton v-if="isEditor" to="/consoles/new" variant="primary">ADD CONSOLE</PixelButton>
    </template>

    <DataTable
      :items="filteredConsoles"
      :columns="columns"
      :default-sort="{ key: 'unitsSold', direction: 'desc' }"
      label="Game console records"
      :busy="loading"
      :interactive="isEditor"
      :show-actions="isEditor"
      @select="editRecord"
    >
      <template #cell-status="{ item }">
        <span :class="item.isDiscontinued ? 'status-chip status-chip--muted' : 'status-chip'">{{ item.isDiscontinued ? 'OFFLINE' : 'ACTIVE' }}</span>
      </template>
      <template #actions="{ item }">
        <PixelButton variant="secondary" :disabled="loading" @click.stop="editRecord(item)">EDIT</PixelButton>
        <PixelButton variant="secondary" class="pixel-btn--danger" :disabled="loading" @click.stop="deleteRecord(item)">DELETE</PixelButton>
      </template>
    </DataTable>
  </ResourceListShell>
</template>