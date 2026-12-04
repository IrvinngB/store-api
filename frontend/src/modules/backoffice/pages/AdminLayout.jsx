import { NavLink, Outlet } from 'react-router-dom'
import { canManageCatalog, isAdmin, roleLabel } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'

export function AdminLayout() {
  const { user } = useAuth()

  return (
    <div className="admin-shell">
      <header className="admin-header">
        <div>
          <h2>Panel de gestión</h2>
          <p className="muted">
            Sesión como <strong>{user.name}</strong> ·{' '}
            <span className={`role-badge role-${user.role}`}>{roleLabel(user.role)}</span>
          </p>
        </div>

        <nav className="admin-tabs" aria-label="Secciones de gestión">
          <NavLink to="/admin" end>
            Resumen
          </NavLink>
          <NavLink to="/admin/orders">Pedidos</NavLink>
          {canManageCatalog(user) && <NavLink to="/admin/products">Productos</NavLink>}
          {canManageCatalog(user) && <NavLink to="/admin/categories">Categorías</NavLink>}
          {canManageCatalog(user) && <NavLink to="/admin/coupons">Cupones</NavLink>}
          {isAdmin(user) && <NavLink to="/admin/users">Usuarios y roles</NavLink>}
          <NavLink to="/admin/logs">Logs API</NavLink>
        </nav>
      </header>

      <Outlet />
    </div>
  )
}
