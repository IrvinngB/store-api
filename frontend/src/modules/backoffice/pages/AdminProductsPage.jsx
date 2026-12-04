import { useCallback, useEffect, useMemo, useState } from 'react'
import { StarIcon } from '../../../shared/components/Icons'
import { Pagination } from '../../../shared/components/Pagination'
import { money } from '../../../shared/utils/format'
import { catalogApi } from '../../catalog/api'
import { isAdmin } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'

const EMPTY_FORM = {
  categoryId: '',
  name: '',
  sku: '',
  description: '',
  imageUrl: '',
  featured: false,
  price: '',
  stock: '0',
}

export function AdminProductsPage() {
  const { user, token, logout } = useAuth()
  const [products, setProducts] = useState([])
  const [categories, setCategories] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState(null)
  const [editingId, setEditingId] = useState(null)
  const [form, setForm] = useState(EMPTY_FORM)
  const [saving, setSaving] = useState(false)

  // Table Filters & Pagination
  const [search, setSearch] = useState('')
  const [categoryFilter, setCategoryFilter] = useState('')
  const [onlyLowStock, setOnlyLowStock] = useState(false)
  const [currentPage, setCurrentPage] = useState(1)
  const [pageSize, setPageSize] = useState(15)

  const loadData = useCallback(() => {
    let ignore = false

    Promise.all([catalogApi.getProducts(), catalogApi.getCategories()])
      .then(([prods, cats]) => {
        if (ignore) return
        setProducts(prods)
        setCategories(cats)
        setForm((prev) =>
          prev.categoryId || cats.length === 0 ? prev : { ...prev, categoryId: String(cats[0].id) },
        )
        setStatus('ready')
        setError(null)
      })
      .catch((err) => {
        if (!ignore) {
          setStatus('error')
          setError(err.message)
        }
      })

    return () => {
      ignore = true
    }
  }, [])

  useEffect(() => loadData(), [loadData])

  const filteredProducts = useMemo(() => {
    const term = search.trim().toLowerCase()
    return products.filter(
      (p) =>
        (!categoryFilter || p.categoryName === categoryFilter) &&
        (!onlyLowStock || p.stock <= 10) &&
        (!term ||
          p.name.toLowerCase().includes(term) ||
          p.sku.toLowerCase().includes(term)),
    )
  }, [products, search, categoryFilter, onlyLowStock])

  const totalPages = Math.max(1, Math.ceil(filteredProducts.length / pageSize))
  const safePage = Math.min(currentPage, totalPages)

  const paginatedProducts = useMemo(() => {
    const start = (safePage - 1) * pageSize
    return filteredProducts.slice(start, start + pageSize)
  }, [filteredProducts, safePage, pageSize])

  function startEdit(product) {
    setEditingId(product.id)
    setForm({
      categoryId: String(product.categoryId),
      name: product.name,
      sku: product.sku,
      description: product.description ?? '',
      imageUrl: product.imageUrl ?? '',
      featured: Boolean(product.featured),
      price: String(product.price),
      stock: String(product.stock),
    })
    setError(null)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  function resetForm() {
    setEditingId(null)
    setForm({
      ...EMPTY_FORM,
      categoryId: categories[0] ? String(categories[0].id) : '',
    })
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setSaving(true)
    setError(null)

    const payload = {
      categoryId: Number(form.categoryId),
      name: form.name,
      sku: form.sku,
      description: form.description || null,
      imageUrl: form.imageUrl || null,
      featured: Boolean(form.featured),
      price: Number(form.price),
      stock: Number(form.stock),
    }

    try {
      if (editingId) {
        const updated = await catalogApi.updateProduct(editingId, payload, token)
        setProducts((prev) => prev.map((p) => (p.id === editingId ? updated : p)))
      } else {
        const created = await catalogApi.createProduct(payload, token)
        setProducts((prev) => [created, ...prev])
      }
      resetForm()
    } catch (err) {
      if (err.status === 401) {
        logout()
        return
      }
      setError(err.message)
    } finally {
      setSaving(false)
    }
  }

  async function handleDelete(id) {
    setError(null)
    try {
      await catalogApi.deleteProduct(id, token)
      setProducts((prev) => prev.filter((p) => p.id !== id))
      if (editingId === id) resetForm()
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <div className="admin-section">
      <form className="admin-card-form" onSubmit={handleSubmit}>
        <h3>{editingId ? `Editar producto #${editingId}` : 'Nuevo producto'}</h3>

        <div className="form-grid">
          <div className="field">
            <label htmlFor="prod-cat">Categoría</label>
            <select
              id="prod-cat"
              value={form.categoryId}
              onChange={(e) => setForm({ ...form, categoryId: e.target.value })}
              required
            >
              {categories.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name}
                </option>
              ))}
            </select>
          </div>

          <div className="field">
            <label htmlFor="prod-name">Nombre</label>
            <input
              id="prod-name"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="prod-sku">SKU</label>
            <input
              id="prod-sku"
              value={form.sku}
              onChange={(e) => setForm({ ...form, sku: e.target.value })}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="prod-price">Precio</label>
            <input
              id="prod-price"
              type="number"
              step="0.01"
              min="0.01"
              value={form.price}
              onChange={(e) => setForm({ ...form, price: e.target.value })}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="prod-stock">Stock</label>
            <input
              id="prod-stock"
              type="number"
              min="0"
              value={form.stock}
              onChange={(e) => setForm({ ...form, stock: e.target.value })}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="prod-img">URL de imagen (opcional)</label>
            <input
              id="prod-img"
              type="url"
              value={form.imageUrl}
              onChange={(e) => setForm({ ...form, imageUrl: e.target.value })}
              placeholder="https://..."
            />
          </div>

          <div className="field" style={{ gridColumn: '1 / -1' }}>
            <label htmlFor="prod-desc">Descripción</label>
            <input
              id="prod-desc"
              value={form.description}
              onChange={(e) => setForm({ ...form, description: e.target.value })}
              placeholder="Características, origen, ingredientes…"
            />
          </div>
        </div>

        <label className="chip-toggle" style={{ width: 'fit-content' }}>
          <input
            type="checkbox"
            checked={form.featured}
            onChange={(e) => setForm({ ...form, featured: e.target.checked })}
          />
          <StarIcon size={13} />
          <span>Destacar producto en portada</span>
        </label>

        <div className="row-actions">
          <button
            type="submit"
            className="btn-primary-inline"
            disabled={saving || categories.length === 0}
          >
            {saving ? 'Guardando…' : editingId ? 'Guardar cambios' : 'Crear producto'}
          </button>
          {editingId && (
            <button type="button" onClick={resetForm}>
              Cancelar edición
            </button>
          )}
        </div>
      </form>

      <div className="filter-panel">
        <div className="toolbar" style={{ marginBottom: 0 }}>
          <input
            type="search"
            value={search}
            onChange={(e) => {
              setSearch(e.target.value)
              setCurrentPage(1)
            }}
            placeholder="Filtrar inventario por nombre o SKU…"
            aria-label="Filtrar inventario"
          />
          <select
            value={categoryFilter}
            onChange={(e) => {
              setCategoryFilter(e.target.value)
              setCurrentPage(1)
            }}
            aria-label="Filtrar inventario por categoría"
          >
            <option value="">Todas las categorías</option>
            {categories.map((c) => (
              <option key={c.id} value={c.name}>
                {c.name}
              </option>
            ))}
          </select>
          <label className="chip-toggle">
            <input
              type="checkbox"
              checked={onlyLowStock}
              onChange={(e) => {
                setOnlyLowStock(e.target.checked)
                setCurrentPage(1)
              }}
            />
            <span>Stock bajo (≤ 10)</span>
          </label>
        </div>
      </div>

      {error && <p className="status error">{error}</p>}
      {status === 'loading' && <p className="status">Cargando productos…</p>}

      {status === 'ready' && (
        <>
          <div className="table-wrap">
            <table className="admin-table">
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Nombre</th>
                  <th>SKU</th>
                  <th>Categoría</th>
                  <th>Rating</th>
                  <th>Precio</th>
                  <th>Stock</th>
                  <th>Acciones</th>
                </tr>
              </thead>
              <tbody>
                {paginatedProducts.map((product) => (
                  <tr key={product.id}>
                    <td>#{product.id}</td>
                    <td>
                      {product.name}{' '}
                      {product.featured && (
                        <span className="featured-pill icon-inline">
                          <StarIcon size={11} />
                        </span>
                      )}
                    </td>
                    <td>
                      <code>{product.sku}</code>
                    </td>
                    <td>{product.categoryName}</td>
                    <td>
                      {product.reviewCount > 0 ? (
                        <span className="rating-pill icon-inline">
                          <StarIcon size={12} />
                          <span>
                            {Number(product.averageRating).toFixed(1)} ({product.reviewCount})
                          </span>
                        </span>
                      ) : (
                        '—'
                      )}
                    </td>
                    <td>{money.format(product.price)}</td>
                    <td className={product.stock <= 5 ? 'warn-text' : ''}>{product.stock}</td>
                    <td>
                      <div className="row-actions">
                        <button type="button" onClick={() => startEdit(product)}>
                          Editar
                        </button>
                        {isAdmin(user) && (
                          <button
                            type="button"
                            className="btn-danger-outline"
                            onClick={() => handleDelete(product.id)}
                          >
                            Eliminar
                          </button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <Pagination
            currentPage={safePage}
            totalItems={filteredProducts.length}
            pageSize={pageSize}
            pageSizeOptions={[15, 30, 60]}
            onPageChange={setCurrentPage}
            onPageSizeChange={(size) => {
              setPageSize(size)
              setCurrentPage(1)
            }}
            itemLabel="productos"
          />
        </>
      )}
    </div>
  )
}
