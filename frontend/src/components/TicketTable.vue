<script setup>
defineProps({
  items: { type: Array, required: true }
})
</script>

<template>
  <div class="table-wrap">
    <table>
      <thead>
        <tr>
          <th>Заявка</th>
          <th>Проблема</th>
          <th>Описание</th>
          <th>Место (ID)</th>
          <th>Статус</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <td>{{ item.description }}</td>
          <td>{{ item.siteId }}</td>
          <td>{{ item.status }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.table-wrap {
  overflow-x: auto;
}

table {
  border-collapse: collapse;
  width: 100%;
}

th, td {
  padding: 12px 14px;
  text-align: left;
}

th {
  background: #edf1f4;
  color: #4b5966;
  font-size: 0.76rem;
  font-weight: 700;
  border-bottom: 1px solid var(--rule);
}

td {
  border-bottom: 1px solid #e4e8eb;
  color: var(--ink);
  font-size: 0.86rem;
}

td:first-child {
  color: var(--blue-ink);
  font-size: 0.84rem;
  font-weight: 600;
  white-space: nowrap;
}

td:last-child {
  color: #4f5c67;
  font-size: 0.82rem;
}

tbody tr:nth-child(even) {
  background: #fafbfc;
}

tbody tr:hover {
  background: #f2f5f7;
}

@media (max-width: 650px) {
  table {
    min-width: 590px;
  }
}
</style>