// API-модуль входа: страницы знают только login / logout / getMe.
import * as mock from './mockAuth.js'
import { ApiError } from './slots.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const baseUrl = import.meta.env.VITE_API_BASE_URL

async function request(path, options) {
  let response
  try {
    // credentials: 'include' — без этого браузер не пошлёт cookie сессии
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
  return response.json()
}

export async function login(loginValue, password) {
  if (USE_MOCK) {
    const res = await mock.mockLogin(loginValue, password)
    if (!res.ok) throw new ApiError(res.data?.message ?? 'Ошибка mock', 'http', res.status)
    return res.data
  }
  return request('/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ login: loginValue, password })
  })
}

export async function registerStudent(name, loginValue, password) {
  if (USE_MOCK) throw new ApiError('Регистрация доступна только при подключении к серверу', 'http', 400)
  return request('/api/auth/register-student', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ name, login: loginValue, password })
  })
}

export async function logout() {
  if (USE_MOCK) {
    await mock.mockLogout()
    return
  }
  await request('/api/auth/logout', { method: 'POST' })
}

export async function getMe() {
  if (USE_MOCK) {
    const res = await mock.mockMe()
    if (!res.ok) throw new ApiError(res.data?.message ?? 'Ошибка mock', 'http', res.status)
    return res.data
  }
  return request('/api/auth/me', { method: 'GET' })
}
