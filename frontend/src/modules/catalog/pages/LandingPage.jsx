import { useMemo } from 'react'
import { Link } from 'react-router-dom'
import '../../../landing.css'
import { BrandLogo } from '../../../shared/components/BrandLogo'
import { money } from '../../../shared/utils/format'
import { useAuth } from '../../identity/useAuth'
import { CountUp } from '../components/landing/CountUp'
import { HeartIcon, LeafIcon, RecycleIcon, SproutIcon } from '../components/landing/Icons'
import { LeafArt } from '../components/landing/LeafArt'
import { Reveal } from '../components/landing/Reveal'
import { ProductSkeleton } from '../components/ProductSkeleton'
import { useProducts } from '../hooks/useProducts'

const TRUST_CHIPS = ['Ingredientes simples', 'Stock en tiempo real', 'Pedidos claros']

const VALUES = [
  'Origen natural',
  'Productores cercanos',
  'Envases responsables',
  'Ingredientes simples',
  'Compra consciente',
]

const BENEFITS = [
  {
    icon: LeafIcon,
    title: 'Origen natural',
    text: 'Priorizamos productos de origen natural y listas de ingredientes cortas.',
  },
  {
    icon: SproutIcon,
    title: 'Productores cercanos',
    text: 'Trabajamos con productores locales siempre que es posible.',
  },
  {
    icon: RecycleIcon,
    title: 'Envases responsables',
    text: 'Menos plástico y más materiales reciclables y reutilizables.',
  },
  {
    icon: HeartIcon,
    title: 'Compra sin vueltas',
    text: 'Carrito que se guarda, cupones en el checkout y seguimiento de tus pedidos.',
  },
]

const STEPS = [
  {
    title: 'Elegí tus productos',
    text: 'Explorá el catálogo, filtrá por categoría y mirá el stock disponible al instante.',
  },
  {
    title: 'Armá tu carrito',
    text: 'Se guarda en tu navegador. En el checkout podés aplicar cupones y elegir envío.',
  },
  {
    title: 'Confirmá y seguí tu pedido',
    text: 'Revisá el estado desde "Mis pedidos". Si sigue pendiente, podés cancelarlo.',
  },
]

const FAQ = [
  {
    q: '¿Necesito una cuenta para comprar?',
    a: 'Podés explorar el catálogo sin cuenta. Para confirmar un pedido necesitás iniciar sesión, así guardamos tu historial y tus datos de envío.',
  },
  {
    q: '¿Cómo uso un cupón?',
    a: 'En el checkout hay un campo para aplicar tu cupón antes de confirmar el pedido. El descuento se muestra en el resumen.',
  },
  {
    q: '¿Puedo cancelar un pedido?',
    a: 'Sí, mientras esté en estado "Pendiente". Lo cancelás desde "Mis pedidos".',
  },
  {
    q: '¿Qué pasa si un producto se agota?',
    a: 'Se marca como agotado y no se puede agregar al carrito. El stock se actualiza cada vez que se confirma un pedido.',
  },
  {
    q: '¿Mi carrito se pierde si cierro la pestaña?',
    a: 'No. Tu carrito se guarda en este navegador y lo encontrás cuando vuelvas.',
  },
]

export function LandingPage() {
  const { user } = useAuth()
  const { products, status } = useProducts()

  const categories = useMemo(() => {
    const counts = new Map()
    for (const product of products) {
      counts.set(product.categoryName, (counts.get(product.categoryName) ?? 0) + 1)
    }
    return [...counts].map(([name, count]) => ({ name, count }))
  }, [products])

  const featured = products.filter((p) => p.featured)
  const picks = (featured.length > 0 ? featured : products).slice(0, 4)
  const available = products.filter((p) => p.stock > 0).length
  const hasData = status === 'ready' && products.length > 0

  const accountLink = user
    ? { to: '/orders', label: 'Mis pedidos' }
    : { to: '/register', label: 'Crear cuenta' }

  return (
    <div className="landing">
      <section className="hero">
        <div className="hero-copy">
          <span className="eyebrow">Natural · Orgánico · Responsable</span>
          <h1>Lo bueno de la tierra, directo a tu mesa</h1>
          <p className="hero-sub">
            Alimentos, infusiones y cuidado personal de origen natural, elegidos con criterio y
            pensados para tu día a día.
          </p>

          <div className="hero-actions">
            <Link to="/tienda" className="button-link primary-link hero-cta">
              Explorar productos
            </Link>
            <Link to={accountLink.to} className="button-link hero-cta">
              {accountLink.label}
            </Link>
          </div>

          <ul className="trust-chips">
            {TRUST_CHIPS.map((chip) => (
              <li key={chip}>{chip}</li>
            ))}
          </ul>
        </div>

        <div className="hero-art">
          <LeafArt />
        </div>
      </section>

      <div className="marquee" aria-hidden="true">
        <div className="marquee-track">
          {[...VALUES, ...VALUES].map((value, i) => (
            <span key={`${value}-${i}`}>{value}</span>
          ))}
        </div>
      </div>

      {hasData && (
        <section className="landing-section" aria-labelledby="categories-title">
          <Reveal className="section-head">
            <div>
              <h2 id="categories-title">Explorá por categoría</h2>
              <p className="muted">Encontrá lo que necesitás en pocos clics.</p>
            </div>
          </Reveal>

          <div className="category-grid">
            {categories.map((category, i) => (
              <Reveal key={category.name} delay={i * 70}>
                <Link
                  to={`/tienda?category=${encodeURIComponent(category.name)}`}
                  className="category-tile"
                >
                  <strong>{category.name}</strong>
                  <span className="muted">
                    {category.count} {category.count === 1 ? 'producto' : 'productos'}
                  </span>
                  <span className="tile-arrow" aria-hidden="true">
                    →
                  </span>
                </Link>
              </Reveal>
            ))}
          </div>
        </section>
      )}

      <section className="landing-section" aria-labelledby="featured-title">
        <Reveal className="section-head">
          <h2 id="featured-title">Destacados</h2>
          <Link to="/tienda" className="back-link">
            Ver todo →
          </Link>
        </Reveal>

        {status === 'loading' && <ProductSkeleton count={4} />}

        {status === 'ready' && picks.length > 0 && (
          <div className="grid">
            {picks.map((product, i) => (
              <Reveal key={product.id} delay={i * 80}>
                <article className="card">
                  <span className="tag category-tag">{product.categoryName}</span>
                  <h3>
                    <Link to={`/products/${product.id}`} className="card-title-link">
                      {product.name}
                    </Link>
                  </h3>
                  <p className="price">{money.format(product.price)}</p>
                  <Link to={`/products/${product.id}`} className="button-link">
                    Ver producto
                  </Link>
                </article>
              </Reveal>
            ))}
          </div>
        )}
      </section>

      <section className="landing-section" aria-labelledby="benefits-title">
        <Reveal className="section-head">
          <div>
            <h2 id="benefits-title">Por qué elegirnos</h2>
            <p className="muted">Hacemos las cosas simples: menos vueltas, más calidad.</p>
          </div>
        </Reveal>

        <div className="benefit-grid">
          {BENEFITS.map(({ icon: Icon, title, text }, i) => (
            <Reveal key={title} delay={i * 80} className="benefit">
              <span className="benefit-icon">
                <Icon />
              </span>
              <h3>{title}</h3>
              <p className="muted">{text}</p>
            </Reveal>
          ))}
        </div>
      </section>

      {hasData && (
        <Reveal as="section" className="stats-band" aria-label="La tienda en números">
          <div className="stat">
            <strong>
              <CountUp key={products.length} value={products.length} />
            </strong>
            <span>productos en catálogo</span>
          </div>
          <div className="stat">
            <strong>
              <CountUp key={categories.length} value={categories.length} />
            </strong>
            <span>categorías</span>
          </div>
          <div className="stat">
            <strong>
              <CountUp key={available} value={available} />
            </strong>
            <span>disponibles hoy</span>
          </div>
        </Reveal>
      )}

      <section className="landing-section" aria-labelledby="steps-title">
        <Reveal className="section-head">
          <h2 id="steps-title">Comprar es simple</h2>
        </Reveal>

        <ol className="steps">
          {STEPS.map((step, i) => (
            <Reveal key={step.title} as="li" delay={i * 100} className="step">
              <span className="step-number">{i + 1}</span>
              <h3>{step.title}</h3>
              <p className="muted">{step.text}</p>
            </Reveal>
          ))}
        </ol>
      </section>

      <section className="landing-section faq" aria-labelledby="faq-title">
        <Reveal className="section-head">
          <h2 id="faq-title">Preguntas frecuentes</h2>
        </Reveal>

        <Reveal className="faq-list">
          {FAQ.map((item) => (
            <details key={item.q}>
              <summary>{item.q}</summary>
              <p className="muted">{item.a}</p>
            </details>
          ))}
        </Reveal>
      </section>

      <Reveal as="section" className="cta-band">
        <div>
          <h2>Empezá hoy con una compra más consciente</h2>
          <p>Lo natural, a un par de clics.</p>
        </div>
        <Link to="/tienda" className="button-link">
          Ver la tienda
        </Link>
      </Reveal>

      <footer className="landing-footer">
        <div className="footer-grid">
          <div>
            <BrandLogo />
            <p className="muted" style={{ marginTop: 8 }}>
              Productos naturales y orgánicos para el día a día.
            </p>
            <p className="signature-badge">
              Arquitectura & Diseño por <strong>Irvinng</strong>
            </p>
          </div>
          <nav aria-label="Explorar">
            <h4>Explorar</h4>
            <Link to="/tienda">Catálogo</Link>
          </nav>
          <nav aria-label="Tu cuenta">
            <h4>Tu cuenta</h4>
            {user ? (
              <>
                <Link to="/orders">Mis pedidos</Link>
                <Link to="/profile">Mi perfil</Link>
              </>
            ) : (
              <>
                <Link to="/login">Iniciar sesión</Link>
                <Link to="/register">Crear cuenta</Link>
              </>
            )}
          </nav>
        </div>
      </footer>
    </div>
  )
}
