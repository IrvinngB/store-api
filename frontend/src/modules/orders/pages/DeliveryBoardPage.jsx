import { useCallback, useEffect, useMemo, useState } from 'react'
import { DeliveryMap } from '../../../shared/components/DeliveryMap'
import {
  CashIcon,
  CheckIcon,
  ExternalLinkIcon,
  MapIcon,
  MapPinIcon,
  NoteIcon,
  PhoneIcon,
  TerminalIcon,
  TruckIcon,
} from '../../../shared/components/Icons'
import { formatDate, money } from '../../../shared/utils/format'
import { DEFAULT_COORDS, googleMapsUrl } from '../../../shared/utils/mapZones'
import { AdminLogsPage } from '../../backoffice/pages/AdminLogsPage'
import { roleLabel } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'
import { ordersApi } from '../api'

const STATUS_LABELS = {
  pending: 'Pendiente (Contra entrega)',
  paid: 'Listo para retiro',
  shipped: 'En reparto',
  delivered: 'Entregado',
}

const PAYMENT_LABELS = {
  card: 'Pagado con tarjeta',
  transfer: 'Pagado por transferencia',
  cash_on_delivery: 'Cobrar contra entrega',
}

export function DeliveryBoardPage() {
  const { user, token, logout } = useAuth()
  const [orders, setOrders] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState(null)
  const [tab, setTab] = useState('active')
  const [selectedOrderId, setSelectedOrderId] = useState(null)
  const [busyId, setBusyId] = useState(null)
  const [showLogs, setShowLogs] = useState(false)

  const load = useCallback(() => {
    let ignore = false

    ordersApi
      .getDeliveries(token)
      .then((data) => {
        if (ignore) return
        setOrders(data)
        setStatus('ready')
        setError(null)
        if (data.length > 0) {
          setSelectedOrderId((prev) => prev ?? data[0].id)
        }
      })
      .catch((err) => {
        if (ignore) return
        if (err.status === 401) {
          logout()
          return
        }
        setStatus('error')
        setError(err.message)
      })

    return () => {
      ignore = true
    }
  }, [token, logout])

  useEffect(() => load(), [load])

  const filteredOrders = useMemo(() => {
    if (tab === 'active') {
      return orders.filter((o) => o.status !== 'delivered')
    }
    if (tab === 'mine') {
      return orders.filter((o) => o.driverId === user.id && o.status !== 'delivered')
    }
    if (tab === 'delivered') {
      return orders.filter((o) => o.status === 'delivered')
    }
    return orders
  }, [orders, tab, user.id])

  const selectedOrder = useMemo(
    () =>
      filteredOrders.find((o) => o.id === selectedOrderId) ??
      orders.find((o) => o.id === selectedOrderId) ??
      filteredOrders[0] ??
      null,
    [filteredOrders, orders, selectedOrderId],
  )

  const mapMarkers = useMemo(
    () =>
      filteredOrders
        .filter((o) => o.shippingLat && o.shippingLng)
        .map((o) => ({
          id: o.id,
          lat: o.shippingLat,
          lng: o.shippingLng,
          status: o.status,
          label: `${o.customerName} (${o.shippingAddress ?? ''})`,
        })),
    [filteredOrders],
  )

  async function handleAction(orderId, action) {
    setBusyId(orderId)
    setError(null)
    try {
      const updated = await ordersApi.processDeliveryAction(orderId, action, token)
      setOrders((prev) => prev.map((o) => (o.id === orderId ? updated : o)))
      setSelectedOrderId(orderId)
    } catch (err) {
      setError(err.message)
    } finally {
      setBusyId(null)
    }
  }

  const mapLat = selectedOrder?.shippingLat ?? DEFAULT_COORDS.lat
  const mapLng = selectedOrder?.shippingLng ?? DEFAULT_COORDS.lng

  const readyCount = orders.filter((o) => o.status === 'paid' || o.status === 'pending').length
  const inTransitCount = orders.filter((o) => o.status === 'shipped').length
  const deliveredCount = orders.filter((o) => o.status === 'delivered').length

  return (
    <div className="admin-shell">
      <header className="admin-header">
        <div className="order-header" style={{ marginBottom: 0 }}>
          <div>
            <h2 className="icon-inline">
              <TruckIcon size={22} /> <span>Central de Reparto y Logística</span>
            </h2>
            <p className="muted">
              Operador: <strong>{user.name}</strong> ·{' '}
              <span className={`role-badge role-${user.role}`}>{roleLabel(user.role)}</span>
            </p>
          </div>
          <button
            type="button"
            className="chip-toggle"
            onClick={() => setShowLogs((prev) => !prev)}
          >
            <TerminalIcon size={14} />
            <span>{showLogs ? 'Ocultar logs API' : 'Ver logs API'}</span>
          </button>
        </div>

        {showLogs && <AdminLogsPage />}

        <div className="kpi-grid">
          <article className="kpi-card">
            <span className="muted">Listos para retirar</span>
            <strong>{readyCount}</strong>
          </article>
          <article className="kpi-card">
            <span className="muted">En reparto activo</span>
            <strong>{inTransitCount}</strong>
          </article>
          <article className="kpi-card">
            <span className="muted">Entregados</span>
            <strong>{deliveredCount}</strong>
          </article>
        </div>
      </header>

      <section className="admin-card-form">
        <div className="order-header" style={{ marginBottom: 0 }}>
          <div>
            <h3>Mapa de paradas en tiempo real</h3>
            {selectedOrder ? (
              <p className="muted" style={{ margin: '2px 0 0' }}>
                Enfocando <strong>Pedido #{selectedOrder.id}</strong> · {selectedOrder.customerName}{' '}
                — {selectedOrder.shippingAddress || 'Sin dirección'} (
                {selectedOrder.shippingCity || 'Ciudad de Panamá'})
              </p>
            ) : (
              <p className="muted" style={{ margin: '2px 0 0' }}>
                Seleccioná un pedido para enfocar su punto de entrega.
              </p>
            )}
          </div>
          {selectedOrder?.shippingLat && (
            <a
              href={googleMapsUrl(selectedOrder.shippingLat, selectedOrder.shippingLng)}
              target="_blank"
              rel="noreferrer"
              className="button-link primary-link icon-inline"
            >
              <span>Navegar con Google Maps</span> <ExternalLinkIcon size={14} />
            </a>
          )}
        </div>

        <DeliveryMap
          lat={mapLat}
          lng={mapLng}
          interactive={false}
          height={290}
          markers={mapMarkers}
          selectedMarkerId={selectedOrder?.id ?? null}
          onSelectMarker={(m) => setSelectedOrderId(m.id)}
        />
      </section>

      <div className="category-pills">
        <button
          type="button"
          className={`cat-pill ${tab === 'active' ? 'active' : ''}`}
          onClick={() => setTab('active')}
        >
          Pendientes y en ruta <span className="pill-count">{readyCount + inTransitCount}</span>
        </button>
        <button
          type="button"
          className={`cat-pill ${tab === 'mine' ? 'active' : ''}`}
          onClick={() => setTab('mine')}
        >
          Asignados a mí{' '}
          <span className="pill-count">
            {orders.filter((o) => o.driverId === user.id && o.status !== 'delivered').length}
          </span>
        </button>
        <button
          type="button"
          className={`cat-pill ${tab === 'delivered' ? 'active' : ''}`}
          onClick={() => setTab('delivered')}
        >
          Entregados <span className="pill-count">{deliveredCount}</span>
        </button>
        <button
          type="button"
          className={`cat-pill ${tab === 'all' ? 'active' : ''}`}
          onClick={() => setTab('all')}
        >
          Todos <span className="pill-count">{orders.length}</span>
        </button>
      </div>

      {error && <p className="status error">{error}</p>}
      {status === 'loading' && <p className="status">Cargando hoja de ruta…</p>}
      {status === 'ready' && filteredOrders.length === 0 && (
        <p className="status">No hay pedidos en esta bandeja.</p>
      )}

      <div className="admin-list">
        {filteredOrders.map((order) => {
          const isSelected = selectedOrder?.id === order.id
          const isCash = order.paymentMethod === 'cash_on_delivery'

          return (
            <article
              key={order.id}
              className={`order delivery-card ${isSelected ? 'selected' : ''}`}
              onClick={() => setSelectedOrderId(order.id)}
            >
              <header className="order-header">
                <div>
                  <strong>Pedido #{order.id}</strong> · <span>{order.customerName}</span>
                  <small className="muted"> · {formatDate(order.createdAtUtc)}</small>
                </div>
                <div className="row-actions">
                  <span className={`badge icon-inline ${isCash ? 'cash-badge' : ''}`}>
                    {isCash && <CashIcon size={13} />}
                    <span>{PAYMENT_LABELS[order.paymentMethod] ?? order.paymentMethod}</span>
                  </span>
                  <span className={`badge icon-inline ${order.status}`}>
                    {order.status === 'shipped' && <TruckIcon size={13} />}
                    {order.status === 'delivered' && <CheckIcon size={13} />}
                    <span>{STATUS_LABELS[order.status] ?? order.status}</span>
                  </span>
                </div>
              </header>

              <div className="order-logistics">
                <p className="order-shipping icon-inline">
                  <MapPinIcon size={15} />
                  <span>
                    <strong>Dirección:</strong> {order.shippingAddress || 'No especificada'}
                    {order.shippingCity ? `, ${order.shippingCity}` : ''}
                  </span>
                </p>
                {order.shippingPhone && (
                  <p className="order-shipping icon-inline">
                    <PhoneIcon size={15} />
                    <span>
                      <strong>Teléfono:</strong>{' '}
                      <a href={`tel:${order.shippingPhone}`} onClick={(e) => e.stopPropagation()}>
                        {order.shippingPhone}
                      </a>
                    </span>
                  </p>
                )}
                {order.shippingNotes && (
                  <p className="order-shipping icon-inline">
                    <NoteIcon size={15} />
                    <span>
                      <strong>Notas de entrega:</strong> {order.shippingNotes}
                    </span>
                  </p>
                )}
                {order.driverName && (
                  <p className="driver-assigned icon-inline">
                    <TruckIcon size={15} />
                    <span>
                      <strong>Repartidor:</strong> {order.driverName}
                      {order.deliveredAtUtc && ` · Entregado ${formatDate(order.deliveredAtUtc)}`}
                    </span>
                  </p>
                )}
              </div>

              <ul className="order-items">
                {order.items.map((item) => (
                  <li key={item.id}>
                    <span>
                      {item.quantity} × {item.productName}
                    </span>
                    <span>{money.format(item.subtotal)}</span>
                  </li>
                ))}
              </ul>

              <div className="order-footer" onClick={(e) => e.stopPropagation()}>
                <div className="cart-total">
                  <span>{isCash ? 'Monto a cobrar al entregar:' : 'Total del pedido:'}</span>
                  <strong>{money.format(order.total)}</strong>
                </div>

                <div className="row-actions">
                  {order.shippingLat && (
                    <a
                      href={googleMapsUrl(order.shippingLat, order.shippingLng)}
                      target="_blank"
                      rel="noreferrer"
                      className="button-link icon-inline"
                    >
                      <MapIcon size={14} /> <span>GPS</span> <ExternalLinkIcon size={13} />
                    </a>
                  )}

                  {(order.status === 'paid' || order.status === 'pending') && (
                    <button
                      type="button"
                      className="btn-primary-inline icon-inline"
                      disabled={busyId === order.id}
                      onClick={() => handleAction(order.id, 'claim')}
                    >
                      <TruckIcon size={15} />
                      <span>
                        {busyId === order.id ? 'Asignando…' : 'Tomar pedido e iniciar reparto'}
                      </span>
                    </button>
                  )}

                  {order.status === 'shipped' && (
                    <button
                      type="button"
                      className="btn-primary-inline icon-inline"
                      disabled={busyId === order.id}
                      onClick={() => handleAction(order.id, 'deliver')}
                    >
                      <CheckIcon size={15} />
                      <span>
                        {busyId === order.id ? 'Confirmando…' : 'Confirmar entrega en destino'}
                      </span>
                    </button>
                  )}
                </div>
              </div>
            </article>
          )
        })}
      </div>
    </div>
  )
}
