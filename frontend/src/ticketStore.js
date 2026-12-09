import { ref } from 'vue'

export const items = ref([
  { id: 1, number: 'IT-104', title: 'Не работает Wi-Fi в аудитории 204', siteId: 1, status: 'InProgress' },
  { id: 2, number: 'IT-105', title: 'Принтер не печатает в деканате', siteId: 2, status: 'Closed' },
  { id: 3, number: 'IT-106', title: 'Не запускается программа на рабочем компьютере', siteId: 1, status: 'New' }
])

let nextId = 4

export function addItem({ title, siteId, description }) {
  const item = {
    id: nextId,
    number: 'IT-' + (100 + nextId),
    title,
    siteId,
    description,
    status: 'New'
  }
  nextId++
  items.value.push(item)
  return item
}