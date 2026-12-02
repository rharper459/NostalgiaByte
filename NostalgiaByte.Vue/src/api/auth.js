import apiClient, { fetchCsrfToken } from './axios'

export { fetchCsrfToken }

export async function login(credentials) {
  return apiClient.post('/auth/login', credentials)
}

export async function getCurrentUser() {
  const response = await apiClient.get('/auth/me')
  return response.data
}

export async function logout() {
  return apiClient.post('/auth/logout')
}