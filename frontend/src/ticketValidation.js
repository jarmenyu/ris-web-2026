export function validateTicket({ title, liftId, description }) {
  const errors = {}
  const titleLength = typeof title === 'string' ? title.trim().length : 0
  const descriptionLength = typeof description === 'string' ? description.trim().length : 0

  if (titleLength < 5 || titleLength > 80) {
    errors.title = 'Введи тему длиной от 5 до 80 символов.'
  }
  if (!Number.isSafeInteger(liftId) || liftId < 1) {
    errors.liftId = 'Введи положительный целый ID лифта.'
  }
  if (descriptionLength < 10 || descriptionLength > 500) {
    errors.description = 'Введи описание длиной от 10 до 500 символов.'
  }

  return errors
}
