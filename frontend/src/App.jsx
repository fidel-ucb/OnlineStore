import { useState } from 'react'
import Navigation from './components/Navigation'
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
  </>
}
