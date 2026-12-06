// Учебный mock авторизации: повторяет поведение POST /api/auth/*.
// Принимает учебные пары логин/пароль (те же, что в README бэкенда):
//   smirnova / teacher123  → роль Teacher
//   kuznetsov / teacher123 → роль Teacher
//   kalosha / student123   → роль Student
let mockUser = null
let nextMockId = 10

const accounts = {
  smirnova: { password: 'teacher123', name: 'Смирнова Ольга Ивановна', role: 'Teacher' },
  kuznetsov: { password: 'teacher123', name: 'Кузнецов Дмитрий Сергеевич', role: 'Teacher' },
  kalosha: { password: 'student123', name: 'Калоша Анастасия Андреевна', role: 'Student' }
}

function respond(ok, status, data) {
  return new Promise((resolve) => setTimeout(() => resolve({ ok, status, data }), 300))
}

export async function mockLogin(login, password) {
  const account = accounts[login]
  if (!account || account.password !== password) {
    return respond(false, 401, { message: 'Неверный логин или пароль' })
  }
  mockUser = { id: nextMockId++, name: account.name, login, role: account.role }
  return respond(true, 200, { ...mockUser })
}

export async function mockLogout() {
  mockUser = null
  return respond(true, 200, { ok: true })
}

export async function mockMe() {
  if (!mockUser) {
    return respond(false, 401, { message: 'Нет активной сессии' })
  }
  return respond(true, 200, { ...mockUser })
}

// Для остальных mock-функций: текущий пользователь (или null — гость)
export function getMockUser() {
  return mockUser
}
