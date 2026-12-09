import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { currentUser, isAuthenticated } from './auth/session.js'
import { UserRoles } from './auth/roles.js'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: TicketList, meta: { requiresAuth: true } },
    {
      path: '/new',
      component: TicketNew,
      meta: { requiresAuth: true, roles: [UserRoles.Student, UserRoles.Teacher] }
    },
    { path: '/login', component: Login }
  ]
})

router.beforeEach((to) => {
  if (to.meta.requiresAuth && !isAuthenticated.value) {
    return { path: '/login', query: { redirect: to.fullPath } }
  }

  if (to.meta.roles && !to.meta.roles.includes(currentUser.value?.role)) {
    return { path: '/' }
  }

  if (to.path === '/login' && isAuthenticated.value) {
    return { path: '/' }
  }
})