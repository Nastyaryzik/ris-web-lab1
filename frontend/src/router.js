import { createRouter, createWebHistory } from 'vue-router'
import SlotList from './pages/SlotList.vue'
import SlotNew from './pages/SlotNew.vue'
import Login from './pages/Login.vue'

const routes = [
  { path: '/', component: SlotList },
  { path: '/new', component: SlotNew },
  { path: '/login', component: Login }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
