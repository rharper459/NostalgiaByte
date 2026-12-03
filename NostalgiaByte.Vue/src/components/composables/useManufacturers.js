import { ref } from 'vue'
import {
  createManufacturer as createManufacturerRequest,
  deleteManufacturer as deleteManufacturerRequest,
  getManufacturer as getManufacturerRequest,
  getManufacturers,
  updateManufacturer as updateManufacturerRequest,
} from '@/api/manufacturers.js'
import { useRequestError } from './useRequestError.js'

export function createEmptyManufacturer() {
  return {
    id: 0,
    name: '',
    countryofOrigin: '',
    foundedDate: '',
    noLongerActiveDate: null,
    isActive: true,
    totalConsolesCount: 0,
  }
}

export function useManufacturers() {
  const items = ref([])
  const loading = ref(false)
  const { error, fieldErrors, clearError, setError } = useRequestError()

  async function fetchManufacturers() {
    loading.value = true
    clearError()

    try {
      items.value = await getManufacturers()
    } catch (requestError) {
      setError(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  async function fetchManufacturer(id) {
    loading.value = true
    clearError()

    try {
      return await getManufacturerRequest(id)
    } catch (requestError) {
      setError(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  async function createManufacturer(data) {
    loading.value = true
    clearError()

    try {
      const created = await createManufacturerRequest(data)
      items.value.push(created)
      return created
    } catch (requestError) {
      setError(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  async function updateManufacturer(id, data) {
    loading.value = true
    clearError()

    try {
      await updateManufacturerRequest(id, data)
      const itemIndex = items.value.findIndex((item) => item.id === Number(id))
      const updated = {
        ...(items.value[itemIndex] ?? {}),
        ...data,
        id: Number(id),
      }

      if (itemIndex >= 0) {
        items.value[itemIndex] = updated
      }

      return updated
    } catch (requestError) {
      setError(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  async function deleteManufacturer(id) {
    loading.value = true
    clearError()

    try {
      await deleteManufacturerRequest(id)
      items.value = items.value.filter((item) => item.id !== Number(id))
    } catch (requestError) {
      setError(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  return {
    items,
    loading,
    error,
    fieldErrors,
    clearError,
    fetchManufacturers,
    fetchManufacturer,
    createManufacturer,
    updateManufacturer,
    deleteManufacturer,
  }
}
