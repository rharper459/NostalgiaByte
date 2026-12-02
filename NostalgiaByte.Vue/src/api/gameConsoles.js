import apiClient from '@/api/axios.js'

const apiPath = '/game-consoles'

export async function getGameConsoles() {
  const response = await apiClient.get(apiPath)
  return response.data
}

export async function getGameConsole(id) {
  const response = await apiClient.get(`${apiPath}/${id}`)
  return response.data
}

export async function createGameConsole(data) {
  const response = await apiClient.post(apiPath, data)
  return response.data
}

export async function updateGameConsole(id, data) {
  await apiClient.put(`${apiPath}/${id}`, data)
}

export async function deleteGameConsole(id) {
  await apiClient.delete(`${apiPath}/${id}`)
}