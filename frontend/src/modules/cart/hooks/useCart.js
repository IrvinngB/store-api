import { useCallback, useEffect, useMemo, useReducer } from 'react'
import { notifyToast } from '../../../shared/utils/toastBus'

const STORAGE_KEY = 'store-cart'
const CART_EVENT = 'store-cart-updated'

function cartReducer(state, action) {
  switch (action.type) {
    case 'set': {
      const { [action.id]: _previous, ...rest } = state
      return action.quantity > 0 ? { ...rest, [action.id]: action.quantity } : rest
    }
    case 'replace':
      return action.payload ?? {}
    case 'clear':
      return {}
    default:
      throw new Error(`Unknown cart action: ${action.type}`)
  }
}

export function readCartQuantities() {
  try {
    const parsed = JSON.parse(localStorage.getItem(STORAGE_KEY) ?? '{}')
    return parsed && typeof parsed === 'object' ? parsed : {}
  } catch {
    return {}
  }
}

export function getStoredCartCount() {
  const quantities = readCartQuantities()
  return Object.values(quantities).reduce((sum, qty) => sum + Number(qty || 0), 0)
}

function writeCart(quantities) {
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(quantities))
    window.dispatchEvent(new CustomEvent(CART_EVENT))
  } catch {
    // Storage unavailable
  }
}

export function useCart(products) {
  const [quantities, dispatch] = useReducer(cartReducer, undefined, readCartQuantities)

  useEffect(() => {
    function handleExternalSync() {
      const latest = readCartQuantities()
      if (JSON.stringify(latest) !== JSON.stringify(quantities)) {
        dispatch({ type: 'replace', payload: latest })
      }
    }

    window.addEventListener(CART_EVENT, handleExternalSync)
    window.addEventListener('storage', handleExternalSync)
    return () => {
      window.removeEventListener(CART_EVENT, handleExternalSync)
      window.removeEventListener('storage', handleExternalSync)
    }
  }, [quantities])

  const lines = useMemo(
    () =>
      Object.entries(quantities)
        .map(([id, quantity]) => ({
          product: products.find((p) => p.id === Number(id)),
          quantity,
        }))
        .filter((line) => line.product),
    [quantities, products],
  )

  const total = useMemo(
    () => lines.reduce((sum, line) => sum + line.product.price * line.quantity, 0),
    [lines],
  )

  const count = useMemo(
    () => Object.values(quantities).reduce((sum, q) => sum + Number(q || 0), 0),
    [quantities],
  )

  const quantityOf = useCallback((productId) => quantities[productId] ?? 0, [quantities])

  const change = useCallback(
    (product, delta, silent = false) => {
      const current = quantities[product.id] ?? 0
      const next = Math.max(0, Math.min(product.stock, current + delta))
      const updated = { ...quantities }
      if (next > 0) {
        updated[product.id] = next
      } else {
        delete updated[product.id]
      }
      writeCart(updated)
      dispatch({ type: 'set', id: product.id, quantity: next })

      if (!silent && delta > 0 && next > current) {
        notifyToast(`${product.name} (${delta > 1 ? `+${next - current}` : '+1'}) en tu carrito`)
      }
    },
    [quantities],
  )

  const clear = useCallback(() => {
    writeCart({})
    dispatch({ type: 'clear' })
  }, [])

  return { lines, total, count, quantityOf, change, clear }
}
