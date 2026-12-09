import { setSession } from '../auth/session.js'

const baseUrl = import.meta.env.DEV ? '' : (import.meta.env.VITE_API_BASE_URL || '')

function makeError(status) {
  const error = new Error('HTTP ' + status)
  error.status = status
  return error
}

export async function signIn(login, password) {
  const response = await fetch(baseUrl + '/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ login, password })
  })

  if (!response.ok) throw makeError(response.status)

  const result = await response.json()
  setSession(result)
  return result.user
}
