export function BrandLogo({ showSubtitle = true }) {
  return (
    <span className="brand-logo">
      <svg
        width="34"
        height="34"
        viewBox="0 0 64 64"
        aria-hidden="true"
        className="brand-mark"
      >
        <defs>
          <linearGradient id="brandLeafGrad" x1="0%" y1="0%" x2="100%" y2="100%">
            <stop offset="0%" stopColor="#3c935f" />
            <stop offset="100%" stopColor="#1d5432" />
          </linearGradient>
        </defs>
        <rect width="64" height="64" rx="16" fill="url(#brandLeafGrad)" />
        <circle cx="49" cy="16" r="4.5" fill="#d9a66b" />
        <path
          d="M32 51C17 42 16 25 32 11c16 14 15 31 0 40z"
          fill="#fffdf8"
        />
        <path
          d="M32 47V22M32 34l-6-5M32 29l6-5"
          stroke="#1d5432"
          strokeWidth="3"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
      <span className="brand-wordmark">
        <span className="brand-title">VerdeRaíz</span>
        {showSubtitle && <small className="brand-sub">Natural · by Irvinng</small>}
      </span>
    </span>
  )
}
