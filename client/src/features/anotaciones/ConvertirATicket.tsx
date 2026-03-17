import { useState, useEffect, useCallback } from 'react'
import { api, type ConvertNoteToTicketRequest, type ResourceLookupDto, type TicketDto, type AutotaskQueueDto } from '../../api/client'
import { AutocompleteLookup } from './AutocompleteLookup'

type Props = {
  noteId: string
  noteContent: string
  onDone: () => void
  onCancel: () => void
}

const PRIORITIES = [
  { value: 1 as const, label: 'Normal' },
  { value: 2 as const, label: 'Media' },
  { value: 3 as const, label: 'Crítica' },
]

export function ConvertirATicket({ noteId, noteContent, onDone, onCancel }: Props) {
  const [companyId, setCompanyId] = useState<number | null>(null)
  const [companyName, setCompanyName] = useState('')
  const [contactId, setContactId] = useState<number | null>(null)
  const [contactName, setContactName] = useState('')
  const [resourceId, setResourceId] = useState<number | null>(null)
  const [resourceName, setResourceName] = useState('')
  const [resources, setResources] = useState<ResourceLookupDto[]>([])
  const [recentCompanies, setRecentCompanies] = useState<{ id: number; name: string }[]>([])
  const [recentContacts, setRecentContacts] = useState<{ id: number; name: string }[]>([])
  const [priority, setPriority] = useState<1 | 2 | 3>(1)
  const [dueDate, setDueDate] = useState<string>('')
  const [queueId, setQueueId] = useState<number | null>(null)
  const [queues, setQueues] = useState<AutotaskQueueDto[]>([])
  const [useAi, setUseAi] = useState(true)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [savedLocally, setSavedLocally] = useState<TicketDto | null>(null)

  useEffect(() => {
    api.autotask.resources().then(setResources).catch(() => setResources([]))
    api.autotask.recent().then((r) => { setRecentCompanies(r.companies); setRecentContacts(r.contacts) }).catch(() => {})
    api.autotask.queues().then(setQueues).catch(() => setQueues([]))
  }, [])

  const searchCompanies = useCallback(async (query: string) => {
    const list = await api.autotask.companies(query)
    return list.map((c) => ({ id: c.id, label: c.companyName }))
  }, [])

  const resolveCompanyIdFromName = useCallback(async (name: string): Promise<boolean> => {
    const trimmed = name.trim()
    if (!trimmed || companyId != null) return false
    try {
      const list = await api.autotask.companies(trimmed)
      const exact = list.find((c) => c.companyName.toLowerCase() === trimmed.toLowerCase())
      const match = exact ?? list[0]
      if (match) {
        setCompanyId(match.id)
        setCompanyName(match.companyName)
        return true
      }
    } catch {
      /* ignore */
    }
    return false
  }, [companyId])

  const searchContacts = useCallback(async (query: string) => {
    if (!companyId) return []
    const list = await api.autotask.contacts(companyId, query)
    return list.map((c) => ({
      id: c.id,
      label: [c.firstName, c.lastName].filter(Boolean).join(' ').trim() || (c.email ?? ''),
    }))
  }, [companyId])

  const searchResources = useCallback(
    async (query: string) => {
      const q = query.toLowerCase()
      return resources
        .filter((r) => r.name.toLowerCase().includes(q))
        .slice(0, 20)
        .map((r) => ({ id: r.id, label: r.name }))
    },
    [resources]
  )

  const submit = async (e: React.FormEvent) => {
    e.preventDefault()
    const name = companyName.trim()
    const contact = contactName.trim()
    if (!name || !contact) {
      setError(companyId == null && name
        ? 'Confirma la empresa (elige de la lista o haz clic en Contacto) y selecciona un contacto.'
        : 'Completa al menos Empresa y Contacto.')
      return
    }
    setLoading(true)
    setError('')
    setSavedLocally(null)
    try {
      const body: ConvertNoteToTicketRequest = {
        noteId,
        companyName: name,
        companyId,
        resource: resourceName.trim(),
        resourceId,
        contact,
        contactId,
        status: 'In Progress',
        priority,
        useAiToEnrich: useAi,
        dueDate: dueDate ? new Date(dueDate).toISOString() : null,
        queueId: queueId ?? undefined,
      }
      const ticket = await api.tickets.convert(body)
      if (ticket.autotaskTicketId != null) {
        onDone()
      } else {
        setSavedLocally(ticket)
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear el ticket')
    } finally {
      setLoading(false)
    }
  }

  const retryAutotask = async () => {
    if (!savedLocally) return
    setLoading(true)
    setError('')
    try {
      const ticket = await api.tickets.retryAutotask(savedLocally.id)
      if (ticket?.autotaskTicketId != null) {
        setSavedLocally(null)
        onDone()
      } else {
        setError('Sigue sin poderse crear en Autotask. Revisa la configuración.')
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al reintentar')
    } finally {
      setLoading(false)
    }
  }

  return (
    <form onSubmit={submit} className="mt-3 p-4 rounded-xl border border-brand-500/30 bg-slate-800/50 space-y-3">
      <p className="text-sm text-slate-300">Completa los datos para Autotask</p>
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
        <div className="sm:col-span-2">
          <label className="block text-xs text-slate-500 mb-1">Empresa</label>
          {recentCompanies.length > 0 && (
            <div className="flex flex-wrap gap-1 mb-2">
              <span className="text-xs text-slate-500 self-center mr-1">Recientes:</span>
              {recentCompanies.map((c) => (
                <button
                  key={c.id}
                  type="button"
                  onClick={() => { setCompanyId(c.id); setCompanyName(c.name); setContactId(null); setContactName('') }}
                  className="px-2 py-1 rounded text-xs bg-slate-700 text-slate-300 hover:bg-slate-600"
                >
                  {c.name}
                </button>
              ))}
            </div>
          )}
          <AutocompleteLookup
            value={companyName}
            onSelect={(id, label) => {
              setCompanyId(id)
              setCompanyName(label)
              setContactId(null)
              setContactName('')
            }}
            onSearch={searchCompanies}
            onBlur={() => {
              if (companyName.trim() && companyId == null) resolveCompanyIdFromName(companyName)
            }}
            placeholder="Buscar empresa..."
            aria-label="Buscar empresa (Company)"
          />
          {companyName.trim() && companyId == null && (
            <p className="text-xs text-amber-500 mt-1">Elige una opción de la lista o haz clic en Contacto para confirmar la empresa.</p>
          )}
        </div>
        <div className="sm:col-span-2">
          <label className="block text-xs text-slate-500 mb-1">Contacto</label>
          {recentContacts.length > 0 && (
            <div className="flex flex-wrap gap-1 mb-2">
              <span className="text-xs text-slate-500 self-center mr-1">Recientes:</span>
              {recentContacts.map((c) => (
                <button
                  key={c.id}
                  type="button"
                  onClick={() => { setContactId(c.id); setContactName(c.name) }}
                  className="px-2 py-1 rounded text-xs bg-slate-700 text-slate-300 hover:bg-slate-600"
                >
                  {c.name}
                </button>
              ))}
            </div>
          )}
          <AutocompleteLookup
            value={contactName}
            onSelect={(id, label) => {
              setContactId(id)
              setContactName(label)
            }}
            onSearch={searchContacts}
            onFocus={() => {
              if (companyName.trim() && companyId == null) resolveCompanyIdFromName(companyName)
            }}
            placeholder={companyId ? 'Buscar contacto...' : 'Selecciona primero una empresa'}
            disabled={!companyId}
            aria-label="Buscar contacto"
          />
        </div>
        <div>
          <label className="block text-xs text-slate-500 mb-1">Resource</label>
          <AutocompleteLookup
            value={resourceName}
            onSelect={(id, label) => {
              setResourceId(id)
              setResourceName(label)
            }}
            onSearch={searchResources}
            placeholder="Buscar recurso..."
            aria-label="Buscar resource"
          />
        </div>
        {queues.length > 0 && (
          <div>
            <label htmlFor="queue-select" className="block text-xs text-slate-500 mb-1">Cola</label>
            <select
              id="queue-select"
              value={queueId ?? ''}
              onChange={(e) => setQueueId(e.target.value ? Number(e.target.value) : null)}
              className="w-full px-3 py-2 rounded-lg border border-slate-600 bg-slate-800 text-white text-sm"
              aria-label="Seleccionar cola del ticket (Level I o Level II Support)"
            >
              <option value="">Por defecto</option>
              {queues.map((q) => (
                <option key={q.id} value={q.id}>
                  {q.name}
                </option>
              ))}
            </select>
          </div>
        )}
        <div className="flex items-center gap-2">
          <label htmlFor="priority-select" className="text-sm text-slate-400">
            Prioridad
          </label>
          <select
            id="priority-select"
            value={priority}
            onChange={(e) => setPriority(Number(e.target.value) as 1 | 2 | 3)}
            className="px-3 py-2 rounded-lg border border-slate-600 bg-slate-800 text-white text-sm"
            aria-label="Seleccionar prioridad del ticket"
          >
            {PRIORITIES.map((p) => (
              <option key={p.value} value={p.value}>
                {p.label}
              </option>
            ))}
          </select>
          <label className="text-sm text-slate-400 flex items-center gap-2">
            Vencimiento (opcional)
            <input
              type="date"
              value={dueDate}
              onChange={(e) => setDueDate(e.target.value)}
              className="px-3 py-2 rounded-lg border border-slate-600 bg-slate-800 text-white text-sm"
              aria-label="Fecha de vencimiento del ticket"
            />
          </label>
        </div>
        <label className="flex items-center gap-2 text-sm text-slate-400 sm:col-span-2">
          <input
            type="checkbox"
            checked={useAi}
            onChange={(e) => setUseAi(e.target.checked)}
            className="rounded border-slate-600"
          />
          Usar IA para descripción y pasos
        </label>
      </div>
      {error && <p className="text-sm text-red-400">{error}</p>}
      {savedLocally && (
        <div className="p-3 rounded-lg bg-amber-500/20 border border-amber-500/50 text-amber-200 text-sm">
          <p>Guardado localmente. No se pudo crear en Autotask.</p>
          <button type="button" onClick={retryAutotask} disabled={loading} className="mt-2 px-3 py-1 rounded bg-amber-600 text-white text-sm font-medium hover:bg-amber-500 disabled:opacity-50">
            Reintentar en Autotask
          </button>
        </div>
      )}
      <div className="flex gap-2">
        <button
          type="submit"
          disabled={loading}
          className="px-4 py-2 rounded-lg bg-brand-600 text-white text-sm font-medium hover:bg-brand-500 disabled:opacity-50"
        >
          {loading ? 'Creando...' : 'Crear ticket en Autotask'}
        </button>
        <button
          type="button"
          onClick={onCancel}
          className="px-4 py-2 rounded-lg border border-slate-600 text-slate-400 text-sm hover:bg-slate-700/50"
        >
          Cancelar
        </button>
      </div>
    </form>
  )
}
