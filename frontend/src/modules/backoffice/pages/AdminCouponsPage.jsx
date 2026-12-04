import { useEffect, useState } from 'react'
import { money } from '../../../shared/utils/format'
import { isAdmin } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'
import { backofficeApi } from '../api'

const EMPTY_FORM = {
  code: '',
  description: '',
  discountType: 'percent',
  discountValue: '10',
  minOrderAmount: '0',
  isActive: true,
}

export function AdminCouponsPage() {
  const { user, token, logout } = useAuth()
  const [coupons, setCoupons] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState(null)
  const [editingId, setEditingId] = useState(null)
  const [form, setForm] = useState(EMPTY_FORM)
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    let ignore = false

    backofficeApi
      .getCoupons(token)
      .then((data) => {
        if (!ignore) {
          setCoupons(data)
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

  function startEdit(coupon) {
    setEditingId(coupon.id)
    setForm({
      code: coupon.code,
      description: coupon.description ?? '',
      discountType: coupon.discountType,
      discountValue: String(coupon.discountValue),
      minOrderAmount: String(coupon.minOrderAmount),
      isActive: Boolean(coupon.isActive),
    })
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
      code: form.code.toUpperCase(),
      description: form.description || null,
      discountType: form.discountType,
      discountValue: Number(form.discountValue),
      minOrderAmount: Number(form.minOrderAmount),
      isActive: Boolean(form.isActive),
    }

    try {
      if (editingId) {
        const updated = await backofficeApi.updateCoupon(editingId, payload, token)
        setCoupons((prev) => prev.map((c) => (c.id === editingId ? updated : c)))
      } else {
        const created = await backofficeApi.createCoupon(payload, token)
        setCoupons((prev) => [created, ...prev])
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
      await backofficeApi.deleteCoupon(id, token)
      setCoupons((prev) => prev.filter((c) => c.id !== id))
      if (editingId === id) resetForm()
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <div className="admin-section">
      <form className="admin-card-form" onSubmit={handleSubmit}>
        <h3>{editingId ? `Editar cupón ${form.code}` : 'Nuevo cupón de descuento'}</h3>

        <div className="form-grid">
          <div className="field">
            <label htmlFor="coup-code">Código</label>
            <input
              id="coup-code"
              value={form.code}
              onChange={(e) => setForm({ ...form, code: e.target.value.toUpperCase() })}
              placeholder="Ej. PROMO20"
              disabled={Boolean(editingId)}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="coup-type">Tipo de descuento</label>
            <select
              id="coup-type"
              value={form.discountType}
              onChange={(e) => setForm({ ...form, discountType: e.target.value })}
            >
              <option value="percent">Porcentaje (%)</option>
              <option value="fixed">Monto fijo ($)</option>
            </select>
          </div>

          <div className="field">
            <label htmlFor="coup-val">Valor</label>
            <input
              id="coup-val"
              type="number"
              step="0.01"
              min="0.01"
              value={form.discountValue}
              onChange={(e) => setForm({ ...form, discountValue: e.target.value })}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="coup-min">Compra mínima ($)</label>
            <input
              id="coup-min"
              type="number"
              step="0.01"
              min="0"
              value={form.minOrderAmount}
              onChange={(e) => setForm({ ...form, minOrderAmount: e.target.value })}
              required
            />
          </div>

          <div className="field" style={{ gridColumn: '1 / -1' }}>
            <label htmlFor="coup-desc">Descripción</label>
            <input
              id="coup-desc"
              value={form.description}
              onChange={(e) => setForm({ ...form, description: e.target.value })}
              placeholder="Ej. 20% de descuento en toda la tienda"
            />
          </div>
        </div>

        <label className="chip-toggle" style={{ width: 'fit-content' }}>
          <input
            type="checkbox"
            checked={form.isActive}
            onChange={(e) => setForm({ ...form, isActive: e.target.checked })}
          />
          <span>Cupón activo</span>
        </label>

        <div className="row-actions">
          <button type="submit" className="btn-primary-inline" disabled={saving}>
            {saving ? 'Guardando…' : editingId ? 'Guardar cambios' : 'Crear cupón'}
          </button>
          {editingId && (
            <button type="button" onClick={resetForm}>
              Cancelar edición
            </button>
          )}
        </div>
      </form>

      {error && <p className="status error">{error}</p>}
      {status === 'loading' && <p className="status">Cargando cupones…</p>}

      {status === 'ready' && (
        <div className="table-wrap">
          <table className="admin-table">
            <thead>
              <tr>
                <th>Código</th>
                <th>Descuento</th>
                <th>Mínimo</th>
                <th>Estado</th>
                <th>Descripción</th>
                <th>Acciones</th>
              </tr>
            </thead>
            <tbody>
              {coupons.map((c) => (
                <tr key={c.id}>
                  <td>
                    <code>{c.code}</code>
                  </td>
                  <td>
                    {c.discountType === 'percent'
                      ? `${c.discountValue}%`
                      : money.format(c.discountValue)}
                  </td>
                  <td>{money.format(c.minOrderAmount)}</td>
                  <td>
                    <span className={`badge ${c.isActive ? 'paid' : 'cancelled'}`}>
                      {c.isActive ? 'Activo' : 'Inactivo'}
                    </span>
                  </td>
                  <td className="muted">{c.description || '—'}</td>
                  <td>
                    <div className="row-actions">
                      <button type="button" onClick={() => startEdit(c)}>
                        Editar
                      </button>
                      {isAdmin(user) && (
                        <button
                          type="button"
                          className="btn-danger-outline"
                          onClick={() => handleDelete(c.id)}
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
