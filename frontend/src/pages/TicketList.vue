<script setup>
import { onMounted, ref } from 'vue'
import { assignTicket, changeStatus, getMechanics, getTickets } from '../api/tickets.js'
import { currentUser } from '../api/session.js'
import TicketTable from '../components/TicketTable.vue'
import { lastCreatedTicket } from '../ticketsStore.js'

const items = ref([])
const screen = ref('loading')
const loadError = ref('')
const filter = ref('')
const mechanics = ref([])
const busy = ref(false)
const actionError = ref('')
const createdTicket = lastCreatedTicket.value
lastCreatedTicket.value = null

async function loadTickets() {
  screen.value = 'loading'
  try {
    const [tickets, people] = await Promise.all([
      getTickets(filter.value),
      currentUser.value?.role === 'Master' ? getMechanics() : [],
    ])
    items.value = tickets
    mechanics.value = people
    screen.value = items.value.length ? 'data' : 'empty'
  } catch (error) {
    loadError.value = error.message
    screen.value = 'error'
  }
}

onMounted(loadTickets)

async function update(action, id, value) {
  if (busy.value) return
  busy.value = true
  actionError.value = ''
  try {
    await action(id, value)
  } catch (error) {
    actionError.value = error.message
  } finally {
    await loadTickets()
    busy.value = false
  }
}
</script>

<template>
  <section aria-labelledby="list-title">
    <h1 id="list-title">Заявки на неисправность</h1>
    <label v-if="currentUser?.role === 'Master'" class="status-filter">
      Статус
      <select v-model="filter" :disabled="screen === 'loading' || busy" @change="loadTickets">
        <option value="">Все статусы</option>
        <option value="New">Поступила</option>
        <option value="InProgress">В ремонте</option>
        <option value="Closed">Лифт исправен</option>
        <option value="Cancelled">Отменена</option>
      </select>
    </label>
    <p v-if="actionError" class="field-error" role="alert">{{ actionError }}</p>
    <p v-if="createdTicket" class="feedback" role="status">
      Заявка {{ createdTicket.number }} создана.
    </p>

    <p v-if="screen === 'loading'" class="intro" role="status">Загрузка…</p>
    <p v-else-if="screen === 'empty'" class="intro">Записей пока нет.</p>
    <div v-else-if="screen === 'error'" class="load-error">
      <p class="field-error" role="alert">{{ loadError }}</p>
      <button type="button" class="primary-button" @click="loadTickets">Повторить</button>
    </div>
    <TicketTable v-else :items="items" :mechanics="mechanics" :busy="busy"
      @assign="(id, value) => update(assignTicket, id, value)"
      @status="(id, value) => update(changeStatus, id, value)" />
  </section>
</template>
