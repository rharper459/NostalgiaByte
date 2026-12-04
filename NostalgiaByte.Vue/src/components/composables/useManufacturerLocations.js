import { ref } from 'vue'
import { getManufacturers } from '@/api/manufacturers.js'
import { manufacturerLocationsApi } from '@/api/manufacturerLocations.js'
import { useResourceCrud } from './useResourceCrud.js'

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
  const manufacturers = ref([])
  const {
    items,
    loading,
    error,
    fieldErrors,
    clearError,
    runRequest,
    fetchAll: fetchManufacturerLocations,
    fetchOne: fetchManufacturerLocation,
    create: createManufacturerLocation,
    update: updateManufacturerLocation,
    remove: deleteManufacturerLocation,
  } = useResourceCrud(manufacturerLocationsApi)

  function fetchManufacturers() {
    return runRequest(async () => {
      manufacturers.value = await getManufacturers()
    })
  }

  return {
    items,
    manufacturers,
    loading,
    error,
    fieldErrors,
    clearError,
    fetchManufacturers,
    fetchManufacturerLocations,
    fetchManufacturerLocation,
    createManufacturerLocation,
    updateManufacturerLocation,
    deleteManufacturerLocation,
  }
}