<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import {
  createEmptyGameConsole,
  useGameConsoles,
} from '../components/composables/useGameConsoles'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import GameConsoleForm from '../components/organism/GameConsoleForm.vue'

const route = useRoute()
const router = useRouter()
const {
  manufacturers,
  manufacturersLoading,
  loading,
  error,
  fieldErrors,
  clearError,
  fetchManufacturers,
  fetchGameConsole,
  updateGameConsole,
  createGameConsole,
} = useGameConsoles()
const record = ref(createEmptyGameConsole())
const ready = ref(!route.params.id)
const isEdit = computed(() => Boolean(route.params.id))

async function loadForm() {
  try {
    await fetchManufacturers()

    if (isEdit.value) {
      record.value = await fetchGameConsole(route.params.id)
    }

    ready.value = true
  } catch {
    ready.value = false
  }
}

async function saveRecord(data) {
  try {
    if (isEdit.value) {
      await updateGameConsole(route.params.id, data)
    } else {
      await createGameConsole(data)
    }

    await router.push({ name: 'consoles' })
  } catch {
    return
  }
}

function cancel() {
  router.push({ name: 'consoles' })
}

onMounted(loadForm)
</script>

<template>
  <div class="screen-frame management-screen">
    <ArcadeHeading
      label="EDITOR MODE"
      :title="isEdit ? 'UPDATE CONSOLE' : 'ADD CONSOLE'"
      tone="cyan"
      description="Enter the hardware record details below."
    />

    <div v-if="!ready && error" class="error-panel" role="alert">
      <strong>COULD NOT LOAD RECORD</strong>
      <p>{{ error }}</p>
    </div>

    <div v-else-if="!ready || manufacturersLoading" class="empty-panel" role="status">
      <strong>LOADING FORM...</strong>
    </div>

    <div v-if="ready && error" class="error-panel" role="alert">
      <strong>COULD NOT SAVE RECORD</strong>
      <p>{{ error }}</p>
    </div>

    <GameConsoleForm
      v-if="ready"
      :model-value="record"
      :manufacturers="manufacturers"
      :server-errors="fieldErrors"
      :loading="loading"
      :mode="isEdit ? 'edit' : 'create'"
      @submit="saveRecord"
      @clear-server-errors="clearError"
      @cancel="cancel"
    />
  </div>
</template>