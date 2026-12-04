import { useCallback, useEffect, useState } from 'react'
import { notifyToast } from '../../../shared/utils/toastBus'
import { useAuth } from '../../identity/useAuth'
import { wishlistApi } from '../api'

const EMPTY_ITEMS = []

export function useWishlist() {
  const { user, token } = useAuth()
  const [items, setItems] = useState(EMPTY_ITEMS)
  const [status, setStatus] = useState('loading')

  useEffect(() => {
    if (!user || !token) return undefined

    let ignore = false

    wishlistApi
      .getWishlist(token)
      .then((data) => {
        if (!ignore) {
          setItems(data)
          setStatus('ready')
        }
      })
      .catch(() => {
        if (!ignore) setStatus('error')
      })

    return () => {
      ignore = true
    }
  }, [user, token])

  const activeItems = user && token ? items : EMPTY_ITEMS
  const activeStatus = user && token ? status : 'ready'

  const has = useCallback(
    (productId) => activeItems.some((p) => p.id === Number(productId)),
    [activeItems],
  )

  const toggle = useCallback(
    async (product) => {
      if (!user || !token) return false
      const exists = items.some((p) => p.id === product.id)
      if (exists) {
        setItems((prev) => prev.filter((p) => p.id !== product.id))
        await wishlistApi.removeFromWishlist(product.id, token)
        notifyToast(`${product.name} quitado de favoritos`)
        return false
      } else {
        setItems((prev) => [product, ...prev])
        await wishlistApi.addToWishlist(product.id, token)
        notifyToast(`${product.name} guardado en favoritos`)
        return true
      }
    },
    [user, token, items],
  )

  return { items: activeItems, status: activeStatus, has, toggle }
}
