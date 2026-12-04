import { useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { TruckIcon } from '../../../shared/components/Icons'
import { identityApi } from '../api'
import { ROLES } from '../roles'
import { useAuth } from '../useAuth'

const DEMO_ACCOUNTS = [
  { label: 'Admin', email: 'admin@store.local', pass: 'Admin123!' },
  { label: 'Gestor', email: 'mateo.manager@tienda.local', pass: 'Store123!' },
  { label: 'Soporte', email: 'santiago.soporte@tienda.local', pass: 'Store123!' },
  { label: 'Repartidor', email: 'carlos.repartidor@tienda.local', pass: 'Store123!', isDriver: true },
  { label: 'Cliente', email: 'cliente@tienda.local', pass: 'Store123!' },
]

export function LoginPage() {
  const auth = useAuth()
  const navigate = useNavigate()
  const location = useLocation()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)

    try {
      const session = await identityApi.login({ email: email.trim(), password })
      auth.login(session)
      const defaultTarget =
        session.user?.role === ROLES.DRIVER ? '/reparto' : '/tienda'
      navigate(location.state?.from ?? defaultTarget, { replace: true })
    } catch (err) {
      setError(err.message)
      setSubmitting(false)
    }
  }

  function fillDemo(account) {
    setEmail(account.email)
    setPassword(account.pass)
    setError(null)
  }

  return (
    <section className="auth-card">
      <h2>Iniciar sesión</h2>

      <div className="demo-accounts">
        <span className="muted">Acceso rápido por rol (Seed):</span>
        <div className="demo-pills">
          {DEMO_ACCOUNTS.map((acc) => (
            <button
              key={acc.label}
              type="button"
              className="chip-toggle"
              onClick={() => fillDemo(acc)}
            >
              {acc.isDriver && <TruckIcon size={14} />}
              <span>{acc.label}</span>
            </button>
          ))}
        </div>
      </div>

      <form className="form" onSubmit={handleSubmit}>
        <label className="field">
          <span>Email</span>
          <input
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            autoComplete="email"
            required
          />
        </label>

        <label className="field">
          <span>Contraseña</span>
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete="current-password"
            required
          />
        </label>

        {error && (
          <p className="message error" role="alert">
            {error}
          </p>
        )}

        <button type="submit" className="primary" disabled={submitting}>
          {submitting && <span className="spinner" aria-hidden="true" />}
          {submitting ? 'Entrando…' : 'Entrar'}
        </button>
      </form>

      <p className="muted">
        ¿No tenés cuenta? <Link to="/register">Crear cuenta</Link>
      </p>
    </section>
  )
}
