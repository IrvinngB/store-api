export const DEFAULT_COORDS = { lat: 8.9924, lng: -79.5248 }

export const DELIVERY_ZONES = [
  { name: 'El Cangrejo', city: 'Ciudad de Panamá', lat: 8.9924, lng: -79.5248 },
  { name: 'Obarrio', city: 'Ciudad de Panamá', lat: 8.9862, lng: -79.5174 },
  { name: 'San Francisco', city: 'Ciudad de Panamá', lat: 8.9935, lng: -79.5030 },
  { name: 'Casco Antiguo', city: 'Ciudad de Panamá', lat: 8.9525, lng: -79.5350 },
  { name: 'Costa del Este', city: 'Ciudad de Panamá', lat: 9.0105, lng: -79.4680 },
  { name: 'Clayton', city: 'Ciudad de Panamá', lat: 9.0012, lng: -79.5785 },
  { name: 'Coronado', city: 'Coronado', lat: 8.5450, lng: -79.9080 },
  { name: 'Boquete', city: 'Boquete', lat: 8.7802, lng: -82.4325 },
]

const TILE_SIZE = 256

export function latLngToWorldPixel(lat, lng, zoom) {
  const scale = TILE_SIZE * 2 ** zoom
  const x = ((lng + 180) / 360) * scale
  const sinLat = Math.sin((lat * Math.PI) / 180)
  const y = (0.5 - Math.log((1 + sinLat) / (1 - sinLat)) / (4 * Math.PI)) * scale
  return { x, y }
}

export function worldPixelToLatLng(x, y, zoom) {
  const scale = TILE_SIZE * 2 ** zoom
  const lng = (x / scale) * 360 - 180
  const n = Math.PI - (2 * Math.PI * y) / scale
  const lat = (180 / Math.PI) * Math.atan(0.5 * (Math.exp(n) - Math.exp(-n)))
  return {
    lat: Number(Math.max(-85, Math.min(85, lat)).toFixed(6)),
    lng: Number((((lng + 540) % 360) - 180).toFixed(6)),
  }
}

export function googleMapsUrl(lat, lng) {
  return `https://www.google.com/maps?q=${lat},${lng}`
}
