# VerdeRaíz · StoreApi

Plataforma e-commerce **Natural · Orgánico · Responsable** construida bajo una arquitectura de **Monolito Modular** con ASP.NET Core (.NET 11), Dapper, MySQL y React 19 + Vite.

> **Arquitectura, Diseño de Dominio & Ingeniería por Irvinng**

---

## Arquitectura (Modular Monolith)

El backend está particionado por dominios de negocio desacoplados bajo `Modules/`, compartiendo infraestructura mínima en `Shared/`:

- `Modules/Identity`: Autenticación JWT, hashing BCrypt, gestión de perfiles y control de acceso basado en 4 roles (`customer`, `support`, `manager`, `admin`).
- `Modules/Catalog`: Categorías, productos (con destacados, imágenes y descripciones) y reseñas verificadas (`1..5` estrellas con moderación por staff).
- `Modules/Wishlist`: Lista de favoritos persistente por usuario.
- `Modules/Promotions`: Motor de cupones de descuento (`percent` y `fixed`) con validación de monto mínimo.
- `Modules/Orders`: Checkout transaccional con bloqueo pesimista de stock (`FOR UPDATE`), aplicación atómica de cupones, seguimiento de estados y cancelación con devolución de stock.
- `Modules/Backoffice`: Métricas ejecutivas en tiempo real (`/api/admin/summary`) y healthcheck (`/health`).
- `Data/`: Inicializador idempotente, migraciones automáticas de columnas y seed completo ([SeedData.cs](./Data/SeedData.cs) / [schema.sql](./schema.sql)).

---

## Seed & Cuentas de Prueba

Con `dotnet run -- --init-db` (o en cada arranque cuando `Database:InitializeOnStartup` es `true`, como en Development), o importando [schema.sql](./schema.sql), se cargan automáticamente **8 categorías**, **122 productos naturales/orgánicos**, **16 usuarios**, **5 cupones** (`NATURAL10`, `WELCOME10`, `TIERRA20`, `ECO15`, `ENVIOGRATIS`), **19 reseñas** y pedidos de ejemplo:

| Rol | Correo | Contraseña | Permisos principales |
| --- | --- | --- | --- |
| `admin` | `admin@store.local` | `Admin123!` | Control total, gestión de usuarios/roles y eliminación |
| `admin` | `valentina.admin@tienda.local` | `Store123!` | Control total, gestión de usuarios/roles y eliminación |
| `manager` | `mateo.manager@tienda.local` | `Store123!` | Gestión de catálogo (productos, categorías, cupones) y pedidos |
| `support` | `santiago.soporte@tienda.local` | `Store123!` | Atención de pedidos, cambio de estados y moderación de reseñas |
| `customer` | `cliente@tienda.local` | `Store123!` | Compra, carrito, favoritos, cupones, reseñas y perfil |

---

## Ejecución

### Backend (.NET 11)
```bash
dotnet run
```
Para inicializar o actualizar únicamente la base de datos y el seed:
```bash
dotnet run -- --init-db
```

### Frontend (React 19 + Vite)
```bash
cd frontend
npm install
npm run dev
```

---

## Tests

```bash
dotnet test
```

La suite vive en [`tests/StoreApi.Tests`](./tests/StoreApi.Tests) (xUnit):

- `Unit/`: lógica pura (cálculo de descuentos, validación de usuarios, roles, hashing BCrypt).
- `Integration/`: levanta la API real con `WebApplicationFactory` y valida autenticación, autorización por roles, checkout, cupones, descuento/rollback de stock y cancelaciones.

Los tests de integración necesitan un MySQL accesible. Cada corrida crea una base temporal `store_test_*` y la elimina al terminar, sin tocar `store_db`. Por defecto usa `root/root` en `127.0.0.1:3306`; para otro servidor:

```bash
STOREAPI_TEST_MYSQL="Server=host;Port=3306;User=usuario;Password=clave;" dotnet test
```

---

Crafted by **Irvinng**.
