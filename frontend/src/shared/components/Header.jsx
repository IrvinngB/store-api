import { useEffect, useState } from 'react'
import { Link, NavLink, useNavigate } from 'react-router-dom'
import { getStoredCartCount } from '../../modules/cart/hooks/useCart'
import { isDelivery, isStaff, roleLabel } from '../../modules/identity/roles'
import { useAuth } from '../../modules/identity/useAuth'
import { BrandLogo } from './BrandLogo'
import { ShoppingBagIcon } from './Icons'

export function Header() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const [cartCount, setCartCount] = useState(getStoredCartCount)

  useEffect(() => {
    function syncCount() {
      setCartCount(getStoredCartCount())
    }

    window.addEventListener('store-cart-updated', syncCount)
    window.addEventListener('storage', syncCount)
    return () => {
      window.removeEventListener('store-cart-updated', syncCount)
      window.removeEventListener('storage', syncCount)
    }
  }, [])

  function handleLogout() {
    logout()
    navigate('/')
  }

  return (
    <header className="topbar">
      <div className="topbar-inner">
        <Link to="/" className="brand" aria-label="VerdeRaíz · Inicio">
          <BrandLogo />
        </Link>

        <nav className="nav">
          <NavLink to="/" end>
            Inicio
          </NavLink>
          <NavLink to="/tienda">Tienda</NavLink>
          {user && <NavLink to="/wishlist">Favoritos</NavLink>}
          {user && <NavLink to="/orders">Mis pedidos</NavLink>}
          {user && <NavLink to="/profile">Mi perfil</NavLink>}
          {isDelivery(user) && <NavLink to="/reparto">Reparto</NavLink>}
          {isStaff(user) && <NavLink to="/admin">Panel</NavLink>}
        </nav>

        <div className="session">
          <Link
            to={cartCount > 0 && user ? '/checkout' : '/tienda'}
            className="header-cart-pill icon-inline"
            aria-label={`Carrito con ${cartCount} productos`}
          >
            <ShoppingBagIcon size={15} />
            <span>Carrito</span>
            {cartCount > 0 && <span className="header-cart-badge">{cartCount}</span>}
          </Link>

          {user ? (
            <>
              <span className="muted">{user.name}</span>
              <span className={`role-badge role-${user.role}`}>{roleLabel(user.role)}</span>
              <button type="button" onClick={handleLogout}>
                Salir
              </button>
            </>
          ) : (
            <>
              <NavLink to="/login">Iniciar sesión</NavLink>
              <NavLink to="/register" className="pill">
                Crear cuenta
              </NavLink>
            </>
          )}
        </div>
      </div>
    </header>
  )
}
