import { CheckIcon, TruckIcon, XIcon } from '../../../shared/components/Icons'

const STEPS = [
  { key: 'pending', label: 'Confirmado' },
  { key: 'paid', label: 'Pagado · Preparando' },
  { key: 'shipped', label: 'En reparto' },
  { key: 'delivered', label: 'Entregado' },
]

const STATUS_INDEX = {
  pending: 0,
  paid: 1,
  shipped: 2,
  delivered: 3,
}

export function OrderStepper({ status }) {
  if (status === 'cancelled') {
    return (
      <div className="order-stepper-cancelled icon-inline">
        <XIcon size={14} />
        <span>Este pedido fue cancelado y el stock fue restituido al inventario.</span>
      </div>
    )
  }

  const currentIdx = STATUS_INDEX[status] ?? 0

  return (
    <div className="order-stepper" aria-label={`Progreso del pedido: ${status}`}>
      {STEPS.map((step, idx) => {
        const done = idx < currentIdx || status === 'delivered'
        const active = idx === currentIdx && status !== 'delivered'

        return (
          <div
            key={step.key}
            className={`stepper-node ${done ? 'done' : ''} ${active ? 'active' : ''}`}
          >
            <div className="stepper-circle">
              {done ? (
                <CheckIcon size={13} />
              ) : active && step.key === 'shipped' ? (
                <TruckIcon size={13} />
              ) : (
                <span>{idx + 1}</span>
              )}
            </div>
            <span className="stepper-label">{step.label}</span>
          </div>
        )
      })}
    </div>
  )
}
