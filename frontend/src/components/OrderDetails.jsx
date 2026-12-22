import { money } from '../format'

export default function OrderDetails({ order }) {
  return <>
    <div className="scroll"><table>
      <thead><tr><th>Producto</th><th>Cantidad</th><th>Precio unitario</th><th>Subtotal</th></tr></thead>
      <tbody>{order.items.map(item => <tr key={item.productId}>
        <td>{item.productName}</td><td>{item.quantity}</td>
        <td>{money(item.unitPrice)}</td><td>{money(item.subtotal)}</td>
      </tr>)}</tbody>
    </table></div>
    <div className="total">Total <strong>{money(order.total)}</strong></div>
  </>
}
