import { defineStore } from 'pinia'
import { parseApiError } from '../api/errors'
import {
  fetchCsrfToken,
  getCurrentUser,
  login as loginRequest,
  logout as logoutRequest,
} from '../api/auth'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    user: null,
    loading: false,
    error: null,
  }),

  getters: {
    isAuthenticated: (state) => Boolean(state.user),
    hasRole: (state) => (role) => state.user?.roles?.includes(role) ?? false,
    hasPermission: (state) => (permission) => state.user?.permissions?.includes(permission) ?? false,
  },

  actions: {
    async loadCurrentUser() {
      try {
        const user = await getCurrentUser()
        await fetchCsrfToken()
        this.user = user
      } catch (error) {
        if (error.response?.status === 401) {
          this.user = null
          return null
        }

        throw error
      }

      return this.user
    },

    async login(credentials) {
      this.loading = true
      this.error = null

      try {
        await fetchCsrfToken()
        await loginRequest(credentials)
        await this.loadCurrentUser()
      } catch (error) {
        this.error = error.response?.status === 401
          ? 'Invalid editor credentials.'
          : parseApiError(error).message
        throw error
      } finally {
        this.loading = false
      }
    },

    async logout() {
      this.loading = true

      try {
        await logoutRequest()
      } finally {
        this.user = null
        this.loading = false
      }
    },
  },
})