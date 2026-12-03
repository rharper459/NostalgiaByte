<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import Swal from 'sweetalert2'
import ArcadeHeading from '../components/molecule/ArcadeHeading.vue'
import PixelButton from '../components/atom/PixelButton.vue'
import DataTable from '../components/organism/DataTable.vue'
import DisabledActionTooltip from '../components/molecule/DisabledActionTooltip.vue'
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
const columns = [
  { key: 'name', label: 'MANUFACTURER', sortLabel: 'Sort by manufacturer name', value: (item) => item.name, sortValue: (item) => item.name },
  { key: 'country', label: 'ORIGIN', sortLabel: 'Sort by country of origin', value: (item) => item.countryofOrigin, sortValue: (item) => item.countryofOrigin },
  { key: 'foundedDate', label: 'FOUNDED', sortLabel: 'Sort by founded year', value: (item) => { const date = new Date(item.foundedDate); return Number.isNaN(date.getTime()) ? '----' : date.getUTCFullYear() }, sortValue: (item) => item.foundedDate ? new Date(item.foundedDate).getTime() : null },
  { key: 'consoleCount', label: 'CONSOLES', sortLabel: 'Sort by console count', value: (item) => new Intl.NumberFormat('en-GB').format(item.totalConsolesCount ?? 0), sortValue: (item) => Number(item.totalConsolesCount) || 0 },
  { key: 'status', label: 'STATUS', sortLabel: 'Sort by status', sortValue: (item) => item.isActive ? 'active' : 'inactive' },
]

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
      label="HI-SCORES"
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

    <div v-if="error" class="error-panel" role="alert">
      <strong>ARCHIVE ERROR</strong>
      <p>{{ error }}</p>
    </div>

    <div v-if="loading" class="empty-panel" role="status">
      <strong>LOADING ARCHIVE...</strong>
    </div>

    <DataTable
      v-else-if="filteredManufacturers.length"
      :items="filteredManufacturers"
      :columns="columns"
      :default-sort="{ key: 'name', direction: 'asc' }"
      label="Manufacturer records"
      :busy="loading"
      :interactive="isEditor"
      :show-actions="isEditor"
      @select="editRecord"
    >
      <template #cell-status="{ item }">
        <span :class="item.isActive ? 'status-chip' : 'status-chip status-chip--muted'">{{ item.isActive ? 'ACTIVE' : 'INACTIVE' }}</span>
      </template>
      <template #actions="{ item }">
        <PixelButton variant="secondary" :disabled="loading" @click.stop="editRecord(item)">EDIT</PixelButton>
        <DisabledActionTooltip v-if="Number(item.totalConsolesCount) > 0" :id="`manufacturer-delete-help-${item.id}`" message="DELETE DISABLED. REMOVE OR REASSIGN THIS MANUFACTURER'S CONSOLES FIRST.">
          <PixelButton variant="secondary" class="pixel-btn--danger" disabled>DELETE</PixelButton>
        </DisabledActionTooltip>
        <PixelButton v-else variant="secondary" class="pixel-btn--danger" :disabled="loading" @click.stop="deleteRecord(item)">DELETE</PixelButton>
      </template>
    </DataTable>

    <div v-else-if="!error" class="empty-panel">
      <strong>{{ searchTerm ? 'NO MATCHING RECORDS' : 'NO MANUFACTURERS FOUND' }}</strong>
      <p>{{ searchTerm ? 'TRY ANOTHER SEARCH TERM.' : 'ADD THE FIRST MANUFACTURER TO THE ARCHIVE.' }}</p>
    </div>
  </div>
</template>
