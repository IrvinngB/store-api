import { getCategoryHue } from '../categoryTheme'

const CATEGORY_SVGS = {
  wheat: () => (
    <svg viewBox="0 0 80 56" fill="none" aria-hidden="true" className="cat-art-svg">
      <path
        d="M40 48V12M40 20c-7-1-11-6-10-11 6 1 10 5 10 11ZM40 20c7-1 11-6 10-11-6 1-10 5-10 11ZM40 30c-8-1-12-6-11-11 6 1 11 5 11 11ZM40 30c8-1 12-6 11-11-6 1-11 5-11 11ZM40 40c-7-1-11-5-10-10 6 1 10 4 10 10ZM40 40c7-1 11-5 10-10-6 1-10 4-10 10Z"
        stroke="currentColor"
        strokeWidth="2.2"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  ),
  coffee: () => (
    <svg viewBox="0 0 80 56" fill="none" aria-hidden="true" className="cat-art-svg">
      <path
        d="M25 26h24v10a12 12 0 0 1-24 0V26ZM49 28h4a5 5 0 0 1 0 10h-4M22 44h30"
        stroke="currentColor"
        strokeWidth="2.2"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
      <path
        d="M33 19c0-3 3-4 3-7M41 19c0-3 3-4 3-7"
        stroke="currentColor"
        strokeWidth="2"
        strokeLinecap="round"
      />
    </svg>
  ),
  amber: () => (
    <svg viewBox="0 0 80 56" fill="none" aria-hidden="true" className="cat-art-svg">
      <path
        d="M40 12c9 6 13 15 10 24-2 6-6 10-10 10s-8-4-10-10c-3-9 1-18 10-24Z"
        stroke="currentColor"
        strokeWidth="2.2"
        strokeLinejoin="round"
      />
      <path
        d="M31 24h18M35 18l10 6M45 18l-10 6M40 12V8"
        stroke="currentColor"
        strokeWidth="2"
        strokeLinecap="round"
      />
    </svg>
  ),
  olive: () => (
    <svg viewBox="0 0 80 56" fill="none" aria-hidden="true" className="cat-art-svg">
      <path
        d="M40 12c7 10 12 16 12 22a12 12 0 0 1-24 0c0-6 5-12 12-22Z"
        stroke="currentColor"
        strokeWidth="2.2"
        strokeLinejoin="round"
      />
      <path
        d="M36 37a5 5 0 0 0 5 4"
        stroke="currentColor"
        strokeWidth="2"
        strokeLinecap="round"
      />
    </svg>
  ),
  rose: () => (
    <svg viewBox="0 0 80 56" fill="none" aria-hidden="true" className="cat-art-svg">
      <circle cx="40" cy="28" r="4.5" stroke="currentColor" strokeWidth="2.2" />
      <path
        d="M40 12c4 4 4 8 0 11-4-3-4-7 0-11ZM40 44c4-4 4-8 0-11-4 3-4 7 0 11ZM24 28c4-4 8-4 11 0-3 4-7 4-11 0ZM56 28c-4-4-8-4-11 0 3 4 7 4 11 0ZM29 17c5 1 7 4 6 8-4 1-7-2-6-8ZM51 39c-5-1-7-4-6-8 4-1 7 2 6 8ZM51 17c-5 1-7 4-6 8 4 1 7-2 6-8ZM29 39c5-1 7-4 6-8-4-1-7 2-6 8Z"
        stroke="currentColor"
        strokeWidth="1.9"
        strokeLinejoin="round"
      />
    </svg>
  ),
  emerald: () => (
    <svg viewBox="0 0 80 56" fill="none" aria-hidden="true" className="cat-art-svg">
      <path
        d="M27 42c2-16 12-26 27-28-2 15-12 25-27 28Z"
        stroke="currentColor"
        strokeWidth="2.2"
        strokeLinejoin="round"
      />
      <path
        d="M27 42L44 25M36 33h7M33 36v-6"
        stroke="currentColor"
        strokeWidth="2"
        strokeLinecap="round"
      />
    </svg>
  ),
  teal: () => (
    <svg viewBox="0 0 80 56" fill="none" aria-hidden="true" className="cat-art-svg">
      <rect
        x="29"
        y="18"
        width="22"
        height="27"
        rx="5"
        stroke="currentColor"
        strokeWidth="2.2"
      />
      <path
        d="M32 14h16M35 18v-4M45 18v-4M40 37v-9M40 31c-4 0-6-3-5-6 4 0 5 3 5 6ZM40 31c4 0 6-3 5-6-4 0-5 3-5 6Z"
        stroke="currentColor"
        strokeWidth="2"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  ),
  honey: () => (
    <svg viewBox="0 0 80 56" fill="none" aria-hidden="true" className="cat-art-svg">
      <path
        d="M40 13l9 5v10l-9 5-9-5V18l9-5ZM31 28l9 5v10l-9 5-9-5V33l9-5ZM49 28l9 5v10l-9 5-9-5V33l9-5Z"
        stroke="currentColor"
        strokeWidth="2.1"
        strokeLinejoin="round"
      />
    </svg>
  ),
}

export function CategoryArt({ categoryName, sku }) {
  const hue = getCategoryHue(categoryName)
  const renderSvg = CATEGORY_SVGS[hue] ?? CATEGORY_SVGS.wheat
  return (
    <div className={`card-art cat-hue-${hue}`}>
      {renderSvg()}
      {sku && <span className="card-sku-watermark">{sku}</span>}
    </div>
  )
}
