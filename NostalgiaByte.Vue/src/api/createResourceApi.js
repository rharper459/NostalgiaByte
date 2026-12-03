import apiClient from '@/api/axios.js'

export function createResourceApi(basePath) {
  return {
    async getAll() {
      const response = await apiClient.get(basePath)
      return response.data
    },

    async getById(id) {
      const response = await apiClient.get(`${basePath}/${id}`)
      return response.data
    },

    async create(data) {
      const response = await apiClient.post(basePath, data)
      return response.data
    },

    async update(id, data) {
      await apiClient.put(`${basePath}/${id}`, data)
    },

    async remove(id) {
      await apiClient.delete(`${basePath}/${id}`)
    },
  }
}
