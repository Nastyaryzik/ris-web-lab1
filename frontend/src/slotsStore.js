import { ref } from 'vue'

// Единственный общий массив слотов (без Pinia). Его наполняет страница списка
// из ответа API-модуля; после F5 модуль создаётся заново.
export const items = ref([])

// Добавляет уже созданный «сервером» объект: id, number и статус приходят
// из ответа API, форма и список их сами не вычисляют.
export function addCreated(created) {
  items.value.push(created)
}
