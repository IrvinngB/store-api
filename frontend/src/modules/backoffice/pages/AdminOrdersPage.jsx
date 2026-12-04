import { useCallback, useEffect, useMemo, useState } from 'react'
import { MapPinIcon, NoteIcon, TruckIcon } from '../../../shared/components/Icons'
import { Pagination } from '../../../shared/components/Pagination'
import { formatDate, money } from '../../../shared/utils/format'
import { isAdmin } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'
import { ordersApi } from '../../orders/api'

const ORDER_STATUSES = [
  { value: 'pending', label: 'Pendiente' },
  { value: 'paid', label: 'Pagado' },
  { value: 'shipped', label: 'En reparto' },
  { value: 'delivered', label: 'Entregado' },
  { value: 'cancelled', label: 'Cancelado' },
]

const PAYMENT_LABELS = {
  card: 'Tarjeta',
  transfer: 'Transferencia',
  cash_on_delivery: 'Contra entrega',
}

export function AdminOrdersPage() {
  const { user, token, logout } = useAuth()
  const [orders, setOrders] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState(null)
  const [filter, setFilter] = useState('')
  const [search, setSearch] = useState('')
  const [currentPage, setCurrentPage] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [busyId, setBusyId] = useState(null)

  const load = useCallback(() => {
    let ignore = false

    ordersApi
      .getMyOrders(token)
      .then((data) => {
        if (!ignore) {
          setOrders(data)
          setStatus('ready')
          setError(null)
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
    const term = search.trim().toLowerCase()
    return orders.filter(
      (o) =>
        (!filter || o.status === filter) &&
        (!term ||
          String(o.id).includes(term) ||
          o.customerName.toLowerCase().includes(term) ||
          o.customerEmail.toLowerCase().includes(term)),
    )
  }, [orders, filter, search])

  const totalPages = Math.max(1, Math.ceil(filteredOrders.length / pageSize))
  const safePage = Math.min(currentPage, totalPages)

  const visibleOrders = useMemo(() => {
    const start = (safePage - 1) * pageSize
    return filteredOrders.slice(start, start + pageSize)
  }, [filteredOrders, safePage, pageSize])

  async function handleStatusChange(orderId, nextStatus) {
    setBusyId(orderId)
    setError(null)
    try {
      const updated = await ordersApi.updateOrderStatus(orderId, nextStatus, token)
      setOrders((prev) => prev.map((o) => (o.id === orderId ? updated : o)))
    } catch (err) {
      setError(err.message)
    } finally {
      setBusyId(null)
    }
  }

  async function handleDelete(orderId) {
    setBusyId(orderId)
    setError(null)
    try {
      await ordersApi.deleteOrder(orderId, token)
      setOrders((prev) => prev.filter((o) => o.id !== orderId))
    } catch (err) {
      setError(err.message)
    } finally {
      setBusyId(null)
    }
  }

  return (
    <div className="admin-section">
      <div className="toolbar">
        <input
          type="search"
          value={search}
          onChange={(e) => {
            setSearch(e.target.value)
            setCurrentPage(1)
          }}
          placeholder="Buscar por # pedido, cliente o correo…"
          aria-label="Buscar pedidos"
        />
        <select
          value={filter}
          onChange={(e) => {
            setFilter(e.target.value)
            setCurrentPage(1)
          }}
          aria-label="Filtrar pedidos por estado"
        >
          <option value="">Todos los estados ({orders.length})</option>
          {ORDER_STATUSES.map((s) => (
            <option key={s.value} value={s.value}>
              {s.label}
            </option>
          ))}
        </select>
      </div>

      {error && <p className="status error">{error}</p>}
      {status === 'loading' && <p className="status">Cargando pedidos…</p>}
      {status === 'ready' && visibleOrders.length === 0 && (
        <p className="status">No hay pedidos para mostrar.</p>
      )}

      <div className="admin-list">
        {visibleOrders.map((order) => (
          <article key={order.id} className="order">
            <header className="order-header">
              <div>
                <strong>Pedido #{order.id}</strong>
                <small className="muted">
                  {' '}
                  · {order.customerName} ({order.customerEmail}) · {formatDate(order.createdAtUtc)}
                </small>
              </div>
              <div className="row-actions">
                <span className="badge">
                  {PAYMENT_LABELS[order.paymentMethod] ?? order.paymentMethod}
                </span>
                <span className={`badge ${order.status}`}>
                  {ORDER_STATUSES.find((s) => s.value === order.status)?.label ?? order.status}
                </span>
              </div>
            </header>

            {order.shippingAddress && (
              <p className="muted order-shipping icon-inline">
                <MapPinIcon size={14} />
                <span>
                  Envío: {order.shippingAddress}
                  {order.shippingCity ? `, ${order.shippingCity}` : ''}
                  {order.shippingPhone ? ` · Tel: ${order.shippingPhone}` : ''}
                </span>
              </p>
            )}
            {order.shippingNotes && (
              <p className="muted order-shipping icon-inline">
                <NoteIcon size={14} /> <span>Notas: {order.shippingNotes}</span>
              </p>
            )}
            {order.driverName && (
              <p className="driver-assigned icon-inline">
                <TruckIcon size={14} />
                <span>
                  Repartidor: {order.driverName}
                  {order.deliveredAtUtc && ` · Entregado ${formatDate(order.deliveredAtUtc)}`}
                </span>
              </p>
            )}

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

            {order.discountAmount > 0 && (
              <div className="order-discount-row muted">
                <span>
                  Subtotal: {money.format(order.subtotal)} · Cupón{' '}
                  <code>{order.couponCode}</code> (−{money.format(order.discountAmount)})
                </span>
              </div>
            )}

            <div className="order-footer">
              <div className="cart-total">
                <span>Total</span>
                <strong>{money.format(order.total)}</strong>
              </div>

              <div className="row-actions">
                <select
                  aria-label={`Estado del pedido ${order.id}`}
                  value={order.status}
                  disabled={busyId === order.id || order.status === 'cancelled'}
                  onChange={(e) => handleStatusChange(order.id, e.target.value)}
                >
                  {ORDER_STATUSES.map((s) => (
                    <option key={s.value} value={s.value}>
                      {s.label}
                    </option>
                  ))}
                </select>

                {isAdmin(user) && (
                  <button
                    type="button"
                    className="btn-danger-outline"
                    disabled={busyId === order.id}
                    onClick={() => handleDelete(order.id)}
                  >
                    Eliminar
                  </button>
                )}
              </div>
            </div>
          </article>
        ))}
      </div>

      <Pagination
        currentPage={safePage}
        totalItems={filteredOrders.length}
        pageSize={pageSize}
        pageSizeOptions={[10, 20, 50]}
        onPageChange={setCurrentPage}
        onPageSizeChange={(size) => {
          setPageSize(size)
          setCurrentPage(1)
        }}
        itemLabel="pedidos"
      />
    </div>
  )
}
