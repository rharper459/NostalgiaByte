<script setup>
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
import ResourceListShell from '../components/template/ResourceListShell.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import DataTable from '../components/organism/DataTable.vue'
import { useEditorSession } from '../components/composables/useEditorSession'
import { useManufacturerLocations } from '../components/composables/useManufacturerLocations'
import { useConfirmDelete } from '../components/composables/useConfirmDelete'

const { items, loading, error, fetchManufacturerLocations, deleteManufacturerLocation } = useManufacturerLocations()
const { confirmDelete } = useConfirmDelete()
const { isEditor } = useEditorSession()
const router = useRouter()
const columns = [
  { key: 'manufacturer', label: 'MANUFACTURER', sortLabel: 'Sort by manufacturer', value: (item) => item.manufacturerName, sortValue: (item) => item.manufacturerName },
  { key: 'name', label: 'LOCATION', sortLabel: 'Sort by location', value: (item) => item.name, sortValue: (item) => item.name },
  { key: 'latitude', label: 'LATITUDE', sortLabel: 'Sort by latitude', value: (item) => item.latitude, sortValue: (item) => Number(item.latitude) },
  { key: 'longitude', label: 'LONGITUDE', sortLabel: 'Sort by longitude', value: (item) => item.longitude, sortValue: (item) => Number(item.longitude) },
  { key: 'primary', label: 'PRIMARY', sortLabel: 'Sort by primary location', value: (item) => item.isPrimary ? 'YES' : 'NO', sortValue: (item) => item.isPrimary },
]

async function loadRecords() {
  try { await fetchManufacturerLocations() } catch { return }
}

function deleteRecord(location) {
  return confirmDelete(location.name, () => deleteManufacturerLocation(location.id))
}

onMounted(loadRecords)
</script>

<template>
  <ResourceListShell
    title="LOCATIONS"
    :loading="loading"
    loading-text="LOADING LOCATIONS..."
    :error="error"
    :has-items="items.length > 0"
    empty-title="NO LOCATIONS FOUND"
    show-retry
    @retry="loadRecords"
  >
    <template #toolbar>
      <PixelButton to="/map" variant="secondary">VIEW MAP</PixelButton>
      <PixelButton v-if="isEditor" to="/locations/new" variant="primary">ADD LOCATION</PixelButton>
    </template>

    <DataTable
      :items="items"
      :columns="columns"
      :default-sort="{ key: 'manufacturer', direction: 'asc' }"
      label="Manufacturer locations"
      :show-actions="isEditor"
    >
      <template #actions="{ item }">
        <PixelButton variant="secondary" :disabled="loading" @click="router.push({ name: 'manufacturer-location-edit', params: { id: item.id } })">EDIT</PixelButton>
        <PixelButton variant="secondary" class="pixel-btn--danger" :disabled="loading" @click="deleteRecord(item)">DELETE</PixelButton>
      </template>
    </DataTable>
  </ResourceListShell>
</template>