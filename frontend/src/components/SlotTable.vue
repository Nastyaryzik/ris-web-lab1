<script setup>
// Таблица получает данные только через props: она не хранит копию массива
// и не объявляет свой ref с элементами. Источник массива — slotsStore.js.
// Действия над строкой (записаться, отменить и т.п.) вставляет родитель
// через слот actions — таблица сама не решает, какие кнопки показывать.
defineProps({
  items: { type: Array, required: true }
})
</script>

<template>
  <table>
    <thead>
      <tr>
        <th>Номер</th>
        <th>Дата и время</th>
        <th>Дисциплина (id)</th>
        <th>Преподаватель (id)</th>
        <th>Студент (id)</th>
        <th>Статус</th>
        <th>Действия</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.number }}</td>
        <td>{{ item.dateTime }}</td>
        <td>{{ item.disciplineId }}</td>
        <td>{{ item.teacherId }}</td>
        <td>{{ item.studentId ?? '—' }}</td>
        <td><span class="status-chip">{{ item.status }}</span></td>
        <td><slot name="actions" :item="item" /></td>
      </tr>
    </tbody>
  </table>
</template>
