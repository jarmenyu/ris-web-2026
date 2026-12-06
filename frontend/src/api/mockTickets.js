import { validateTicket } from '../ticketValidation.js'

const tickets = [
  {
    id: 1,
    number: 'ЛФТ-2026-0001',
    title: 'Не открываются двери лифта',
    description: 'На первом этаже двери лифта не открываются.',
    liftId: 2,
    liftName: 'Лифт №2',
    status: 'New',
    createdByUserId: 3,
    assigneeUserId: null,
    assigneeFullName: null,
  },
  {
    id: 2,
    number: 'ЛФТ-2026-0002',
    title: 'Не работает кнопка первого этажа',
    description: 'Кнопка первого этажа не реагирует на нажатие.',
    liftId: 1,
    liftName: 'Лифт №1',
    status: 'InProgress',
    createdByUserId: 3,
    assigneeUserId: 7,
    assigneeFullName: 'Алексей Иванов',
  },
]

const initialTicketCount = tickets.length
let nextId = Math.max(...tickets.map((ticket) => ticket.id)) + 1

const delay = () => new Promise((resolve) => setTimeout(resolve, 500))

function failure(status, title, errors) {
  return { ok: false, status, data: { status, title, errors } }
}

export async function mockGetTickets(scenario) {
  await delay()
  if (scenario === '500') return failure(500, 'Ошибка учебного API.')

  const visibleTickets = scenario === 'empty' ? tickets.slice(initialTicketCount) : tickets
  return {
    ok: true,
    status: 200,
    data: visibleTickets.map((ticket) => ({ ...ticket })),
  }
}

export async function mockCreateTicket(body, scenario) {
  await delay()
  if (scenario === '500') return failure(500, 'Ошибка учебного API.')

  const fieldErrors = validateTicket(body)
  if (scenario === 'create400') {
    fieldErrors.liftId = 'Выбранный лифт недоступен.'
  }

  if (Object.keys(fieldErrors).length > 0) {
    const errors = Object.fromEntries(
      Object.entries(fieldErrors).map(([field, message]) => [field, [message]]),
    )
    return failure(400, 'Проверь поля заявки.', errors)
  }

  const id = nextId++
  const { title, liftId, description } = body
  const ticket = {
    id,
    number: `ЛФТ-${new Date().getFullYear()}-${String(id).padStart(4, '0')}`,
    title: title.trim(),
    description: description.trim(),
    status: 'New',
    liftId,
    liftName: `Лифт №${liftId}`,
    createdByUserId: 3,
    assigneeUserId: null,
    assigneeFullName: null,
  }

  tickets.push(ticket)
  return { ok: true, status: 201, data: { ...ticket } }
}
