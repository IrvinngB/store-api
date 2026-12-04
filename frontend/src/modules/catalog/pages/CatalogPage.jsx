import { useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { StarIcon, XIcon } from '../../../shared/components/Icons'
import { Pagination } from '../../../shared/components/Pagination'
import { CartPanel } from '../../cart/components/CartPanel'
import { useCart } from '../../cart/hooks/useCart'
import { useAuth } from '../../identity/useAuth'
import { useWishlist } from '../../wishlist/hooks/useWishlist'
import { ProductGrid } from '../components/ProductGrid'
import { ProductSkeleton } from '../components/ProductSkeleton'
import { useProducts } from '../hooks/useProducts'

const PRICE_RANGES = [
  { id: 'all', label: 'Cualquier precio', min: 0, max: Infinity },
  { id: 'under-7', label: 'Hasta $7', min: 0, max: 7 },
  { id: '7-to-15', label: '$7 a $15', min: 7, max: 15 },
  { id: 'over-15', label: 'Más de $15', min: 15, max: Infinity },
]

export function CatalogPage() {
  const { user } = useAuth()
  const { products, status, error: loadError } = useProducts()
  const cart = useCart(products)
  const wishlist = useWishlist()
  const [searchParams, setSearchParams] = useSearchParams()

  const [search, setSearch] = useState('')
  const [category, setCategory] = useState(() => searchParams.get('category') ?? '')
  const [priceRange, setPriceRange] = useState('all')
  const [minRating, setMinRating] = useState(0)
  const [sortBy, setSortBy] = useState('featured')
  const [onlyInStock, setOnlyInStock] = useState(false)
  const [onlyFeatured, setOnlyFeatured] = useState(false)
  const [currentPage, setCurrentPage] = useState(1)
  const [pageSize, setPageSize] = useState(12)

  const categoryCounts = useMemo(() => {
    const map = new Map()
    for (const p of products) {
      map.set(p.categoryName, (map.get(p.categoryName) ?? 0) + 1)
    }
    return [...map.entries()]
      .sort(([a], [b]) => a.localeCompare(b))
      .map(([name, count]) => ({ name, count }))
  }, [products])

  function handleCategoryChange(nextCategory) {
    setCategory(nextCategory)
    setCurrentPage(1)
    if (nextCategory) {
      setSearchParams({ category: nextCategory }, { replace: true })
    } else {
      setSearchParams({}, { replace: true })
    }
  }

  function handleResetFilters() {
    setSearch('')
    setPriceRange('all')
    setMinRating(0)
    setSortBy('featured')
    setOnlyInStock(false)
    setOnlyFeatured(false)
    handleCategoryChange('')
  }

  const hasActiveFilters =
    Boolean(search.trim()) ||
    Boolean(category) ||
    priceRange !== 'all' ||
    minRating > 0 ||
    onlyInStock ||
    onlyFeatured

  const filteredProducts = useMemo(() => {
    const term = search.trim().toLowerCase()
    const range = PRICE_RANGES.find((r) => r.id === priceRange) ?? PRICE_RANGES[0]

    const list = products.filter(
      (p) =>
        (!category || p.categoryName === category) &&
        (!onlyInStock || p.stock > 0) &&
        (!onlyFeatured || p.featured) &&
        p.price >= range.min &&
        p.price <= range.max &&
        (minRating === 0 || Number(p.averageRating) >= minRating) &&
        (!term ||
          p.name.toLowerCase().includes(term) ||
          p.sku.toLowerCase().includes(term) ||
          (p.description && p.description.toLowerCase().includes(term))),
    )

    return [...list].sort((a, b) => {
      if (sortBy === 'price-asc') return a.price - b.price
      if (sortBy === 'price-desc') return b.price - a.price
      if (sortBy === 'rating-desc') return b.averageRating - a.averageRating || b.reviewCount - a.reviewCount
      if (sortBy === 'name-asc') return a.name.localeCompare(b.name)
      if (sortBy === 'featured') return Number(b.featured) - Number(a.featured) || a.id - b.id
      return a.id - b.id
    })
  }, [products, search, category, priceRange, minRating, sortBy, onlyInStock, onlyFeatured])

  const totalPages = Math.max(1, Math.ceil(filteredProducts.length / pageSize))
  const safePage = Math.min(currentPage, totalPages)

  const paginatedProducts = useMemo(() => {
    const start = (safePage - 1) * pageSize
    return filteredProducts.slice(start, start + pageSize)
  }, [filteredProducts, safePage, pageSize])

  function handlePageChange(nextPage) {
    setCurrentPage(nextPage)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  return (
    <div className="layout">
      <section className="catalog" aria-labelledby="catalog-title">
        <div className="hero-banner">
          <div>
            <span className="tag">Natural · Orgánico · Responsable</span>
            <h2 id="catalog-title">Almacén natural, infusiones, botánicos y hogar sustentable</h2>
            <p className="muted">
              Usá el cupón <code>NATURAL10</code> para 10% OFF o <code>TIERRA20</code> para 20% OFF en
              compras conscientes desde $60.
            </p>
          </div>
        </div>

        {/* Category Pill Navigation */}
        {categoryCounts.length > 0 && (
          <div className="category-pills" role="tablist" aria-label="Categorías">
            <button
              type="button"
              className={`cat-pill ${category === '' ? 'active' : ''}`}
              onClick={() => handleCategoryChange('')}
            >
              Todas <span className="pill-count">{products.length}</span>
            </button>
            {categoryCounts.map((c) => (
              <button
                key={c.name}
                type="button"
                className={`cat-pill ${category === c.name ? 'active' : ''}`}
                onClick={() => handleCategoryChange(c.name)}
              >
                {c.name} <span className="pill-count">{c.count}</span>
              </button>
            ))}
          </div>
        )}

        {/* Primary Search & Filters Toolbar */}
        <div className="filter-panel">
          <div className="toolbar">
            <input
              type="search"
              value={search}
              onChange={(e) => {
                setSearch(e.target.value)
                setCurrentPage(1)
              }}
              placeholder="Buscar por nombre, SKU o ingrediente…"
              aria-label="Buscar productos"
            />
            <select
              value={priceRange}
              onChange={(e) => {
                setPriceRange(e.target.value)
                setCurrentPage(1)
              }}
              aria-label="Filtrar por rango de precio"
            >
              {PRICE_RANGES.map((r) => (
                <option key={r.id} value={r.id}>
                  {r.label}
                </option>
              ))}
            </select>
            <select
              value={minRating}
              onChange={(e) => {
                setMinRating(Number(e.target.value))
                setCurrentPage(1)
              }}
              aria-label="Calificación mínima"
            >
              <option value={0}>Todas las calificaciones</option>
              <option value={4}>4+ estrellas</option>
              <option value={5}>5 estrellas</option>
            </select>
            <select
              value={sortBy}
              onChange={(e) => {
                setSortBy(e.target.value)
                setCurrentPage(1)
              }}
              aria-label="Ordenar productos"
            >
              <option value="featured">Destacados primero</option>
              <option value="price-asc">Precio: menor a mayor</option>
              <option value="price-desc">Precio: mayor a menor</option>
              <option value="rating-desc">Mejor calificados</option>
              <option value="name-asc">Nombre: A–Z</option>
            </select>
          </div>

          <div className="filter-chips">
            <label className="chip-toggle">
              <input
                type="checkbox"
                checked={onlyFeatured}
                onChange={(e) => {
                  setOnlyFeatured(e.target.checked)
                  setCurrentPage(1)
                }}
              />
              <StarIcon size={13} />
              <span>Solo destacados</span>
            </label>
            <label className="chip-toggle">
              <input
                type="checkbox"
                checked={onlyInStock}
                onChange={(e) => {
                  setOnlyInStock(e.target.checked)
                  setCurrentPage(1)
                }}
              />
              <span>Solo con stock</span>
            </label>

            {hasActiveFilters && (
              <button
                type="button"
                className="btn-clear-filters icon-inline"
                onClick={handleResetFilters}
              >
                <XIcon size={13} /> <span>Limpiar filtros</span>
              </button>
            )}

            <span className="muted" style={{ marginLeft: 'auto' }}>
              {filteredProducts.length} resultados
            </span>
          </div>
        </div>

        {status === 'loading' && <ProductSkeleton count={8} />}
        {status === 'error' && (
          <p className="status error">No se pudieron cargar los productos: {loadError}</p>
        )}
        {status === 'ready' && (
          <>
            <ProductGrid
              products={paginatedProducts}
              quantityOf={cart.quantityOf}
              onAdd={(product) => cart.change(product, 1)}
              isWishlisted={user ? wishlist.has : undefined}
              onToggleWishlist={user ? wishlist.toggle : undefined}
            />

            <Pagination
              currentPage={safePage}
              totalItems={filteredProducts.length}
              pageSize={pageSize}
              onPageChange={handlePageChange}
              onPageSizeChange={(size) => {
                setPageSize(size)
                setCurrentPage(1)
              }}
              itemLabel="productos"
            />
          </>
        )}
      </section>

      <CartPanel lines={cart.lines} total={cart.total} user={user} onChange={cart.change} />
    </div>
  )
}
