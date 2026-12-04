import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { money } from '../../../shared/utils/format'
import { canManageCatalog, isAdmin } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'
import { backofficeApi } from '../api'

const STATUS_ROWS = [
  { key: 'pending', label: 'Pendientes', colorClass: 'bar-pending' },
  { key: 'paid', label: 'Pagados · Preparando', colorClass: 'bar-paid' },
  { key: 'shipped', label: 'En reparto', colorClass: 'bar-shipped' },
  { key: 'delivered', label: 'Entregados', colorClass: 'bar-delivered' },
  { key: 'cancelled', label: 'Cancelados', colorClass: 'bar-cancelled' },
]

export function AdminDashboardPage() {
  const { user, token, logout } = useAuth()
  const [state, setState] = useState({ status: 'loading', summary: null, error: null })

  useEffect(() => {
    let ignore = false

    backofficeApi
      .getAdminSummary(token)
      .then((summary) => {
        if (!ignore) setState({ status: 'ready', summary, error: null })
      })
      .catch((err) => {
        if (ignore) return
        if (err.status === 401) {
          logout()
          return
        }
        setState({ status: 'error', summary: null, error: err.message })
      })

    return () => {
      ignore = true
    }
  }, [token, logout])

  if (state.status === 'loading') {
    return <p className="status">Cargando métricas…</p>
  }

  if (state.status === 'error') {
    return <p className="status error">{state.error}</p>
  }

  const s = state.summary
  const breakdown = s.ordersByStatus ?? {}
  const maxStatusCount = Math.max(
    1,
    breakdown.pending ?? 0,
    breakdown.paid ?? 0,
    breakdown.shipped ?? 0,
    breakdown.delivered ?? 0,
    breakdown.cancelled ?? 0,
  )

  return (
    <div className="admin-section">
      <div className="kpi-grid">
        <article className="kpi-card">
          <span className="muted">Ingresos (sin cancelados)</span>
          <strong>{money.format(s.totalRevenue)}</strong>
        </article>
        <article className="kpi-card">
          <span className="muted">Pedidos totales</span>
          <strong>{s.totalOrders}</strong>
          <small className="muted">{s.pendingOrders} pendientes</small>
        </article>
        <article className="kpi-card">
          <span className="muted">Productos</span>
          <strong>{s.totalProducts}</strong>
          <small className={s.lowStockProducts > 0 ? 'warn-text' : 'muted'}>
            {s.lowStockProducts} con stock ≤ 10
          </small>
        </article>
        <article className="kpi-card">
          <span className="muted">Categorías</span>
          <strong>{s.totalCategories}</strong>
        </article>
        <article className="kpi-card">
          <span className="muted">Cupones activos</span>
          <strong>{s.activeCoupons}</strong>
        </article>
        <article className="kpi-card">
          <span className="muted">Reseñas publicadas</span>
          <strong>{s.totalReviews}</strong>
        </article>
        {s.totalUsers !== null && (
          <article className="kpi-card">
            <span className="muted">Usuarios registrados</span>
            <strong>{s.totalUsers}</strong>
          </article>
        )}
      </div>

      {/* Visual Analytics Panels */}
      <div className="analytics-grid">
        <article className="admin-card-form">
          <h3>Distribución de pedidos por estado</h3>
          <div className="bar-chart">
            {STATUS_ROWS.map((row) => {
              const count = breakdown[row.key] ?? 0
              const pct = Math.round((count / maxStatusCount) * 100)
              return (
                <div key={row.key} className="bar-chart-row">
                  <div className="bar-chart-label">
                    <span>{row.label}</span>
                    <strong>{count}</strong>
                  </div>
                  <div className="bar-track">
                    <div
                      className={`bar-fill ${row.colorClass}`}
                      style={{ width: `${Math.max(count > 0 ? 8 : 0, pct)}%` }}
                    />
                  </div>
                </div>
              )
            })}
          </div>
        </article>

        <article className="admin-card-form">
          <h3>Top 5 productos más vendidos</h3>
          {(!s.topProducts || s.topProducts.length === 0) ? (
            <p className="muted">Aún no hay ventas registradas.</p>
          ) : (
            <ul className="analytics-list">
              {s.topProducts.map((tp, idx) => (
                <li key={tp.productId}>
                  <div>
                    <span className="rank-badge">#{idx + 1}</span>{' '}
                    <strong>{tp.productName}</strong>
                    <small className="muted"> · {tp.unitsSold} u. vendidas</small>
                  </div>
                  <strong>{money.format(tp.revenue)}</strong>
                </li>
              ))}
            </ul>
          )}
        </article>

        <article className="admin-card-form">
          <div className="order-header" style={{ marginBottom: 0 }}>
            <h3>Prioridad de reposición de stock</h3>
            {canManageCatalog(user) && (
              <Link to="/admin/products" className="back-link">
                Gestionar →
              </Link>
            )}
          </div>
          {(!s.lowStockItems || s.lowStockItems.length === 0) ? (
            <p className="muted">Todo el inventario tiene stock saludable.</p>
          ) : (
            <ul className="analytics-list">
              {s.lowStockItems.map((item) => (
                <li key={item.id}>
                  <div>
                    <strong>{item.name}</strong>
                    <small className="muted">
                      {' '}
                      · <code>{item.sku}</code> ({item.categoryName})
                    </small>
                  </div>
                  <span className={item.stock <= 10 ? 'warn-text' : 'muted'}>
                    {item.stock} u.
                  </span>
                </li>
              ))}
            </ul>
          )}
        </article>
      </div>

      <div className="admin-shortcuts">
        <Link to="/admin/orders" className="button-link">
          Gestionar pedidos
        </Link>
        <Link to="/reparto" className="button-link">
          Central de reparto
        </Link>
        {canManageCatalog(user) && (
          <Link to="/admin/products" className="button-link">
            Gestionar productos
          </Link>
        )}
        {canManageCatalog(user) && (
          <Link to="/admin/categories" className="button-link">
            Gestionar categorías
          </Link>
        )}
        {canManageCatalog(user) && (
          <Link to="/admin/coupons" className="button-link">
            Gestionar cupones
          </Link>
        )}
        {isAdmin(user) && (
          <Link to="/admin/users" className="button-link primary-link">
            Administrar usuarios y roles
          </Link>
        )}
      </div>
    </div>
  )
}
