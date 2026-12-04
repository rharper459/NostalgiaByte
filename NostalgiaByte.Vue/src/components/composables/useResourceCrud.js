import { ref } from 'vue'
import { useRequestError } from './useRequestError.js'

export function useResourceCrud(api) {
  const items = ref([])
  const loading = ref(false)
  const { error, fieldErrors, clearError, setError } = useRequestError()

  async function runRequest(action, loadingRef = loading) {
    loadingRef.value = true
    clearError()

    try {
      return await action()
    } catch (requestError) {
      setError(requestError)
      throw requestError
    } finally {
      loadingRef.value = false
    }
  }

  function fetchAll() {
    return runRequest(async () => {
      items.value = await api.getAll()
      return items.value
    })
  }

  function fetchOne(id) {
    return runRequest(() => api.getById(id))
  }

  function create(data) {
    return runRequest(async () => {
      const created = await api.create(data)
      items.value.push(created)
      return created
    })
  }

  function update(id, data) {
    return runRequest(async () => {
      await api.update(id, data)
      const itemIndex = items.value.findIndex((item) => item.id === Number(id))
      const updated = {
        ...(items.value[itemIndex] ?? {}),
        ...data,
        id: Number(id),
      }

      if (itemIndex >= 0) {
        items.value[itemIndex] = updated
      }

      return updated
    })
  }

  function remove(id) {
    return runRequest(async () => {
      await api.remove(id)
      items.value = items.value.filter((item) => item.id !== Number(id))
    })
  }

  return {
    items,
    loading,
    error,
    fieldErrors,
    clearError,
    setError,
    runRequest,
    fetchAll,
    fetchOne,
    create,
    update,
    remove,
  }
}
