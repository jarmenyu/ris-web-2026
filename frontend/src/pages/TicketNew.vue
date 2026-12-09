<script setup>
import { nextTick, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket, getLifts } from '../api/tickets.js'
import { validateTicket } from '../ticketValidation.js'
import { lastCreatedTicket } from '../ticketsStore.js'

const router = useRouter()
const initialForm = { title: '', liftId: '', description: '' }
const form = ref({ ...initialForm })
const errors = ref({})
const submitError = ref('')
const isSubmitting = ref(false)
const formElement = ref(null)
const firstField = ref(null)
const lifts = ref([])
const directoryError = ref('')

async function loadLifts() {
  directoryError.value = ''
  try {
    lifts.value = await getLifts()
  } catch (error) {
    directoryError.value = error.message
  }
}

onMounted(() => {
  firstField.value?.focus()
  void loadLifts()
})

function focusFirstError() {
  return nextTick(() => formElement.value?.querySelector('[aria-invalid="true"]')?.focus())
}

async function onCreate() {
  if (isSubmitting.value) return

  const draft = {
    title: form.value.title.trim(),
    liftId: form.value.liftId,
    description: form.value.description.trim(),
  }

  submitError.value = ''
  errors.value = validateTicket(draft)
  if (Object.keys(errors.value).length > 0) {
    await focusFirstError()
    return
  }

  isSubmitting.value = true
  try {
    lastCreatedTicket.value = await createTicket(draft)
    form.value = { ...initialForm }
    await router.push('/')
  } catch (error) {
    submitError.value = error.message
    if (error.status === 400 && error.fields) {
      for (const field of Object.keys(initialForm)) {
        const messages = error.fields[field]
        if (Array.isArray(messages)) errors.value[field] = messages.join(' ')
      }
      await focusFirstError()
    }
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
        <label for="liftId">Лифт</label>
        <select
          id="liftId"
          v-model.number="form.liftId"
          name="liftId"
          required
          :aria-invalid="errors.liftId ? 'true' : undefined"
          :aria-describedby="errors.liftId ? 'lift-error' : undefined"
        >
          <option value="" disabled>Выбери лифт</option>
          <option v-for="lift in lifts" :key="lift.id" :value="lift.id">
            {{ lift.buildingName }}, {{ lift.name }}
          </option>
        </select>
        <div v-if="directoryError" role="alert">
          {{ directoryError }} <button type="button" @click="loadLifts">Повторить</button>
        </div>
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
      <button type="submit" class="primary-button" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём…' : 'Создать' }}
      </button>
      <p v-if="submitError" class="field-error submit-error" role="alert">{{ submitError }}</p>
    </form>
  </section>
</template>
