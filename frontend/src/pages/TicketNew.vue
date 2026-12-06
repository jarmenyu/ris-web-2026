<script setup>
import { nextTick, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { addItem } from '../ticketsStore.js'

const router = useRouter()
const initialForm = { title: '', liftId: '', description: '' }
const form = ref({ ...initialForm })
const errors = ref({})
const isSubmitting = ref(false)
const formElement = ref(null)
const firstField = ref(null)

onMounted(() => firstField.value?.focus())

function validate({ title, liftId, description }) {
  const fieldErrors = {}

  if (title.length < 5 || title.length > 80) {
    fieldErrors.title = 'Введи тему длиной от 5 до 80 символов.'
  }
  if (!Number.isSafeInteger(liftId) || liftId < 1) {
    fieldErrors.liftId = 'Введи положительный целый ID лифта.'
  }
  if (description.length < 10 || description.length > 500) {
    fieldErrors.description = 'Введи описание длиной от 10 до 500 символов.'
  }

  return fieldErrors
}

async function onCreate() {
  if (isSubmitting.value) return

  const draft = {
    title: form.value.title.trim(),
    liftId: form.value.liftId,
    description: form.value.description.trim(),
  }

  errors.value = validate(draft)
  if (Object.keys(errors.value).length > 0) {
    await nextTick()
    formElement.value?.querySelector('[aria-invalid="true"]')?.focus()
    return
  }

  isSubmitting.value = true
  try {
    addItem(draft)
    form.value = { ...initialForm }
    await router.push('/')
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section aria-labelledby="new-title">
    <h1 id="new-title">Новая заявка</h1>

    <form ref="formElement" class="form-card" novalidate @submit.prevent="onCreate">
      <div class="field">
        <label for="title">Тема</label>
        <input
          id="title"
          ref="firstField"
          v-model="form.title"
          name="title"
          required
          :aria-invalid="errors.title ? 'true' : undefined"
          :aria-describedby="errors.title ? 'title-hint title-error' : 'title-hint'"
        />
        <p id="title-hint" class="hint">От 5 до 80 символов.</p>
        <p v-if="errors.title" id="title-error" class="field-error">{{ errors.title }}</p>
      </div>
      <div class="field">
        <label for="liftId">ID лифта из справочника</label>
        <input
          id="liftId"
          v-model.number="form.liftId"
          name="liftId"
          type="number"
          min="1"
          step="1"
          required
          :aria-invalid="errors.liftId ? 'true' : undefined"
          :aria-describedby="errors.liftId ? 'lift-error' : undefined"
        />
        <p v-if="errors.liftId" id="lift-error" class="field-error">{{ errors.liftId }}</p>
      </div>
      <div class="field">
        <label for="description">Описание</label>
        <textarea
          id="description"
          v-model="form.description"
          name="description"
          rows="4"
          required
          :aria-invalid="errors.description ? 'true' : undefined"
          :aria-describedby="errors.description ? 'description-hint description-error' : 'description-hint'"
        ></textarea>
        <p id="description-hint" class="hint">От 10 до 500 символов. Укажи этаж и опиши неисправность.</p>
        <p v-if="errors.description" id="description-error" class="field-error">{{ errors.description }}</p>
      </div>
      <button type="submit" class="primary-button" :disabled="isSubmitting">Создать</button>
    </form>
  </section>
</template>
