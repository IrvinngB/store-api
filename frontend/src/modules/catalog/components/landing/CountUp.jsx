import { useEffect, useState } from 'react'
import { useInView } from './useInView'

function prefersReducedMotion() {
  return typeof window !== 'undefined' && window.matchMedia('(prefers-reduced-motion: reduce)').matches
}

// Counts from 0 up to `value` once visible. With reduced motion it shows the final value right away.
// Mount it with key={value} so a new value restarts the count.
export function CountUp({ value, duration = 1200 }) {
  const [ref, inView] = useInView()
  const [shown, setShown] = useState(() => (prefersReducedMotion() ? value : 0))

  useEffect(() => {
    if (!inView || prefersReducedMotion()) return undefined

    let frame
    const start = performance.now()

    const tick = (now) => {
      const progress = Math.min((now - start) / duration, 1)
      const eased = 1 - Math.pow(1 - progress, 3)
      setShown(Math.round(value * eased))
      if (progress < 1) frame = requestAnimationFrame(tick)
    }

    frame = requestAnimationFrame(tick)
    return () => cancelAnimationFrame(frame)
  }, [inView, value, duration])

  return <span ref={ref}>{shown}</span>
}
