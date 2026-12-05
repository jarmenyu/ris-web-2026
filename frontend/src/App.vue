<script setup>
import { nextTick, ref } from 'vue'

const screens = [
  { id: 'list', label: 'Список' },
  { id: 'new', label: 'Создать заявку' },
  { id: 'login', label: 'Вход' },
]

const requests = [
  {
    id: 1,
    number: 'ЛФТ-2026-0001',
    title: 'Не открываются двери лифта',
    liftId: 2,
    status: 'New',
    assigneeFullName: null,
  },
  {
    id: 2,
    number: 'ЛФТ-2026-0002',
    title: 'Не работает кнопка первого этажа',
    liftId: 1,
    status: 'InProgress',
    assigneeFullName: 'Алексей Иванов',
  },
]

const statusLabels = {
  New: 'Поступила',
  InProgress: 'В ремонте',
  Closed: 'Лифт исправен',
  Cancelled: 'Отменена',
}

const screen = ref('list')
const firstField = ref(null)
const feedback = ref('')

async function showScreen(nextScreen) {
  if (screen.value === nextScreen) return

  screen.value = nextScreen
  feedback.value = ''
  await nextTick()
  firstField.value?.focus()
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
      <nav aria-label="Разделы">
        <button
          v-for="item in screens"
          :key="item.id"
          type="button"
          class="nav-button"
          :aria-current="screen === item.id ? 'page' : undefined"
          @click="showScreen(item.id)"
        >
          {{ item.label }}
        </button>
      </nav>
    </div>
  </header>

  <main class="workspace">
    <section v-if="screen === 'list'" aria-labelledby="list-title">
      <h1 id="list-title">Заявки на неисправность</h1>
      <p class="intro">Тестовые заявки по лифтам учебных корпусов.</p>

      <div
        class="table-frame"
        role="region"
        aria-labelledby="list-title"
        tabindex="0"
      >
        <table aria-labelledby="list-title">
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
            <tr v-for="item in requests" :key="item.id">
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
    </section>

    <section v-else-if="screen === 'new'" aria-labelledby="new-title">
      <h1 id="new-title">Новая заявка</h1>

      <form
        key="create"
        class="form-card"
        @submit.prevent="feedback = 'Демонстрация формы. Заявка не сохранена.'"
      >
        <div class="field">
          <label for="title">Тема</label>
          <input id="title" ref="firstField" name="title" aria-describedby="title-hint" />
          <p id="title-hint" class="hint">От 5 до 80 символов.</p>
        </div>
        <div class="field">
          <label for="liftId">ID лифта из справочника</label>
          <input id="liftId" name="liftId" type="number" min="1" step="1" />
        </div>
        <div class="field">
          <label for="description">Описание</label>
          <textarea id="description" name="description" rows="4" aria-describedby="description-hint"></textarea>
          <p id="description-hint" class="hint">От 10 до 500 символов. Укажи этаж и опиши неисправность.</p>
        </div>
        <button type="submit" class="primary-button">Создать</button>
        <p v-show="feedback" class="feedback" role="status">{{ feedback }}</p>
      </form>
    </section>

    <section v-else aria-labelledby="login-title">
      <h1 id="login-title">Вход</h1>
      <p class="intro">Демонстрация экрана. Для проверки можно ввести любые тестовые данные.</p>

      <form
        key="login"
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
  </main>
</template>
