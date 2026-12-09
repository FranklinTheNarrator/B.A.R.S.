<script setup>
import { useRouter } from 'vue-router'
import { clearSession, currentUser, isAuthenticated } from '../auth/session.js'
import { UserRoles } from '../auth/roles.js'

const router = useRouter()

function logout() {
  clearSession()
  router.replace('/login')
}
</script>

<template>
  <header class="site-header">
    <router-link to="/" class="brand" aria-label="ИТ-поддержка — главная">
      <span class="brand-copy">
        <strong>ИТ-служба университета</strong>
        <small>Университет · техническая поддержка</small>
      </span>
    </router-link>

    <nav class="menu" aria-label="Основная навигация">
      <router-link to="/">Заявки</router-link>
      <router-link
        v-if="currentUser && [UserRoles.Student, UserRoles.Teacher].includes(currentUser.role)"
        to="/new"
      >
        Создать заявку
      </router-link>
      <span v-if="currentUser" class="user-role">{{ currentUser.fullName }} · {{ currentUser.role }}</span>
      <router-link v-if="!isAuthenticated" to="/login">Войти</router-link>
      <button v-else type="button" class="menu-action" @click="logout">Выйти</button>
    </nav>
  </header>
</template>

<style scoped>
.site-header {
  min-height: 78px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
  padding: 0 40px;
  border-bottom: 3px solid var(--accent);
  background: #202a35;
}

.brand {
  display: inline-block;
  color: inherit;
  text-decoration: none;
  flex-shrink: 0;
}

.brand-copy {
  display: grid;
  gap: 3px;
}

.brand-copy strong {
  color: #fff;
  font-size: 0.94rem;
  font-weight: 700;
}

.brand-copy small {
  color: #b9c3cc;
  font-size: 0.73rem;
}

.menu a {
  display: inline-block;
  margin-left: 20px;
  padding: 10px 12px;
  border: 1px solid transparent;
  border-radius: 3px;
  color: #d1d8de;
  font-size: 0.84rem;
  text-decoration: none;
}

.menu a.router-link-active {
  border-color: var(--accent);
  background: #2a3743;
  color: #fff;
}

.menu a:hover {
  border-color: #536271;
  color: #fff;
}

.user-role {
  margin-left: 18px;
  color: #b9c3cc;
  font-size: 0.78rem;
  white-space: nowrap;
}

.menu-action {
  display: inline-block;
  margin-left: 20px;
  padding: 10px 12px;
  border: 1px solid transparent;
  border-radius: 3px;
  background: transparent;
  color: #d1d8de;
  font-size: 0.84rem;
  cursor: pointer;
}

.menu-action:hover {
  border-color: #536271;
  color: #fff;
}

@media (max-width: 700px) {
  .site-header {
    align-items: flex-start;
    flex-direction: column;
    gap: 8px;
    padding: 15px 18px 10px;
  }

  .menu {
    width: 100%;
    display: flex;
    overflow-x: auto;
  }

  .menu a {
    margin: 0 18px 0 0;
    padding: 8px 10px;
    white-space: nowrap;
  }
}
</style>