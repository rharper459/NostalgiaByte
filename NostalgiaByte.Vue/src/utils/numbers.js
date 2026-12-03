const gbNumberFormatter = new Intl.NumberFormat('en-GB')

export function formatNumber(value, fallback = '0') {
  if (value === null || value === undefined || value === '') return fallback
  const numeric = Number(value)
  return Number.isNaN(numeric) ? fallback : gbNumberFormatter.format(numeric)
}
