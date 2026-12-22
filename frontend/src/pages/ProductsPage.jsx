import { useRef, useState } from 'react'
import { api } from '../services/api'
import useResource from '../useResource'
import Icon from '../components/Icon'
import EmptyBox from '../components/EmptyBox'
import LoadState from '../components/LoadState'
import { money } from '../format'

export default function ProductsPage() {
  const inventory = useResource(api.products)
  const { data: products } = inventory
  const dialog = useRef(null)
  const [target, setTarget] = useState(null)
  const [query, setQuery] = useState('')
  const [result, setResult] = useState(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [formError, setFormError] = useState('')
  const [notice, setNotice] = useState('')

  function open(product) {
    setTarget(product)
    setError('')
    setNotice('')
    dialog.current.showModal()
  }

  async function search(event) {
    event.preventDefault()
    setError('')
    setNotice('')
    setBusy(true)
    try {
      setResult(await api.product(Number(query)))
    } catch (e) {
      setError(e.message)
    } finally {
      setBusy(false)
    }
  }

  async function save(event) {
    event.preventDefault()
    const fields = new FormData(event.currentTarget)
    setBusy(true)
    setError('')
    try {
      const saved = target
        ? await api.restock(target.id, Number(fields.get('quantity')))
        : await api.register({
            id: Number(fields.get('id')), name: fields.get('name'),
            price: Number(fields.get('price')), stock: Number(fields.get('stock')),
          })
      setNotice(target ? 'Existencias actualizadas para ' + saved.name + '.' : 'Producto registrado correctamente.')
      dialog.current.close()
      setQuery('')
      setResult(null)
      inventory.reload()
    } catch (e) {
      setFormError(e.message)
    } finally {
      setBusy(false)
    }
  }

  const rows = result ? [result] : products
  const stats = [
    ['box', 'Productos registrados', products?.length],
    ['layers', 'Unidades en stock', products?.reduce((sum, product) => sum + product.stock, 0)],
    ['alert', 'Sin existencias', products?.filter(product => !product.stock).length],
  ]

  return <>
    <div className="heading">
      <div><h1>Productos</h1><p>Gestiona el catálogo y las existencias de tu tienda.</p></div>
      <button className="primary" disabled={busy} onClick={() => open(null)}><Icon name="plus" />Registrar producto</button>
    </div>
    <div className="stats">
      {stats.map(([icon, label, count]) => <div className="card stat" key={icon}>
        <span className={icon}><Icon name={icon} size={25} /></span>
        <div>{label}<strong>{count ?? '—'}</strong></div>
      </div>)}
    </div>
    {notice && <p className="success" role="status">{notice}</p>}
    <section className="card">
      <div className="toolbar">
        <h2>Inventario</h2>
        <form className="search" onSubmit={search}>
          <div><Icon name="search" size={18} />
            <input aria-label="Buscar por ID" placeholder="Buscar por ID" type="number" min="1" required
              disabled={busy} value={query} onChange={e => { setQuery(e.target.value); setResult(null); setError('') }} />
          </div>
          <button disabled={busy}>Buscar</button>
        </form>
      </div>
      <LoadState resource={inventory} />
      {error && <p role="alert">{error}</p>}
      {result && <button className="link" onClick={() => { setResult(null); setQuery('') }}>Ver todos los productos</button>}
      {rows && <div className="scroll"><table className="inventory">
        <thead><tr><th>ID</th><th>Nombre</th><th>Precio</th><th>Existencias</th><th>Acciones</th></tr></thead>
        <tbody>{rows.map(product => <tr key={product.id}>
          <td data-label="ID">{product.id}</td><td data-label="Nombre">{product.name}</td><td data-label="Precio">{money(product.price)}</td>
          <td data-label="Existencias"><span className={product.stock ? 'stock' : 'stock zero'}>{product.stock}</span></td>
          <td><button className="link" disabled={busy} onClick={() => open(product)}><Icon name="plus" size={16} />Reponer</button></td>
        </tr>)}</tbody>
      </table></div>}
      {rows?.length === 0 && <div className="empty">
        <EmptyBox />
        <h3>Aún no hay productos</h3>
        <p>Registra tu primer producto para empezar a gestionar el inventario.</p>
        <button className="link" onClick={() => open(null)}><Icon name="plus" size={17} />Registrar producto</button>
      </div>}
    </section>
    <dialog ref={dialog} aria-labelledby="form-title" onCancel={e => busy && e.preventDefault()}
      onClose={() => { setFormError(''); dialog.current.querySelector('form').reset() }}>
      <div className="toolbar">
        <h2 id="form-title">{target ? 'Reponer existencias' : 'Registrar producto'}</h2>
        <button className="link" disabled={busy} aria-label="Cerrar" onClick={() => dialog.current.close()}><Icon name="close" /></button>
      </div>
      <form className="pad stack" onSubmit={save}>
        {target ? <>
          <p>{target.name} · {target.stock} unidades disponibles</p>
          <label>Cantidad a añadir<input name="quantity" type="number" min="1" required /></label>
        </> : <>
          <label>Identificador<input name="id" type="number" min="1" required /></label>
          <label>Nombre<input name="name" required /></label>
          <label>Precio (Bs)<input name="price" type="number" min="0" step="any" required /></label>
          <label>Stock inicial<input name="stock" type="number" min="0" required /></label>
        </>}
        {formError && <p role="alert">{formError}</p>}
        <button className="primary" disabled={busy}>{busy ? 'Guardando…' : target ? 'Añadir unidades' : 'Guardar producto'}</button>
      </form>
    </dialog>
  </>
}
