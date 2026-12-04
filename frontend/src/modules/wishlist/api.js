import { request } from '../../shared/api/client'

export const wishlistApi = {
  getWishlist: (token) => request('/api/wishlist', { token }),
  addToWishlist: (productId, token) => request(`/api/wishlist/${productId}`, { method: 'POST', token }),
  removeFromWishlist: (productId, token) => request(`/api/wishlist/${productId}`, { method: 'DELETE', token }),
}
