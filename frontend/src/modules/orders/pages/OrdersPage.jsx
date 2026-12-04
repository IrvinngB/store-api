import { useCallback, useEffect, useState } from 'react'
import { DeliveryMap } from '../../../shared/components/DeliveryMap'
import {
  CreditCardIcon,
  MapIcon,
  MapPinIcon,
  NoteIcon,
  PrinterIcon,
  ShieldCheckIcon,
  TruckIcon,
} from '../../../shared/components/Icons'
import { formatDate, money } from '../../../shared/utils/format'
import { notifyToast } from '../../../shared/utils/toastBus'
import { useAuth } from '../../identity/useAuth'
import { ordersApi } from '../api'
import { OrderReceiptModal } from '../components/OrderReceiptModal'
import { OrderStepper } from '../components/OrderStepper'

const STATUS_LABELS = {
  pending: 'Pendiente',
  paid: 'Pagado · Preparando',
  shipped: 'En reparto',
  delivered: 'Entregado',
  cancelled: 'Cancelado',
}

const PAYMENT_LABELS = {
  card: 'Tarjeta',
  transfer: 'Transferencia',
  cash_on_delivery: 'Contra entrega',
}

export function OrdersPage() {
  const { token, logout } = useAuth()
  const [state, setState] = useState({ status: 'loading', orders: [], error: null })
  const [cancellingId, setCancellingId] = useState(null)
  const [openMapId, setOpenMapId] = useState(null)
  const [receiptOrder, setReceiptOrder] = useState(null)
  const [actionError, setActionError] = useState(null)

  const loadOrders = useCallback(() => {
    let ignore = false

    ordersApi
      .getMyOrders(token)
      .then((orders) => {
        if (ignore) return
        setState({ status: 'ready', orders, error: null })
      })
      .catch((err) => {
        if (ignore) return
        if (err.status === 401) {
          logout()
          return
        }
        setState({ status: 'error', orders: [], error: err.message })
      })

    return () => {
      ignore = true
    }
  }, [token, logout])

  useEffect(() => loadOrders(), [loadOrders])

  async function handleCancel(orderId) {
    setCancellingId(orderId)
    setActionError(null)
    try {
      const updated = await ordersApi.cancelOrder(orderId, token)
      setState((prev) => ({
        ...prev,
        orders: prev.orders.map((o) => (o.id === orderId ? updated : o)),
      }))
      notifyToast(`Pedido #${orderId} cancelado`, 'error')
    } catch (err) {
      if (err.status === 401) {
        logout()
        return
      }
      setActionError(err.message)
    } finally {
      setCancellingId(null)
    }
  }

  return (
    <section className="orders">
      <h2>Mis pedidos</h2>

      {actionError && <p className="status error">{actionError}</p>}
      {state.status === 'loading' && <p className="status">Cargando pedidos…</p>}
      {state.status === 'error' && <p className="status error">{state.error}</p>}
      {state.status === 'ready' && state.orders.length === 0 && (
        <p className="status">Todavía no tenés pedidos.</p>
      )}

      {state.status === 'ready' &&
        state.orders.map((order) => {
          const hasCoords =
            Number.isFinite(Number(order.shippingLat)) &&
            Number.isFinite(Number(order.shippingLng)) &&
            Number(order.shippingLat) !== 0
          const showMap = openMapId === order.id

          return (
            <article key={order.id} className="order">
              <header className="order-header">
                <div>
                  <strong>Pedido #{order.id}</strong>
                  <small className="muted"> · {formatDate(order.createdAtUtc)}</small>
                </div>
                <div className="row-actions">
                  <span className="badge icon-inline">
                    {order.paymentMethod === 'card' ? (
                      <CreditCardIcon size={13} />
                    ) : (
                      <ShieldCheckIcon size={13} />
                    )}
                    <span>
                      {PAYMENT_LABELS[order.paymentMethod] ?? order.paymentMethod}
                      {order.cardLast4 ? ` •••• ${order.cardLast4}` : ''}
                    </span>
                  </span>
                  <span className={`badge ${order.status}`}>
                    {STATUS_LABELS[order.status] ?? order.status}
                  </span>
                </div>
              </header>

              <OrderStepper status={order.status} />

              {(order.shippingAddress || order.driverName || order.paymentReference) && (
                <div className="order-logistics">
                  {order.paymentReference && (
                    <p className="muted order-shipping icon-inline">
                      <ShieldCheckIcon size={15} />
                      <span>
                        <strong>Transacción:</strong> <code>{order.paymentReference}</code>
                      </span>
                    </p>
                  )}
                  {order.shippingAddress && (
                    <p className="muted order-shipping icon-inline">
                      <MapPinIcon size={15} />
                      <span>
                        <strong>Destino:</strong> {order.shippingAddress}
                        {order.shippingCity ? `, ${order.shippingCity}` : ''}
                        {order.shippingPhone ? ` · Tel: ${order.shippingPhone}` : ''}
                      </span>
                    </p>
                  )}
                  {order.shippingNotes && (
                    <p className="muted order-shipping icon-inline">
                      <NoteIcon size={15} />
                      <span>
                        <strong>Referencias:</strong> {order.shippingNotes}
                      </span>
                    </p>
                  )}
                  {order.driverName && (
                    <p className="driver-assigned icon-inline">
                      <TruckIcon size={15} />
                      <span>
                        <strong>Repartidor asignado:</strong> {order.driverName}
                        {order.deliveredAtUtc && ` · Entregado el ${formatDate(order.deliveredAtUtc)}`}
                      </span>
                    </p>
                  )}
                </div>
              )}

              {hasCoords && (
                <div style={{ marginBottom: 10 }}>
                  <button
                    type="button"
                    className="chip-toggle"
                    onClick={() => setOpenMapId(showMap ? null : order.id)}
                  >
                    <MapIcon size={14} />
                    <span>{showMap ? 'Ocultar mapa de entrega' : 'Ver ubicación en el mapa'}</span>
                  </button>
                  {showMap && (
                    <div style={{ marginTop: 10 }}>
                      <DeliveryMap
                        lat={order.shippingLat}
                        lng={order.shippingLng}
                        interactive={false}
                        height={210}
                      />
                    </div>
                  )}
                </div>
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
                <div className="cart-total" style={{ marginBottom: 0 }}>
                  <span>Total</span>
                  <strong>{money.format(order.total)}</strong>
                </div>

                <div className="row-actions">
                  <button
                    type="button"
                    className="chip-toggle icon-inline"
                    onClick={() => setReceiptOrder(order)}
                  >
                    <PrinterIcon size={14} /> <span>Comprobante</span>
                  </button>

                  {order.status === 'pending' && (
                    <button
                      type="button"
                      className="btn-danger-outline"
                      disabled={cancellingId === order.id}
                      onClick={() => handleCancel(order.id)}
                    >
                      {cancellingId === order.id ? 'Cancelando…' : 'Cancelar pedido'}
                    </button>
                  )}
                </div>
              </div>
            </article>
          )
        })}

      <OrderReceiptModal order={receiptOrder} onClose={() => setReceiptOrder(null)} />
    </section>
  )
}
