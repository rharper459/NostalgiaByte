import { createResourceApi } from '@/api/createResourceApi.js'

export const manufacturerLocationsApi = createResourceApi('/manufacturerlocations')

export const getManufacturerLocations = manufacturerLocationsApi.getAll
export const getManufacturerLocation = manufacturerLocationsApi.getById
export const createManufacturerLocation = manufacturerLocationsApi.create
export const updateManufacturerLocation = manufacturerLocationsApi.update
export const deleteManufacturerLocation = manufacturerLocationsApi.remove