import { useCallback, useEffect, useState } from 'react'
import { RefreshIcon } from '../../../shared/components/Icons'
import { formatDate } from '../../../shared/utils/format'
import { isAdmin, roleLabel } from '../../identity/roles'
import { useAuth } from '../../identity/useAuth'
import { backofficeApi } from '../api'

export function AdminLogsPage() {
  const { user, token, logout } = useAuth()
  const [logs, setLogs] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState(null)
  const [minStatus, setMinStatus] = useState('')
  const [search, setSearch] = useState('')

  const loadLogs = useCallback(() => {
    let ignore = false

    backofficeApi
      .getLogs({ minStatus, search }, token)
      .then((data) => {
        if (!ignore) {
          setLogs(data)
          setStatus('ready')
          setError(null)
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
  }, [minStatus, search, token, logout])

  useEffect(() => loadLogs(), [loadLogs])

  async function handleClear() {
    try {
      await backofficeApi.clearLogs(token)
      setLogs([])
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <div className="admin-section">
      <div className="filter-panel">
        <div className="toolbar" style={{ marginBottom: 0 }}>
          <input
            type="search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Filtrar por endpoint (/api/orders), método, usuario o rol…"
            aria-label="Filtrar logs"
          />
          <select
            value={minStatus}
            onChange={(e) => setMinStatus(e.target.value)}
            aria-label="Filtrar por código HTTP"
          >
            <option value="">Todos los códigos HTTP</option>
            <option value="400">Solo errores (4xx y 5xx)</option>
            <option value="500">Solo errores críticos (5xx)</option>
          </select>
          <button type="button" className="icon-inline" onClick={loadLogs}>
            <RefreshIcon size={14} /> <span>Actualizar</span>
          </button>
          {isAdmin(user) && logs.length > 0 && (
            <button type="button" className="btn-danger-outline" onClick={handleClear}>
              Limpiar
            </button>
          )}
        </div>
      </div>

      {error && <p className="status error">{error}</p>}
      {status === 'loading' && <p className="status">Cargando registros de actividad…</p>}
      {status === 'ready' && logs.length === 0 && (
        <p className="status">No hay registros que coincidan con el filtro.</p>
      )}

      {logs.length > 0 && (
        <div className="table-wrap">
          <table className="admin-table">
            <thead>
              <tr>
                <th>Hora</th>
                <th>Método</th>
                <th>Endpoint</th>
                <th>Estado</th>
                <th>Tiempo</th>
                <th>Usuario / Rol</th>
                <th>Detalle</th>
              </tr>
            </thead>
            <tbody>
              {logs.map((entry) => {
                const isErr = entry.statusCode >= 400
                return (
                  <tr key={entry.id}>
                    <td className="muted">{formatDate(entry.timestampUtc)}</td>
                    <td>
                      <code>{entry.method}</code>
                    </td>
                    <td>
                      <code>{entry.path}</code>
                    </td>
                    <td>
                      <span className={`badge ${isErr ? 'cancelled' : 'paid'}`}>
                        {entry.statusCode}
                      </span>
                    </td>
                    <td className="muted">{entry.elapsedMs} ms</td>
                    <td>
                      {entry.userEmail ? (
                        <>
                          <span>{entry.userEmail}</span>{' '}
                          {entry.userRole && (
                            <span className={`role-badge role-${entry.userRole}`}>
                              {roleLabel(entry.userRole)}
                            </span>
                          )}
                        </>
                      ) : (
                        <span className="muted">Anónimo</span>
                      )}
                    </td>
                    <td className={isErr ? 'warn-text' : 'muted'}>{entry.note || '—'}</td>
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
