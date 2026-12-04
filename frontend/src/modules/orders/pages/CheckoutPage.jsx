import { useState } from 'react'
import { Link } from 'react-router-dom'
import { DeliveryMap } from '../../../shared/components/DeliveryMap'
import {
  CashIcon,
  CheckIcon,
  CreditCardIcon,
  PrinterIcon,
  ShieldCheckIcon,
} from '../../../shared/components/Icons'
import { money } from '../../../shared/utils/format'
import { DEFAULT_COORDS } from '../../../shared/utils/mapZones'
import { notifyToast } from '../../../shared/utils/toastBus'
import { useCart } from '../../cart/hooks/useCart'
import { useProducts } from '../../catalog/hooks/useProducts'
import { useAuth } from '../../identity/useAuth'
import { ordersApi } from '../api'
import { OrderReceiptModal } from '../components/OrderReceiptModal'
import { OrderStepper } from '../components/OrderStepper'

function detectCardBrand(digits) {
  if (digits.startsWith('5') || digits.startsWith('2')) return 'Mastercard'
  if (digits.startsWith('3')) return 'Amex'
  return 'Visa'
}

function formatCardNumber(value) {
  const digits = value.replace(/\D/g, '').slice(0, 16)
  return digits.replace(/(\d{4})(?=\d)/g, '$1 ')
}

function formatExpiry(value) {
  const digits = value.replace(/\D/g, '').slice(0, 4)
  if (digits.length >= 3) {
    return `${digits.slice(0, 2)}/${digits.slice(2)}`
  }
  return digits
}

export function CheckoutPage() {
  const { user, token } = useAuth()
  const { products, reload } = useProducts()
  const cart = useCart(products)

  const [shippingAddress, setShippingAddress] = useState(user?.defaultAddress ?? '')
  const [shippingCity, setShippingCity] = useState(user?.defaultCity ?? 'Ciudad de Panamá')
  const [shippingPhone, setShippingPhone] = useState(user?.phone ?? '')
  const [shippingLat, setShippingLat] = useState(user?.defaultLat ?? DEFAULT_COORDS.lat)
  const [shippingLng, setShippingLng] = useState(user?.defaultLng ?? DEFAULT_COORDS.lng)
  const [shippingNotes, setShippingNotes] = useState('')
  const [paymentMethod, setPaymentMethod] = useState('card')

  // Simulated online card fields
  const [cardNumber, setCardNumber] = useState('4242 4242 4242 4242')
  const [cardHolder, setCardHolder] = useState(user?.name?.toUpperCase() ?? 'SOFIA MARTINEZ')
  const [cardExpiry, setCardExpiry] = useState('08/29')
  const [cardCvc, setCardCvc] = useState('842')

  // Simulated bank transfer / Yappy reference
  const [transferRef, setTransferRef] = useState('YAPPY-948210')

  const [couponInput, setCouponInput] = useState('')
  const [appliedCoupon, setAppliedCoupon] = useState(null)
  const [couponError, setCouponError] = useState(null)
  const [validatingCoupon, setValidatingCoupon] = useState(false)

  const [submitting, setSubmitting] = useState(false)
  const [gatewayStep, setGatewayStep] = useState(null)
  const [error, setError] = useState(null)
  const [completedOrder, setCompletedOrder] = useState(null)
  const [showReceipt, setShowReceipt] = useState(false)

  const rawCardDigits = cardNumber.replace(/\D/g, '')
  const cardBrand = detectCardBrand(rawCardDigits)

  function fillTestCard(brand) {
    if (brand === 'Mastercard') {
      setCardNumber('5412 7534 8891 5100')
    } else {
      setCardNumber('4242 4242 4242 4242')
    }
    setCardHolder((user?.name ?? 'Cliente VerdeRaiz').toUpperCase())
    setCardExpiry('11/29')
    setCardCvc('777')
    setError(null)
  }

  async function handleApplyCoupon(e) {
    e.preventDefault()
    if (!couponInput.trim()) return
    setValidatingCoupon(true)
    setCouponError(null)
    try {
      const result = await ordersApi.validateCoupon(couponInput.trim(), cart.total, token)
      setAppliedCoupon(result)
      notifyToast(`Cupón ${result.code} aplicado (−${money.format(result.discountAmount)})`)
    } catch (err) {
      setAppliedCoupon(null)
      setCouponError(err.message)
    } finally {
      setValidatingCoupon(false)
    }
  }

  function handleRemoveCoupon() {
    setAppliedCoupon(null)
    setCouponInput('')
    setCouponError(null)
  }

  async function handleConfirmOrder(e) {
    e.preventDefault()
    setError(null)

    if (paymentMethod === 'card') {
      if (rawCardDigits.length < 15) {
        setError('Ingresá los 16 dígitos de la tarjeta o usá el botón de tarjeta de prueba.')
        return
      }
      if (cardExpiry.length < 5) {
        setError('Ingresá una fecha de vencimiento válida (MM/AA).')
        return
      }
      if (cardCvc.replace(/\D/g, '').length < 3) {
        setError('Ingresá el código de seguridad CVC (3 o 4 dígitos).')
        return
      }
    }

    setSubmitting(true)

    try {
      if (paymentMethod === 'card' || paymentMethod === 'transfer') {
        setGatewayStep('Verificando pago con pasarela SecurePay SSL…')
        await new Promise((resolve) => setTimeout(resolve, 650))
        setGatewayStep('Pago aprobado · Reservando inventario…')
        await new Promise((resolve) => setTimeout(resolve, 350))
      } else {
        setGatewayStep('Confirmando pedido contra entrega…')
      }

      const order = await ordersApi.createOrder(
        {
          customerName: user.name,
          customerEmail: user.email,
          shippingAddress,
          shippingCity,
          shippingPhone,
          shippingLat,
          shippingLng,
          shippingNotes: shippingNotes.trim() || null,
          paymentMethod,
          cardBrand: paymentMethod === 'card' ? cardBrand : null,
          cardLast4: paymentMethod === 'card' ? rawCardDigits.slice(-4) : null,
          paymentReference: paymentMethod === 'transfer' ? transferRef : null,
          couponCode: appliedCoupon?.code ?? null,
          items: cart.lines.map(({ product, quantity }) => ({
            productId: product.id,
            quantity,
          })),
        },
        token,
      )

      cart.clear()
      setCompletedOrder(order)
      notifyToast(`Pedido #${order.id} confirmado con éxito`)
      await reload()
    } catch (err) {
      setError(err.message)
    } finally {
      setSubmitting(false)
      setGatewayStep(null)
    }
  }

  if (completedOrder) {
    return (
      <section className="detail-page">
        <article className="detail-card">
          <div className="order-header" style={{ marginBottom: 4 }}>
            <span className="featured-pill icon-inline">
              <CheckIcon size={13} /> <span>Transacción confirmada</span>
            </span>
            {completedOrder.paymentReference && (
              <code className="muted">{completedOrder.paymentReference}</code>
            )}
          </div>

          <h2>¡Gracias por tu compra, {completedOrder.customerName}!</h2>
          <p className="muted">
            Tu pedido <strong>#{completedOrder.id}</strong> fue procesado por{' '}
            <strong>{money.format(completedOrder.total)}</strong>.
            {completedOrder.cardLast4 && (
              <>
                {' '}
                Pagado con <strong>{completedOrder.cardBrand} •••• {completedOrder.cardLast4}</strong>.
              </>
            )}
          </p>

          <OrderStepper status={completedOrder.status} />

          {completedOrder.shippingLat && completedOrder.shippingLng && (
            <DeliveryMap
              lat={completedOrder.shippingLat}
              lng={completedOrder.shippingLng}
              interactive={false}
              height={190}
            />
          )}

          <div className="detail-actions">
            <button
              type="button"
              className="btn-primary-inline icon-inline"
              onClick={() => setShowReceipt(true)}
            >
              <PrinterIcon size={15} /> <span>Ver comprobante</span>
            </button>
            <Link to="/orders" className="button-link">
              Seguir mi pedido
            </Link>
            <Link to="/tienda" className="button-link">
              Volver a la tienda
            </Link>
          </div>
        </article>

        {showReceipt && (
          <OrderReceiptModal order={completedOrder} onClose={() => setShowReceipt(false)} />
        )}
      </section>
    )
  }

  if (cart.lines.length === 0) {
    return (
      <section className="detail-page">
        <article className="detail-card">
          <h2>Tu carrito está vacío</h2>
          <p className="muted">Agregá productos antes de pasar por el checkout.</p>
          <div>
            <Link to="/tienda" className="button-link primary-link">
              Explorar catálogo
            </Link>
          </div>
        </article>
      </section>
    )
  }

  const discountAmount = appliedCoupon ? appliedCoupon.discountAmount : 0
  const finalTotal = Math.max(0, cart.total - discountAmount)

  return (
    <div className="layout">
      <section className="catalog">
        <Link to="/tienda" className="back-link">
          ← Volver al carrito y catálogo
        </Link>
        <h2 style={{ marginTop: 12 }}>Finalizar compra</h2>

        <form className="admin-card-form" onSubmit={handleConfirmOrder}>
          <h3>1. Datos de envío y ubicación en el mapa</h3>

          <DeliveryMap
            lat={shippingLat}
            lng={shippingLng}
            onChange={({ lat, lng }) => {
              setShippingLat(lat)
              setShippingLng(lng)
            }}
            onSelectZone={(zone) => {
              setShippingCity(zone.city)
              if (!shippingAddress.trim()) {
                setShippingAddress(`${zone.name}, calle principal`)
              }
            }}
            height={240}
          />

          <div className="form-grid">
            <div className="field">
              <label htmlFor="ship-address">Dirección exacta</label>
              <input
                id="ship-address"
                value={shippingAddress}
                onChange={(e) => setShippingAddress(e.target.value)}
                placeholder="Calle, número, edificio, piso / depto"
                required
              />
            </div>

            <div className="field">
              <label htmlFor="ship-city">Ciudad</label>
              <input
                id="ship-city"
                value={shippingCity}
                onChange={(e) => setShippingCity(e.target.value)}
                placeholder="Ej. Ciudad de Panamá"
                required
              />
            </div>

            <div className="field">
              <label htmlFor="ship-phone">Teléfono para el repartidor</label>
              <input
                id="ship-phone"
                value={shippingPhone}
                onChange={(e) => setShippingPhone(e.target.value)}
                placeholder="+507 6000-0000"
                required
              />
            </div>

            <div className="field" style={{ gridColumn: '1 / -1' }}>
              <label htmlFor="ship-notes">Referencias para el repartidor (opcional)</label>
              <input
                id="ship-notes"
                value={shippingNotes}
                onChange={(e) => setShippingNotes(e.target.value)}
                placeholder="Ej. Portón verde de madera, tocar timbre 3B o dejar en garita"
              />
            </div>
          </div>

          <h3>2. Pasarela de pago</h3>
          <div className="payment-options">
            <label className={`payment-option ${paymentMethod === 'card' ? 'selected' : ''}`}>
              <input
                type="radio"
                name="paymentMethod"
                value="card"
                checked={paymentMethod === 'card'}
                onChange={(e) => setPaymentMethod(e.target.value)}
              />
              <CreditCardIcon size={16} />
              <span>Tarjeta de crédito o débito (Pago instantáneo SecurePay)</span>
            </label>

            <label className={`payment-option ${paymentMethod === 'transfer' ? 'selected' : ''}`}>
              <input
                type="radio"
                name="paymentMethod"
                value="transfer"
                checked={paymentMethod === 'transfer'}
                onChange={(e) => setPaymentMethod(e.target.value)}
              />
              <ShieldCheckIcon size={16} />
              <span>Transferencia inmediata / Yappy Comercial</span>
            </label>

            <label
              className={`payment-option ${paymentMethod === 'cash_on_delivery' ? 'selected' : ''}`}
            >
              <input
                type="radio"
                name="paymentMethod"
                value="cash_on_delivery"
                checked={paymentMethod === 'cash_on_delivery'}
                onChange={(e) => setPaymentMethod(e.target.value)}
              />
              <CashIcon size={16} />
              <span>Pago contra entrega (al recibir del repartidor)</span>
            </label>
          </div>

          {/* Interactive Card Payment Gateway Simulator */}
          {paymentMethod === 'card' && (
            <div className="payment-gateway-box">
              <div className="gateway-header">
                <span className="icon-inline">
                  <ShieldCheckIcon size={15} />
                  <strong>VerdeRaíz SecurePay · Conexión cifrada TLS</strong>
                </span>
                <div className="row-actions">
                  <button
                    type="button"
                    className="chip-toggle"
                    onClick={() => fillTestCard('Visa')}
                  >
                    Visa 4242
                  </button>
                  <button
                    type="button"
                    className="chip-toggle"
                    onClick={() => fillTestCard('Mastercard')}
                  >
                    Mastercard 5100
                  </button>
                </div>
              </div>

              <div className="virtual-card">
                <div className="virtual-card-top">
                  <span className="virtual-chip" />
                  <strong>{cardBrand}</strong>
                </div>
                <div className="virtual-card-number">
                  {cardNumber || '•••• •••• •••• ••••'}
                </div>
                <div className="virtual-card-bottom">
                  <div>
                    <small>TITULAR</small>
                    <span>{cardHolder || 'NOMBRE DEL TITULAR'}</span>
                  </div>
                  <div>
                    <small>VENCE</small>
                    <span>{cardExpiry || 'MM/AA'}</span>
                  </div>
                </div>
              </div>

              <div className="form-grid">
                <div className="field" style={{ gridColumn: '1 / -1' }}>
                  <label htmlFor="card-num">Número de tarjeta</label>
                  <input
                    id="card-num"
                    value={cardNumber}
                    onChange={(e) => setCardNumber(formatCardNumber(e.target.value))}
                    placeholder="4242 4242 4242 4242"
                    inputMode="numeric"
                    required
                  />
                </div>
                <div className="field">
                  <label htmlFor="card-holder">Nombre en la tarjeta</label>
                  <input
                    id="card-holder"
                    value={cardHolder}
                    onChange={(e) => setCardHolder(e.target.value.toUpperCase())}
                    placeholder="COMO FIGURA EN LA TARJETA"
                    required
                  />
                </div>
                <div className="field">
                  <label htmlFor="card-exp">Vencimiento (MM/AA)</label>
                  <input
                    id="card-exp"
                    value={cardExpiry}
                    onChange={(e) => setCardExpiry(formatExpiry(e.target.value))}
                    placeholder="08/29"
                    inputMode="numeric"
                    required
                  />
                </div>
                <div className="field">
                  <label htmlFor="card-cvc">CVC / CVV</label>
                  <input
                    id="card-cvc"
                    type="password"
                    maxLength={4}
                    value={cardCvc}
                    onChange={(e) => setCardCvc(e.target.value.replace(/\D/g, ''))}
                    placeholder="842"
                    inputMode="numeric"
                    required
                  />
                </div>
              </div>
            </div>
          )}

          {/* Simulated Bank Transfer / Yappy Gateway */}
          {paymentMethod === 'transfer' && (
            <div className="payment-gateway-box">
              <div className="gateway-header">
                <span className="icon-inline">
                  <ShieldCheckIcon size={15} />
                  <strong>Datos bancarios para acreditación inmediata</strong>
                </span>
                <button
                  type="button"
                  className="chip-toggle"
                  onClick={() =>
                    setTransferRef(`YAPPY-${Math.floor(100000 + Math.random() * 900000)}`)
                  }
                >
                  Simular nuevo código Yappy
                </button>
              </div>
              <p className="muted" style={{ margin: 0 }}>
                Banco General · Cuenta Corriente <code>03-72-994102-8</code> · Yappy Comercial{' '}
                <code>@VerdeRaiz</code>
              </p>
              <div className="field" style={{ marginBottom: 0 }}>
                <label htmlFor="trf-ref">Número de comprobante / referencia Yappy</label>
                <input
                  id="trf-ref"
                  value={transferRef}
                  onChange={(e) => setTransferRef(e.target.value)}
                  placeholder="Ej. YAPPY-948210"
                  required
                />
              </div>
            </div>
          )}

          {error && <p className="status error">{error}</p>}

          <button type="submit" className="primary" disabled={submitting}>
            {submitting && <span className="spinner" aria-hidden="true" />}
            {submitting
              ? gatewayStep || 'Procesando pago…'
              : paymentMethod === 'cash_on_delivery'
                ? `Confirmar pedido contra entrega · ${money.format(finalTotal)}`
                : `Pagar ahora ${money.format(finalTotal)}`}
          </button>
        </form>
      </section>

      <aside className="cart">
        <h2>Resumen del pedido</h2>
        <ul className="cart-items">
          {cart.lines.map(({ product, quantity }) => (
            <li key={product.id}>
              <div>
                <strong>
                  {quantity} × {product.name}
                </strong>
                <small className="muted">{money.format(product.price)} c/u</small>
              </div>
              <span>{money.format(product.price * quantity)}</span>
            </li>
          ))}
        </ul>

        <form className="coupon-box" onSubmit={handleApplyCoupon}>
          <input
            value={couponInput}
            onChange={(e) => setCouponInput(e.target.value.toUpperCase())}
            placeholder="Código de cupón (ej. NATURAL10)"
            aria-label="Código de cupón"
            disabled={Boolean(appliedCoupon)}
          />
          {appliedCoupon ? (
            <button type="button" onClick={handleRemoveCoupon}>
              Quitar
            </button>
          ) : (
            <button type="submit" disabled={validatingCoupon || !couponInput.trim()}>
              {validatingCoupon ? '…' : 'Aplicar'}
            </button>
          )}
        </form>

        {couponError && <p className="status error">{couponError}</p>}
        {appliedCoupon && (
          <p className="notice success">
            Cupón <strong>{appliedCoupon.code}</strong> aplicado (−
            {money.format(appliedCoupon.discountAmount)})
          </p>
        )}

        <div className="summary-lines">
          <div className="summary-line">
            <span className="muted">Subtotal</span>
            <span>{money.format(cart.total)}</span>
          </div>
          {discountAmount > 0 && (
            <div className="summary-line discount">
              <span>Descuento ({appliedCoupon.code})</span>
              <span>−{money.format(discountAmount)}</span>
            </div>
          )}
          <div className="cart-total">
            <span>Total a pagar</span>
            <strong>{money.format(finalTotal)}</strong>
          </div>
        </div>
      </aside>
    </div>
  )
}
