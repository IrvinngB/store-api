import { ProductCard } from './ProductCard'

export function ProductGrid({
  products,
  quantityOf,
  onAdd,
  isWishlisted,
  onToggleWishlist,
}) {
  if (products.length === 0) {
    return <p className="status">No hay productos que coincidan con esos filtros.</p>
  }

  return (
    <div className="grid">
      {products.map((product, index) => (
        <ProductCard
          key={product.id}
          index={index}
          product={product}
          inCart={quantityOf(product.id)}
          onAdd={() => onAdd(product)}
          isWishlisted={isWishlisted ? isWishlisted(product.id) : false}
          onToggleWishlist={onToggleWishlist ? () => onToggleWishlist(product) : undefined}
        />
      ))}
    </div>
  )
}
