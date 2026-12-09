<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { currentUser, logout } from '../api/session.js'

const router = useRouter()
const error = ref('')
const roles = { Watchman: 'Вахтёр', Master: 'Мастер', Mechanic: 'Лифтёр' }
async function leave() {
  error.value = ''
  try {
    await logout()
    await router.replace('/login')
  } catch (cause) {
    error.value = cause.message
  }
}
</script>

<template>
  <header class="site-header">
    <div class="header-content">
      <div class="brand">
        <span class="brand-icon" aria-hidden="true">↕</span>
        <div>
          <p class="brand-name">Лифт-Сервис</p>
          <p class="brand-caption">Лифтовой участок КГЭУ</p>
        </div>
      </div>
      <nav v-if="currentUser" aria-label="Разделы">
        <span class="session-label">{{ currentUser.fullName }} · {{ roles[currentUser.role] }}</span>
        <RouterLink to="/" class="nav-button">Список</RouterLink>
        <RouterLink v-if="currentUser.role === 'Watchman'" to="/new" class="nav-button">Создать заявку</RouterLink>
        <button type="button" class="nav-button" @click="leave">Выйти</button>
        <span v-if="error" role="alert">{{ error }}</span>
      </nav>
    </div>
  </header>
</template>
