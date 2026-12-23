<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { createSlot } from '../api/slots.js'
import { getDisciplines } from '../api/disciplines.js'

const router = useRouter()
const disciplines = ref([])
const loadingDisciplines = ref(true)
const disciplineError = ref('')
const form = ref({ dateTime: '', endDateTime: '', description: '', disciplineId: '' })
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
  const start = new Date(form.value.dateTime)
  const end = new Date(form.value.endDateTime)

  if (!form.value.dateTime || Number.isNaN(start.getTime())) {
    next.dateTime = 'Укажите дату и время начала консультации.'
  } else if (start.getTime() <= Date.now()) {
    next.dateTime = 'Начало консультации должно быть в будущем.'
  }

  if (!form.value.endDateTime || Number.isNaN(end.getTime())) {
    next.endDateTime = 'Укажите дату и время окончания консультации.'
  } else if (!Number.isNaN(start.getTime()) && end.getTime() <= start.getTime()) {
    next.endDateTime = 'Окончание должно быть позже начала.'
  }

  if (form.value.description.trim().length < 10) {
    next.description = 'Описание должно содержать не менее 10 символов.'
  } else if (form.value.description.trim().length > 500) {
    next.description = 'Описание не должно превышать 500 символов.'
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
      endDateTime: new Date(form.value.endDateTime).toISOString(),
      description: form.value.description.trim(),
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
            ? 'Проверьте даты, описание и выбранную дисциплину.'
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
      <p class="page-description">Укажите дисциплину, время и краткое описание консультации.</p>
    </div>

    <p v-if="loadingDisciplines" class="hint">Загружаем дисциплины…</p>
    <p v-else-if="disciplineError" class="form-error" role="alert">{{ disciplineError }}</p>

    <form v-else @submit.prevent="onCreate" class="slot-form">
      <label for="dateTime">Дата и время начала</label>
      <input id="dateTime" name="dateTime" type="datetime-local" v-model="form.dateTime" required>
      <p class="field-error" role="alert">{{ errors.dateTime }}</p>

      <label for="endDateTime">Дата и время окончания</label>
      <input id="endDateTime" name="endDateTime" type="datetime-local" v-model="form.endDateTime" required>
      <p class="field-error" role="alert">{{ errors.endDateTime }}</p>

      <label for="disciplineId">Дисциплина</label>
      <select id="disciplineId" name="disciplineId" v-model="form.disciplineId" required>
        <option value="" disabled>Выберите дисциплину</option>
        <option v-for="discipline in disciplines" :key="discipline.id" :value="String(discipline.id)">
          {{ discipline.name }}
        </option>
      </select>
      <p class="field-error" role="alert">{{ errors.disciplineId }}</p>

      <label for="description">Описание консультации</label>
      <textarea id="description" name="description" v-model="form.description"
        maxlength="500" minlength="10" rows="4" required
        placeholder="Например: разбор лабораторной работы и ответы на вопросы по теме." />
      <p class="field-error" role="alert">{{ errors.description }}</p>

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
