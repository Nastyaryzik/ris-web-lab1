<script setup>
// Каркас приложения: шапка снаружи router-view (видна на всех маршрутах).
// При старте восстанавливаем сессию: GET /api/auth/me — кто вошёл (после F5).
import { onMounted } from 'vue'
import AppHeader from './components/AppHeader.vue'
import { getMe } from './api/auth.js'
import { setUser } from './userStore.js'

onMounted(async () => {
  try {
    // Восстановление сессии после перезагрузки страницы
    setUser(await getMe())
  } catch {
    setUser(null) // гость
  }
})
</script>

<template>
  <AppHeader />
  <main>
    <!-- router-view подставляет страницу текущего маршрута (/ , /new , /login) -->
    <router-view />
  </main>
</template>
