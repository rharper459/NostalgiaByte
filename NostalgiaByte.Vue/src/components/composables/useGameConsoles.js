import { ref } from 'vue'
import { gameConsolesApi } from '@/api/gameConsoles.js'
import { getManufacturers } from '@/api/manufacturers.js'
import { useResourceCrud } from './useResourceCrud.js'

export function createEmptyGameConsole() {
  return {
    id: 0,
    name: '',
    manufacturerId: '',
    releaseDate: '',
    consoleGeneration: 1,
    unitsSold: 0,
    description: '',
    discontinuedDate: null,
    isDiscontinued: false,
  }
}

export function useGameConsoles() {
  const manufacturers = ref([])
  const manufacturersLoading = ref(false)
  const {
    items,
    loading,
    error,
    fieldErrors,
    clearError,
    runRequest,
    fetchAll: fetchGameConsoles,
    fetchOne: fetchGameConsole,
    create: createGameConsole,
    update: updateGameConsole,
    remove: deleteGameConsole,
  } = useResourceCrud(gameConsolesApi)

  function manufacturerById(id) {
    return manufacturers.value.find((manufacturer) => manufacturer.id === Number(id))
  }

  function fetchManufacturers() {
    return runRequest(async () => {
      manufacturers.value = await getManufacturers()
    }, manufacturersLoading)
  }

  return {
    items,
    manufacturers,
    loading,
    manufacturersLoading,
    error,
    fieldErrors,
    clearError,
    manufacturerById,
    fetchGameConsoles,
    fetchGameConsole,
    fetchManufacturers,
    createGameConsole,
    updateGameConsole,
    deleteGameConsole,
  }
}