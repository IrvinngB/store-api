import { Link } from 'react-router-dom'
import { money } from '../../../shared/utils/format'

export function CartPanel({ lines, total, user, onChange }) {
  return (
    <aside className="cart" aria-labelledby="cart-title">
      <h2 id="cart-title">Carrito</h2>

      {lines.length === 0 ? (
        <p className="status">Tu carrito está vacío.</p>
      ) : (
        <ul className="cart-items">
          {lines.map(({ product, quantity }) => (
            <li key={product.id}>
              <div>
                <strong>{product.name}</strong>
                <small className="muted">{money.format(product.price)} c/u</small>
              </div>

              <div className="qty">
                <button
                  type="button"
                  onClick={() => onChange(product, -1)}
                  aria-label={`Quitar uno de ${product.name}`}
                >
                  −
                </button>
                <span key={quantity} className="pop">
                  {quantity}
                </span>
                <button
                  type="button"
                  onClick={() => onChange(product, 1)}
                  disabled={quantity >= product.stock}
                  aria-label={`Agregar uno de ${product.name}`}
                >
                  +
                </button>
              </div>

              <span>{money.format(product.price * quantity)}</span>
            </li>
          ))}
        </ul>
      )}

      <div className="cart-total">
        <span>Subtotal</span>
        <strong key={total} className="pop">
          {money.format(total)}
        </strong>
      </div>

      {user ? (
        lines.length > 0 && (
          <div className="checkout">
            <Link to="/checkout" className="button-link primary-link checkout-btn">
              Proceder al pago →
            </Link>
            <small className="muted">Podés aplicar cupones y elegir envío en el checkout.</small>
          </div>
        )
      ) : (
        <p className="muted">
          <Link to="/login" state={{ from: '/checkout' }}>
            Inicia sesión
          </Link>{' '}
          para finalizar tu compra.
        </p>
      )}
    </aside>
  )
}
