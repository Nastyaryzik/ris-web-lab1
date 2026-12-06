import { ref } from 'vue'

// Текущий пользователь (ЛР11). null — гость.
// Наполняется из /api/auth/me при загрузке приложения и после входа.
export const user = ref(null)

export function setUser(value) {
  user.value = value
}
