import { useState } from 'react'
import { api } from '../services/api'
import useResource from '../useResource'
import LoadState from '../components/LoadState'
import Icon from '../components/Icon'
import OrderDetails from '../components/OrderDetails'
import { dateTime, money } from '../format'

export default function NewOrderPage() {
  const inventory = useResource(api.products)
  const [email, setEmail] = useState('')
  const [items, setItems] = useState([])
  const [receipt, setReceipt] = useState(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  function add(event) {
    event.preventDefault()
    const fields = new FormData(event.currentTarget)
    const product = inventory.data.find(p => p.id === Number(fields.get('product')))
    const quantity = Number(fields.get('quantity'))
    if (items.some(item => item.id === product.id)) {
      setItems(items.map(item => item.id === product.id ? { ...item, quantity: Number(item.quantity) + quantity } : item))
    } else {
      setItems([...items, { ...product, quantity }])
    }
    event.currentTarget.reset()
    setError('')
  }

  async function confirm(event) {
    event.preventDefault()
    setBusy(true)
    setError('')
    try {
      const lines = items.map(item => ({ productId: item.id, quantity: Number(item.quantity) }))
      setReceipt(await api.purchase(email, lines))
      setEmail('')
      setItems([])
      inventory.reload()
    } catch (e) {
      setError(e.message)
    } finally {
      setBusy(false)
    }
  }

  if (receipt) return <section className="card">
    <div className="pad stack">
      <h1>Comprobante de compra</h1>
      <h2>{receipt.message || `Pedido #${receipt.id}`}</h2>
      <p>{dateTime(receipt.date)}</p>
      <p className="success receipt-email" role="status">
        <Icon name="mailCheck" size={22} />
        <span>Dirección para la confirmación por correo: <strong>{receipt.customerEmail}</strong></span>
      </p>
    </div>
    <OrderDetails order={receipt} />
    <div className="pad"><button className="primary" onClick={() => setReceipt(null)}>Nueva compra</button></div>
  </section>

  return <>
    <div className="heading"><div><h1>Nueva compra</h1><p>Selecciona los productos y confirma el pedido.</p></div></div>
    <div className="stack">
      <section className="card pad">
        <LoadState resource={inventory} />
        {inventory.data?.length === 0 && <p>Registra un producto en Productos para iniciar una compra.</p>}
        {inventory.data?.length > 0 && <form className="picker" onSubmit={add}>
          <label>Producto<select name="product" required defaultValue="">
            <option value="" disabled>Selecciona un producto</option>
            {inventory.data.map(p => <option key={p.id} value={p.id}>
              {p.id} · {p.name} — {money(p.price)} ({p.stock} disponibles)
            </option>)}
          </select></label>
          <label>Cantidad<input name="quantity" type="number" min="1" required defaultValue="1" /></label>
          <button disabled={busy}>Añadir producto</button>
        </form>}
      </section>
      <form className="card" onSubmit={confirm} onChange={() => setError('')}>
        <div className="pad stack">
          <h2>Resumen de compra</h2>
          <label>Correo del comprador<input type="email" required placeholder="cliente@ejemplo.com"
            disabled={busy} value={email} onChange={event => setEmail(event.target.value)} /></label>
        </div>
        {items.length > 0 ? <div className="scroll"><table>
          <thead><tr><th>Producto</th><th>Cantidad</th><th>Precio unitario</th><th>Subtotal</th><th>Acciones</th></tr></thead>
          <tbody>{items.map(item => <tr key={item.id}>
            <td>{item.name}</td>
            <td><input aria-label={'Cantidad de ' + item.name} type="number" required min="1" disabled={busy}
              value={item.quantity} onChange={event => setItems(items.map(line =>
                line.id === item.id ? { ...line, quantity: event.target.value } : line))} /></td>
            <td>{money(item.price)}</td><td>{money(item.price * item.quantity)}</td>
            <td><button className="link remove" type="button" disabled={busy}
              onClick={() => { setError(''); setItems(items.filter(line => line.id !== item.id)) }}>Retirar</button></td>
          </tr>)}</tbody>
        </table></div> : <p className="pad">Todavía no has añadido productos.</p>}
        {error && <p role="alert">{error}</p>}
        <div className="total">Total estimado <strong>{money(items.reduce((sum, item) => sum + item.price * item.quantity, 0))}</strong>
          <button className="primary" disabled={busy || !items.length}>{busy ? 'Procesando…' : 'Confirmar compra'}</button>
        </div>
      </form>
    </div>
  </>
}
