<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import Swal from 'sweetalert2'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import ManufacturerTable from '../components/organism/ManufacturerTable.vue'
import SearchBar from '../components/molecule/SearchBar.vue'
import { useAuthStore } from '../stores/authStore'
import { useManufacturers } from '../components/composables/useManufacturers'

const {
  items,
  loading,
  error,
  fetchManufacturers,
  deleteManufacturer,
} = useManufacturers()
const authStore = useAuthStore()
const router = useRouter()
const searchTerm = ref('')
const isEditor = computed(() => authStore.hasRole('Editor'))

const filteredManufacturers = computed(() => {
  const query = searchTerm.value.trim().toLowerCase()

  if (!query) return items.value

  return items.value.filter((manufacturer) => {
    const year = manufacturer.foundedDate
      ? new Date(manufacturer.foundedDate).getUTCFullYear()
      : ''

    return [manufacturer.name, manufacturer.countryofOrigin, year]
      .some((value) => String(value ?? '').toLowerCase().includes(query))
  })
})

async function loadRecords() {
  try {
    await fetchManufacturers()
  } catch {
    return
  }
}

function editRecord(manufacturer) {
  router.push({ name: 'manufacturer-edit', params: { id: manufacturer.id } })
}

async function deleteRecord(manufacturer) {
  const result = await Swal.fire({
    title: 'DELETE RECORD?',
    text: `${manufacturer.name} will be removed from the archive.`,
    icon: 'warning',
    showCancelButton: true,
    confirmButtonText: 'DELETE',
    cancelButtonText: 'CANCEL',
    background: '#120824',
    color: '#f0f7f2',
    confirmButtonColor: '#ff4757',
    cancelButtonColor: '#26104a',
  })

  if (!result.isConfirmed) return

  try {
    await deleteManufacturer(manufacturer.id)
    await Swal.fire({
      title: 'RECORD DELETED',
      icon: 'success',
      timer: 1300,
      showConfirmButton: false,
      background: '#120824',
      color: '#f0f7f2',
    })
  } catch {
    return
  }
}

onMounted(loadRecords)

onMounted(() => {
  if (!authStore.user) {
    authStore.loadCurrentUser().catch(() => undefined)
  }
})
</script>

<template>
  <div class="screen-frame management-screen">
    <ArcadeHeading
      label="PUBLIC ARCHIVE"
      title="MANUFACTURERS"
      tone="green"
      description="Browse the companies behind the hardware archive."
    />

    <div class="management-toolbar">
      <SearchBar
        v-model="searchTerm"
        :loading="loading"
        :total="items.length"
        label="Search the manufacturer catalog"
        @refresh="loadRecords"
      />
      <PixelButton v-if="isEditor" to="/manufacturers/new" variant="primary">ADD MANUFACTURER</PixelButton>
    </div>

    <div v-if="loading" class="empty-panel" role="status">
      <strong>LOADING ARCHIVE...</strong>
    </div>

    <div v-else-if="error" class="error-panel" role="alert">
      <strong>ARCHIVE ERROR</strong>
      <p>{{ error }}</p>
    </div>

    <ManufacturerTable
      v-else-if="filteredManufacturers.length"
      :manufacturers="filteredManufacturers"
      :busy="loading"
      :can-edit="isEditor"
      :can-delete="isEditor"
      @edit="editRecord"
      @delete="deleteRecord"
    />

    <div v-else class="empty-panel">
      <strong>{{ searchTerm ? 'NO MATCHING RECORDS' : 'NO MANUFACTURERS FOUND' }}</strong>
      <p>{{ searchTerm ? 'TRY ANOTHER SEARCH TERM.' : 'ADD THE FIRST MANUFACTURER TO THE ARCHIVE.' }}</p>
    </div>
  </div>
</template>
