// Единый источник справочника дисциплин для формы и фильтра списка.
import { ApiError } from './slots.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const baseUrl = import.meta.env.VITE_API_BASE_URL

const mockDisciplines = [
  { id: 1, name: 'Веб-программирование' },
  { id: 2, name: 'Базы данных' },
  { id: 3, name: 'Операционные системы' },
  { id: 4, name: 'Информационная безопасность' }
]

export async function getDisciplines() {
  if (USE_MOCK) return mockDisciplines.map((item) => ({ ...item }))

  let response
  try {
    response = await fetch(`${baseUrl}/api/disciplines`, {
      method: 'GET',
      credentials: 'include'
    })
  } catch {
    throw new ApiError('Нет связи с сервером', 'network')
  }

  if (!response.ok) {
    let detail = `Сервер ответил ошибкой ${response.status}`
    try {
      const problem = await response.json()
      if (problem?.detail) detail = problem.detail
    } catch {
      // Оставляем общее сообщение, если сервер вернул не JSON.
    }
    throw new ApiError(detail, 'http', response.status)
  }

  return response.json()
}
