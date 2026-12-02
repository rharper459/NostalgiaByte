import apiClient from '@/api/axios.js'

const apiPath = '/manufacturerlocations'

export async function getManufacturerLocations() {
  const response = await apiClient.get(apiPath)
  return response.data
}

export async function getManufacturerLocation(id) {
  const response = await apiClient.get(`${apiPath}/${id}`)
  return response.data
}

export async function createManufacturerLocation(data) {
  const response = await apiClient.post(apiPath, data)
  return response.data
}

export async function updateManufacturerLocation(id, data) {
  await apiClient.put(`${apiPath}/${id}`, data)
}

export async function deleteManufacturerLocation(id) {
  await apiClient.delete(`${apiPath}/${id}`)
}