import { Link } from 'react-router-dom'
import { HeartIcon, StarIcon } from '../../../shared/components/Icons'
import { money } from '../../../shared/utils/format'
import { getCategoryHue } from '../categoryTheme'
import { CategoryArt } from './CategoryArt'

export function ProductCard({
  product,
  inCart,
  onAdd,
  isWishlisted = false,
  onToggleWishlist,
  index = 0,
}) {
  const soldOut = product.stock === 0
  const lowStock = product.stock > 0 && product.stock <= 10
  const maxInCart = inCart >= product.stock
  const label = soldOut ? 'Agotado' : maxInCart ? 'Máximo en carrito' : 'Agregar al carrito'
  const hue = getCategoryHue(product.categoryName)

  return (
    <article className="card" style={{ '--i': Math.min(index, 12) }}>
      <div className="card-top">
        <div className="card-badges">
          <span className={`tag category-tag cat-hue-${hue}`}>{product.categoryName}</span>
          {product.featured && (
            <span className="featured-pill icon-inline">
              <StarIcon size={12} /> <span>Destacado</span>
            </span>
          )}
        </div>
        {onToggleWishlist && (
          <button
            type="button"
            className={`wish-btn ${isWishlisted ? 'active' : ''}`}
            onClick={onToggleWishlist}
            aria-label={isWishlisted ? 'Quitar de favoritos' : 'Guardar en favoritos'}
            title={isWishlisted ? 'Quitar de favoritos' : 'Guardar en favoritos'}
          >
            <HeartIcon size={16} filled={isWishlisted} />
          </button>
        )}
      </div>

      {product.imageUrl ? (
        <Link to={`/products/${product.id}`} className="card-thumb-link">
          <img src={product.imageUrl} alt={product.name} className="card-thumb" loading="lazy" />
        </Link>
      ) : (
        <Link
          to={`/products/${product.id}`}
          className="card-thumb-link"
          aria-label={`Ver ${product.name}`}
        >
          <CategoryArt categoryName={product.categoryName} sku={product.sku} />
        </Link>
      )}

      <div className="card-body">
        <h3>
          <Link to={`/products/${product.id}`} className="card-title-link">
            {product.name}
          </Link>
        </h3>

        {product.description && <p className="card-desc muted">{product.description}</p>}
      </div>

      <div className="card-footer">
        <div className="card-meta">
          <p className="price">{money.format(product.price)}</p>
          {product.reviewCount > 0 && (
            <span className="rating-pill icon-inline" title={`${product.reviewCount} reseñas`}>
              <StarIcon size={13} />
              <span>
                {Number(product.averageRating).toFixed(1)} ({product.reviewCount})
              </span>
            </span>
          )}
        </div>

        <p className={`muted stock ${soldOut ? 'empty' : lowStock ? 'low' : ''}`}>
          {soldOut
            ? 'Sin stock'
            : lowStock
              ? `¡Últimas ${product.stock} unidades!`
              : `${product.stock} disponibles`}
        </p>

        <button type="button" className="card-add-btn" onClick={onAdd} disabled={soldOut || maxInCart}>
          {label}
        </button>
      </div>
    </article>
  )
}
