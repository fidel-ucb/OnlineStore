const baseUrl = 'http://localhost:5000/api'

async function request(path, body) {
  let response
  try {
    response = await fetch(baseUrl + path, body && {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    })
  } catch {
    throw new Error('No se pudo conectar con el servidor. Comprueba que la API esté en ejecución.')
  }
  const data = await response.json().catch(() => null)
  if (!response.ok || data === null) {
    throw new Error(data?.message || 'No se pudo completar la solicitud.')
  }
  return data
}

export const api = {
  products: () => request('/products'),
  product: id => request('/products/' + id),
  register: product => request('/products', product),
  restock: (id, quantity) => request('/products/' + id + '/restock', { quantity }),
  orders: () => request('/orders'),
  purchase: (customerEmail, items) => request('/orders', { customerEmail, items }),
  byProduct: () => request('/reports/by-product'),
  byDay: () => request('/reports/by-day'),
}
