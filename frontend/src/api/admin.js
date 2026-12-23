import { ApiError } from './slots.js'

const baseUrl = import.meta.env.VITE_API_BASE_URL

export async function createTeacher(payload) {
  let response
  try {
    response = await fetch(baseUrl + '/api/admin/teachers', {
      method: 'POST', credentials: 'include',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    })
  } catch { throw new ApiError('Нет связи с сервером', 'network') }
  if (!response.ok) {
    let message = 'Ошибка сервера: ' + response.status
    try { message = (await response.json()).detail || message } catch {}
    throw new ApiError(message, 'http', response.status)
  }
  return response.json()
}
