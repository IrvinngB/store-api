import { request } from '../../shared/api/client'

export const backofficeApi = {
  getAdminSummary: (token) => request('/api/admin/summary', { token }),
  getCoupons: (token) => request('/api/coupons', { token }),
  createCoupon: (body, token) => request('/api/coupons', { method: 'POST', body, token }),
  updateCoupon: (id, body, token) => request(`/api/coupons/${id}`, { method: 'PUT', body, token }),
  deleteCoupon: (id, token) => request(`/api/coupons/${id}`, { method: 'DELETE', token }),

  getLogs: ({ minStatus = '', search = '' } = {}, token) => {
    const params = new URLSearchParams()
    if (minStatus) params.set('minStatus', minStatus)
    if (search) params.set('search', search)
    const qs = params.toString()
    return request(`/api/admin/logs${qs ? `?${qs}` : ''}`, { token })
  },
  clearLogs: (token) => request('/api/admin/logs', { method: 'DELETE', token }),
}
