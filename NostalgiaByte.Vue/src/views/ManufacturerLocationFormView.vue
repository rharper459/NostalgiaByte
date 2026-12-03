<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import Swal from 'sweetalert2'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import ManufacturerLocationForm from '../components/organism/ManufacturerLocationForm.vue'
import { createEmptyManufacturerLocation, useManufacturerLocations } from '../components/composables/useManufacturerLocations'

const route = useRoute()
const router = useRouter()
const { items, manufacturers, loading, error, fetchManufacturerLocations, fetchManufacturerLocation, createManufacturerLocation, updateManufacturerLocation } = useManufacturerLocations()
const record = ref(createEmptyManufacturerLocation())
const ready = ref(false)
const isEdit = computed(() => !!route.params.id)

async function showError(title) {
  await Swal.fire({ title, text: error.value ?? 'The request could not be completed.', icon: 'error', background: '#120824', color: '#f0f7f2', confirmButtonColor: '#ff4757' })
}

async function loadForm() {
  try {
    await fetchManufacturerLocations()
    if (isEdit.value) record.value = await fetchManufacturerLocation(route.params.id)
    ready.value = true
  } catch { await showError('COULD NOT LOAD RECORD') }
}

async function saveRecord(data) {
  try {
    if (isEdit.value) await updateManufacturerLocation(route.params.id, data)
    else await createManufacturerLocation(data)
    await router.push({ name: 'manufacturer-locations' })
  } catch { await showError('COULD NOT SAVE RECORD') }
}

onMounted(loadForm)
</script>

<template>
  <div class="screen-frame management-screen">
    <ArcadeHeading label="EDITOR MODE" :title="isEdit ? 'UPDATE LOCATION' : 'ADD LOCATION'" tone="cyan" />
    <div v-if="!ready && error" class="error-panel" role="alert"><strong>COULD NOT LOAD RECORD</strong><p>{{ error }}</p></div>
    <div v-else-if="!ready" class="empty-panel" role="status"><strong>LOADING FORM...</strong></div>
    <div v-if="ready && error" class="error-panel" role="alert"><strong>COULD NOT SAVE RECORD</strong><p>{{ error }}</p></div>
    <ManufacturerLocationForm v-if="ready" :model-value="record" :manufacturers="manufacturers" :locations="items" :loading="loading" :mode="isEdit ? 'edit' : 'create'" @submit="saveRecord" @cancel="router.push({ name: 'manufacturer-locations' })" />
  </div>
</template>