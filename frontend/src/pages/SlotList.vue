<script setup>
// Страница списка. Загружает данные асинхронно через API-модуль и показывает
// ровно одно из четырёх состояний: loading / empty / data / error.
// С ЛР11 список требует входа (гость получает 401), вид зависит от роли:
// студент записывается на свободные слоты и отменяет свою запись,
// преподаватель отмечает проведённой и отменяет свои слоты.
// Весь пользовательский текст выводится интерполяцией {{ }} — не v-html:
// даже строка со script-тегом покажется текстом, alert не выполнится (ЛР11 §6).
import { ref, onMounted } from 'vue'
import { items } from '../slotsStore.js'
import { user } from '../userStore.js'
import SlotTable from '../components/SlotTable.vue'
import { getSlots, bookSlot, changeStatus } from '../api/slots.js'

const screen = ref('loading')
const errorText = ref('')
const rowError = ref('')
const busyId = ref(null)

async function load() {
  screen.value = 'loading'
  try {
    const data = await getSlots()
    items.value = data
    screen.value = data.length === 0 ? 'empty' : 'data'
  } catch (e) {
    if (e.status === 401) {
      errorText.value = 'Требуется вход. Откройте страницу «Вход».'
    } else if (e.kind === 'network') {
      errorText.value = 'Нет связи с сервером. Проверьте, что API запущен, или включите mock (VITE_USE_MOCK=true).'
    } else {
      errorText.value = `Не удалось загрузить слоты (ошибка ${e.status ?? 'без статуса'}).`
    }
    screen.value = 'error'
  }
}

// Записаться на свободный слот (студент; studentId — свой id)
async function onBook(slot) {
  await withRowAction(slot.id, () => bookSlot(slot.id, user.value.id))
}

// Отменить свою запись: InProgress → New (студент отвязывается)
async function onCancelBooking(slot) {
  await withRowAction(slot.id, () => changeStatus(slot.id, 'New'))
}

// Консультация проведена (преподаватель, свой слот): InProgress → Closed
async function onComplete(slot) {
  await withRowAction(slot.id, () => changeStatus(slot.id, 'Closed'))
}

// Отменить слот (преподаватель, свой): New/InProgress → Cancelled
async function onCancelSlot(slot) {
  await withRowAction(slot.id, () => changeStatus(slot.id, 'Cancelled'))
}

async function withRowAction(id, action) {
  rowError.value = ''
  busyId.value = id
  try {
    await action()
    await load() // заново загружаем список после изменения
  } catch (e) {
    rowError.value = e.kind === 'network' ? 'Нет связи с сервером' : e.message
  } finally {
    busyId.value = null
  }
}

onMounted(load)
</script>

<template>
  <section>
    <h1>Слоты консультаций</h1>

    <!-- Состояния взаимоисключающие: v-if / v-else-if / v-else -->
    <p v-if="screen === 'loading'">Загрузка…</p>

    <div v-else-if="screen === 'empty'" class="empty-state">
      <p>Записей пока нет.</p>
      <router-link v-if="user?.role === 'Teacher'" to="/new">Создать первый слот</router-link>
    </div>

    <template v-else-if="screen === 'data'">
      <p v-if="rowError" class="form-error" role="alert">{{ rowError }}</p>
      <SlotTable :items="items">
        <template #actions="{ item }">
          <!-- Студент: запись на свободный слот -->
          <button
            v-if="user?.role === 'Student' && item.status === 'New'"
            type="button" :disabled="busyId === item.id" @click="onBook(item)">Записаться</button>

          <!-- Студент: отмена своей записи -->
          <button
            v-else-if="user?.role === 'Student' && item.status === 'InProgress' && item.studentId === user.id"
            type="button" :disabled="busyId === item.id" @click="onCancelBooking(item)">Отменить запись</button>

          <!-- Преподаватель: провести свою консультацию -->
          <button
            v-if="user?.role === 'Teacher' && item.status === 'InProgress'"
            type="button" :disabled="busyId === item.id" @click="onComplete(item)">Проведена</button>

          <!-- Преподаватель: отменить свой слот -->
          <button
            v-if="user?.role === 'Teacher' && (item.status === 'New' || item.status === 'InProgress')"
            type="button" :disabled="busyId === item.id" @click="onCancelSlot(item)">Отменить слот</button>
        </template>
      </SlotTable>
      <p class="hint">Названия дисциплин будут подтягиваться из справочника после настройки БД (ЛР10).</p>
    </template>

    <div v-else class="empty-state">
      <p class="form-error">{{ errorText }}</p>
      <button type="button" @click="load">Повторить</button>
    </div>
  </section>
</template>
