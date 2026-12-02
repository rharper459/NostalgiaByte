<script setup>
import { computed, onMounted, ref } from 'vue'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import SearchBar from '../components/molecule/SearchBar.vue'
import ConsoleTable from '../components/organism/ConsoleTable.vue'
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

    <div v-if="loading || manufacturersLoading" class="empty-panel" role="status">
      <strong>LOADING ROM...</strong>
    </div>

    <div v-else-if="error" class="error-panel" role="alert">
      <strong>COULD NOT LOAD CATALOG</strong>
      <p>{{ error }}</p>
    </div>

    <ConsoleTable v-else-if="filteredConsoles.length" :consoles="filteredConsoles" />

    <div v-else class="empty-panel">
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
