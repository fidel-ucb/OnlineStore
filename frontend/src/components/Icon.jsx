const paths = {
  store: 'M3 10v11h18V10 M2 9l2-6h16l2 6a3.33 3.33 0 0 1-6.67 0 3.33 3.33 0 0 1-6.66 0A3.33 3.33 0 0 1 2 9 M9 21v-6h6v6 M8.67 9l1-6m5.66 6-1-6',
  box: 'M12 2 2.8 7v10l9.2 5 9.2-5V7L12 2Z M3 7l9 5 9-5m-9 5v10M7.5 4.5l9 5',
  cart: 'M2 3h3l3 13h11l3-10H6M10 20a1 1 0 1 1-2 0 1 1 0 0 1 2 0M19 20a1 1 0 1 1-2 0 1 1 0 0 1 2 0',
  orders: 'M9 5H5v17h14V5h-4M9 3h6v4H9zM9 12h6m-6 5h5',
  reports: 'M3 3v18h18M8 16v-5m5 5V5m5 11V8',
  mailCheck: 'M11 19H4a2 2 0 0 1-2-2V7a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5M2 7l10 7 10-7M14 18l3 3 5-6',
  plus: 'M5 12h14M12 5v14',
  search: 'M17 10a7 7 0 1 1-14 0 7 7 0 1 1 14 0M15 15l6 6',
  layers: 'M2 7l10-5 10 5-10 5zM2 12l10 5 10-5M2 17l10 5 10-5',
  alert: 'M10.3 4a2 2 0 0 1 3.4 0l8 14a2 2 0 0 1-1.7 3H4a2 2 0 0 1-1.7-3zM12 10v4m0 3v.2',
  close: 'M6 6l12 12M6 18 18 6',
}

export default function Icon({ name, size = 19 }) {
  return <svg width={size} height={size} viewBox="0 0 24 24" fill="none" stroke="currentColor"
    strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
    <path d={paths[name]} />
  </svg>
}
