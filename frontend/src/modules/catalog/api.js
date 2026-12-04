import { request } from '../../shared/api/client'

export const catalogApi = {
  getCategories: () => request('/api/categories'),
  createCategory: (body, token) => request('/api/categories', { method: 'POST', body, token }),
  updateCategory: (id, body, token) => request(`/api/categories/${id}`, { method: 'PUT', body, token }),
  deleteCategory: (id, token) => request(`/api/categories/${id}`, { method: 'DELETE', token }),

  getProducts: () => request('/api/products'),
  getProduct: (id) => request(`/api/products/${id}`),
  createProduct: (body, token) => request('/api/products', { method: 'POST', body, token }),
  updateProduct: (id, body, token) => request(`/api/products/${id}`, { method: 'PUT', body, token }),
  deleteProduct: (id, token) => request(`/api/products/${id}`, { method: 'DELETE', token }),

  getProductReviews: (productId) => request(`/api/products/${productId}/reviews`),
  createProductReview: (productId, body, token) =>
    request(`/api/products/${productId}/reviews`, { method: 'POST', body, token }),
  deleteProductReview: (productId, reviewId, token) =>
    request(`/api/products/${productId}/reviews/${reviewId}`, { method: 'DELETE', token }),
}
