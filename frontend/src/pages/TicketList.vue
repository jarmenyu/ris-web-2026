<script setup>
import TicketTable from '../components/TicketTable.vue'
import { items } from '../ticketsStore.js'
</script>

<template>
  <section aria-labelledby="list-title">
    <h1 id="list-title">Заявки на неисправность</h1>
    <p class="intro">Добавленные заявки хранятся до обновления страницы.</p>
    <TicketTable :items="items" />
  </section>
</template>
