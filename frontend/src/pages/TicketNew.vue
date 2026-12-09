<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket } from '../api/tickets.js'

const router = useRouter()

const form = ref({ title: '', siteId: 0, description: '' })
const errors = ref({ title: '', siteId: '', description: '' })
const serverError = ref('')
const isSubmitting = ref(false)

function validate() {
  errors.value = { title: '', siteId: '', description: '' }
  let ok = true

  const title = form.value.title.trim()
  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    ok = false
  }
  if (!Number.isInteger(form.value.siteId) || form.value.siteId <= 0) {
    errors.value.siteId = 'ID места обслуживания: целое число больше нуля'
    ok = false
  }
  const description = form.value.description.trim()
  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    ok = false
  }
  return ok
}

async function onCreate() {
  if (isSubmitting.value) return
  if (!validate()) return

  isSubmitting.value = true
  serverError.value = ''

  try {
    await createTicket({
      title: form.value.title.trim(),
      siteId: form.value.siteId,
      description: form.value.description.trim()
    })
    form.value = { title: '', siteId: 0, description: '' }
    router.push('/')
  } catch (err) {
    if (err.status === 400) serverError.value = 'Проверьте поля'
    else if (err.status === 500) serverError.value = 'Сервер не смог обработать запрос'
    else serverError.value = 'Нет связи с сервером'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main>
    <div class="form-intro">
      <p class="section-label">Обращение в ИТ-службу</p>
      <h3>Новая заявка</h3>
      <p>Опишите неисправность оборудования, сети или программного обеспечения.</p>
    </div>
    <section class="form-card">
      <form @submit.prevent="onCreate">
        <p>
          <label for="title">Тема обращения</label>
          <input id="title" name="title" v-model="form.title" autofocus :disabled="isSubmitting" placeholder="Например: не работает Wi-Fi в аудитории" />
          <span v-if="errors.title" class="error">{{ errors.title }}</span>
        </p>
        <p>
          <label for="siteId">Место обслуживания (ID)</label>
          <input id="siteId" name="siteId" type="number" v-model.number="form.siteId" :disabled="isSubmitting" placeholder="1 — главный корпус, 2 — библиотека" />
          <span v-if="errors.siteId" class="error">{{ errors.siteId }}</span>
        </p>
        <p>
          <label for="description">Описание</label>
          <textarea id="description" name="description" rows="5" v-model="form.description" :disabled="isSubmitting" placeholder="Укажите, где и когда возникла проблема, и что вы уже пробовали сделать"></textarea>
          <span v-if="errors.description" class="error">{{ errors.description }}</span>
        </p>
        <p v-if="serverError" class="server-error">{{ serverError }}</p>
        <div class="form-actions">
          <button type="submit" :disabled="isSubmitting">
            {{ isSubmitting ? 'Отправляем…' : 'Отправить заявку' }}
          </button>
        </div>
      </form>
    </section>
  </main>
</template>

<style scoped>
.form-intro {
  margin-bottom: 28px;
  padding-bottom: 20px;
  border-bottom: 1px solid var(--rule);
}

.section-label {
  margin: 0 0 9px;
  color: var(--accent);
  font-size: 0.72rem;
  font-weight: 600;
}

.form-intro > p:last-child {
  margin: 8px 0 0;
  color: var(--muted-ink);
  font-size: 0.9rem;
}

.form-card {
  max-width: 720px;
}

form p {
  margin: 18px 0;
}

label {
  display: block;
  margin-bottom: 6px;
  color: var(--ink);
  font-size: 0.88rem;
  font-weight: 600;
}

input, textarea {
  width: 100%;
  padding: 10px 11px;
  border: 1px solid #c5cdd4;
  border-radius: 3px;
  background: #fff;
  color: var(--ink);
  font-size: 0.88rem;
}

input::placeholder, textarea::placeholder {
  color: #89939d;
}

input:focus, textarea:focus {
  outline: none;
  border-color: var(--blue-ink);
  box-shadow: 0 0 0 2px rgba(48, 78, 108, 0.13);
}

textarea {
  resize: vertical;
  line-height: 1.55;
}

.error {
  display: block;
  margin-top: 5px;
  color: #9b4134;
  font-size: 0.82rem;
}

.server-error {
  color: #9b4134;
  font-weight: 600;
  margin: 12px 0;
}

.form-actions {
  margin-top: 22px;
  padding-top: 17px;
  border-top: 1px solid var(--rule);
}

button {
  min-height: 36px;
  padding: 0 15px;
  border: 1px solid var(--accent);
  border-radius: 3px;
  background: var(--accent);
  color: #fff;
  font-weight: 600;
  font-size: 0.88rem;
  cursor: pointer;
}

button:hover:not(:disabled) {
  background: #2f648f;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

@media (max-width: 600px) {
  .form-card {
    width: 100%;
  }
}
</style>