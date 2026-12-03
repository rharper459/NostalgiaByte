<script setup>
import { computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import Swal from 'sweetalert2'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import DataTable from '../components/organism/DataTable.vue'
import { useManufacturerLocations } from '../components/composables/useManufacturerLocations'
import { useAuthStore } from '../stores/authStore'

const { items, loading, error, manufacturerName, fetchManufacturerLocations, deleteManufacturerLocation } = useManufacturerLocations()
const authStore = useAuthStore()
const router = useRouter()
const isEditor = computed(() => authStore.hasRole('Editor'))
const columns = [
  { key: 'manufacturer', label: 'MANUFACTURER', sortLabel: 'Sort by manufacturer', value: (item) => manufacturerName(item.manufacturerID), sortValue: (item) => manufacturerName(item.manufacturerID) },
  { key: 'name', label: 'LOCATION', sortLabel: 'Sort by location', value: (item) => item.name, sortValue: (item) => item.name },
  { key: 'latitude', label: 'LATITUDE', sortLabel: 'Sort by latitude', value: (item) => item.latitude, sortValue: (item) => Number(item.latitude) },
  { key: 'longitude', label: 'LONGITUDE', sortLabel: 'Sort by longitude', value: (item) => item.longitude, sortValue: (item) => Number(item.longitude) },
  { key: 'primary', label: 'PRIMARY', sortLabel: 'Sort by primary location', value: (item) => item.isPrimary ? 'YES' : 'NO', sortValue: (item) => item.isPrimary },
]

async function loadRecords() {
  try { await fetchManufacturerLocations() } catch { return }
}

async function deleteRecord(location) {
  const result = await Swal.fire({
    title: 'DELETE RECORD?', text: `${location.name} will be removed from the archive.`,
    icon: 'warning', showCancelButton: true, confirmButtonText: 'DELETE', cancelButtonText: 'CANCEL',
    background: '#120824', color: '#f0f7f2', confirmButtonColor: '#ff4757', cancelButtonColor: '#26104a',
  })
  if (!result.isConfirmed) return
  try { await deleteManufacturerLocation(location.id) } catch { return }
}

onMounted(() => {
  loadRecords()
  if (!authStore.user) authStore.loadCurrentUser().catch(() => undefined)
})
</script>

<template>
  <div class="screen-frame management-screen">
    <ArcadeHeading label="HI-SCORES" title="LOCATIONS" tone="green" />
    <div class="management-toolbar">
      <PixelButton to="/map" variant="secondary">VIEW MAP</PixelButton>
      <PixelButton v-if="isEditor" to="/locations/new" variant="primary">ADD LOCATION</PixelButton>
    </div>
    <div v-if="error" class="error-panel" role="alert"><strong>ARCHIVE ERROR</strong><p>{{ error }}</p><PixelButton variant="secondary" @click="loadRecords">RETRY</PixelButton></div>
    <div v-if="loading" class="empty-panel" role="status"><strong>LOADING LOCATIONS...</strong></div>
    <DataTable
      v-else-if="items.length" :items="items" :columns="columns"
      :default-sort="{ key: 'manufacturer', direction: 'asc' }" label="Manufacturer locations" :show-actions="isEditor"
    >
      <template #actions="{ item }">
        <PixelButton variant="secondary" :disabled="loading" @click="router.push({ name: 'manufacturer-location-edit', params: { id: item.id } })">EDIT</PixelButton>
        <PixelButton variant="secondary" class="pixel-btn--danger" :disabled="loading" @click="deleteRecord(item)">DELETE</PixelButton>
      </template>
    </DataTable>
    <div v-else-if="!error" class="empty-panel"><strong>NO LOCATIONS FOUND</strong></div>
  </div>
</template>