<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import ResourceListShell from '../components/template/ResourceListShell.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import DataTable from '../components/organism/DataTable.vue'
import DisabledActionTooltip from '../components/molecule/DisabledActionTooltip.vue'
import SearchBar from '../components/molecule/SearchBar.vue'
import { useEditorSession } from '../components/composables/useEditorSession'
import { useManufacturers } from '../components/composables/useManufacturers'
import { useConfirmDelete } from '../components/composables/useConfirmDelete'
import { formatUtcYear } from '../utils/dates'
import { formatNumber } from '../utils/numbers'

const {
  items,
  loading,
  error,
  fetchManufacturers,
  deleteManufacturer,
} = useManufacturers()
const { confirmDelete } = useConfirmDelete()
const { isEditor } = useEditorSession()
const router = useRouter()
const searchTerm = ref('')
const columns = [
  { key: 'name', label: 'MANUFACTURER', sortLabel: 'Sort by manufacturer name', value: (item) => item.name, sortValue: (item) => item.name },
  { key: 'country', label: 'ORIGIN', sortLabel: 'Sort by country of origin', value: (item) => item.countryOfOrigin, sortValue: (item) => item.countryOfOrigin },
  { key: 'foundedDate', label: 'FOUNDED', sortLabel: 'Sort by founded year', value: (item) => formatUtcYear(item.foundedDate), sortValue: (item) => item.foundedDate ? new Date(item.foundedDate).getTime() : null },
  { key: 'consoleCount', label: 'CONSOLES', sortLabel: 'Sort by console count', value: (item) => formatNumber(item.totalConsolesCount ?? 0), sortValue: (item) => Number(item.totalConsolesCount) || 0 },
  { key: 'status', label: 'STATUS', sortLabel: 'Sort by status', sortValue: (item) => item.isActive ? 'active' : 'inactive' },
]

const filteredManufacturers = computed(() => {
  const query = searchTerm.value.trim().toLowerCase()

  if (!query) return items.value

  return items.value.filter((manufacturer) => {
    const year = formatUtcYear(manufacturer.foundedDate, '')

    return [manufacturer.name, manufacturer.countryOfOrigin, year]
      .some((value) => String(value ?? '').toLowerCase().includes(query))
  })
})

async function loadRecords() {
  try {
    await fetchManufacturers()
  } catch {
    return
  }
}

function editRecord(manufacturer) {
  router.push({ name: 'manufacturer-edit', params: { id: manufacturer.id } })
}

function deleteRecord(manufacturer) {
  return confirmDelete(manufacturer.name, () => deleteManufacturer(manufacturer.id))
}

onMounted(loadRecords)
</script>

<template>
  <ResourceListShell
    title="MANUFACTURERS"
    description="Browse the companies behind the hardware archive."
    :loading="loading"
    :error="error"
    :has-items="filteredManufacturers.length > 0"
    :empty-title="searchTerm ? 'NO MATCHING RECORDS' : 'NO MANUFACTURERS FOUND'"
    :empty-message="searchTerm ? 'TRY ANOTHER SEARCH TERM.' : 'ADD THE FIRST MANUFACTURER TO THE ARCHIVE.'"
  >
    <template #toolbar>
      <SearchBar
        v-model="searchTerm"
        :loading="loading"
        :total="items.length"
        label="Search the manufacturer catalog"
        @refresh="loadRecords"
      />
      <PixelButton v-if="isEditor" to="/manufacturers/new" variant="primary">ADD MANUFACTURER</PixelButton>
    </template>

    <DataTable
      :items="filteredManufacturers"
      :columns="columns"
      :default-sort="{ key: 'name', direction: 'asc' }"
      label="Manufacturer records"
      :busy="loading"
      :interactive="isEditor"
      :show-actions="isEditor"
      @select="editRecord"
    >
      <template #cell-status="{ item }">
        <span :class="item.isActive ? 'status-chip' : 'status-chip status-chip--muted'">{{ item.isActive ? 'ACTIVE' : 'INACTIVE' }}</span>
      </template>
      <template #actions="{ item }">
        <PixelButton variant="secondary" :disabled="loading" @click.stop="editRecord(item)">EDIT</PixelButton>
        <DisabledActionTooltip v-if="Number(item.totalConsolesCount) > 0" :id="`manufacturer-delete-help-${item.id}`" message="DELETE DISABLED. REMOVE OR REASSIGN THIS MANUFACTURER'S CONSOLES FIRST.">
          <PixelButton variant="secondary" class="pixel-btn--danger" disabled>DELETE</PixelButton>
        </DisabledActionTooltip>
        <PixelButton v-else variant="secondary" class="pixel-btn--danger" :disabled="loading" @click.stop="deleteRecord(item)">DELETE</PixelButton>
      </template>
    </DataTable>
  </ResourceListShell>
</template>
