const delay = (ms) => new Promise((resolve) => setTimeout(resolve, ms))

let mockItems = [
  { id: 1, number: 'IT-104', title: 'Не работает Wi-Fi в аудитории 204', siteId: 1, description: 'Ноутбуки не подключаются к университетской сети.', status: 'InProgress' },
  { id: 2, number: 'IT-105', title: 'Принтер не печатает в деканате', siteId: 2, description: 'Документы отправляются в очередь, но печать не начинается.', status: 'Closed' },
  { id: 3, number: 'IT-106', title: 'Не запускается программа на рабочем компьютере', siteId: 1, description: 'После обновления приложение закрывается при запуске.', status: 'New' }
]

let nextId = 4

let force500 = false
let forceEmpty = false

export function setForce500(v) { force500 = v }
export function setForceEmpty(v) { forceEmpty = v }

export async function mockGetTickets() {
  await delay(500)
  if (force500) {
    return { ok: false, status: 500, data: { message: 'Internal error' } }
  }
  if (forceEmpty) {
    return { ok: true, status: 200, data: [] }
  }
  return { ok: true, status: 200, data: mockItems.slice() }
}

export async function mockCreateTicket(body) {
  await delay(500)

  if (force500) {
    return { ok: false, status: 500, data: { message: 'Internal error' } }
  }
  if (!body.title || body.title.length < 5) {
    return { ok: false, status: 400, data: { title: 'Слишком короткая тема' } }
  }

  const created = {
    id: nextId,
    number: 'IT-' + (100 + nextId),
    title: body.title,
    siteId: body.siteId,
    description: body.description,
    status: 'New'
  }
  nextId++
  mockItems.push(created)

  return { ok: true, status: 201, data: created }
}