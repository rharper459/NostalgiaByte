<script setup>
import { computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import Swal from 'sweetalert2'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import ManufacturerLocationTable from '../components/organism/ManufacturerLocationTable.vue'
import { useManufacturerLocations } from '../components/composables/useManufacturerLocations'
import { useAuthStore } from '../stores/authStore'

const { items, loading, error, manufacturerName, fetchManufacturerLocations, deleteManufacturerLocation } = useManufacturerLocations()
const authStore = useAuthStore()
const router = useRouter()
const isEditor = computed(() => authStore.hasRole('Editor'))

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
    <ArcadeHeading label="PUBLIC ARCHIVE" title="LOCATIONS" tone="green" />
    <div class="management-toolbar">
      <PixelButton to="/map" variant="secondary">VIEW MAP</PixelButton>
      <PixelButton v-if="isEditor" to="/locations/new" variant="primary">ADD LOCATION</PixelButton>
    </div>
    <div v-if="loading" class="empty-panel" role="status"><strong>LOADING LOCATIONS...</strong></div>
    <div v-else-if="error" class="error-panel" role="alert"><strong>ARCHIVE ERROR</strong><p>{{ error }}</p><PixelButton variant="secondary" @click="loadRecords">RETRY</PixelButton></div>
    <ManufacturerLocationTable
      v-else-if="items.length" :locations="items" :manufacturer-name="manufacturerName" :can-edit="isEditor" :busy="loading"
      @edit="router.push({ name: 'manufacturer-location-edit', params: { id: $event.id } })" @delete="deleteRecord"
    />
    <div v-else class="empty-panel"><strong>NO LOCATIONS FOUND</strong></div>
  </div>
</template>