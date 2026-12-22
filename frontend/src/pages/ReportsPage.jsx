import { useState } from 'react'
import { api } from '../services/api'
import useResource from '../useResource'
import LoadState from '../components/LoadState'
import { money } from '../format'

export default function ReportsPage() {
  const [byDay, setByDay] = useState(false)
  const report = useResource(byDay ? api.byDay : api.byProduct)
  const rows = Object.entries(report.data ?? {})
  const total = rows.reduce((sum, [, value]) => sum + value, 0)
  return <>
    <div className="heading"><div><h1>Reportes</h1><p>Consulta los ingresos por producto o por día.</p></div></div>
    <section className="card">
      <div className="toolbar">
        <h2>Ventas</h2>
        <select aria-label="Tipo de reporte" value={byDay ? 'day' : 'product'} onChange={e => setByDay(e.target.value === 'day')}>
          <option value="product">Ventas por producto</option>
          <option value="day">Ventas por día</option>
        </select>
      </div>
      <LoadState resource={report} />
      {report.data && !rows.length && <p className="empty">Aún no hay ventas registradas.</p>}
      {rows.length > 0 && <>
        <table>
          <thead><tr><th>{byDay ? 'Fecha' : 'Producto'}</th><th>Ingresos</th></tr></thead>
          <tbody>{rows.map(([label, amount]) => <tr key={label}>
            <td>{label}<div className="bar" style={{ width: (total ? amount / total * 100 : 0) + '%' }} /></td>
            <td>{money(amount)}</td>
          </tr>)}</tbody>
        </table>
        <div className="total">Ingreso total <strong>{money(total)}</strong></div>
      </>}
    </section>
  </>
}
