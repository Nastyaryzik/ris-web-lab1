<script setup>
defineProps({
  items: { type: Array, required: true },
  disciplines: { type: Array, default: () => [] }
})

const statusLabels = {
  New: 'Свободен',
  InProgress: 'Записан',
  Closed: 'Проведена',
  Cancelled: 'Отменён'
}

function disciplineName(id, disciplines) {
  return disciplines.find(item => item.id === id)?.name ?? `Дисциплина №${id}`
}

function formatRange(item) {
  const start = new Date(item.dateTime).toLocaleString('ru-RU')
  const end = new Date(item.endDateTime).toLocaleString('ru-RU')
  return `${start} — ${end}`
}
</script>

<template>
  <div class="table-wrap">
    <table>
      <thead>
        <tr>
          <th>Номер</th>
          <th>Время консультации</th>
          <th>Дисциплина</th>
          <th>Описание</th>
          <th>Статус</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td><strong>{{ item.number }}</strong></td>
          <td>{{ formatRange(item) }}</td>
          <td>{{ disciplineName(item.disciplineId, disciplines) }}</td>
          <td class="description-cell">{{ item.description }}</td>
          <td><span class="status-chip" :class="'status-' + item.status">{{ statusLabels[item.status] ?? item.status }}</span></td>
          <td class="actions-cell"><slot name="actions" :item="item" /></td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
