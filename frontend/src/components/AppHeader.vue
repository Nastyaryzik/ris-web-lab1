<script setup>
// Шапка приложения. Живёт в App.vue СНАРУЖИ router-view,
// поэтому видна на всех маршрутах и не копируется в страницы.
// С ЛР11 показывает вошедшего пользователя и роль; меню учитывает права:
// «Создать» видно только преподавателю (студенту сервер всё равно ответит 403).
import { user, setUser } from '../userStore.js'
import { logout } from '../api/auth.js'
import { useRouter } from 'vue-router'

const router = useRouter()

async function onLogout() {
  try {
    await logout()
  } finally {
    setUser(null)
    router.push('/login')
  }
}
</script>

<template>
  <header class="app-header">
    <span class="app-title">Запись на консультацию</span>
    <nav class="screen-switch">
      <router-link to="/" custom v-slot="{ navigate, isActive }">
        <button type="button" :class="{ active: isActive }" @click="navigate">Список</button>
      </router-link>
      <router-link v-if="user?.role === 'Teacher'" to="/new" custom v-slot="{ navigate, isActive }">
        <button type="button" :class="{ active: isActive }" @click="navigate">Создать</button>
      </router-link>
      <router-link v-if="user?.isAdmin" to="/admin" custom v-slot="{ navigate, isActive }">
        <button type="button" :class="{ active: isActive }" @click="navigate">Администрирование</button>
      </router-link>
      <template v-if="user">
        <span class="user-badge">{{ user.name }} · {{ user.isAdmin ? 'администратор' : user.role === 'Teacher' ? 'преподаватель' : 'студент' }}</span>
        <button type="button" @click="onLogout">Выход</button>
      </template>
      <router-link v-else to="/login" custom v-slot="{ navigate, isActive }">
        <button type="button" :class="{ active: isActive }" @click="navigate">Вход</button>
      </router-link>
    </nav>
  </header>
</template>

<style scoped>
.user-badge {
  align-self: center;
  font-size: 0.9rem;
  color: #e6edf6;
}
</style>
