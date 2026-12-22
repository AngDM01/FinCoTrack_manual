import { createRouter, createWebHistory } from 'vue-router'

import AuthPage from '../../views/auth/authPage.vue'

const routes = [
  { path: '/', name: 'auth', component: AuthPage },
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
