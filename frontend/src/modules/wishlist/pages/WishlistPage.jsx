import { Link } from 'react-router-dom'
import { useCart } from '../../cart/hooks/useCart'
import { ProductGrid } from '../../catalog/components/ProductGrid'
import { useWishlist } from '../hooks/useWishlist'

export function WishlistPage() {
  const wishlist = useWishlist()
  const cart = useCart(wishlist.items)

  return (
    <section className="orders" style={{ maxWidth: 1100 }}>
      <div className="order-header">
        <h2>Mis favoritos ({wishlist.items.length})</h2>
        <Link to="/tienda" className="button-link">
          Seguir comprando
        </Link>
      </div>

      {wishlist.status === 'loading' && <p className="status">Cargando favoritos…</p>}

      {wishlist.status === 'ready' && wishlist.items.length === 0 && (
        <article className="order">
          <p className="muted" style={{ margin: 0 }}>
            Todavía no guardaste productos en favoritos. Usá el ícono de favorito en cualquier
            producto del catálogo para guardarlo acá.
          </p>
        </article>
      )}

      {wishlist.items.length > 0 && (
        <ProductGrid
          products={wishlist.items}
          quantityOf={cart.quantityOf}
          onAdd={(product) => cart.change(product, 1)}
          isWishlisted={wishlist.has}
          onToggleWishlist={wishlist.toggle}
        />
      )}
    </section>
  )
}
