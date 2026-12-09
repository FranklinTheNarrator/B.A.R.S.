import { computed, ref } from 'vue'

const session = ref(null)

export const currentUser = computed(() => session.value?.user ?? null)
export const isAuthenticated = computed(() => Boolean(session.value?.accessToken))

export function setSession(value) {
  session.value = value
}

export function clearSession() {
  session.value = null
}

export function authorizationHeaders() {
  return session.value?.accessToken
    ? { Authorization: `Bearer ${session.value.accessToken}` }
    : {}
}
