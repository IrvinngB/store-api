import { useCallback, useEffect, useState } from 'react'
import { catalogApi } from '../api'

export function useProducts() {
  const [products, setProducts] = useState([])
  const [status, setStatus] = useState('loading')
  const [error, setError] = useState(null)

  const reload = useCallback(async () => {
    try {
      setProducts(await catalogApi.getProducts())
      setError(null)
      setStatus('ready')
    } catch (err) {
      setError(err.message)
      setStatus('error')
    }
  }, [])

  useEffect(() => {
    let ignore = false

    catalogApi
      .getProducts()
      .then((data) => {
        if (ignore) return
        setProducts(data)
        setError(null)
        setStatus('ready')
      })
      .catch((err) => {
        if (ignore) return
        setError(err.message)
        setStatus('error')
      })

    return () => {
      ignore = true
    }
  }, [])

  return { products, status, error, reload }
}
