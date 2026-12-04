import { Navigate, Route, Routes } from 'react-router-dom'
import './App.css'
import './app-shell.css'
import './motion.css'
import { AdminCategoriesPage } from './modules/backoffice/pages/AdminCategoriesPage'
import { AdminCouponsPage } from './modules/backoffice/pages/AdminCouponsPage'
import { AdminDashboardPage } from './modules/backoffice/pages/AdminDashboardPage'
import { AdminLayout } from './modules/backoffice/pages/AdminLayout'
import { AdminLogsPage } from './modules/backoffice/pages/AdminLogsPage'
import { AdminOrdersPage } from './modules/backoffice/pages/AdminOrdersPage'
import { AdminProductsPage } from './modules/backoffice/pages/AdminProductsPage'
import { AdminUsersPage } from './modules/backoffice/pages/AdminUsersPage'
import { CatalogPage } from './modules/catalog/pages/CatalogPage'
import { LandingPage } from './modules/catalog/pages/LandingPage'
import { ProductDetailPage } from './modules/catalog/pages/ProductDetailPage'
import { LoginPage } from './modules/identity/pages/LoginPage'
import { ProfilePage } from './modules/identity/pages/ProfilePage'
import { RegisterPage } from './modules/identity/pages/RegisterPage'
import { RequireAuth } from './modules/identity/RequireAuth'
import { CATALOG_MANAGER_ROLES, DELIVERY_ROLES, ROLES, STAFF_ROLES } from './modules/identity/roles'
import { CheckoutPage } from './modules/orders/pages/CheckoutPage'
import { DeliveryBoardPage } from './modules/orders/pages/DeliveryBoardPage'
import { OrdersPage } from './modules/orders/pages/OrdersPage'
import { WishlistPage } from './modules/wishlist/pages/WishlistPage'
import { Header } from './shared/components/Header'
import { Toast } from './shared/components/Toast'
import { useToastBus } from './shared/utils/toastBus'

export default function App() {
  const { notice, dismiss } = useToastBus()

  return (
    <>
      <Header />
      <main className="page">
        <Routes>
          <Route path="/" element={<LandingPage />} />
          <Route path="/tienda" element={<CatalogPage />} />
          <Route path="/products/:id" element={<ProductDetailPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route
            path="/wishlist"
            element={
              <RequireAuth>
                <WishlistPage />
              </RequireAuth>
            }
          />
          <Route
            path="/checkout"
            element={
              <RequireAuth>
                <CheckoutPage />
              </RequireAuth>
            }
          />
          <Route
            path="/orders"
            element={
              <RequireAuth>
                <OrdersPage />
              </RequireAuth>
            }
          />
          <Route
            path="/profile"
            element={
              <RequireAuth>
                <ProfilePage />
              </RequireAuth>
            }
          />
          <Route
            path="/reparto"
            element={
              <RequireAuth roles={DELIVERY_ROLES}>
                <DeliveryBoardPage />
              </RequireAuth>
            }
          />
          <Route
            path="/admin"
            element={
              <RequireAuth roles={STAFF_ROLES}>
                <AdminLayout />
              </RequireAuth>
            }
          >
            <Route index element={<AdminDashboardPage />} />
            <Route path="orders" element={<AdminOrdersPage />} />
            <Route
              path="products"
              element={
                <RequireAuth roles={CATALOG_MANAGER_ROLES}>
                  <AdminProductsPage />
                </RequireAuth>
              }
            />
            <Route
              path="categories"
              element={
                <RequireAuth roles={CATALOG_MANAGER_ROLES}>
                  <AdminCategoriesPage />
                </RequireAuth>
              }
            />
            <Route
              path="coupons"
              element={
                <RequireAuth roles={CATALOG_MANAGER_ROLES}>
                  <AdminCouponsPage />
                </RequireAuth>
              }
            />
            <Route
              path="users"
              element={
                <RequireAuth roles={[ROLES.ADMIN]}>
                  <AdminUsersPage />
                </RequireAuth>
              }
            />
            <Route path="logs" element={<AdminLogsPage />} />
          </Route>
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
      <footer className="site-signature">
        <span>VerdeRaíz · Almacén Natural & Orgánico</span>
        <span>
          Crafted with Modular Monolith Architecture (BE & FE) by <strong>Irvinng</strong>
        </span>
      </footer>
      <Toast notice={notice} onDismiss={dismiss} />
    </>
  )
}
