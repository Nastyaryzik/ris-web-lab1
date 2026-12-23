<script setup>
import { ref } from 'vue'
import { user } from '../userStore.js'
import { createTeacher } from '../api/admin.js'

const form = ref({ name: '', login: '', password: '' })
const error = ref('')
const message = ref('')
const busy = ref(false)

async function submit() {
  error.value = ''
  message.value = ''
  busy.value = true
  try {
    const teacher = await createTeacher(form.value)
    message.value = 'Учётная запись преподавателя «' + teacher.name + '» создана. Логин: ' + teacher.login
    form.value = { name: '', login: '', password: '' }
  } catch (e) {
    error.value = e.message || 'Не удалось создать учётную запись'
  } finally {
    busy.value = false
  }
}
</script>

<template>
  <section>
    <div class="page-heading">
      <p class="eyebrow">УПРАВЛЕНИЕ ДОСТУПОМ</p>
      <h1>Панель администратора</h1>
      <p class="page-description">Создание учётных записей преподавателей. Студенты регистрируются самостоятельно на странице входа.</p>
    </div>
    <div v-if="!user?.isAdmin" class="page-card">
      <h2>Доступ запрещён</h2>
      <p class="form-error">Раздел доступен только администратору системы.</p>
    </div>
    <form v-else class="page-card slot-form admin-form" @submit.prevent="submit">
      <h2>Добавить преподавателя</h2>
      <label for="teacher-name">ФИО преподавателя</label>
      <input id="teacher-name" v-model="form.name" required minlength="2" maxlength="200" autocomplete="name">
      <label for="teacher-login">Логин</label>
      <input id="teacher-login" v-model="form.login" required minlength="3" maxlength="100" autocomplete="off">
      <label for="teacher-password">Временный пароль (не менее 8 символов)</label>
      <input id="teacher-password" v-model="form.password" type="password" required minlength="8" autocomplete="new-password">
      <p v-if="error" class="form-error" role="alert">{{ error }}</p>
      <p v-if="message" class="success-message" role="status">{{ message }}</p>
      <button class="primary-button" type="submit" :disabled="busy">{{ busy ? 'Создаём…' : 'Создать аккаунт преподавателя' }}</button>
    </form>
  </section>
</template>

<style scoped>
.admin-form { max-width: 560px; }
.success-message { color: #027a48; font-weight: 600; }
</style>
