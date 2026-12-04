import { request } from '../../shared/api/client'

export const ordersApi = {
  createOrder: (order, token) => request('/api/orders', { method: 'POST', body: order, token }),
  getMyOrders: (token) => request('/api/orders', { token }),
  cancelOrder: (id, token) => request(`/api/orders/${id}/cancel`, { method: 'POST', token }),
  updateOrderStatus: (id, status, token) =>
    request(`/api/orders/${id}/status`, { method: 'PATCH', body: { status }, token }),
  deleteOrder: (id, token) => request(`/api/orders/${id}`, { method: 'DELETE', token }),

  getDeliveries: (token) => request('/api/orders/deliveries', { token }),
  processDeliveryAction: (id, action, token) =>
    request(`/api/orders/${id}/delivery`, { method: 'PATCH', body: { action }, token }),

  validateCoupon: (code, subtotal, token) =>
    request(
      `/api/coupons/validate?code=${encodeURIComponent(code)}&subtotal=${encodeURIComponent(subtotal)}`,
      { token },
    ),
}
