<script setup>
import { onMounted, ref } from 'vue'

const firstField = ref(null)
const feedback = ref('')

onMounted(() => firstField.value?.focus())
</script>

<template>
  <section aria-labelledby="login-title">
    <h1 id="login-title">Вход</h1>
    <p class="intro">Демонстрация экрана. Для проверки можно ввести любые тестовые данные.</p>

    <form
      class="form-card"
      @submit.prevent="feedback = 'Вход будет доступен после подключения авторизации.'"
    >
      <div class="field">
        <label for="login">Логин</label>
        <input id="login" ref="firstField" name="login" autocomplete="username" />
      </div>
      <div class="field">
        <label for="password">Пароль</label>
        <input id="password" name="password" type="password" autocomplete="current-password" />
      </div>
      <button type="submit" class="primary-button">Войти</button>
      <p v-show="feedback" class="feedback" role="status">{{ feedback }}</p>
    </form>
  </section>
</template>
