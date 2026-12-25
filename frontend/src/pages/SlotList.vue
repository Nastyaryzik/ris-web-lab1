<script setup>
import { ref, computed, onMounted } from 'vue'
import { items } from '../slotsStore.js'
import { user } from '../userStore.js'
import SlotTable from '../components/SlotTable.vue'
import { getSlots, bookSlot, changeStatus } from '../api/slots.js'
import { getDisciplines } from '../api/disciplines.js'

const screen = ref('loading')
const errorText = ref('')
const rowError = ref('')
const busyId = ref(null)
const disciplines = ref([])
const selectedDiscipline = ref('all')
const selectedStatus = ref('all')

const filteredItems = computed(() => items.value.filter(item => {
  const byDiscipline = selectedDiscipline.value === 'all' || item.disciplineId === Number(selectedDiscipline.value)
  const byStatus = selectedStatus.value === 'all' || item.status === selectedStatus.value
  return byDiscipline && byStatus
}))

async function load() {
  screen.value = 'loading'
  errorText.value = ''
  try {
    const [slots, disciplineList] = await Promise.all([getSlots(), getDisciplines()])
    items.value = slots
    disciplines.value = disciplineList
    screen.value = slots.length === 0 ? 'empty' : 'data'
  } catch (error) {
    errorText.value = error.status === 401
      ? 'Требуется вход. Откройте страницу «Вход».'
      : error.kind === 'network'
        ? 'Нет связи с сервером. Проверьте запуск API.'
        : `Не удалось загрузить данные (ошибка ${error.status ?? 'без статуса'}).`
    screen.value = 'error'
  }
}

async function onBook(slot) {
  await withRowAction(slot.id, async () => {
    // Назначение студента и смена статуса — два отдельных действия API.
    await bookSlot(slot.id, user.value.id)
    try {
      await changeStatus(slot.id, 'InProgress')
    } catch (error) {
      // Если подтверждение статуса не прошло, обновляем строку:
      // студент увидит кнопку «Подтвердить запись», а не повторное назначение.
      await load()
      throw error
    }
  })
}
async function onConfirmBooking(slot) {
  await withRowAction(slot.id, () => changeStatus(slot.id, 'InProgress'))
}
async function onCancelBooking(slot) {
  await withRowAction(slot.id, () => changeStatus(slot.id, 'New'))
}
async function onComplete(slot) {
  await withRowAction(slot.id, () => changeStatus(slot.id, 'Closed'))
}
async function onCancelSlot(slot) {
  await withRowAction(slot.id, () => changeStatus(slot.id, 'Cancelled'))
}

async function withRowAction(id, action) {
  rowError.value = ''
  busyId.value = id
  try {
    await action()
    await load()
  } catch (error) {
    rowError.value = error.kind === 'network' ? 'Нет связи с сервером.' : error.message
  } finally {
    busyId.value = null
  }
}

onMounted(load)
</script>

<template>
  <section>
    <div class="page-heading">
      <p class="eyebrow">КОНСУЛЬТАЦИИ · КГЭУ</p>
      <h1>Расписание консультаций</h1>
      <p class="page-description">Свободные часы преподавателей и ваши записи в одном месте.</p>
    </div>

    <p v-if="screen === 'loading'" class="hint">Загружаем расписание…</p>

    <div v-else-if="screen === 'empty'" class="empty-state">
      <div class="empty-icon">▦</div>
      <h2>Пока нет доступных слотов</h2>
      <p>Новые консультации появятся здесь, когда преподаватели добавят расписание.</p>
      <router-link v-if="user?.role === 'Teacher'" class="primary-link" to="/new">Создать первый слот</router-link>
    </div>

    <template v-else-if="screen === 'data'">
      <p v-if="rowError" class="form-error" role="alert">{{ rowError }}</p>
      <div class="filters">
        <label>
          <span>Дисциплина</span>
          <select v-model="selectedDiscipline">
            <option value="all">Все дисциплины</option>
            <option v-for="discipline in disciplines" :key="discipline.id" :value="String(discipline.id)">
              {{ discipline.name }}
            </option>
          </select>
        </label>
        <label v-if="user?.role === 'Teacher'">
          <span>Статус</span>
          <select v-model="selectedStatus">
            <option value="all">Все статусы</option>
            <option value="New">Свободен</option>
            <option value="InProgress">Записан</option>
            <option value="Closed">Проведена</option>
            <option value="Cancelled">Отменён</option>
          </select>
        </label>
      </div>

      <div v-if="filteredItems.length === 0" class="empty-state compact-empty">
        <h2>По выбранным условиям ничего не найдено</h2>
        <p>Измените фильтры, чтобы увидеть другие консультации.</p>
      </div>

      <SlotTable v-else :items="filteredItems" :disciplines="disciplines">
        <template #actions="{ item }">
          <button v-if="user?.role === 'Student' && item.status === 'New' && item.studentId === user.id"
            type="button" class="small-button primary-button" :disabled="busyId === item.id" @click="onConfirmBooking(item)">Подтвердить запись</button>
          <button v-else-if="user?.role === 'Student' && item.status === 'New'"
            type="button" class="small-button primary-button" :disabled="busyId === item.id" @click="onBook(item)">Записаться</button>
          <button v-else-if="user?.role === 'Student' && item.status === 'InProgress' && item.studentId === user.id"
            type="button" class="small-button secondary-button" :disabled="busyId === item.id" @click="onCancelBooking(item)">Отменить запись</button>
          <template v-if="user?.role === 'Teacher'">
            <button v-if="item.status === 'InProgress'" type="button" class="small-button primary-button"
              :disabled="busyId === item.id" @click="onComplete(item)">Проведена</button>
            <button v-if="item.status === 'New' || item.status === 'InProgress'" type="button" class="small-button danger-button"
              :disabled="busyId === item.id" @click="onCancelSlot(item)">Отменить слот</button>
          </template>
        </template>
      </SlotTable>
    </template>

    <div v-else class="empty-state">
      <h2>Не удалось загрузить расписание</h2>
      <p class="form-error" role="alert">{{ errorText }}</p>
      <button type="button" class="primary-button" @click="load">Повторить</button>
    </div>
  </section>
</template>
