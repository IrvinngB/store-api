import { useState } from 'react'
import {
  DEFAULT_COORDS,
  DELIVERY_ZONES,
  googleMapsUrl,
  latLngToWorldPixel,
  worldPixelToLatLng,
} from '../utils/mapZones'
import { CompassIcon, ExternalLinkIcon } from './Icons'

const TILE_SIZE = 256
const GRID_OFFSETS = [-1, 0, 1]

export function DeliveryMap({
  lat,
  lng,
  onChange,
  onSelectZone,
  interactive = true,
  height = 260,
  markers = [],
  selectedMarkerId = null,
  onSelectMarker,
}) {
  const centerLat = Number.isFinite(Number(lat)) && Number(lat) !== 0 ? Number(lat) : DEFAULT_COORDS.lat
  const centerLng = Number.isFinite(Number(lng)) && Number(lng) !== 0 ? Number(lng) : DEFAULT_COORDS.lng

  const [zoom, setZoom] = useState(14)
  const [gpsStatus, setGpsStatus] = useState(null)

  const centerWorld = latLngToWorldPixel(centerLat, centerLng, zoom)
  const centerTileX = Math.floor(centerWorld.x / TILE_SIZE)
  const centerTileY = Math.floor(centerWorld.y / TILE_SIZE)
  const offsetX = centerWorld.x - centerTileX * TILE_SIZE
  const offsetY = centerWorld.y - centerTileY * TILE_SIZE
  const maxTile = 2 ** zoom

  function handleMapClick(event) {
    if (!interactive || !onChange) return
    const rect = event.currentTarget.getBoundingClientRect()
    const dx = event.clientX - (rect.left + rect.width / 2)
    const dy = event.clientY - (rect.top + rect.height / 2)
    const next = worldPixelToLatLng(centerWorld.x + dx, centerWorld.y + dy, zoom)
    onChange(next)
  }

  function handleUseGps() {
    if (!navigator.geolocation) {
      setGpsStatus('Tu navegador no soporta geolocalización.')
      return
    }
    setGpsStatus('Obteniendo ubicación…')
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        const next = {
          lat: Number(pos.coords.latitude.toFixed(6)),
          lng: Number(pos.coords.longitude.toFixed(6)),
        }
        setGpsStatus(null)
        onChange?.(next)
      },
      () => {
        setGpsStatus('No se pudo obtener el GPS. Tocá cualquier punto en el mapa.')
      },
      { enableHighAccuracy: true, timeout: 6000 },
    )
  }

  function handleZoneClick(zone) {
    onChange?.({ lat: zone.lat, lng: zone.lng })
    onSelectZone?.(zone)
  }

  return (
    <div className="delivery-map-wrap">
      {interactive && (
        <div className="map-zones-bar">
          <span className="muted">Zonas rápidas:</span>
          {DELIVERY_ZONES.map((z) => (
            <button
              key={z.name}
              type="button"
              className="chip-toggle"
              onClick={() => handleZoneClick(z)}
            >
              {z.name}
            </button>
          ))}
          <button type="button" className="chip-toggle gps-btn" onClick={handleUseGps}>
            <CompassIcon size={14} /> Usar mi GPS
          </button>
        </div>
      )}

      {gpsStatus && <small className="muted">{gpsStatus}</small>}

      <div
        className={`map-viewport ${interactive ? 'interactive' : ''}`}
        style={{ height }}
        onClick={handleMapClick}
        role={interactive ? 'application' : 'img'}
        aria-label="Mapa de ubicación de entrega"
      >
        <div
          className="map-tile-stage"
          style={{
            transform: `translate(calc(-50% + ${TILE_SIZE / 2 - offsetX}px), calc(-50% + ${TILE_SIZE / 2 - offsetY}px))`,
          }}
        >
          {GRID_OFFSETS.map((dy) =>
            GRID_OFFSETS.map((dx) => {
              const tx = ((centerTileX + dx) % maxTile + maxTile) % maxTile
              const ty = Math.max(0, Math.min(maxTile - 1, centerTileY + dy))
              return (
                <img
                  key={`${zoom}-${tx}-${ty}-${dx}-${dy}`}
                  src={`https://tile.openstreetmap.org/${zoom}/${tx}/${ty}.png`}
                  alt=""
                  className="map-tile"
                  style={{
                    left: (dx + 1) * TILE_SIZE,
                    top: (dy + 1) * TILE_SIZE,
                  }}
                  draggable={false}
                />
              )
            }),
          )}
        </div>

        {/* Multi-order markers for Driver Delivery Board */}
        {markers.map((m) => {
          if (!Number.isFinite(Number(m.lat)) || !Number.isFinite(Number(m.lng))) return null
          const pt = latLngToWorldPixel(Number(m.lat), Number(m.lng), zoom)
          const dx = pt.x - centerWorld.x
          const dy = pt.y - centerWorld.y
          if (Math.abs(dx) > 600 || Math.abs(dy) > 350) return null
          const isSelected = m.id === selectedMarkerId

          return (
            <button
              key={m.id}
              type="button"
              className={`map-order-pin status-${m.status} ${isSelected ? 'selected' : ''}`}
              style={{
                left: `calc(50% + ${dx}px)`,
                top: `calc(50% + ${dy}px)`,
              }}
              onClick={(e) => {
                e.stopPropagation()
                onSelectMarker?.(m)
              }}
              title={`Pedido #${m.id} · ${m.label}`}
            >
              <span>#{m.id}</span>
            </button>
          )
        })}

        {/* Primary Center Pin */}
        <div className="map-center-pin" aria-hidden="true">
          <svg width="34" height="42" viewBox="0 0 34 42" fill="none">
            <path
              d="M17 1C8.7 1 2 7.7 2 16c0 10.8 15 24 15 24s15-13.2 15-24C32 7.7 25.3 1 17 1Z"
              fill="#266b41"
              stroke="#fffdf9"
              strokeWidth="2.5"
            />
            <circle cx="17" cy="15" r="5.5" fill="#fffdf9" />
          </svg>
          <span className="map-pin-pulse" />
        </div>

        {/* Zoom Controls */}
        <div className="map-zoom-controls" onClick={(e) => e.stopPropagation()}>
          <button
            type="button"
            onClick={() => setZoom((z) => Math.min(17, z + 1))}
            aria-label="Acercar mapa"
          >
            +
          </button>
          <button
            type="button"
            onClick={() => setZoom((z) => Math.max(9, z - 1))}
            aria-label="Alejar mapa"
          >
            −
          </button>
        </div>
      </div>

      <div className="map-footer-bar">
        <span className="muted">
          Coordenadas: <code>{centerLat.toFixed(5)}, {centerLng.toFixed(5)}</code>
          {interactive && ' · Tocá el mapa para mover el pin'}
        </span>
        <a
          href={googleMapsUrl(centerLat, centerLng)}
          target="_blank"
          rel="noreferrer"
          className="back-link icon-inline"
        >
          <span>Abrir en Google Maps</span> <ExternalLinkIcon size={13} />
        </a>
      </div>
    </div>
  )
}
