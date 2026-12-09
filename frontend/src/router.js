import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { clearSession, currentUser, restoreSession } from './api/session.js'

export const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', component: TicketList },
    { path: '/new', component: TicketNew },
    { path: '/login', component: Login },
  ],
})

router.beforeEach(async (to) => {
  try {
    await restoreSession()
  } catch {
    return to.path === '/login' || '/login'
  }
  if (!currentUser.value) return to.path === '/login' || '/login'
  if (to.path === '/login' || (to.path === '/new' && currentUser.value.role !== 'Watchman')) return '/'
})

window.addEventListener('session-expired', () => {
  clearSession()
  void router.replace('/login')
})
