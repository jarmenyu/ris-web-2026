import { ref } from 'vue'

export const items = ref([
  {
    id: 1,
    number: 'ЛФТ-2026-0001',
    title: 'Не открываются двери лифта',
    liftId: 2,
    status: 'New',
    assigneeFullName: null,
  },
  {
    id: 2,
    number: 'ЛФТ-2026-0002',
    title: 'Не работает кнопка первого этажа',
    liftId: 1,
    status: 'InProgress',
    assigneeFullName: 'Алексей Иванов',
  },
])

let nextId = Math.max(0, ...items.value.map((item) => item.id)) + 1

export function addItem({ title, liftId, description }) {
  const id = nextId++

  items.value.push({
    id,
    number: `TMP-${id}`,
    title,
    liftId,
    description,
    status: 'New',
    assigneeFullName: null,
  })
}
