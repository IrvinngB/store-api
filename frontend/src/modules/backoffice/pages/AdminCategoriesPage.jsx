import { useEffect, useState } from 'react'
import { catalogApi } from '../../catalog/api'
import { isAdmin } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'

const EMPTY_FORM = { name: '', description: '' }

export function AdminCategoriesPage() {
  const { user, token, logout } = useAuth()
  const [categories, setCategories] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState(null)
  const [editingId, setEditingId] = useState(null)
  const [form, setForm] = useState(EMPTY_FORM)
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    let ignore = false

    catalogApi
      .getCategories()
      .then((data) => {
        if (!ignore) {
          setCategories(data)
          setStatus('ready')
        }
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

  function startEdit(category) {
    setEditingId(category.id)
    setForm({ name: category.name, description: category.description ?? '' })
    setError(null)
  }

  function resetForm() {
    setEditingId(null)
    setForm(EMPTY_FORM)
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setSaving(true)
    setError(null)

    const payload = {
      name: form.name,
      description: form.description || null,
    }

    try {
      if (editingId) {
        const updated = await catalogApi.updateCategory(editingId, payload, token)
        setCategories((prev) => prev.map((c) => (c.id === editingId ? updated : c)))
      } else {
        const created = await catalogApi.createCategory(payload, token)
        setCategories((prev) => [...prev, created])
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
      await catalogApi.deleteCategory(id, token)
      setCategories((prev) => prev.filter((c) => c.id !== id))
      if (editingId === id) resetForm()
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <div className="admin-section">
      <form className="admin-card-form" onSubmit={handleSubmit}>
        <h3>{editingId ? `Editar categoría #${editingId}` : 'Nueva categoría'}</h3>

        <div className="form-grid">
          <div className="field">
            <label htmlFor="cat-name">Nombre</label>
            <input
              id="cat-name"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="cat-desc">Descripción</label>
            <input
              id="cat-desc"
              value={form.description}
              onChange={(e) => setForm({ ...form, description: e.target.value })}
            />
          </div>
        </div>

        <div className="row-actions">
          <button type="submit" className="btn-primary-inline" disabled={saving}>
            {saving ? 'Guardando…' : editingId ? 'Guardar cambios' : 'Crear categoría'}
          </button>
          {editingId && (
            <button type="button" onClick={resetForm}>
              Cancelar edición
            </button>
          )}
        </div>
      </form>

      {error && <p className="status error">{error}</p>}
      {status === 'loading' && <p className="status">Cargando categorías…</p>}

      {status === 'ready' && (
        <div className="table-wrap">
          <table className="admin-table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Nombre</th>
                <th>Descripción</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>
              {categories.map((cat) => (
                <tr key={cat.id}>
                  <td>#{cat.id}</td>
                  <td>{cat.name}</td>
                  <td className="muted">{cat.description || '—'}</td>
                  <td>
                    <div className="row-actions">
                      <button type="button" onClick={() => startEdit(cat)}>
                        Editar
                      </button>
                      {isAdmin(user) && (
                        <button
                          type="button"
                          className="btn-danger-outline"
                          onClick={() => handleDelete(cat.id)}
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
      )}
    </div>
  )
}
