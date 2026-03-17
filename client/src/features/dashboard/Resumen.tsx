import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api, type DashboardSummaryDto } from '../../api/client'

export function Resumen() {
  const [data, setData] = useState<DashboardSummaryDto | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    api.dashboard.summary()
      .then(setData)
      .catch(() => setError('No se pudo cargar el resumen.'))
      .finally(() => setLoading(false))
  }, [])

  if (loading) {
    return (
      <div className="flex items-center justify-center py-20">
        <div className="text-slate-400">Cargando resumen...</div>
      </div>
    )
  }

  if (error || !data) {
    return (
      <div className="rounded-xl border border-amber-500/50 bg-amber-500/10 p-6 text-amber-200">
        <p>{error ?? 'Sin datos'}</p>
      </div>
    )
  }

  const cards = [
    { label: 'Tickets creados hoy', value: data.ticketsCreatedToday, link: '/tickets' },
    { label: 'Tickets cerrados hoy', value: data.ticketsClosedToday, link: '/historial' },
    { label: 'En progreso', value: data.ticketsInProgress, link: '/tickets' },
    { label: 'Waiting Customer', value: data.ticketsWaitingCustomer, link: '/tickets' },
    { label: 'Waiting Vendor', value: data.ticketsWaitingVendor, link: '/tickets' },
    { label: 'On Hold', value: data.ticketsOnHold, link: '/tickets' },
    { label: 'Notas creadas hoy', value: data.notesCreatedToday, link: '/' },
  ]

  return (
    <div className="space-y-6">
      <h2 className="text-2xl font-semibold text-white">Resumen del día</h2>
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
        {cards.map((c) => (
          <Link
            key={c.label}
            to={c.link}
            className="p-4 rounded-xl border border-slate-700 bg-slate-800/50 hover:bg-slate-800 transition-colors"
          >
            <p className="text-2xl font-semibold text-white">{c.value}</p>
            <p className="text-sm text-slate-400 mt-1">{c.label}</p>
          </Link>
        ))}
      </div>
      <p className="text-slate-500 text-sm">
        Los datos se basan en la información guardada en NoteIT. Usa &quot;Sincronizar con Autotask&quot; en Tickets para actualizar estados.
      </p>

      <section className="mt-8 p-4 rounded-xl border border-slate-700 bg-slate-800/30" aria-labelledby="sugerencias-heading">
        <h3 id="sugerencias-heading" className="text-lg font-medium text-slate-300 mb-2">
          Como soporte, ¿qué más te gustaría visualizar?
        </h3>
        <p className="text-sm text-slate-500 mb-3">
          Ideas para tener más visibilidad del día a día (se pueden implementar más adelante):
        </p>
        <ul className="text-sm text-slate-400 space-y-1 list-disc list-inside">
          <li>Tickets por <strong>prioridad</strong> (Normal / Media / Crítica)</li>
          <li>Listado de <strong>notas creadas hoy</strong> con enlace directo al bloque</li>
          <li><strong>Resumen copiable</strong> del día (texto para pegar en email o informe)</li>
          <li>Tickets <strong>pendientes de sincronizar</strong> con Autotask (guardados solo en NoteIT)</li>
          <li>Empresas y contactos <strong>más usados</strong> esta semana</li>
          <li>Filtro por <strong>etiqueta</strong> en notas y en historial</li>
        </ul>
      </section>
    </div>
  )
}
