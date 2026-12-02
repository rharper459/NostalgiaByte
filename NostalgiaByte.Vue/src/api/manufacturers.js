import apiClient from '@/api/axios.js'

const apiPath = '/manufacturers'

export async function getManufacturers() {
  const response = await apiClient.get(apiPath)
  return response.data
}

export async function getManufacturer(id) {
  const response = await apiClient.get(`${apiPath}/${id}`)
  return response.data
}

export async function createManufacturer(data) {
  const response = await apiClient.post(apiPath, data)
  return response.data
}

export async function updateManufacturer(id, data) {
  await apiClient.put(`${apiPath}/${id}`, data)
}

export async function deleteManufacturer(id) {
  await apiClient.delete(`${apiPath}/${id}`)
}