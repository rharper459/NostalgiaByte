import { createRouter, createWebHistory } from 'vue-router'
import GameConsoleFormView from '../views/GameConsoleFormView.vue'
import GameConsoleListView from '../views/GameConsoleListView.vue'
import ManufacturerFormView from '../views/ManufacturerFormView.vue'
import ManufacturerListView from '../views/ManufacturerListView.vue'
import LoginView from '../views/LoginView.vue'
import HomeView from '../views/HomeView.vue'
import { useAuthStore } from '../stores/authStore'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },
    {
      path: '/consoles',
      name: 'consoles',
      component: GameConsoleListView,
    },
    {
      path: '/manufacturers',
      name: 'manufacturers',
      component: ManufacturerListView,
    },
    {
      path: '/map',
      name: 'map',
      component: () => import('../views/MapView.vue'),
    },
    {
      path: '/locations',
      name: 'manufacturer-locations',
      component: () => import('../views/ManufacturerLocationsView.vue'),
    },
    {
      path: '/locations/new',
      name: 'manufacturer-location-create',
      component: () => import('../views/ManufacturerLocationFormView.vue'),
      meta: { requiresEditor: true, roles: ['Editor'] },
    },
    {
      path: '/locations/:id/edit',
      name: 'manufacturer-location-edit',
      component: () => import('../views/ManufacturerLocationFormView.vue'),
      meta: { requiresEditor: true, roles: ['Editor'] },
    },
    {
      path: '/login',
      name: 'login',
      component: LoginView,
    },
    {
      path: '/catalog',
      redirect: { name: 'consoles' },
    },
    {
      path: '/game-consoles/new',
      redirect: { name: 'game-console-create' },
      meta: { requiresEditor: true },
    },
    {
      path: '/game-consoles',
      redirect: { name: 'consoles' },
    },
    {
      path: '/consoles/new',
      name: 'game-console-create',
      component: GameConsoleFormView,
      meta: { requiresEditor: true },
    },
    {
      path: '/consoles/:id/edit',
      name: 'game-console-edit',
      component: GameConsoleFormView,
      meta: { requiresEditor: true },
    },
    {
      path: '/manufacturers/new',
      name: 'manufacturer-create',
      component: ManufacturerFormView,
      meta: { requiresEditor: true, roles: ['Editor'] },
    },
    {
      path: '/manufacturers/:id/edit',
      name: 'manufacturer-edit',
      component: ManufacturerFormView,
      meta: { requiresEditor: true, roles: ['Editor'] },
    },
    {
      path: '/game-consoles/:id/edit',
      redirect: (to) => ({ name: 'game-console-edit', params: { id: to.params.id } }),
      meta: { requiresEditor: true },
    },
    {
      path: '/:pathMatch(.*)*',
      redirect: '/',
    },
  ],
})

router.beforeEach(async (to) => {
  if (!to.meta.requiresEditor) {
    return true
  }

  const authStore = useAuthStore()

  if (!authStore.user) {
    try {
      await authStore.loadCurrentUser()
    } catch {
      return {
        name: 'login',
        query: { redirect: to.fullPath, reason: 'unavailable' },
      }
    }
  }

  if (!authStore.hasRole('Editor')) {
    return authStore.user
      ? { name: 'home' }
      : { name: 'login', query: { redirect: to.fullPath } }
  }

  return true
})

export default router
