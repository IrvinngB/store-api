export const money = new Intl.NumberFormat('en-US', {
  style: 'currency',
  currency: 'USD',
})

// The API sends UTC timestamps without a zone suffix.
export function formatDate(value) {
  const date = new Date(value.endsWith('Z') ? value : `${value}Z`)
  return date.toLocaleString('es-PA', { dateStyle: 'medium', timeStyle: 'short' })
}
