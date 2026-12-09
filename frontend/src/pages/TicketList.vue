<script setup>
import { ref, onMounted } from 'vue'
import TicketTable from '../components/TicketTable.vue'
import { getTickets } from '../api/tickets.js'

const screen = ref('loading')
const items = ref([])
const errorMessage = ref('')

async function load() {
  screen.value = 'loading'
  errorMessage.value = ''
  try {
    const data = await getTickets()
    items.value = data
    screen.value = data.length === 0 ? 'empty' : 'data'
  } catch (err) {
    errorMessage.value =
      err.status === 500
        ? 'Сервер не смог обработать запрос'
        : err.status
          ? 'Ошибка ' + err.status
          : 'Нет связи с сервером'
    screen.value = 'error'
  }
}

onMounted(load)
</script>

<template>
  <main>
    <div class="page-heading">
      <div>
        <p class="section-label">Заявки в ИТ-службу</p>
        <h3>Очередь заявок</h3>
        <p class="page-description">Обращения по работе сети, компьютеров, принтеров и программ.</p>
      </div>
      <router-link class="primary-link" to="/new">
        <span aria-hidden="true">+</span> Новая запись
      </router-link>
    </div>

    <div v-if="screen === 'loading'" class="state-message">
      <p>Загрузка заявок…</p>
    </div>
    <div v-else-if="screen === 'empty'" class="state-message empty-state">
      <p>Заявок пока нет.</p>
      <router-link to="/new">Создать заявку</router-link>
    </div>
    <div v-else-if="screen === 'error'" class="error-box">
      <p>{{ errorMessage }}</p>
      <button type="button" @click="load">Повторить</button>
    </div>
    <section v-else class="ticket-panel">
      <div class="panel-heading">
        <span class="ticket-count">Заявок: {{ items.length }}</span>
      </div>
      <TicketTable :items="items" />
    </section>
  </main>
</template>

<style scoped>
.page-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
  margin-bottom: 30px;
  padding-bottom: 22px;
  border-bottom: 1px solid var(--rule);
}

.section-label {
  margin: 0 0 9px;
  color: var(--accent);
  font-size: 0.72rem;
  font-weight: 600;
}

.page-description {
  margin: 9px 0 0;
  color: var(--muted-ink);
  font-size: 0.9rem;
}

.primary-link {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 7px;
  min-height: 36px;
  padding: 0 14px;
  border: 1px solid var(--accent);
  border-radius: 3px;
  background: var(--accent);
  color: #fff;
  font-weight: 600;
  font-size: 0.82rem;
  text-decoration: none;
}

.primary-link:hover {
  border-color: #2f648f;
  background: #2f648f;
}

.primary-link span {
  font-size: 1.15rem;
  line-height: 1;
}

.ticket-panel {
  border-top: 2px solid var(--ink);
}

.panel-heading {
  min-height: 38px;
  display: flex;
  align-items: center;
  justify-content: flex-end;
  padding: 8px 12px;
  border: 1px solid var(--rule);
  background: var(--panel);
}

.ticket-count {
  color: var(--muted-ink);
  font-size: 0.76rem;
  white-space: nowrap;
}

.state-message {
  padding: 16px 0;
  border-top: 1px solid var(--rule);
  color: var(--muted-ink);
}

.state-message p {
  margin: 0;
}

.empty-state p {
  margin-bottom: 9px;
}

.empty-state a {
  color: var(--accent);
  text-decoration-thickness: 1px;
  text-underline-offset: 3px;
}

.error-box {
  padding: 14px;
  border-left: 3px solid #bb4a42;
  background: #fff3f1;
  color: #85382e;
}

.error-box button {
  min-height: 32px;
  padding: 0 12px;
  border: 1px solid var(--blue-ink);
  border-radius: 3px;
  background: var(--blue-ink);
  color: #fff;
  cursor: pointer;
}

@media (max-width: 600px) {
  .page-heading {
    align-items: flex-start;
    flex-direction: column;
    margin-bottom: 20px;
  }

  .page-heading {
    padding-bottom: 18px;
  }
}
</style>