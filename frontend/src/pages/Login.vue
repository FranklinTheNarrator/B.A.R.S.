<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { signIn } from '../api/auth.js'

const username = ref('')
const password = ref('')
const errorMessage = ref('')
const isSubmitting = ref(false)
const route = useRoute()
const router = useRouter()

async function onLogin() {
  if (isSubmitting.value) return

  isSubmitting.value = true
  errorMessage.value = ''

  try {
    await signIn(username.value.trim(), password.value)
    const target = route.query.redirect
    const destination =
      typeof target === 'string' && target.startsWith('/') && !target.startsWith('//')
        ? target
        : '/'
    await router.replace(destination)
  } catch (error) {
    errorMessage.value =
      error.status === 401
        ? 'Неверный логин или пароль'
        : error.status
          ? `Ошибка ${error.status}`
          : 'Нет связи с сервером'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main>
    <section class="login-panel">
      <p class="section-label">Вход в систему</p>
      <h3>Вход в систему заявок</h3>
      <p class="login-description">Войдите как студент, преподаватель или системный администратор.</p>
      <form @submit.prevent="onLogin" class="login-form">
        <p>
          <label for="login">Логин</label>
          <input id="login" name="login" v-model="username" autocomplete="username" required :disabled="isSubmitting" placeholder="Ваш университетский логин" />
        </p>
        <p>
          <label for="password">Пароль</label>
          <input id="password" name="password" type="password" v-model="password" autocomplete="current-password" required :disabled="isSubmitting" placeholder="Введите пароль" />
        </p>
        <p v-if="errorMessage" class="login-error" role="alert">{{ errorMessage }}</p>
        <button type="submit" :disabled="isSubmitting">{{ isSubmitting ? 'Входим…' : 'Войти' }}</button>
      </form>
    </section>
  </main>
</template>

<style scoped>
.login-form {
  max-width: 420px;
}

.login-panel {
  max-width: 640px;
}

.section-label {
  margin: 0 0 9px;
  color: var(--accent);
  font-size: 0.72rem;
  font-weight: 600;
}

.login-description {
  margin: 8px 0 22px;
  color: var(--muted-ink);
  font-size: 0.9rem;
}

form p {
  margin: 16px 0;
}

label {
  display: block;
  margin-bottom: 6px;
  color: var(--ink);
  font-size: 0.88rem;
  font-weight: 600;
}

input {
  width: 100%;
  padding: 10px 11px;
  border: 1px solid #c5cdd4;
  border-radius: 3px;
  background: #fff;
  color: var(--ink);
  font-size: 0.88rem;
}

input:focus {
  outline: none;
  border-color: var(--blue-ink);
  box-shadow: 0 0 0 2px rgba(48, 78, 108, 0.13);
}

button {
  min-height: 36px;
  margin-top: 4px;
  padding: 0 15px;
  border: 1px solid var(--accent);
  border-radius: 3px;
  background: var(--accent);
  color: #fff;
  font-weight: 600;
  font-size: 0.9rem;
  cursor: pointer;
}

button:hover {
  background: #2f648f;
}

button:disabled {
  opacity: 0.6;
  cursor: wait;
}

.login-error {
  color: #9b4134;
  font-weight: 600;
}
</style>