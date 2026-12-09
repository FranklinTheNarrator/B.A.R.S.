<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <div class="app-shell">
    <AppHeader />
    <router-view />
    <footer class="app-footer">
      <span>Университетская ИТ-служба</span>
      <span>Система учёта обращений</span>
    </footer>
  </div>
</template>

<style>
:root {
  font-family: Arial, Helvetica, sans-serif;
  color: #202a35;
  background: #edf0f3;
  --paper: #ffffff;
  --ink: #202a35;
  --muted-ink: #6b7783;
  --rule: #d9dfe5;
  --blue-ink: #304e6c;
  --accent: #3c78a8;
  --panel: #f5f7f9;
  font-synthesis: none;
  font-weight: 400;
}

* {
  box-sizing: border-box;
}

body {
  min-width: 320px;
  min-height: 100vh;
  margin: 0;
  background: #edf0f3;
}

button,
input,
textarea {
  font: inherit;
}

button,
a {
  -webkit-tap-highlight-color: transparent;
}

.app-shell {
  width: min(1200px, calc(100% - 40px));
  min-height: 100vh;
  margin: 0 auto;
  display: flex;
  flex-direction: column;
  background: var(--paper);
  box-shadow: 0 0 0 1px #dce1e6;
}

main {
  flex: 1;
  padding: 34px 40px 52px;
}

main h3 {
  margin: 0;
  color: var(--ink);
  font-size: 1.8rem;
  font-weight: 650;
  line-height: 1.25;
}

.app-footer {
  display: flex;
  justify-content: space-between;
  gap: 16px;
  padding: 15px 40px;
  border-top: 1px solid var(--rule);
  color: var(--muted-ink);
  font-size: 0.78rem;
}

@media (max-width: 600px) {
  .app-shell {
    width: 100%;
    border: 0;
  }

  main {
    padding: 26px 18px 38px;
  }

  .app-footer {
    flex-direction: column;
    gap: 5px;
    padding: 14px 18px;
  }

  main h3 {
    font-size: 1.55rem;
  }
}
</style>