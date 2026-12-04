import { useEffect } from 'react'

const DURATION_MS = 4000

export function Toast({ notice, onDismiss }) {
  useEffect(() => {
    if (!notice) return undefined

    const timer = setTimeout(onDismiss, DURATION_MS)
    return () => clearTimeout(timer)
  }, [notice, onDismiss])

  if (!notice) return null

  return (
    <div className={`toast ${notice.type}`} role="status" aria-live="polite">
      <span>{notice.text}</span>
      <button type="button" onClick={onDismiss} aria-label="Cerrar aviso">
        ×
      </button>
    </div>
  )
}
