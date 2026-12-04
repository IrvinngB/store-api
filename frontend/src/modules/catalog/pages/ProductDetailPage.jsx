import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { HeartIcon, ShoppingBagIcon, StarIcon } from '../../../shared/components/Icons'
import { formatDate, money } from '../../../shared/utils/format'
import { notifyToast } from '../../../shared/utils/toastBus'
import { useCart } from '../../cart/hooks/useCart'
import { isStaff } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'
import { useWishlist } from '../../wishlist/hooks/useWishlist'
import { catalogApi } from '../api'
import { getCategoryHue } from '../categoryTheme'
import { CategoryArt } from '../components/CategoryArt'
import { ProductCard } from '../components/ProductCard'

export function ProductDetailPage() {
  const { id } = useParams()
  const { user, token } = useAuth()
  const wishlist = useWishlist()

  const [state, setState] = useState({
    status: 'loading',
    product: null,
    reviews: [],
    related: [],
    error: null,
  })
  const [qty, setQty] = useState(1)
  const [rating, setRating] = useState(5)
  const [comment, setComment] = useState('')
  const [submittingReview, setSubmittingReview] = useState(false)
  const [reviewError, setReviewError] = useState(null)

  const loadAll = useCallback(() => {
    let ignore = false

    Promise.all([
      catalogApi.getProduct(id),
      catalogApi.getProductReviews(id),
      catalogApi.getProducts(),
    ])
      .then(([product, reviews, allProducts]) => {
        if (ignore) return
        const related = allProducts
          .filter((p) => p.categoryId === product.categoryId && p.id !== product.id)
          .slice(0, 4)
        setState({ status: 'ready', product, reviews, related, error: null })
        setQty(1)
      })
      .catch((err) => {
        if (!ignore) {
          setState({ status: 'error', product: null, reviews: [], related: [], error: err.message })
        }
      })

    return () => {
      ignore = true
    }
  }, [id])

  useEffect(() => loadAll(), [loadAll])

  const productsForCart = state.product ? [state.product, ...state.related] : state.related
  const cart = useCart(productsForCart)

  if (state.status === 'loading') {
    return (
      <section className="detail-page">
        <p className="status">Cargando producto…</p>
      </section>
    )
  }

  if (state.status === 'error' || !state.product) {
    return (
      <section className="detail-page">
        <p className="status error">{state.error ?? 'Producto no encontrado.'}</p>
        <Link to="/tienda" className="button-link">
          Volver a la tienda
        </Link>
      </section>
    )
  }

  const { product, reviews, related } = state
  const inCart = cart.quantityOf(product.id)
  const remainingStock = Math.max(0, product.stock - inCart)
  const soldOut = product.stock === 0
  const maxInCart = remainingStock === 0
  const safeQty = Math.max(1, Math.min(qty, remainingStock || 1))
  const wishlisted = user ? wishlist.has(product.id) : false

  function handleAdd() {
    cart.change(product, safeQty)
    setQty(1)
  }

  async function handleReviewSubmit(e) {
    e.preventDefault()
    setSubmittingReview(true)
    setReviewError(null)
    try {
      await catalogApi.createProductReview(product.id, { rating: Number(rating), comment }, token)
      setComment('')
      notifyToast('Reseña publicada')
      loadAll()
    } catch (err) {
      setReviewError(err.message)
    } finally {
      setSubmittingReview(false)
    }
  }

  async function handleDeleteReview(reviewId) {
    setReviewError(null)
    try {
      await catalogApi.deleteProductReview(product.id, reviewId, token)
      notifyToast('Reseña eliminada')
      loadAll()
    } catch (err) {
      setReviewError(err.message)
    }
  }

  return (
    <section className="detail-page">
      <Link to="/tienda" className="back-link">
        ← Volver al catálogo
      </Link>

      <article className="detail-card">
        <div className="detail-header">
          <div className="card-badges">
            <span className={`tag category-tag cat-hue-${getCategoryHue(product.categoryName)}`}>
              {product.categoryName}
            </span>
            {product.featured && (
              <span className="featured-pill icon-inline">
                <StarIcon size={12} /> <span>Destacado</span>
              </span>
            )}
          </div>
          <span className="muted">SKU: {product.sku}</span>
        </div>

        {product.imageUrl ? (
          <img src={product.imageUrl} alt={product.name} className="detail-image" />
        ) : (
          <CategoryArt categoryName={product.categoryName} sku={product.sku} />
        )}

        <h2>{product.name}</h2>

        {product.reviewCount > 0 && (
          <p className="muted icon-inline">
            <span className="rating-pill icon-inline">
              <StarIcon size={14} /> <span>{Number(product.averageRating).toFixed(1)}</span>
            </span>{' '}
            <span>
              · {product.reviewCount} {product.reviewCount === 1 ? 'reseña' : 'reseñas'}
            </span>
          </p>
        )}

        {product.description && <p className="detail-description">{product.description}</p>}

        <p className="detail-price">{money.format(product.price)}</p>
        <p className={`muted stock ${soldOut ? 'empty' : ''}`}>
          {soldOut ? 'Sin stock disponible' : `${product.stock} unidades disponibles`}
          {inCart > 0 && ` · Ya tenés ${inCart} en tu carrito`}
        </p>

        <div className="detail-actions">
          {!soldOut && !maxInCart && (
            <div className="qty detail-qty">
              <button
                type="button"
                onClick={() => setQty((q) => Math.max(1, q - 1))}
                disabled={safeQty <= 1}
                aria-label="Restar unidad"
              >
                −
              </button>
              <strong>{safeQty}</strong>
              <button
                type="button"
                onClick={() => setQty((q) => Math.min(remainingStock, q + 1))}
                disabled={safeQty >= remainingStock}
                aria-label="Sumar unidad"
              >
                +
              </button>
            </div>
          )}

          <button
            type="button"
            className="primary icon-inline"
            style={{ justifyContent: 'center' }}
            disabled={soldOut || maxInCart}
            onClick={handleAdd}
          >
            <ShoppingBagIcon size={16} />
            <span>
              {soldOut
                ? 'Agotado'
                : maxInCart
                  ? 'Máximo en carrito'
                  : `Agregar ${safeQty > 1 ? `(${safeQty})` : ''} al carrito`}
            </span>
          </button>

          {user && (
            <button
              type="button"
              className={`wish-btn-full icon-inline ${wishlisted ? 'active' : ''}`}
              onClick={() => wishlist.toggle(product)}
            >
              <HeartIcon size={16} filled={wishlisted} />
              <span>{wishlisted ? 'En tus favoritos' : 'Guardar en favoritos'}</span>
            </button>
          )}

          {inCart > 0 && (
            <Link to="/checkout" className="button-link primary-link">
              Ir al pago →
            </Link>
          )}
        </div>
      </article>

      <section className="reviews-section" aria-labelledby="reviews-title">
        <h3 id="reviews-title">Reseñas de clientes ({reviews.length})</h3>

        {user ? (
          <form className="admin-card-form" onSubmit={handleReviewSubmit}>
            <strong>Dejá tu calificación</strong>
            <div className="form-grid">
              <div className="field">
                <label htmlFor="review-rating">Puntuación</label>
                <select
                  id="review-rating"
                  value={rating}
                  onChange={(e) => setRating(Number(e.target.value))}
                >
                  <option value={5}>5 estrellas - Excelente</option>
                  <option value={4}>4 estrellas - Muy bueno</option>
                  <option value={3}>3 estrellas - Bueno</option>
                  <option value={2}>2 estrellas - Regular</option>
                  <option value={1}>1 estrella - Malo</option>
                </select>
              </div>
              <div className="field" style={{ gridColumn: '1 / -1' }}>
                <label htmlFor="review-comment">Comentario</label>
                <input
                  id="review-comment"
                  value={comment}
                  onChange={(e) => setComment(e.target.value)}
                  placeholder="Contá qué te pareció el producto…"
                  maxLength={1000}
                  required
                />
              </div>
            </div>
            {reviewError && <p className="status error">{reviewError}</p>}
            <div>
              <button type="submit" className="btn-primary-inline" disabled={submittingReview}>
                {submittingReview ? 'Publicando…' : 'Publicar reseña'}
              </button>
            </div>
          </form>
        ) : (
          <p className="muted">
            <Link to="/login" state={{ from: `/products/${product.id}` }}>
              Iniciá sesión
            </Link>{' '}
            para escribir una reseña.
          </p>
        )}

        {reviews.length === 0 ? (
          <p className="status">Todavía no hay reseñas para este producto.</p>
        ) : (
          <div className="admin-list">
            {reviews.map((rev) => {
              const canDelete = user && (user.id === rev.userId || isStaff(user))
              return (
                <article key={rev.id} className="order">
                  <header className="order-header">
                    <div>
                      <strong>{rev.userName}</strong>
                      <small className="muted"> · {formatDate(rev.createdAtUtc)}</small>
                    </div>
                    <div className="row-actions">
                      <span className="rating-pill icon-inline" aria-label={`${rev.rating} de 5`}>
                        {Array.from({ length: rev.rating }, (_, idx) => (
                          <StarIcon key={idx} size={13} />
                        ))}
                      </span>
                      {canDelete && (
                        <button
                          type="button"
                          className="btn-danger-outline"
                          onClick={() => handleDeleteReview(rev.id)}
                        >
                          Eliminar
                        </button>
                      )}
                    </div>
                  </header>
                  <p style={{ margin: 0 }}>{rev.comment}</p>
                </article>
              )
            })}
          </div>
        )}
      </section>

      {related.length > 0 && (
        <section className="reviews-section" aria-labelledby="related-title">
          <div className="order-header" style={{ marginBottom: 0 }}>
            <h3 id="related-title">También te puede interesar en {product.categoryName}</h3>
            <Link
              to={`/tienda?category=${encodeURIComponent(product.categoryName)}`}
              className="back-link"
            >
              Ver categoría →
            </Link>
          </div>
          <div className="grid">
            {related.map((item, idx) => (
              <ProductCard
                key={item.id}
                index={idx}
                product={item}
                inCart={cart.quantityOf(item.id)}
                onAdd={() => cart.change(item, 1)}
                isWishlisted={user ? wishlist.has(item.id) : false}
                onToggleWishlist={user ? () => wishlist.toggle(item) : undefined}
              />
            ))}
          </div>
        </section>
      )}
    </section>
  )
}
