import { useState } from 'react'
import Navigation from './components/Navigation'
import Icon from './components/Icon'
import ProductsPage from './pages/ProductsPage'
import NewOrderPage from './pages/NewOrderPage'
import OrdersPage from './pages/OrdersPage'
import ReportsPage from './pages/ReportsPage'

const pages = [ProductsPage, NewOrderPage, OrdersPage, ReportsPage]

export default function App() {
  const [active, setActive] = useState(0)
  const Page = pages[active]
  return <>
    <Navigation active={active} onSelect={setActive} />
    <main className="wrap"><Page /></main>
    <footer className="wrap"><Icon name="info" size={16} />Los datos se guardan en memoria y se pierden al reiniciar el servidor.</footer>
  </>
}
