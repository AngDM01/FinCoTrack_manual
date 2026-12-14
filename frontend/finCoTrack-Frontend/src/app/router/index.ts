import { createRouter, createWebHistory } from 'vue-router'

import authPage from '../../views/auth/authPage.vue'

const routes = [
  { path: '/', name: 'auth', component: authPage },
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
