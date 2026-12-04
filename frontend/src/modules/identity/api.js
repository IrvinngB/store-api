import { request } from '../../shared/api/client'

export const identityApi = {
  register: (body) => request('/api/auth/register', { method: 'POST', body }),
  login: (body) => request('/api/auth/login', { method: 'POST', body }),
  getMe: (token) => request('/api/auth/me', { token }),
  updateProfile: (body, token) => request('/api/auth/profile', { method: 'PUT', body, token }),
  changePassword: (body, token) => request('/api/auth/change-password', { method: 'POST', body, token }),

  getUsers: (token) => request('/api/users', { token }),
  createUser: (body, token) => request('/api/users', { method: 'POST', body, token }),
  updateUserRole: (id, role, token) =>
    request(`/api/users/${id}/role`, { method: 'PATCH', body: { role }, token }),
}
