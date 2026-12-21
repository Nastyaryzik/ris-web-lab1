<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { createSlot } from '../api/slots.js'
import { getDisciplines } from '../api/disciplines.js'

const router = useRouter()
const disciplines = ref([])
const loadingDisciplines = ref(true)
const disciplineError = ref('')
const form = ref({ dateTime: '', disciplineId: '' })
const errors = ref({})
const formError = ref('')
const isSubmitting = ref(false)

onMounted(async () => {
  try {
    disciplines.value = await getDisciplines()
  } catch (error) {
    disciplineError.value = error.status === 401
      ? 'Войдите в систему, чтобы создать слот.'
      : 'Не удалось загрузить справочник дисциплин. Проверьте подключение к API.'
  } finally {
    loadingDisciplines.value = false
  }
})

function validate() {
  const next = {}
  const date = new Date(form.value.dateTime)

  if (!form.value.dateTime || Number.isNaN(date.getTime())) {
    next.dateTime = 'Укажите дату и время консультации.'
  } else if (date.getTime() <= Date.now()) {
    next.dateTime = 'Дата и время должны быть в будущем.'
  }

  const disciplineId = Number(form.value.disciplineId)
  if (!Number.isInteger(disciplineId) || !disciplines.value.some(d => d.id === disciplineId)) {
    next.disciplineId = 'Выберите дисциплину из списка.'
  }

  errors.value = next
  return Object.keys(next).length === 0
}

async function onCreate() {
  if (isSubmitting.value || !validate()) return

  isSubmitting.value = true
  formError.value = ''
  try {
    await createSlot({
      dateTime: new Date(form.value.dateTime).toISOString(),
      disciplineId: Number(form.value.disciplineId)
    })
    router.push('/')
  } catch (error) {
    formError.value = error.kind === 'network'
      ? 'Нет связи с сервером. Проверьте, что API запущен.'
      : error.status === 401
        ? 'Сессия завершилась. Войдите снова.'
        : error.status === 403
          ? 'Создавать слоты может только преподаватель.'
          : error.status === 400
            ? 'Проверьте дату и выбранную дисциплину.'
            : 'Не удалось создать слот. Попробуйте ещё раз.'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section class="page-card">
    <div class="page-heading">
      <p class="eyebrow">РАСПИСАНИЕ КОНСУЛЬТАЦИЙ</p>
      <h1>Создание слота</h1>
      <p class="page-description">Выберите дисциплину и удобное время консультации.</p>
    </div>

    <p v-if="loadingDisciplines" class="hint">Загружаем дисциплины…</p>
    <p v-else-if="disciplineError" class="form-error" role="alert">{{ disciplineError }}</p>

    <form v-else @submit.prevent="onCreate" class="slot-form">
      <label for="dateTime">Дата и время</label>
      <input id="dateTime" name="dateTime" type="datetime-local" v-model="form.dateTime" required>
      <p class="field-error" role="alert">{{ errors.dateTime }}</p>

      <label for="disciplineId">Дисциплина</label>
      <select id="disciplineId" name="disciplineId" v-model="form.disciplineId" required>
        <option value="" disabled>Выберите дисциплину</option>
        <option v-for="discipline in disciplines" :key="discipline.id" :value="String(discipline.id)">
          {{ discipline.name }}
        </option>
      </select>
      <p class="field-error" role="alert">{{ errors.disciplineId }}</p>

      <p v-if="formError" class="form-error" role="alert">{{ formError }}</p>

      <div class="form-actions">
        <button type="submit" class="primary-button" :disabled="isSubmitting || disciplines.length === 0">
          {{ isSubmitting ? 'Создаём…' : 'Создать слот' }}
        </button>
        <button type="button" class="secondary-button" @click="router.push('/')">Отмена</button>
      </div>
    </form>
  </section>
</template>
