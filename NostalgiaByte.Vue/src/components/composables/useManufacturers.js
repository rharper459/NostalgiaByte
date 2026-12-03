import { ref } from 'vue'
import {
  createManufacturer as createManufacturerRequest,
  deleteManufacturer as deleteManufacturerRequest,
  getManufacturer as getManufacturerRequest,
  getManufacturers,
  updateManufacturer as updateManufacturerRequest,
} from '@/api/manufacturers.js'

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

function getErrorMessage(error) {
  return error.response?.data?.detail
    ?? error.response?.data?.title
    ?? 'The manufacturer archive could not complete that request.'
}

export function useManufacturers() {
  const items = ref([])
  const loading = ref(false)
  const error = ref(null)

  async function fetchManufacturers() {
    loading.value = true
    error.value = null

    try {
      items.value = await getManufacturers()
    } catch (requestError) {
      error.value = getErrorMessage(requestError)
    } finally {
      loading.value = false
    }
  }

  async function fetchManufacturer(id) {
    loading.value = true
    error.value = null

    try {
      return await getManufacturerRequest(id)
    } catch (requestError) {
      error.value = getErrorMessage(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  async function createManufacturer(data) {
    loading.value = true
    error.value = null

    try {
      const created = await createManufacturerRequest(data)
      items.value.push(created)
      return created
    } catch (requestError) {
      error.value = getErrorMessage(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  async function updateManufacturer(id, data) {
    loading.value = true
    error.value = null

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
      error.value = getErrorMessage(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  async function deleteManufacturer(id) {
    loading.value = true
    error.value = null

    try {
      await deleteManufacturerRequest(id)
      items.value = items.value.filter((item) => item.id !== Number(id))
    } catch (requestError) {
      error.value = getErrorMessage(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  return {
    items,
    loading,
    error,
    fetchManufacturers,
    fetchManufacturer,
    createManufacturer,
    updateManufacturer,
    deleteManufacturer,
  }
}
