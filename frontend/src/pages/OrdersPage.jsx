import { Fragment, useState } from 'react'
import { api } from '../services/api'
import useResource from '../useResource'
import LoadState from '../components/LoadState'
import OrderDetails from '../components/OrderDetails'
import { dateTime, money } from '../format'

export default function OrdersPage() {
  const orders = useResource(api.orders)
  const [expanded, setExpanded] = useState(null)
  return <>
    <div className="heading"><div><h1>Pedidos</h1><p>Consulta el historial y el detalle de las compras.</p></div></div>
    <section className="card">
      <LoadState resource={orders} />
      {orders.data?.length === 0 && <p className="empty">Aún no hay pedidos registrados.</p>}
      {orders.data?.length > 0 && <div className="scroll"><table>
        <thead><tr><th>Pedido</th><th>Fecha</th><th>Correo del comprador</th><th>Total</th><th>Acciones</th></tr></thead>
        <tbody>{orders.data.map(order => <Fragment key={order.id}>
          <tr>
            <td>#{order.id}</td><td>{dateTime(order.date)}</td><td>{order.customerEmail}</td><td>{money(order.total)}</td>
            <td><button className="link" aria-expanded={expanded === order.id}
              onClick={() => setExpanded(expanded === order.id ? null : order.id)}>
              {expanded === order.id ? 'Ocultar detalle' : 'Ver detalle'}
            </button></td>
          </tr>
          {expanded === order.id && <tr><td colSpan="5"><OrderDetails order={order} /></td></tr>}
        </Fragment>)}</tbody>
      </table></div>}
    </section>
  </>
}
