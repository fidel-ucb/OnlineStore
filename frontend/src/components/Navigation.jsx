import Icon from './Icon'

const sections = [
  ['box', 'Productos'], ['cart', 'Nueva compra'], ['orders', 'Pedidos'], ['reports', 'Reportes'],
]

export default function Navigation({ active, onSelect }) {
  return <header><div className="wrap top">
    <div className="brand"><span><Icon name="store" size={25} /></span>OnlineStore</div>
    <nav aria-label="Principal">
      {sections.map(([icon, label], index) =>
        <button key={label} aria-current={active === index ? 'page' : undefined} onClick={() => onSelect(index)}>
          <Icon name={icon} />{label}
        </button>)}
    </nav>
  </div></header>
}
