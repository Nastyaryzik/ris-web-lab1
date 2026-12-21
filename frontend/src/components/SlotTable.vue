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
</script>

<template>
  <div class="table-wrap">
    <table>
      <thead>
        <tr>
          <th>Номер</th>
          <th>Дата и время</th>
          <th>Дисциплина</th>
          <th>Статус</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td><strong>{{ item.number }}</strong></td>
          <td>{{ new Date(item.dateTime).toLocaleString('ru-RU') }}</td>
          <td>{{ disciplineName(item.disciplineId, disciplines) }}</td>
          <td><span class="status-chip" :class="'status-' + item.status">{{ statusLabels[item.status] ?? item.status }}</span></td>
          <td class="actions-cell"><slot name="actions" :item="item" /></td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
