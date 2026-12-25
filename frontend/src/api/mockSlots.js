// Учебный mock сервера: повторяет структуру HTTP-ответов, роли и проверки API.
import { getMockUser } from './mockAuth.js'

const LATENCY_MS = 500
const slots = []
let nextId = 1

export const mockFlags = { force500: false }

function delay(ms) {
  return new Promise(resolve => setTimeout(resolve, ms))
}

function makeNumber(id) {
  return `CON-${new Date().getFullYear()}-${String(id).padStart(3, '0')}`
}

function validate(body) {
  const problems = []
  const start = new Date(body?.dateTime ?? '')
  const end = new Date(body?.endDateTime ?? '')
  if (!body?.dateTime || Number.isNaN(start.getTime())) problems.push('dateTime: укажите корректное начало')
  else if (start.getTime() <= Date.now()) problems.push('dateTime: начало должно быть в будущем')
  if (!body?.endDateTime || Number.isNaN(end.getTime())) problems.push('endDateTime: укажите корректное окончание')
  else if (!Number.isNaN(start.getTime()) && end.getTime() <= start.getTime()) problems.push('endDateTime: окончание должно быть позже начала')
  if (typeof body?.description !== 'string' || body.description.trim().length < 10 || body.description.trim().length > 500) {
    problems.push('description: от 10 до 500 символов')
  }
  if (!Number.isInteger(body?.disciplineId) || ![1, 2, 3, 4].includes(body.disciplineId)) {
    problems.push('disciplineId: выберите существующую дисциплину из справочника')
  }
  return problems
}

export async function getSlots() {
  await delay(LATENCY_MS)
  const user = getMockUser()
  if (!user) return { ok: false, status: 401, data: { message: 'Войдите в систему, чтобы работать со слотами' } }
  if (mockFlags.force500) return { ok: false, status: 500, data: { message: 'Учебная ошибка 500' } }
  const visible = user.role === 'Teacher'
    ? slots.filter(s => s.teacherId === user.id)
    : slots.filter(s => s.studentId === user.id || (s.status === 'New' && s.studentId === null && new Date(s.dateTime).getTime() > Date.now()))
  return { ok: true, status: 200, data: visible.map(s => ({ ...s })) }
}

export async function bookSlot(id, studentId) {
  await delay(LATENCY_MS)
  const user = getMockUser()
  if (!user) return { ok: false, status: 401, data: { message: 'Войдите в систему, чтобы записаться на консультацию' } }
  if (user.role !== 'Student' || studentId !== user.id) return { ok: false, status: 403, data: { message: 'Записаться можно только от имени текущего студента' } }
  if (mockFlags.force500) return { ok: false, status: 500, data: { message: 'Учебная ошибка 500' } }
  const slot = slots.find(s => s.id === id)
  if (!slot) return { ok: false, status: 404, data: { message: `Слот ${id} не найден` } }
  if (slot.status !== 'New' || slot.studentId !== null) return { ok: false, status: 409, data: { message: `Слот ${slot.number} уже занят или недоступен` } }
  if (new Date(slot.dateTime).getTime() <= Date.now()) return { ok: false, status: 409, data: { message: `Время записи на слот ${slot.number} уже прошло` } }
  slot.studentId = studentId
  // Назначение не меняет статус: это отдельный PATCH /status.
  return { ok: true, status: 200, data: { ...slot } }
}

export async function changeStatus(id, status) {
  await delay(LATENCY_MS)
  const user = getMockUser()
  if (!user) return { ok: false, status: 401, data: { message: 'Войдите в систему, чтобы изменить слот' } }
  if (mockFlags.force500) return { ok: false, status: 500, data: { message: 'Учебная ошибка 500' } }
  const slot = slots.find(s => s.id === id)
  if (!slot) return { ok: false, status: 404, data: { message: `Слот ${id} не найден` } }
  if (user.role === 'Teacher' && slot.teacherId !== user.id) return { ok: false, status: 403, data: { message: 'Преподаватель меняет статус только своих слотов' } }
  if (user.role === 'Student' && (slot.studentId !== user.id || !['InProgress', 'New'].includes(status))) return { ok: false, status: 403, data: { message: 'Студент может изменить статус только собственной записи' } }
  if (user.role !== 'Teacher' && user.role !== 'Student') return { ok: false, status: 403, data: { message: 'Роль не позволяет менять статус слота' } }
  const allowed = { New: ['InProgress', 'Cancelled'], InProgress: ['Closed', 'Cancelled', 'New'], Closed: [], Cancelled: [] }
  if (status === 'InProgress' && user.role !== 'Student') return { ok: false, status: 409, data: { message: 'Статус InProgress устанавливает записавшийся студент' } }
  if (!allowed[slot.status].includes(status)) return { ok: false, status: 409, data: { message: `Переход ${slot.status} → ${status} запрещён правилами процесса` } }
  if (slot.status === 'InProgress' && status === 'New') slot.studentId = null
  slot.status = status
  return { ok: true, status: 200, data: { ...slot } }
}

export async function createSlot(body) {
  await delay(LATENCY_MS)
  const user = getMockUser()
  if (!user) return { ok: false, status: 401, data: { message: 'Войдите в систему, чтобы работать со слотами' } }
  if (user.role !== 'Teacher') return { ok: false, status: 403, data: { message: 'Слоты создаёт преподаватель' } }
  if (mockFlags.force500) return { ok: false, status: 500, data: { message: 'Учебная ошибка 500' } }
  const problems = validate(body)
  if (problems.length) return { ok: false, status: 400, data: { message: 'Проверьте поля формы', errors: problems } }
  const created = {
    id: nextId,
    number: makeNumber(nextId),
    dateTime: body.dateTime,
    endDateTime: body.endDateTime,
    description: body.description.trim(),
    disciplineId: body.disciplineId,
    teacherId: user.id,
    studentId: null,
    status: 'New'
  }
  nextId += 1
  slots.push(created)
  return { ok: true, status: 201, data: { ...created } }
}
