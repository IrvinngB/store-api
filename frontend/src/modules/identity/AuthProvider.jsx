import { useCallback, useMemo, useState } from 'react'
import { AuthContext } from './context'

const STORAGE_KEY = 'store-session'

function isExpired(session) {
  return new Date(session.expiresAtUtc).getTime() <= Date.now()
}

function readSession() {
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    const session = raw ? JSON.parse(raw) : null
    return session && !isExpired(session) ? session : null
  } catch {
    return null
  }
}

function writeSession(session) {
  try {
    if (session) {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(session))
    } else {
      localStorage.removeItem(STORAGE_KEY)
    }
  } catch {
    // Storage unavailable: keep going with in-memory state only.
  }
}

export function AuthProvider({ children }) {
  const [session, setSession] = useState(readSession)

  const login = useCallback((auth) => {
    const next = { token: auth.token, expiresAtUtc: auth.expiresAtUtc, user: auth.user }
    writeSession(next)
    setSession(next)
  }, [])

  const updateUser = useCallback((user) => {
    setSession((prev) => {
      if (!prev) return prev
      const next = { ...prev, user }
      writeSession(next)
      return next
    })
  }, [])

  const logout = useCallback(() => {
    writeSession(null)
    setSession(null)
  }, [])

  const value = useMemo(
    () => ({
      user: session?.user ?? null,
      token: session?.token ?? null,
      login,
      updateUser,
      logout,
    }),
    [session, login, updateUser, logout],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
