export function formatUtcYear(value, fallback = '----') {
  if (!value) return fallback
  const date = new Date(value)
  return Number.isNaN(date.getTime()) ? fallback : date.getUTCFullYear()
}

export function dateInputValue(value) {
  return value ? String(value).slice(0, 10) : ''
}
