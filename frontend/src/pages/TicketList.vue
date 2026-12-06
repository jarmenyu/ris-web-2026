<script setup>
import { onMounted, ref } from 'vue'
import { getTickets } from '../api/tickets.js'
import TicketTable from '../components/TicketTable.vue'
import { lastCreatedTicket } from '../ticketsStore.js'

const items = ref([])
const screen = ref('loading')
const loadError = ref('')
const createdTicket = lastCreatedTicket.value
lastCreatedTicket.value = null

async function loadTickets() {
  screen.value = 'loading'
  try {
    items.value = await getTickets()
    screen.value = items.value.length ? 'data' : 'empty'
  } catch (error) {
    loadError.value = error.message
    screen.value = 'error'
  }
}

onMounted(loadTickets)
</script>

<template>
  <section aria-labelledby="list-title">
    <h1 id="list-title">Заявки на неисправность</h1>
    <p v-if="createdTicket" class="feedback" role="status">
      Заявка {{ createdTicket.number }} создана.
    </p>

    <p v-if="screen === 'loading'" class="intro" role="status">Загрузка…</p>
    <p v-else-if="screen === 'empty'" class="intro">Записей пока нет.</p>
    <div v-else-if="screen === 'error'" class="load-error">
      <p class="field-error" role="alert">{{ loadError }}</p>
      <button type="button" class="primary-button" @click="loadTickets">Повторить</button>
    </div>
    <TicketTable v-else :items="items" />
  </section>
</template>
