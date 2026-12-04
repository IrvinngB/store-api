// Decorative hero illustration: three leaves growing from one base, plus a few floating seeds.
// Each leaf is drawn from its base (0,0) to its tip (0,-180) so it can sway around the base.
const LEAF = 'M0 0 C 55 -40, 60 -130, 0 -180 C -60 -130, -55 -40, 0 0 Z'
const VEIN = 'M0 -8 L0 -165'

const LEAVES = [
  { angle: -34, className: 'leaf-a', tone: 'art-1' },
  { angle: 0, className: 'leaf-b', tone: 'art-2' },
  { angle: 32, className: 'leaf-c', tone: 'art-3' },
]

const SEEDS = [
  { cx: 78, cy: 130, r: 9, className: 'seed-a' },
  { cx: 290, cy: 96, r: 7, className: 'seed-b' },
  { cx: 308, cy: 214, r: 11, className: 'seed-c' },
  { cx: 62, cy: 236, r: 6, className: 'seed-d' },
]

export function LeafArt() {
  return (
    <svg className="leaf-art" viewBox="0 0 360 360" aria-hidden="true">
      <circle className="art-bg" cx="180" cy="180" r="160" />
      <circle className="art-ring" cx="180" cy="180" r="128" />

      <g transform="translate(180 296)">
        {LEAVES.map((leaf) => (
          <g key={leaf.className} transform={`rotate(${leaf.angle})`}>
            <g className={`leaf ${leaf.className}`}>
              <path className={`leaf-shape ${leaf.tone}`} d={LEAF} />
              <path className="leaf-vein" d={VEIN} />
            </g>
          </g>
        ))}
      </g>

      {SEEDS.map((seed) => (
        <circle
          key={seed.className}
          className={`seed ${seed.className}`}
          cx={seed.cx}
          cy={seed.cy}
          r={seed.r}
        />
      ))}
    </svg>
  )
}
