const amount = new Intl.NumberFormat('es-BO', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
export const money = value => 'Bs ' + amount.format(value)
export const dateTime = value => new Date(value).toLocaleString('es-BO', { dateStyle: 'short', timeStyle: 'short' })
