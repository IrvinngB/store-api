const BASE = {
  width: 28,
  height: 28,
  viewBox: '0 0 24 24',
  fill: 'none',
  stroke: 'currentColor',
  strokeWidth: 1.7,
  strokeLinecap: 'round',
  strokeLinejoin: 'round',
  'aria-hidden': true,
}

export function LeafIcon(props) {
  return (
    <svg {...BASE} {...props}>
      <path d="M5 19c0-9 5-14 15-14 0 10-5 15-14 15" />
      <path d="M5 19c3-5 6-8 10-10" />
    </svg>
  )
}

export function SproutIcon(props) {
  return (
    <svg {...BASE} {...props}>
      <path d="M12 21v-8" />
      <path d="M12 13c-4 0-6-2-6-6 4 0 6 2 6 6z" />
      <path d="M12 15c0-3 2-5 6-5 0 3-2 5-6 5z" />
    </svg>
  )
}

export function RecycleIcon(props) {
  return (
    <svg {...BASE} {...props}>
      <path d="M20 12a8 8 0 0 1-14 5.3" />
      <path d="M4 12a8 8 0 0 1 14-5.3" />
      <path d="M18 3v4h-4" />
      <path d="M6 21v-4h4" />
    </svg>
  )
}

export function HeartIcon(props) {
  return (
    <svg {...BASE} {...props}>
      <path d="M12 20s-7-4.5-7-10a4 4 0 0 1 7-2.5A4 4 0 0 1 19 10c0 5.5-7 10-7 10z" />
    </svg>
  )
}
