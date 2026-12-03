export function parseApiError(error) {
  const response = error?.response
  const status = response?.status ?? null
  const data = response?.data && typeof response.data === 'object' ? response.data : {}
  const fields = {}

  if (data.errors && typeof data.errors === 'object') {
    for (const [field, messages] of Object.entries(data.errors)) {
      const property = field.startsWith('$.') ? field.slice(2) : field
      const name = property.charAt(0).toLowerCase() + property.slice(1)
      const message = Array.isArray(messages) ? messages.find((item) => typeof item === 'string') : messages
      if (name && typeof message === 'string') fields[name] = message
    }
  }

  let message
  if (!response) {
    message = error?.code === 'ECONNABORTED' || error?.code === 'ETIMEDOUT'
      ? 'The request timed out. Check the result before trying again.'
      : 'The service could not be reached. Check your connection.'
  } else if (status === 401) {
    message = 'Your session has ended. Sign in again.'
  } else if (status === 403) {
    message = 'You do not have permission to complete this request.'
  } else if (status >= 500) {
    message = 'The service could not complete the request. Try again later.'
  } else {
    message = data.detail || data.title || 'The request could not be completed.'
  }

  return { status, code: data.code ?? null, traceId: data.traceId ?? null, message, fields }
}