<script setup>
import { computed, onMounted } from 'vue'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import ManufacturerLocationMap from '../components/organism/ManufacturerLocationMap.vue'
import { useManufacturerLocations } from '../components/composables/useManufacturerLocations'

const { items, loading, error, manufacturerName, manufacturerConsoleCount, fetchManufacturerLocations } = useManufacturerLocations()
const locations = computed(() => items.value.map((location) => ({
  ...location,
  manufacturerName: manufacturerName(location.manufacturerID),
  totalConsolesCount: manufacturerConsoleCount(location.manufacturerID),
})))

async function loadLocations() {
  try { await fetchManufacturerLocations() } catch { return }
}

onMounted(loadLocations)
</script>

<template>
  <div class="screen-frame management-screen">
    <ArcadeHeading label="MANUFACTURER LOCATIONS" title="WORLD MAP" tone="green" />
    <div class="management-toolbar"><PixelButton to="/locations" variant="secondary">VIEW LOCATIONS</PixelButton></div>
    <div v-if="loading" class="empty-panel" role="status"><strong>LOADING LOCATIONS...</strong></div>
    <div v-else-if="error" class="error-panel" role="alert"><strong>LOCATION ERROR</strong><p>{{ error }}</p><PixelButton variant="secondary" @click="loadLocations">RETRY</PixelButton></div>
    <div v-else-if="!locations.length" class="empty-panel"><strong>NO LOCATIONS FOUND</strong></div>
    <ManufacturerLocationMap :locations="locations" />
  </div>
</template>