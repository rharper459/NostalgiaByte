import { createResourceApi } from '@/api/createResourceApi.js'

export const manufacturersApi = createResourceApi('/manufacturers')

export const getManufacturers = manufacturersApi.getAll
export const getManufacturer = manufacturersApi.getById
export const createManufacturer = manufacturersApi.create
export const updateManufacturer = manufacturersApi.update
export const deleteManufacturer = manufacturersApi.remove