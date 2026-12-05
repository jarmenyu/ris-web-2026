<script setup>
defineProps({
  items: { type: Array, required: true },
})

const statusLabels = {
  New: 'Поступила',
  InProgress: 'В ремонте',
  Closed: 'Лифт исправен',
  Cancelled: 'Отменена',
}
</script>

<template>
  <div class="table-frame" role="region" aria-label="Таблица заявок" tabindex="0">
    <table aria-label="Заявки на неисправность">
      <thead>
        <tr>
          <th scope="col">Номер заявки</th>
          <th scope="col">Тема</th>
          <th scope="col">ID лифта</th>
          <th scope="col">Статус</th>
          <th scope="col">Исполнитель</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <th scope="row">{{ item.number }}</th>
          <td>{{ item.title }}</td>
          <td>{{ item.liftId }}</td>
          <td>
            <span class="status" :class="`status-${item.status}`">
              {{ statusLabels[item.status] }}
            </span>
          </td>
          <td>{{ item.assigneeFullName ?? 'Не назначен' }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
