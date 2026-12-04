import { BrandLogo } from '../../../shared/components/BrandLogo'
import { CheckIcon, PrinterIcon, ShieldCheckIcon, XIcon } from '../../../shared/components/Icons'
import { formatDate, money } from '../../../shared/utils/format'

const PAYMENT_LABELS = {
  card: 'Tarjeta Online (SecurePay)',
  transfer: 'Transferencia / Yappy',
  cash_on_delivery: 'Pago contra entrega',
}

export function OrderReceiptModal({ order, onClose }) {
  if (!order) return null

  return (
    <div className="modal-backdrop" onClick={onClose} role="dialog" aria-modal="true">
      <article className="receipt-modal" onClick={(e) => e.stopPropagation()}>
        <header className="receipt-header">
          <BrandLogo />
          <div className="receipt-meta">
            <strong>Comprobante #{order.id}</strong>
            <span className="muted">{formatDate(order.createdAtUtc)}</span>
          </div>
        </header>

        <div className="receipt-status-bar">
          <span className="icon-inline">
            <ShieldCheckIcon size={16} />
            <strong>Referencia:</strong> <code>{order.paymentReference || `ORD-${order.id}`}</code>
          </span>
          <span className="muted">
            {PAYMENT_LABELS[order.paymentMethod] ?? order.paymentMethod}
            {order.cardLast4 ? ` · ${order.cardBrand || 'Visa'} •••• ${order.cardLast4}` : ''}
          </span>
        </div>

        <div className="receipt-parties">
          <div>
            <small className="muted">Cliente</small>
            <strong>{order.customerName}</strong>
            <div className="muted">{order.customerEmail}</div>
            {order.shippingPhone && <div className="muted">Tel: {order.shippingPhone}</div>}
          </div>
          <div>
            <small className="muted">Dirección de entrega</small>
            <strong>{order.shippingAddress || 'Retiro / No especificada'}</strong>
            {order.shippingCity && <div className="muted">{order.shippingCity}</div>}
            {order.driverName && <div className="muted">Repartidor: {order.driverName}</div>}
          </div>
        </div>

        <table className="admin-table receipt-table">
          <thead>
            <tr>
              <th>Producto</th>
              <th>Cant.</th>
              <th>Unitario</th>
              <th>Subtotal</th>
            </tr>
          </thead>
          <tbody>
            {order.items.map((item) => (
              <tr key={item.id}>
                <td>{item.productName}</td>
                <td>{item.quantity}</td>
                <td>{money.format(item.unitPrice)}</td>
                <td>{money.format(item.subtotal)}</td>
              </tr>
            ))}
          </tbody>
        </table>

        <div className="summary-lines">
          <div className="summary-line">
            <span className="muted">Subtotal</span>
            <span>{money.format(order.subtotal || order.total)}</span>
          </div>
          {order.discountAmount > 0 && (
            <div className="summary-line discount">
              <span>Descuento ({order.couponCode})</span>
              <span>−{money.format(order.discountAmount)}</span>
            </div>
          )}
          <div className="cart-total" style={{ marginBottom: 0 }}>
            <span>Total</span>
            <strong>{money.format(order.total)}</strong>
          </div>
        </div>

        <footer className="receipt-footer">
          <span className="muted icon-inline">
            <CheckIcon size={14} /> <span>VerdeRaíz · E-Commerce Modular by Irvinng</span>
          </span>
          <div className="row-actions">
            <button
              type="button"
              className="btn-primary-inline icon-inline"
              onClick={() => window.print()}
            >
              <PrinterIcon size={15} /> <span>Imprimir</span>
            </button>
            <button type="button" className="icon-inline" onClick={onClose}>
              <XIcon size={14} /> <span>Cerrar</span>
            </button>
          </div>
        </footer>
      </article>
    </div>
  )
}
