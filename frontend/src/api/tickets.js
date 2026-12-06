import { mockCreateTicket, mockGetTickets } from './mockTickets.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const scenario = import.meta.env.VITE_MOCK_SCENARIO ?? 'data'
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
const ticketsUrl = `${baseUrl.replace(/\/+$/, '')}/api/lift-requests`

function unwrap({ ok, status, data }) {
  if (ok) return data

  let message = `Запрос завершился ошибкой (${status}).`
  if (status === 400) message = 'Проверь поля заявки.'
  if (status >= 500) message = 'Сервер не смог обработать запрос.'

  const error = new Error(message)
  error.status = status
  error.fields = data?.errors
  throw error
}

async function request(options) {
  let response
  try {
    response = await fetch(ticketsUrl, options)
  } catch (cause) {
    throw new Error('Нет связи с сервером. Проверь, запущен ли API.', { cause })
  }

  const data = await response.json().catch(() => null)
  if (response.ok && data === null) {
    throw new Error('Сервер вернул непонятный ответ.')
  }

  return unwrap({ ok: response.ok, status: response.status, data })
}

export async function getTickets() {
  if (USE_MOCK) return unwrap(await mockGetTickets(scenario))
  return request()
}

export async function createTicket(body) {
  if (USE_MOCK) return unwrap(await mockCreateTicket(body, scenario))
  return request({
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
}
