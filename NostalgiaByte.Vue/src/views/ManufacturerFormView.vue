<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { getGameConsoles } from '../api/gameConsoles.js'
import {
  createEmptyManufacturer,
  useManufacturers,
} from '../components/composables/useManufacturers'
import ResourceFormShell from '../components/template/ResourceFormShell.vue'
import ManufacturerForm from '../components/organism/ManufacturerForm.vue'

const route = useRoute()
const router = useRouter()
const {
  loading,
  error,
  fieldErrors,
  clearError,
  fetchManufacturer,
  updateManufacturer,
  createManufacturer,
} = useManufacturers()
const record = ref(createEmptyManufacturer())
const consoles = ref([])
const ready = ref(!route.params.id)
const isEdit = computed(() => !!route.params.id)

async function loadForm() {
  if (!isEdit.value) return

  try {
    const [manufacturer, gameConsoles] = await Promise.all([
      fetchManufacturer(route.params.id),
      getGameConsoles(),
    ])
    record.value = manufacturer
    consoles.value = gameConsoles
    ready.value = true
  } catch {
    error.value ??= 'The console archive could not be loaded.'
    ready.value = false
  }
}

async function saveRecord(data) {
  try {
    if (isEdit.value) {
      await updateManufacturer(route.params.id, data)
    } else {
      await createManufacturer(data)
    }

    await router.push({ name: 'manufacturers' })
  } catch {
    return
  }
}

function cancel() {
  router.push({ name: 'manufacturers' })
}

onMounted(loadForm)
</script>

<template>
  <ResourceFormShell
    :title="isEdit ? 'UPDATE MANUFACTURER' : 'ADD MANUFACTURER'"
    description="Enter the manufacturer record details below."
    :ready="ready"
    :error="error"
  >
    <ManufacturerForm
      :model-value="record"
      :consoles="consoles"
      :server-errors="fieldErrors"
      :loading="loading"
      :mode="isEdit ? 'edit' : 'create'"
      @submit="saveRecord"
      @clear-server-errors="clearError"
      @cancel="cancel"
    />
  </ResourceFormShell>
</template>
