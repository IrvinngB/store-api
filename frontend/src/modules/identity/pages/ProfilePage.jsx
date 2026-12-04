import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { DeliveryMap } from '../../../shared/components/DeliveryMap'
import { TruckIcon } from '../../../shared/components/Icons'
import { DEFAULT_COORDS } from '../../../shared/utils/mapZones'
import { identityApi } from '../api'
import { ROLE_PERMISSIONS, isDelivery, isStaff, roleLabel } from '../roles'
import { useAuth } from '../useAuth'

export function ProfilePage() {
  const { user, token, updateUser, logout } = useAuth()
  const [form, setForm] = useState({
    name: user?.name ?? '',
    phone: user?.phone ?? '',
    defaultAddress: user?.defaultAddress ?? '',
    defaultCity: user?.defaultCity ?? '',
    defaultLat: user?.defaultLat ?? DEFAULT_COORDS.lat,
    defaultLng: user?.defaultLng ?? DEFAULT_COORDS.lng,
  })
  const [savingProfile, setSavingProfile] = useState(false)
  const [profileNotice, setProfileNotice] = useState(null)
  const [profileError, setProfileError] = useState(null)

  const [passwords, setPasswords] = useState({ currentPassword: '', newPassword: '' })
  const [savingPassword, setSavingPassword] = useState(false)
  const [passwordNotice, setPasswordNotice] = useState(null)
  const [passwordError, setPasswordError] = useState(null)

  useEffect(() => {
    let ignore = false

    identityApi
      .getMe(token)
      .then((me) => {
        if (ignore) return
        updateUser(me)
        setForm({
          name: me.name ?? '',
          phone: me.phone ?? '',
          defaultAddress: me.defaultAddress ?? '',
          defaultCity: me.defaultCity ?? '',
          defaultLat: me.defaultLat ?? DEFAULT_COORDS.lat,
          defaultLng: me.defaultLng ?? DEFAULT_COORDS.lng,
        })
      })
      .catch((err) => {
        if (!ignore && err.status === 401) {
          logout()
        }
      })

    return () => {
      ignore = true
    }
  }, [token, updateUser, logout])

  const permissions = ROLE_PERMISSIONS[user?.role?.toLowerCase()] ?? []

  async function handleSaveProfile(e) {
    e.preventDefault()
    setSavingProfile(true)
    setProfileNotice(null)
    setProfileError(null)
    try {
      const updated = await identityApi.updateProfile(form, token)
      updateUser(updated)
      setProfileNotice('Perfil y ubicación predeterminada actualizados.')
    } catch (err) {
      setProfileError(err.message)
    } finally {
      setSavingProfile(false)
    }
  }

  async function handleChangePassword(e) {
    e.preventDefault()
    setSavingPassword(true)
    setPasswordNotice(null)
    setPasswordError(null)
    try {
      await identityApi.changePassword(passwords, token)
      setPasswords({ currentPassword: '', newPassword: '' })
      setPasswordNotice('Contraseña actualizada correctamente.')
    } catch (err) {
      setPasswordError(err.message)
    } finally {
      setSavingPassword(false)
    }
  }

  return (
    <section className="orders">
      <h2>Mi perfil</h2>

      <article className="order">
        <header className="order-header">
          <div>
            <strong>{user.name}</strong>
            <div className="muted">{user.email}</div>
          </div>
          <span className={`role-badge role-${user.role}`}>{roleLabel(user.role)}</span>
        </header>

        <div style={{ marginTop: 14 }}>
          <strong className="muted">Permisos de tu rol</strong>
          <ul className="permissions-list">
            {permissions.map((item) => (
              <li key={item}>{item}</li>
            ))}
          </ul>
        </div>

        <div className="detail-actions" style={{ marginTop: 16 }}>
          <Link to="/orders" className="button-link">
            Ver mis pedidos
          </Link>
          <Link to="/wishlist" className="button-link">
            Mis favoritos
          </Link>
          {isDelivery(user) && (
            <Link to="/reparto" className="button-link primary-link icon-inline">
              <TruckIcon size={16} /> <span>Ir a Central de Reparto</span>
            </Link>
          )}
          {isStaff(user) && (
            <Link to="/admin" className="button-link primary-link">
              Ir al panel de gestión
            </Link>
          )}
        </div>
      </article>

      <form className="admin-card-form" onSubmit={handleSaveProfile}>
        <h3>Datos personales y ubicación de entrega predeterminada</h3>
        <div className="form-grid">
          <div className="field">
            <label htmlFor="prof-name">Nombre completo</label>
            <input
              id="prof-name"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              required
            />
          </div>
          <div className="field">
            <label htmlFor="prof-phone">Teléfono</label>
            <input
              id="prof-phone"
              value={form.phone}
              onChange={(e) => setForm({ ...form, phone: e.target.value })}
              placeholder="+507 6000-0000"
            />
          </div>
          <div className="field">
            <label htmlFor="prof-addr">Dirección</label>
            <input
              id="prof-addr"
              value={form.defaultAddress}
              onChange={(e) => setForm({ ...form, defaultAddress: e.target.value })}
              placeholder="Calle, número, edificio"
            />
          </div>
          <div className="field">
            <label htmlFor="prof-city">Ciudad</label>
            <input
              id="prof-city"
              value={form.defaultCity}
              onChange={(e) => setForm({ ...form, defaultCity: e.target.value })}
              placeholder="Ciudad"
            />
          </div>
        </div>

        <DeliveryMap
          lat={form.defaultLat}
          lng={form.defaultLng}
          onChange={({ lat, lng }) => setForm((prev) => ({ ...prev, defaultLat: lat, defaultLng: lng }))}
          onSelectZone={(zone) =>
            setForm((prev) => ({
              ...prev,
              defaultCity: zone.city,
              defaultAddress: prev.defaultAddress || `${zone.name}, calle principal`,
            }))
          }
          height={230}
        />

        {profileError && <p className="status error">{profileError}</p>}
        {profileNotice && <p className="notice success">{profileNotice}</p>}
        <div>
          <button type="submit" className="btn-primary-inline" disabled={savingProfile}>
            {savingProfile ? 'Guardando…' : 'Guardar datos y pin de mapa'}
          </button>
        </div>
      </form>

      <form className="admin-card-form" onSubmit={handleChangePassword}>
        <h3>Cambiar contraseña</h3>
        <div className="form-grid">
          <div className="field">
            <label htmlFor="curr-pass">Contraseña actual</label>
            <input
              id="curr-pass"
              type="password"
              value={passwords.currentPassword}
              onChange={(e) => setPasswords({ ...passwords, currentPassword: e.target.value })}
              required
            />
          </div>
          <div className="field">
            <label htmlFor="new-pass">Nueva contraseña (mín. 8 caracteres)</label>
            <input
              id="new-pass"
              type="password"
              minLength={8}
              value={passwords.newPassword}
              onChange={(e) => setPasswords({ ...passwords, newPassword: e.target.value })}
              required
            />
          </div>
        </div>
        {passwordError && <p className="status error">{passwordError}</p>}
        {passwordNotice && <p className="notice success">{passwordNotice}</p>}
        <div>
          <button type="submit" className="btn-primary-inline" disabled={savingPassword}>
            {savingPassword ? 'Actualizando…' : 'Actualizar contraseña'}
          </button>
        </div>
      </form>
    </section>
  )
}
