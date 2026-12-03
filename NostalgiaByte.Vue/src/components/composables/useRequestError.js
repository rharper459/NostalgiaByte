import { ref } from 'vue'
import { parseApiError } from '@/api/errors.js'

export function useRequestError() {
  const error = ref(null)
  const fieldErrors = ref({})

  function clearError() {
    error.value = null
    fieldErrors.value = {}
  }

  function setError(requestError) {
    const parsed = parseApiError(requestError)
    error.value = parsed.message
    fieldErrors.value = parsed.fields
  }

  return { error, fieldErrors, clearError, setError }
}