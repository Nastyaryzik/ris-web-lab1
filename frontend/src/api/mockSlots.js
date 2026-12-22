// Учебный mock сервера: повторяет структуру HTTP-ответов (ok/status/data),
// но реализован в JavaScript и без настоящих HTTP-запросов.
// Задержка ~500 мс нужна, чтобы UI успел показать «Загрузка…»
// и заблокированную кнопку. С ЛР11 mock требует входа и знает роли —
// как настоящий сервер.
import { getMockUser } from './mockAuth.js'

const LATENCY_MS = 500

// Учебное хранилище mock. Стартует пустым, чтобы было видно состояние
// «Записей пока нет»; созданные записи живут до перезагрузки страницы.
const slots = []
let nextId = 1

// Учебные флаги: force500 = true → «сервер» отвечает 500 (демо отказа).
export const mockFlags = {
  force500: false
}

function delay(ms) {
  return new Promise((resolve) => setTimeout(resolve, ms))
}

// Серверный номер слота из контракта темы: CON-2026-001
function makeNumber(id) {
  return `CON-${new Date().getFullYear()}-${String(id).padStart(3, '0')}`
}

function validate(body) {
  const problems = []
  const dt = new Date(body?.dateTime ?? '')
  if (!body?.dateTime || Number.isNaN(dt.getTime())) {
    problems.push('dateTime: обязателен и должен быть корректной датой')
  } else if (dt.getTime() <= Date.now()) {
    problems.push('dateTime: дата и время должны быть в будущем')
  }
  if (!Number.isInteger(body?.disciplineId) || ![1, 2, 3, 4].includes(body.disciplineId)) {
    problems.push('disciplineId: выберите существующую дисциплину из справочника')
  }
  return problems
}

export async function getSlots() {
  await delay(LATENCY_MS)
  const user = getMockUser()
  if (!user) {
    // Как настоящий сервер: без входа список недоступен (401)
    return { ok: false, status: 401, data: { message: 'Войдите в систему, чтобы работать со слотами' } }
  }
  if (mockFlags.force500) {
    return { ok: false, status: 500, data: { message: 'Учебная ошибка 500' } }
  }
  // Преподаватель видит только свои слоты, студент — свободные и свои записи
  let visible = slots
  if (user.role === 'Teacher') {
    visible = slots.filter((s) => s.teacherId === user.id)
  } else {
    visible = slots.filter((s) => s.status === 'New' || s.studentId === user.id)
  }
  // Отдаём копии: страницы не должны мутировать хранилище mock напрямую.
  return { ok: true, status: 200, data: visible.map((s) => ({ ...s })) }
}

// Мост для учебного флага force500 (демо отказа 500 в режиме mock).
export async function bookSlot(id, studentId) {
  await delay(LATENCY_MS)
  const user = getMockUser()
  if (!user) {
    return { ok: false, status: 401, data: { message: 'Войдите в систему, чтобы записаться на консультацию' } }
  }
  if (user.role !== 'Student' || studentId !== user.id) {
    return { ok: false, status: 403, data: { message: 'Записаться можно только от имени текущего студента' } }
  }
  if (mockFlags.force500) {
    return { ok: false, status: 500, data: { message: 'Учебная ошибка 500' } }
  }
  const slot = slots.find((s) => s.id === id)
  if (!slot) {
    return { ok: false, status: 404, data: { message: `Слот ${id} не найден` } }
  }
  if (slot.status !== 'New') {
    return { ok: false, status: 409, data: { message: `Слот ${slot.number} не свободен (статус ${slot.status})` } }
  }
  slot.studentId = studentId
  slot.status = 'InProgress'
  return { ok: true, status: 200, data: { ...slot } }
}

export async function changeStatus(id, status) {
  await delay(LATENCY_MS)
  const user = getMockUser()
  if (!user) {
    return { ok: false, status: 401, data: { message: 'Войдите в систему, чтобы изменить слот' } }
  }
  if (mockFlags.force500) {
    return { ok: false, status: 500, data: { message: 'Учебная ошибка 500' } }
  }
  const slot = slots.find((s) => s.id === id)
  if (!slot) {
    return { ok: false, status: 404, data: { message: `Слот ${id} не найден` } }
  }
  if (user.role === 'Teacher' && slot.teacherId !== user.id) {
    return { ok: false, status: 403, data: { message: 'Преподаватель меняет статус только своих слотов' } }
  }
  if (user.role === 'Student') {
    if (slot.studentId !== user.id || status !== 'New') {
      return { ok: false, status: 403, data: { message: 'Студент может отменить только собственную запись' } }
    }
  } else if (user.role !== 'Teacher') {
    return { ok: false, status: 403, data: { message: 'Роль не позволяет менять статус слота' } }
  }
  const allowed = {
    New: ['Cancelled'],
    InProgress: ['Closed', 'Cancelled', 'New'],
    Closed: [],
    Cancelled: []
  }
  if (status === 'InProgress') {
    return { ok: false, status: 409, data: { message: 'Статус InProgress задаётся только через запись студента' } }
  }
  if (!allowed[slot.status].includes(status)) {
    return { ok: false, status: 409, data: { message: `Переход ${slot.status} → ${status} запрещён правилами процесса` } }
  }
  if (slot.status === 'InProgress' && status === 'New') {
    slot.studentId = null // отмена записи: студент отвязывается
  }
  slot.status = status
  return { ok: true, status: 200, data: { ...slot } }
}

export async function createSlot(body) {
  await delay(LATENCY_MS)
  const user = getMockUser()
  if (!user) {
    return { ok: false, status: 401, data: { message: 'Войдите в систему, чтобы работать со слотами' } }
  }
  if (user.role !== 'Teacher') {
    return { ok: false, status: 403, data: { message: 'Слоты создаёт преподаватель' } }
  }
  if (mockFlags.force500) {
    return { ok: false, status: 500, data: { message: 'Учебная ошибка 500' } }
  }
  const problems = validate(body)
  if (problems.length > 0) {
    return { ok: false, status: 400, data: { message: 'Проверьте поля формы', errors: problems } }
  }
  // id, number, teacherId (из вошедшего пользователя) и status назначает «сервер».
  const created = {
    id: nextId,
    number: makeNumber(nextId),
    dateTime: body.dateTime,
    disciplineId: body.disciplineId,
    teacherId: user.id,
    studentId: null,
    status: 'New'
  }
  nextId += 1
  slots.push(created)
  return { ok: true, status: 201, data: { ...created } }
}
