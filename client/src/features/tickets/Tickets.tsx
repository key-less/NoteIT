import { useEffect, useState } from 'react'
import { api, type TicketDto } from '../../api/client'

export function Tickets() {
  const [tickets, setTickets] = useState<TicketDto[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [syncing, setSyncing] = useState(false)

  const load = async () => {
    setError(null)
    try {
      const list = await api.tickets.list()
      setTickets(list)
    } catch {
      setError('No se pudo conectar con el backend.')
      setTickets([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    load()
  }, [])

  const sync = async () => {
    setSyncing(true)
    try {
      await api.tickets.sync()
      await load()
    } catch {
      await load()
    } finally {
      setSyncing(false)
    }
  }

  if (loading) {
    return (
      <div className="flex items-center justify-center py-20">
        <div className="text-slate-400">Cargando tickets...</div>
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
      <div className="flex items-center justify-between">
        <h2 className="text-2xl font-semibold text-white">Tickets</h2>
        <button
          type="button"
          onClick={sync}
          disabled={syncing}
          className="px-4 py-2 rounded-lg bg-slate-700 text-white text-sm font-medium hover:bg-slate-600 disabled:opacity-50"
        >
          {syncing ? 'Sincronizando...' : 'Sincronizar con Autotask'}
        </button>
      </div>
      <p className="text-slate-400 text-sm">
        Tickets creados desde anotaciones. Solo se muestran los que tienen estado: Complete, Waiting vendor, Waiting Customer, In Progress, On Hold.
      </p>
      {tickets.length === 0 ? (
        <div className="py-12 rounded-xl border border-slate-700 text-center text-slate-500">
          No hay tickets aún. Convierte una anotación en Anotaciones.
        </div>
      ) : (
        <div className="space-y-3">
          {tickets.map((t) => (
            <div
              key={t.id}
              className="p-4 rounded-xl border border-slate-700 bg-slate-800/30 flex flex-col gap-2"
            >
              <div className="flex flex-wrap items-center gap-2">
                <span className="font-medium text-white">{t.companyName}</span>
                <span className="text-slate-500">·</span>
                <span className="text-slate-400">{t.contact}</span>
                {t.autotaskTicketId && (
                  <span className="text-xs text-slate-500">#{t.autotaskTicketId}</span>
                )}
              </div>
              <p className="text-slate-300 text-sm line-clamp-2">{t.description}</p>
              <div className="flex flex-wrap gap-2">
                <span
                  className={`px-2 py-0.5 rounded text-xs font-medium ${
                    t.isClosed
                      ? 'bg-emerald-500/20 text-emerald-400'
                      : 'bg-brand-500/20 text-brand-400'
                  }`}
                >
                  {t.status}
                </span>
                <span className="px-2 py-0.5 rounded text-xs bg-slate-600/50 text-slate-400">
                  {t.priority}
                </span>
                {t.dueDate && (
                  <span className="text-xs text-slate-500">
                    Vence: {new Date(t.dueDate).toLocaleDateString('es')}
                  </span>
                )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}
