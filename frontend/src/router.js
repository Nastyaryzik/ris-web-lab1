import { createRouter, createWebHistory } from 'vue-router'
import SlotList from './pages/SlotList.vue'
import SlotNew from './pages/SlotNew.vue'
import Login from './pages/Login.vue'
import Admin from './pages/Admin.vue'

// Три адреса приложения. /new — это маршрут внутри Vue, а не API-запрос:
// POST /api/slots появится на сервере позже (ЛР7–8).
const routes = [
  { path: '/', component: SlotList },
  { path: '/new', component: SlotNew },
  { path: '/login', component: Login },
  { path: '/admin', component: Admin }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
