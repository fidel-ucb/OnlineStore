export default function LoadState({ resource }) {
  if (resource.loading) return <p role="status">Cargando datos…</p>
  if (resource.error) return <div role="alert">{resource.error}
    <button className="link" onClick={resource.reload}>Reintentar</button>
  </div>
  return null
}
