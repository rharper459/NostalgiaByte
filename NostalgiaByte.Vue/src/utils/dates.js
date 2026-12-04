export function formatUtcYear(value, fallback = '----') {
  if (!value) return fallback
  const date = new Date(typeof value === 'string' ? value.slice(0, 10) : value)
  return Number.isNaN(date.getTime()) ? fallback : date.getUTCFullYear()
}

export function dateInputValue(value) {
  return value ? String(value).slice(0, 10) : ''
}
