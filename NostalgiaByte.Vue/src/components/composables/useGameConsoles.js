import { ref } from 'vue'
import {
  createGameConsole as createGameConsoleRequest,
  deleteGameConsole as deleteGameConsoleRequest,
  getGameConsole as getGameConsoleRequest,
  getGameConsoles,
  updateGameConsole as updateGameConsoleRequest,
} from '@/api/gameConsoles.js'
import { getManufacturers } from '@/api/manufacturers.js'

export function createEmptyGameConsole() {
  return {
    id: 0,
    name: '',
    manufacturerID: '',
    releaseDate: '',
    consoleGeneration: 1,
    unitsSold: 0,
    description: '',
    discontinuedDate: null,
    isDiscontinued: false,
  }
}

function getErrorMessage(error) {
  return error.response?.data?.title
    ?? error.response?.data?.detail
    ?? 'The console archive could not complete that request.'
}

export function useGameConsoles() {
  const items = ref([])
  const manufacturers = ref([])
  const loading = ref(false)
  const manufacturersLoading = ref(false)
  const error = ref(null)

  function manufacturerById(id) {
    return manufacturers.value.find((manufacturer) => manufacturer.id === Number(id))
  }

  async function fetchGameConsoles() {
    loading.value = true
    error.value = null

    try {
      items.value = await getGameConsoles()
    } catch (requestError) {
      error.value = getErrorMessage(requestError)
    } finally {
      loading.value = false
    }
  }

  async function fetchGameConsole(id) {
    loading.value = true
    error.value = null

    try {
      return await getGameConsoleRequest(id)
    } catch (requestError) {
      error.value = getErrorMessage(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  async function fetchManufacturers() {
    manufacturersLoading.value = true
    error.value = null

    try {
      manufacturers.value = await getManufacturers()
    } catch (requestError) {
      error.value = getErrorMessage(requestError)
      throw requestError
    } finally {
      manufacturersLoading.value = false
    }
  }

  async function createGameConsole(data) {
    loading.value = true
    error.value = null

    try {
      const created = await createGameConsoleRequest(data)
      items.value.push(created)
      return created
    } catch (requestError) {
      error.value = getErrorMessage(requestError)
      throw requestError
    } finally {
      loading.value = false
    }
  }

  async function updateGameConsole(id, data) {
    loading.value = true
    error.value = null

    try {
      await updateGameConsoleRequest(id, data)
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

  async function deleteGameConsole(id) {
    loading.value = true
    error.value = null

    try {
      await deleteGameConsoleRequest(id)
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
    manufacturers,
    loading,
    manufacturersLoading,
    error,
    manufacturerById,
    fetchGameConsoles,
    fetchGameConsole,
    fetchManufacturers,
    createGameConsole,
    updateGameConsole,
    deleteGameConsole,
  }
}