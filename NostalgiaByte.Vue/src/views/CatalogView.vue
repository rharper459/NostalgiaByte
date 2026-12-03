<script setup>
import { computed, onMounted, ref } from 'vue'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import SearchBar from '../components/molecule/SearchBar.vue'
import DataTable from '../components/organism/DataTable.vue'
import RankBadge from '../components/atom/RankBadge.vue'
import { useGameConsoles } from '../components/composables/useGameConsoles'

const {
  items,
  manufacturers,
  loading,
  manufacturersLoading,
  error,
  manufacturerById,
  fetchGameConsoles,
  fetchManufacturers,
} = useGameConsoles()
const searchTerm = ref('')
const columns = [
  { key: 'rank', label: 'RNK', sortable: false, rowHeader: false, cellClass: 'leaderboard-rank' },
  { key: 'name', label: 'CONSOLE', sortLabel: 'Sort by console name', rowHeader: true, value: (item) => item.name },
  { key: 'manufacturer', label: 'MAKER', sortLabel: 'Sort by manufacturer', cellClass: 'leaderboard-maker', value: (item) => item.manufacturer },
  { key: 'releaseYear', label: 'YEAR', sortLabel: 'Sort by release year', cellClass: 'leaderboard-year', value: (item) => item.releaseYear, sortValue: (item) => item.releaseYear === '----' ? null : Number(item.releaseYear) },
  { key: 'unitsSold', label: 'UNITS SOLD', sortLabel: 'Sort by units sold', cellClass: 'leaderboard-units', value: (item) => new Intl.NumberFormat('en-GB').format(item.unitsSold ?? 0), sortValue: (item) => Number(item.unitsSold) || 0 },
  { key: 'description', label: 'NOTES', sortLabel: 'Sort by notes', cellClass: 'leaderboard-notes', value: (item) => item.description || '---', sortValue: (item) => item.description },
]

function rowTier(item, index) {
  return index < 3 ? `is-rank-${index + 1}` : 'is-rank-other'
}

function releaseYear(value) {
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? '----' : date.getUTCFullYear()
}

const filteredConsoles = computed(() => {
  const query = searchTerm.value.trim().toLowerCase()
  const consoles = items.value.map((gameConsole) => ({
    ...gameConsole,
    manufacturer: manufacturerById(gameConsole.manufacturerID)?.name
      ?? `MAKER #${gameConsole.manufacturerID}`,
    releaseYear: releaseYear(gameConsole.releaseDate),
  }))

  if (!query) {
    return consoles
  }

  return consoles.filter((console) =>
    [console.name, console.manufacturer, console.releaseYear]
      .some((value) => String(value).toLowerCase().includes(query)),
  )
})

async function loadCatalog() {
  try {
    await Promise.all([
      fetchGameConsoles(),
      fetchManufacturers(),
    ])
  } catch {
    return
  }
}

function refreshCatalog() {
  loadCatalog()
}

onMounted(loadCatalog)
</script>

<template>
  <div class="screen-frame catalog-screen">
    <ArcadeHeading
      label="HI-SCORES"
      title="HIGH SCORES"
      tone="green"
      description="CONSOLE CATALOG LEADERBOARD"
    />

    <SearchBar
      v-model="searchTerm"
      :loading="loading || manufacturersLoading"
      :total="items.length"
      @refresh="refreshCatalog"
    />

    <div v-if="error" class="error-panel" role="alert">
      <strong>COULD NOT LOAD CATALOG</strong>
      <p>{{ error }}</p>
    </div>

    <div v-if="loading || manufacturersLoading" class="empty-panel" role="status">
      <strong>LOADING ROM...</strong>
    </div>

    <DataTable v-else-if="filteredConsoles.length" :items="filteredConsoles" :columns="columns"
      :default-sort="{ key: 'unitsSold', direction: 'desc' }" label="Console catalog table" variant="leaderboard" :row-class="rowTier">
      <template #cell-rank="{ index }"><RankBadge :rank="index + 1" /></template>
    </DataTable>

    <div v-else-if="!error" class="empty-panel">
      <strong>{{ searchTerm ? 'NO MATCHING RECORDS' : 'NO RECORDS FOUND' }}</strong>
      <p>
        {{ searchTerm
          ? 'TRY ANOTHER CONSOLE, MAKER OR YEAR.'
          : 'THE CATALOG IS CURRENTLY EMPTY.' }}
      </p>
    </div>
  </div>
</template>

<style scoped>
.sr-only {
  position: absolute;
  width: 1px;
  height: 1px;
  padding: 0;
  margin: -1px;
  overflow: hidden;
  clip: rect(0, 0, 0, 0);
  white-space: nowrap;
  border: 0;
}
</style>
