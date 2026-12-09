<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/session.js'

const firstField = ref(null)
const feedback = ref('')
const loginName = ref('')
const password = ref('')
const busy = ref(false)
const router = useRouter()

onMounted(() => firstField.value?.focus())

async function submit() {
  if (busy.value) return
  busy.value = true
  feedback.value = ''
  try {
    await login(loginName.value.trim(), password.value)
    password.value = ''
    await router.replace('/')
  } catch (error) {
    feedback.value = error.message
  } finally {
    busy.value = false
  }
}
</script>

<template>
  <section aria-labelledby="login-title">
    <h1 id="login-title">Вход</h1>
    <form class="form-card" @submit.prevent="submit">
      <div class="field">
        <label for="login">Логин</label>
        <input id="login" ref="firstField" v-model="loginName" name="login" autocomplete="username" required />
      </div>
      <div class="field">
        <label for="password">Пароль</label>
        <input id="password" v-model="password" name="password" type="password" autocomplete="current-password" required />
      </div>
      <button type="submit" class="primary-button" :disabled="busy">{{ busy ? 'Входим…' : 'Войти' }}</button>
      <p v-if="feedback" class="field-error" role="alert">{{ feedback }}</p>
    </form>
  </section>
</template>
