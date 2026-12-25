<script setup>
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
      <template v-if="user">
        <span class="user-badge">{{ user.name }} · {{ user.role === 'Teacher' ? 'преподаватель' : 'студент' }}</span>
        <button type="button" @click="onLogout">Выход</button>
      </template>
      <router-link v-else to="/login" custom v-slot="{ navigate, isActive }">
        <button type="button" :class="{ active: isActive }" @click="navigate">Вход</button>
      </router-link>
    </nav>
  </header>
</template>

<style scoped>
.user-badge { align-self: center; font-size: 0.9rem; color: #e6edf6; }
</style>
