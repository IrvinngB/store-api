import { useEffect, useState } from 'react'
import { identityApi } from '../../identity/api'
import { ROLE_LABELS, ROLES, roleLabel } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'

const ROLE_OPTIONS = [ROLES.CUSTOMER, ROLES.DRIVER, ROLES.SUPPORT, ROLES.MANAGER, ROLES.ADMIN]
const EMPTY_USER_FORM = { name: '', email: '', password: '', role: ROLES.DRIVER }

export function AdminUsersPage() {
  const { user: currentUser, token, logout } = useAuth()
  const [users, setUsers] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState(null)
  const [notice, setNotice] = useState(null)
  const [busyId, setBusyId] = useState(null)
  const [form, setForm] = useState(EMPTY_USER_FORM)
  const [creating, setCreating] = useState(false)

  useEffect(() => {
    let ignore = false

    identityApi
      .getUsers(token)
      .then((data) => {
        if (!ignore) {
          setUsers(data)
          setStatus('ready')
        }
      })
      .catch((err) => {
        if (ignore) return
        if (err.status === 401) {
          logout()
          return
        }
        setStatus('error')
        setError(err.message)
      })

    return () => {
      ignore = true
    }
  }, [token, logout])

  async function handleRoleChange(userId, nextRole) {
    setBusyId(userId)
    setError(null)
    setNotice(null)

    try {
      const updated = await identityApi.updateUserRole(userId, nextRole, token)
      setUsers((prev) => prev.map((u) => (u.id === userId ? updated : u)))
      setNotice(`Rol actualizado para ${updated.name} (${roleLabel(updated.role)}).`)
    } catch (err) {
      setError(err.message)
    } finally {
      setBusyId(null)
    }
  }

  async function handleCreateUser(e) {
    e.preventDefault()
    setCreating(true)
    setError(null)
    setNotice(null)

    try {
      const created = await identityApi.createUser(form, token)
      setUsers((prev) => [...prev, created])
      setForm(EMPTY_USER_FORM)
      setNotice(`Usuario ${created.name} creado con rol ${roleLabel(created.role)}.`)
    } catch (err) {
      if (err.status === 401) {
        logout()
        return
      }
      setError(err.message)
    } finally {
      setCreating(false)
    }
  }

  return (
    <div className="admin-section">
      <form className="admin-card-form" onSubmit={handleCreateUser}>
        <h3>Crear usuario / miembro del equipo</h3>

        <div className="form-grid">
          <div className="field">
            <label htmlFor="user-name">Nombre</label>
            <input
              id="user-name"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="user-email">Correo</label>
            <input
              id="user-email"
              type="email"
              value={form.email}
              onChange={(e) => setForm({ ...form, email: e.target.value })}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="user-password">Contraseña (mín. 8)</label>
            <input
              id="user-password"
              type="password"
              minLength={8}
              value={form.password}
              onChange={(e) => setForm({ ...form, password: e.target.value })}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="user-role">Rol</label>
            <select
              id="user-role"
              value={form.role}
              onChange={(e) => setForm({ ...form, role: e.target.value })}
            >
              {ROLE_OPTIONS.map((r) => (
                <option key={r} value={r}>
                  {ROLE_LABELS[r]}
                </option>
              ))}
            </select>
          </div>
        </div>

        <button type="submit" className="btn-primary-inline" disabled={creating}>
          {creating ? 'Creando…' : 'Crear usuario'}
        </button>
      </form>

      {error && <p className="status error">{error}</p>}
      {notice && <p className="notice success">{notice}</p>}
      {status === 'loading' && <p className="status">Cargando usuarios…</p>}

      {status === 'ready' && (
        <div className="table-wrap">
          <table className="admin-table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Nombre</th>
                <th>Correo</th>
                <th>Rol actual</th>
                <th>Cambiar rol</th>
              </tr>
            </thead>
            <tbody>
              {users.map((u) => {
                const isSelf = u.id === currentUser.id
                return (
                  <tr key={u.id}>
                    <td>#{u.id}</td>
                    <td>
                      {u.name} {isSelf && <small className="muted">(vos)</small>}
                    </td>
                    <td>{u.email}</td>
                    <td>
                      <span className={`role-badge role-${u.role}`}>{roleLabel(u.role)}</span>
                    </td>
                    <td>
                      <select
                        aria-label={`Rol de ${u.name}`}
                        value={u.role}
                        disabled={busyId === u.id || isSelf}
                        onChange={(e) => handleRoleChange(u.id, e.target.value)}
                      >
                        {ROLE_OPTIONS.map((r) => (
                          <option key={r} value={r}>
                            {ROLE_LABELS[r]}
                          </option>
                        ))}
                      </select>
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
