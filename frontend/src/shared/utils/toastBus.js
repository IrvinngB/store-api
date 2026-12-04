import { useCallback, useEffect, useState } from 'react'

const EVENT_NAME = 'store-toast-event'

export function notifyToast(text, type = 'success') {
  window.dispatchEvent(new CustomEvent(EVENT_NAME, { detail: { text, type, id: Date.now() } }))
}

export function useToastBus() {
  const [notice, setNotice] = useState(null)

  useEffect(() => {
    function handleEvent(event) {
      setNotice(event.detail)
    }

    window.addEventListener(EVENT_NAME, handleEvent)
    return () => window.removeEventListener(EVENT_NAME, handleEvent)
  }, [])

  const dismiss = useCallback(() => setNotice(null), [])

  return { notice, dismiss }
}
