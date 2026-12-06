// API-модуль: страницы знают только функции этого файла (и auth.js).
// Они не знают URL и не импортируют mock напрямую — источник данных один здесь.
import * as mock from './mockSlots.js'

// Переключатель источника данных: true — учебный mock, false — настоящий fetch.
// Управляется через .env: VITE_USE_MOCK=false → работа с реальным API.
const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'

const baseUrl = import.meta.env.VITE_API_BASE_URL

// kind: 'http' — сервер ответил кодом отказа (400/401/403/404/409/500...);
// 'network' — ответа нет вообще (API не запущен, неверный URL, нет сети).
// Сетевую ошибку НЕ подменяем кодом 500.
export class ApiError extends Error {
  constructor(message, kind, status = null) {
    super(message)
    this.name = 'ApiError'
    this.kind = kind
    this.status = status
  }
}

async function request(path, options) {
  let response
  try {
    // credentials: 'include' — cookie сессии ЛР11 уходит с каждым запросом
    response = await fetch(`${baseUrl}${path}`, { credentials: 'include', ...options })
  } catch {
    throw new ApiError('Нет связи с сервером', 'network')
  }
  if (!response.ok) {
    let detail = `Сервер ответил ошибкой ${response.status}`
    try {
      const problem = await response.json()
      if (problem?.detail) detail = problem.detail
    } catch {
      // тело не JSON — оставляем общий текст
    }
    throw new ApiError(detail, 'http', response.status)
  }
  return response.status === 204 ? null : await response.json()
}

export async function getSlots() {
  if (USE_MOCK) {
    const res = await mock.getSlots()
    if (!res.ok) throw new ApiError(res.data?.message ?? 'Ошибка mock', 'http', res.status)
    return res.data
  }
  return request('/api/slots', { method: 'GET' })
}

export async function createSlot(body) {
  if (USE_MOCK) {
    const res = await mock.createSlot(body)
    if (!res.ok) throw new ApiError(res.data?.message ?? 'Ошибка mock', 'http', res.status)
    return res.data
  }
  return request('/api/slots', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  })
}

// PATCH /api/slots/{id}/student — записаться на слот (студент, только себя)
export async function bookSlot(id, studentId) {
  if (USE_MOCK) {
    const res = await mock.bookSlot(id, studentId)
    if (!res.ok) throw new ApiError(res.data?.message ?? 'Ошибка mock', 'http', res.status)
    return res.data
  }
  return request(`/api/slots/${id}/student`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ studentId })
  })
}

// PATCH /api/slots/{id}/status — сменить статус (права проверяет сервер)
export async function changeStatus(id, status) {
  if (USE_MOCK) {
    const res = await mock.changeStatus(id, status)
    if (!res.ok) throw new ApiError(res.data?.message ?? 'Ошибка mock', 'http', res.status)
    return res.data
  }
  return request(`/api/slots/${id}/status`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ status })
  })
}

// Мост для учебного флага force500 (демо отказа 500 в режиме mock).
// Страницы вызывают его, но сам mock напрямую не импортируют.
export function setForce500(value) {
  mock.mockFlags.force500 = value
}
