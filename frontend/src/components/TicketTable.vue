<script setup>
import { currentUser } from '../api/session.js'
defineProps({
  items: { type: Array, required: true },
  mechanics: { type: Array, required: true },
  busy: Boolean,
})
defineEmits(['assign', 'status'])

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
          <th scope="col">Лифт</th>
          <th scope="col">Статус</th>
          <th scope="col">Исполнитель</th>
          <th v-if="currentUser?.role !== 'Watchman'" scope="col">Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <th scope="row">{{ item.number }}<br><small>ID {{ item.id }}</small></th>
          <td><strong>{{ item.title }}</strong><p class="ticket-description">{{ item.description }}</p></td>
          <td>{{ item.liftName }}</td>
          <td>
            <span class="status" :class="`status-${item.status}`">
              {{ statusLabels[item.status] }}
            </span>
          </td>
          <td>{{ item.assigneeFullName ?? 'Не назначен' }}</td>
          <td v-if="currentUser?.role === 'Master'">
            <div class="row-actions">
              <select v-if="item.status === 'New'" :value="item.assigneeUserId ?? ''" :disabled="busy"
                :aria-label="'Исполнитель заявки ' + item.number"
                @change="$emit('assign', item.id, Number($event.target.value))">
                <option disabled value="">Назначить лифтёра</option>
                <option v-for="person in mechanics" :key="person.id" :value="person.id">{{ person.fullName }}</option>
              </select>
              <button v-if="['New', 'InProgress'].includes(item.status)" type="button" :disabled="busy"
                @click="$emit('status', item.id, 'Cancelled')">Отменить заявку</button>
            </div>
          </td>
          <td v-else-if="currentUser?.role === 'Mechanic'">
            <button v-if="item.status === 'New'" type="button" :disabled="busy"
              @click="$emit('status', item.id, 'InProgress')">Взять в работу</button>
            <button v-if="item.status === 'InProgress'" type="button" :disabled="busy"
              @click="$emit('status', item.id, 'Closed')">Завершить ремонт</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
