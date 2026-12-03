<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import Swal from 'sweetalert2'
import { getGameConsoles } from '../api/gameConsoles.js'
import {
  createEmptyManufacturer,
  useManufacturers,
} from '../components/composables/useManufacturers'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import ManufacturerForm from '../components/organism/ManufacturerForm.vue'

const route = useRoute()
const router = useRouter()
const {
  loading,
  error,
  fetchManufacturer,
  updateManufacturer,
  createManufacturer,
} = useManufacturers()
const record = ref(createEmptyManufacturer())
const consoles = ref([])
const ready = ref(!route.params.id)
const isEdit = computed(() => !!route.params.id)

async function showError(title) {
  await Swal.fire({
    title,
    text: error.value ?? 'The request could not be completed.',
    icon: 'error',
    background: '#120824',
    color: '#f0f7f2',
    confirmButtonColor: '#ff4757',
  })
}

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
    await showError('COULD NOT LOAD RECORD')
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
    await showError('COULD NOT SAVE RECORD')
  }
}

function cancel() {
  router.push({ name: 'manufacturers' })
}

onMounted(loadForm)
</script>

<template>
  <div class="screen-frame management-screen">
    <ArcadeHeading
      label="EDITOR MODE"
      :title="isEdit ? 'UPDATE MANUFACTURER' : 'ADD MANUFACTURER'"
      tone="cyan"
      description="Enter the manufacturer record details below."
    />

    <div v-if="!ready && error" class="error-panel" role="alert">
      <strong>COULD NOT LOAD RECORD</strong>
      <p>{{ error }}</p>
    </div>

    <div v-else-if="!ready" class="empty-panel" role="status">
      <strong>LOADING FORM...</strong>
    </div>

    <div v-if="ready && error" class="error-panel" role="alert">
      <strong>COULD NOT SAVE RECORD</strong>
      <p>{{ error }}</p>
    </div>

    <ManufacturerForm
      v-if="ready"
      :model-value="record"
      :consoles="consoles"
      :loading="loading"
      :mode="isEdit ? 'edit' : 'create'"
      @submit="saveRecord"
      @cancel="cancel"
    />
  </div>
</template>
