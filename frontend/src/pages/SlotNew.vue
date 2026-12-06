<script setup>
// Страница создания слота (преподаватель). Преподаватель берётся из сессии —
// поле teacherId из тела запроса больше не нужно (ЛР11): слот создаётся
// от имени вошедшего. id, number и status назначает сервер.
import { ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { createSlot, setForce500 } from '../api/slots.js'

const router = useRouter()

const form = ref({
  dateTime: '',
  disciplineId: 0
})

const errors = ref({})
const formError = ref('')
const isSubmitting = ref(false)

// Учебный флаг для демонстрации отказа 500 в режиме mock (ЛР6, шаг G).
const force500 = ref(false)
watch(force500, (value) => setForce500(value))

function validate() {
  const next = {}
  let ok = true

  const dt = new Date(form.value.dateTime)
  if (!form.value.dateTime || Number.isNaN(dt.getTime())) {
    next.dateTime = 'Укажите дату и время консультации'
    ok = false
  } else if (dt.getTime() <= Date.now()) {
    next.dateTime = 'Дата и время должны быть в будущем'
    ok = false
  }

  if (!Number.isInteger(form.value.disciplineId) || form.value.disciplineId <= 0) {
    next.disciplineId = 'Дисциплина: целое число больше нуля'
    ok = false
  }

  errors.value = next
  return ok
}

async function onCreate() {
  if (!validate()) return          // клиентская проверка: отказ до запроса
  if (isSubmitting.value) return   // защита от двойного submit

  isSubmitting.value = true
  formError.value = ''
  try {
    // Созданный объект берём целиком из ответа: id, number, status: 'New'
    await createSlot({
      dateTime: form.value.dateTime,
      disciplineId: form.value.disciplineId
    })
    form.value = { dateTime: '', disciplineId: 0 }
    router.push('/')               // список заново загрузится при входе на '/'
  } catch (e) {
    formError.value = e.kind === 'network'
      ? 'Нет связи с сервером'
      : e.status === 401
        ? 'Требуется вход'
        : e.status === 403
          ? 'Слоты создаёт преподаватель'
          : e.status === 400
            ? 'Проверьте поля формы'
            : 'Сервер не смог обработать запрос'
  } finally {
    isSubmitting.value = false     // кнопка разблокируется при любом исходе
  }
}
</script>

<template>
  <section>
    <h1>Новый слот консультации</h1>
    <form @submit.prevent="onCreate">
      <label for="dateTime">Дата и время консультации</label>
      <input id="dateTime" name="dateTime" type="datetime-local" v-model="form.dateTime" autofocus>
      <p class="field-error" role="alert">{{ errors.dateTime }}</p>

      <label for="disciplineId">Дисциплина (id из справочника)</label>
      <input id="disciplineId" name="disciplineId" type="number" min="1" v-model.number="form.disciplineId">
      <p class="field-error" role="alert">{{ errors.disciplineId }}</p>

      <label class="dev-flag">
        <input type="checkbox" v-model="force500">
        учебный флаг mock: force500 → «сервер» отвечает 500
      </label>

      <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём…' : 'Создать' }}
      </button>
    </form>
  </section>
</template>

<style scoped>
.dev-flag {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-weight: 400;
  font-size: 0.9rem;
  color: #5b6472;
  margin-top: 0.8rem;
}

.dev-flag input {
  width: 1rem;
  height: 1rem;
}
</style>
