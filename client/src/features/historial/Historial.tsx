import { useEffect, useState } from 'react'
import { api, type TicketDto } from '../../api/client'

const STATUSES = [
  'Complete',
  'Waiting vendor',
  'Waiting Customer',
  'In Progress',
  'On Hold',
]

export function Historial() {
  const [tickets, setTickets] = useState<TicketDto[]>([])
  const [filterStatus, setFilterStatus] = useState<string>('')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const load = async () => {
    setError(null)
    try {
      const list = await api.tickets.list(filterStatus || undefined)
      setTickets(list)
    } catch {
      setError('No se pudo conectar con el backend.')
      setTickets([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    setLoading(true)
    load()
  }, [filterStatus])

  const closed = tickets.filter((t) => t.isClosed)
  const open = tickets.filter((t) => !t.isClosed)

  if (loading) {
    return (
      <div className="flex items-center justify-center py-20">
        <div className="text-slate-400">Cargando historial...</div>
      </div>
    )
  }

  if (error) {
    return (
      <div className="rounded-xl border border-amber-500/50 bg-amber-500/10 p-6 text-amber-200">
        <p className="font-medium">Error de conexión</p>
        <p className="mt-2 text-sm">{error}</p>
        <button
          type="button"
          onClick={() => { setError(null); setLoading(true); load(); }}
          className="mt-4 px-4 py-2 rounded-lg bg-amber-600 text-white text-sm font-medium hover:bg-amber-500"
        >
          Reintentar
        </button>
      </div>
    )
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between flex-wrap gap-4">
        <h2 className="text-2xl font-semibold text-white">Historial</h2>
        <div className="flex items-center gap-2">
          <label htmlFor="filter-status-select" className="text-sm text-slate-400">
            Filtrar por estado:
          </label>
          <select
            id="filter-status-select"
            value={filterStatus}
            onChange={(e) => setFilterStatus(e.target.value)}
            className="px-4 py-2 rounded-lg border border-slate-600 bg-slate-800 text-white text-sm focus:outline-none focus:ring-2 focus:ring-brand-500"
            aria-label="Filtrar tickets por estado"
          >
            <option value="">Todos</option>
            {STATUSES.map((s) => (
              <option key={s} value={s}>
                {s}
              </option>
            ))}
          </select>
        </div>
      </div>
      <p className="text-slate-400 text-sm">
        Tickets convertidos desde anotaciones. Los <strong>cerrados</strong> son los que están en estado &quot;Complete&quot;. El resto se actualiza al sincronizar con Autotask.
      </p>

      {closed.length > 0 && (
        <section>
          <h3 className="text-lg font-medium text-emerald-400/90 mb-3">Cerrados (Complete)</h3>
          <div className="space-y-3">
            {closed.map((t) => (
              <TicketCard key={t.id} ticket={t} />
            ))}
          </div>
        </section>
      )}

      {open.length > 0 && (
        <section>
          <h3 className="text-lg font-medium text-brand-400/90 mb-3">En curso</h3>
          <div className="space-y-3">
            {open.map((t) => (
              <TicketCard key={t.id} ticket={t} />
            ))}
          </div>
        </section>
      )}

      {tickets.length === 0 && (
        <div className="py-12 rounded-xl border border-slate-700 text-center text-slate-500">
          No hay tickets en el historial con los filtros actuales.
        </div>
      )}
    </div>
  )
}

function TicketCard({ ticket }: { ticket: TicketDto }) {
  return (
    <div className="p-4 rounded-xl border border-slate-700 bg-slate-800/30">
      <div className="flex flex-wrap items-center gap-2 mb-2">
        <span className="font-medium text-white">{ticket.companyName}</span>
        <span className="text-slate-500">·</span>
        <span className="text-slate-400">{ticket.contact}</span>
        {ticket.autotaskTicketId && (
          <span className="text-xs text-slate-500">Autotask #{ticket.autotaskTicketId}</span>
        )}
      </div>
      <p className="text-slate-300 text-sm mb-2 line-clamp-2">{ticket.description}</p>
      <div className="flex flex-wrap gap-2">
        <span
          className={`px-2 py-0.5 rounded text-xs font-medium ${
            ticket.isClosed
              ? 'bg-emerald-500/20 text-emerald-400'
              : 'bg-brand-500/20 text-brand-400'
          }`}
        >
          {ticket.status}
        </span>
        <span className="px-2 py-0.5 rounded text-xs bg-slate-600/50 text-slate-400">
          {ticket.priority}
        </span>
        {ticket.dueDate && (
          <span className="text-xs text-slate-500">
            Vence: {new Date(ticket.dueDate).toLocaleDateString('es')}
          </span>
        )}
        {ticket.lastSyncedAt && (
          <span className="text-xs text-slate-500">
            Sync: {new Date(ticket.lastSyncedAt).toLocaleString('es')}
          </span>
        )}
      </div>
    </div>
  )
}
