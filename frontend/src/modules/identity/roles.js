export const ROLES = {
  CUSTOMER: 'customer',
  DRIVER: 'driver',
  SUPPORT: 'support',
  MANAGER: 'manager',
  ADMIN: 'admin',
}

export const STAFF_ROLES = [ROLES.SUPPORT, ROLES.MANAGER, ROLES.ADMIN]
export const DELIVERY_ROLES = [ROLES.DRIVER, ROLES.SUPPORT, ROLES.MANAGER, ROLES.ADMIN]
export const CATALOG_MANAGER_ROLES = [ROLES.MANAGER, ROLES.ADMIN]

export const ROLE_LABELS = {
  [ROLES.CUSTOMER]: 'Cliente',
  [ROLES.DRIVER]: 'Repartidor',
  [ROLES.SUPPORT]: 'Soporte',
  [ROLES.MANAGER]: 'Gestor de catálogo',
  [ROLES.ADMIN]: 'Administrador',
}

export const ROLE_PERMISSIONS = {
  [ROLES.CUSTOMER]: [
    'Explorar el catálogo, filtrar, paginar y ver detalle de productos',
    'Fijar ubicación exacta en el mapa durante el checkout y en su perfil',
    'Consultar seguimiento con repartidor asignado y cancelar pedidos pendientes',
  ],
  [ROLES.DRIVER]: [
    'Acceder a la Central de Reparto (/reparto) con mapa interactivo de paradas',
    'Tomar pedidos listos e iniciar ruta de entrega (En reparto)',
    'Confirmar entregas en destino y abrir navegación GPS externa',
  ],
  [ROLES.SUPPORT]: [
    'Ver todos los pedidos de la tienda, mapa de entregas y moderar reseñas',
    'Actualizar el estado de los pedidos (pendiente, pagado, en reparto, entregado, cancelado)',
    'Acceder al resumen operativo en el panel de gestión',
  ],
  [ROLES.MANAGER]: [
    'Todo lo permitido para Soporte y Reparto',
    'Crear y editar productos, precios, destacados y stock',
    'Crear y editar categorías y cupones promocionales',
  ],
  [ROLES.ADMIN]: [
    'Control total sobre productos, categorías, cupones, entregas y pedidos (incluyendo eliminar)',
    'Gestionar usuarios, crear cuentas de equipo (incluyendo repartidores) y asignar roles',
    'Acceso completo a métricas globales de la tienda',
  ],
}

export function hasRole(user, allowedRoles) {
  if (!user?.role) return false
  if (!allowedRoles || allowedRoles.length === 0) return true
  return allowedRoles.includes(user.role.toLowerCase())
}

export function isStaff(user) {
  return hasRole(user, STAFF_ROLES)
}

export function isDelivery(user) {
  return hasRole(user, DELIVERY_ROLES)
}

export function canManageCatalog(user) {
  return hasRole(user, CATALOG_MANAGER_ROLES)
}

export function isAdmin(user) {
  return hasRole(user, [ROLES.ADMIN])
}

export function roleLabel(role) {
  if (!role) return ''
  return ROLE_LABELS[role.toLowerCase()] ?? role
}
