import { manufacturersApi } from '@/api/manufacturers.js'
import { useResourceCrud } from './useResourceCrud.js'

export function createEmptyManufacturer() {
  return {
    id: 0,
    name: '',
    countryOfOrigin: '',
    foundedDate: '',
    noLongerActiveDate: null,
    isActive: true,
    totalConsolesCount: 0,
  }
}

export function useManufacturers() {
  const {
    items,
    loading,
    error,
    fieldErrors,
    clearError,
    fetchAll: fetchManufacturers,
    fetchOne: fetchManufacturer,
    create: createManufacturer,
    update: updateManufacturer,
    remove: deleteManufacturer,
  } = useResourceCrud(manufacturersApi)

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
