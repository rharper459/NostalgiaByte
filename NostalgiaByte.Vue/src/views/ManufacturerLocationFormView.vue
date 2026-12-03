<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import ResourceFormShell from '../components/template/ResourceFormShell.vue'
import ManufacturerLocationForm from '../components/organism/ManufacturerLocationForm.vue'
import { createEmptyManufacturerLocation, useManufacturerLocations } from '../components/composables/useManufacturerLocations'

const route = useRoute()
const router = useRouter()
const {
  items,
  manufacturers,
  loading,
  error,
  fieldErrors,
  clearError,
  fetchManufacturers,
  fetchManufacturerLocations,
  fetchManufacturerLocation,
  createManufacturerLocation,
  updateManufacturerLocation,
} = useManufacturerLocations()
const record = ref(createEmptyManufacturerLocation())
const ready = ref(false)
const isEdit = computed(() => !!route.params.id)

async function loadForm() {
  try {
    await Promise.all([
      fetchManufacturers(),
      fetchManufacturerLocations(),
    ])
    if (isEdit.value) record.value = await fetchManufacturerLocation(route.params.id)
    ready.value = true
  } catch { return }
}

async function saveRecord(data) {
  try {
    if (isEdit.value) await updateManufacturerLocation(route.params.id, data)
    else await createManufacturerLocation(data)
    await router.push({ name: 'manufacturer-locations' })
  } catch { return }
}

onMounted(loadForm)
</script>

<template>
  <ResourceFormShell
    :title="isEdit ? 'UPDATE LOCATION' : 'ADD LOCATION'"
    :ready="ready"
    :error="error"
  >
    <ManufacturerLocationForm
      :model-value="record"
      :manufacturers="manufacturers"
      :locations="items"
      :server-errors="fieldErrors"
      :loading="loading"
      :mode="isEdit ? 'edit' : 'create'"
      @submit="saveRecord"
      @clear-server-errors="clearError"
      @cancel="router.push({ name: 'manufacturer-locations' })"
    />
  </ResourceFormShell>
</template>