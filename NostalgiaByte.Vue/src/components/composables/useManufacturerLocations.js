import { ref } from 'vue'
import { getManufacturers } from '@/api/manufacturers.js'
import {
  getManufacturerLocations,
  getManufacturerLocation,
  createManufacturerLocation as createRequest,
  updateManufacturerLocation as updateRequest,
  deleteManufacturerLocation as deleteRequest,
} from '@/api/manufacturerLocations.js'
import { useRequestError } from './useRequestError.js'

export function createEmptyManufacturerLocation() {
  return {
    manufacturerId: '',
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
  const { error, fieldErrors, clearError, setError } = useRequestError()

  async function request(action) {
    loading.value = true
    clearError()
    try {
      return await action()
    } catch (requestError) {
      setError(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  function fetchManufacturerLocations() {
    return request(async () => {
      items.value = await getManufacturerLocations()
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

  return {
    items, manufacturers, loading, error, fieldErrors, clearError, fetchManufacturers,
    fetchManufacturerLocations, fetchManufacturerLocation, createManufacturerLocation,
    updateManufacturerLocation, deleteManufacturerLocation,
  }
}