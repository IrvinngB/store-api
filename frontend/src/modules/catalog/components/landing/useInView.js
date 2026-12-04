import { useEffect, useRef, useState } from 'react'

// Returns [ref, inView]. inView turns true once the element enters the viewport and stays true.
// Without IntersectionObserver support it starts as true, so content is never hidden.
export function useInView({ threshold = 0.15 } = {}) {
  const ref = useRef(null)
  const [inView, setInView] = useState(() => typeof IntersectionObserver === 'undefined')

  useEffect(() => {
    const node = ref.current
    if (!node || typeof IntersectionObserver === 'undefined') return undefined

    const observer = new IntersectionObserver(
      ([entry]) => {
        if (entry.isIntersecting) {
          setInView(true)
          observer.disconnect()
        }
      },
      { threshold },
    )

    observer.observe(node)
    return () => observer.disconnect()
  }, [threshold])

  return [ref, inView]
}
