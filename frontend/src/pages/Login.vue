<script setup>
// Страница входа (ЛР11): POST /api/auth/login, при успехе пользователь
// сохраняется в userStore и происходит переход на список.
// Сообщение об ошибке выводит введённый логин обычной интерполяцией {{}},
// что безопасно: Vue экранирует HTML, <script> в логине будет виден текстом.
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/auth.js'
import { setUser } from '../userStore.js'

const router = useRouter()

const form = ref({ login: '', password: '' })
const errorMessage = ref('')
const isSubmitting = ref(false)

async function onSubmit() {
  if (isSubmitting.value) return
  isSubmitting.value = true
  errorMessage.value = ''
  try {
    const me = await login(form.value.login, form.value.password)
    setUser(me)
    form.value = { login: '', password: '' }
    router.push('/')
  } catch (e) {
    errorMessage.value = e.kind === 'network'
      ? 'Нет связи с сервером'
      : e.status === 401
        ? `Неверный логин или пароль (проверьте логин "${form.value.login}")`
        : 'Сервер не смог обработать запрос'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section>
    <h1>Вход</h1>
    <form class="login-form" @submit.prevent="onSubmit">
      <label for="login">Логин</label>
      <input id="login" name="login" type="text" autocomplete="username" v-model="form.login" autofocus>
      <p class="field-error" role="alert">{{ errorMessage }}</p>

      <label for="password">Пароль</label>
      <input id="password" name="password" type="password" autocomplete="current-password" v-model="form.password">

      <button class="primary-button login-submit" type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Входим…' : 'Войти' }}
      </button>
    </form>

    <div class="hint-box">
      <p class="hint">Учебные учётки (см. README):</p>
      <ul class="hint">
        <li>преподаватель: <code>smirnova</code> / <code>teacher123</code></li>
        <li>студент: <code>kalosha</code> / <code>student123</code></li>
      </ul>
    </div>
  </section>
</template>

<style scoped>
.login-form {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  gap: 8px;
}

.login-form input {
  width: 100%;
}

.login-submit {
  min-width: 112px;
  min-height: 44px;
  margin-top: 2px;
  padding: 11px 24px;
  border: 0;
  border-radius: 10px;
  background: #4f46e5;
  color: #fff;
  font: inherit;
  font-weight: 700;
  box-shadow: 0 2px 5px rgba(79, 70, 229, .18);
  transition: background .18s ease, box-shadow .18s ease, transform .18s ease;
}

.login-submit:hover:not(:disabled) {
  background: #3730a3;
  box-shadow: 0 4px 10px rgba(79, 70, 229, .24);
  transform: translateY(-1px);
}

.login-submit:focus-visible {
  outline: 3px solid rgba(79, 70, 229, .28);
  outline-offset: 3px;
}

.login-submit:active:not(:disabled) {
  transform: translateY(0);
}

.login-submit:disabled {
  opacity: .65;
  cursor: wait;
}

.hint-box {
  margin-top: 1rem;
}

code {
  background: #eef2f7;
  padding: 0.1rem 0.35rem;
  border-radius: 4px;
}
</style>
