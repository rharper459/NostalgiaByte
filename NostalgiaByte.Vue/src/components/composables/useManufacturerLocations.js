import { ref } from 'vue'
import { getManufacturers } from '@/api/manufacturers.js'
import {
  getManufacturerLocations,
  getManufacturerLocation,
  createManufacturerLocation as createRequest,
  updateManufacturerLocation as updateRequest,
  deleteManufacturerLocation as deleteRequest,
} from '@/api/manufacturerLocations.js'

export function createEmptyManufacturerLocation() {
  return {
    manufacturerID: '',
    name: '',
    latitude: '',
    longitude: '',
    isPrimary: false,
    validFromDate: '',
    validToDate: '',
    description: '',
  }
}

export function useManufacturerLocations() {
  const items = ref([])
  const manufacturers = ref([])
  const loading = ref(false)
  const error = ref(null)

  async function request(action) {
    loading.value = true
    error.value = null
    try {
      return await action()
    } catch (requestError) {
      error.value = requestError.response?.data?.detail
        ?? requestError.response?.data?.title
        ?? 'The location archive could not complete that request.'
      throw requestError
    } finally {
      loading.value = false
    }
  }

  function fetchManufacturerLocations() {
    return request(async () => {
      const [locations, lookup] = await Promise.all([getManufacturerLocations(), getManufacturers()])
      items.value = locations
      manufacturers.value = lookup
    })
  }

  function fetchManufacturers() {
    return request(async () => { manufacturers.value = await getManufacturers() })
  }

  function fetchManufacturerLocation(id) {
    return request(() => getManufacturerLocation(id))
  }

  function createManufacturerLocation(data) {
    return request(async () => {
      const created = await createRequest(data)
      items.value.push(created)
      return created
    })
  }

  function updateManufacturerLocation(id, data) {
    return request(() => updateRequest(id, data))
  }

  function deleteManufacturerLocation(id) {
    return request(async () => {
      await deleteRequest(id)
      items.value = items.value.filter((item) => item.id !== Number(id))
    })
  }

  function manufacturerName(id) {
    return manufacturers.value.find((manufacturer) => manufacturer.id === id)?.name ?? 'Unknown manufacturer'
  }

  function manufacturerConsoleCount(id) {
    return manufacturers.value.find((manufacturer) => manufacturer.id === id)?.totalConsolesCount ?? 0
  }

  return {
    items, manufacturers, loading, error, manufacturerName, manufacturerConsoleCount, fetchManufacturers,
    fetchManufacturerLocations, fetchManufacturerLocation, createManufacturerLocation,
    updateManufacturerLocation, deleteManufacturerLocation,
  }
}