import { request } from './http.js'

const tickets = '/lift-requests'

export const getTickets = (status = '') =>
  request(status ? tickets + '?status=' + encodeURIComponent(status) : tickets)
export const createTicket = (body) => request(tickets, { method: 'POST', body })
export const getLifts = () => request('/lifts')
export const getMechanics = () => request('/users?role=Mechanic')
export const assignTicket = (id, assigneeUserId) =>
  request(`${tickets}/${id}/assignee`, { method: 'PATCH', body: { assigneeUserId } })
export const changeStatus = (id, status) =>
  request(`${tickets}/${id}/status`, { method: 'PATCH', body: { status } })
