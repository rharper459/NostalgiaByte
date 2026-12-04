<script setup>
import { onMounted } from 'vue'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import ManufacturerLocationMap from '../components/organism/ManufacturerLocationMap.vue'
import { useManufacturerLocations } from '../components/composables/useManufacturerLocations'

const { items, loading, error, fetchManufacturerLocations } = useManufacturerLocations()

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
    <div v-else-if="!items.length" class="empty-panel"><strong>NO LOCATIONS FOUND</strong></div>
    <ManufacturerLocationMap :locations="items" />
  </div>
</template>