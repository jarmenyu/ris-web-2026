<script setup>
import { onMounted, ref } from 'vue'

const firstField = ref(null)
const feedback = ref('')

onMounted(() => firstField.value?.focus())
</script>

<template>
  <section aria-labelledby="new-title">
    <h1 id="new-title">Новая заявка</h1>

    <form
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
        <textarea
          id="description"
          name="description"
          rows="4"
          aria-describedby="description-hint"
        ></textarea>
        <p id="description-hint" class="hint">От 10 до 500 символов. Укажи этаж и опиши неисправность.</p>
      </div>
      <button type="submit" class="primary-button">Создать</button>
      <p v-show="feedback" class="feedback" role="status">{{ feedback }}</p>
    </form>
  </section>
</template>
