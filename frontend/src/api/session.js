import { shallowRef } from 'vue'
import { request } from './http.js'
import { lastCreatedTicket } from '../ticketsStore.js'

export const currentUser = shallowRef(null)
let initialized = false

export function clearSession() {
  currentUser.value = null
  lastCreatedTicket.value = null
  initialized = true
}

export async function restoreSession() {
  if (initialized) return
  try {
    currentUser.value = await request('/auth/me', { notifyUnauthorized: false })
    initialized = true
  } catch (error) {
    if (error.status !== 401) throw error
    clearSession()
  }
}

export async function login(loginName, password) {
  const user = await request('/auth/login', {
    method: 'POST', body: { login: loginName, password }, notifyUnauthorized: false,
  })
  clearSession()
  currentUser.value = user
}

export async function logout() {
  await request('/auth/logout', { method: 'POST' })
  clearSession()
}
