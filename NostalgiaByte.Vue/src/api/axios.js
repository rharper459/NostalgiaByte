import axios from 'axios'

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5080/api',
  timeout: 5000,
  withCredentials: true,
  headers: {
    Accept: 'application/json',
  },
})

let csrfToken = null
let csrfTokenRequest = null

export function fetchCsrfToken() {
  if (!csrfTokenRequest) {
    csrfTokenRequest = apiClient.get('/auth/csrf')
      .then((response) => {
        csrfToken = response.data.requestToken
        return csrfToken
      })
      .finally(() => {
        csrfTokenRequest = null
      })
  }

  return csrfTokenRequest
}

apiClient.interceptors.request.use((config) => {
  const method = config.method?.toUpperCase()

  if (csrfToken && method && !['GET', 'HEAD', 'OPTIONS'].includes(method)) {
    config.headers['X-CSRF-TOKEN'] = csrfToken
  }

  return config
})

export default apiClient