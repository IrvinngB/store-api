import { Link, Navigate, useLocation } from 'react-router-dom'
import { hasRole } from './roles'
import { useAuth } from './useAuth'

export function RequireAuth({ children, roles }) {
  const { user } = useAuth()
  const location = useLocation()

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />
  }

  if (roles && !hasRole(user, roles)) {
    return (
      <section className="auth-card">
        <h2>Acceso restringido</h2>
        <p className="muted">No tenés permisos suficientes para ver esta sección.</p>
        <p style={{ marginTop: 16 }}>
          <Link to="/tienda" className="button-link">
            Volver a la tienda
          </Link>
        </p>
      </section>
    )
  }

  return children
}
