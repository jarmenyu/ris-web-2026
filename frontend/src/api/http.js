export async function request(path, { method = 'GET', body, notifyUnauthorized = true } = {}) {
  let response
  try {
    response = await fetch('/api' + path, {
      method,
      credentials: 'same-origin',
      headers: body === undefined ? {} : { 'Content-Type': 'application/json' },
      body: body === undefined ? undefined : JSON.stringify(body),
    })
  } catch (cause) {
    throw new Error('Нет связи с сервером. Проверь, запущен ли API.', { cause })
  }

  if (response.status === 204) return null
  const data = await response.json().catch(() => null)
  if (response.ok && data !== null) return data
  if (response.status === 401 && notifyUnauthorized) {
    window.dispatchEvent(new Event('session-expired'))
  }
  const error = new Error(data?.detail || data?.title || 'Не удалось получить ответ от сервера.')
  error.status = response.status
  error.fields = data?.errors
  throw error
}
