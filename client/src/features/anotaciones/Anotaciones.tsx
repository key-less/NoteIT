import { useEffect, useState, useRef } from 'react'
import { useLocation } from 'react-router-dom'
import { api, type NoteBlockDto, type NoteDto, type TemplateDto, type AutotaskTicketPickerDto } from '../../api/client'
import { ConsultaIA } from './ConsultaIA'
import { NuevaNota } from './NuevaNota'
import { ConvertirATicket } from './ConvertirATicket'

export function Anotaciones() {
  const location = useLocation()
  const stateBlockId = (location.state as { blockId?: string } | null)?.blockId
  const [blocks, setBlocks] = useState<NoteBlockDto[]>([])
  const [selectedBlockId, setSelectedBlockId] = useState<string | null>(null)
  const [notes, setNotes] = useState<NoteDto[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [convertingNoteId, setConvertingNoteId] = useState<string | null>(null)
  const [templateModalOpen, setTemplateModalOpen] = useState(false)
  const [templates, setTemplates] = useState<TemplateDto[]>([])
  const [templateLoading, setTemplateLoading] = useState(false)

  const loadBlocks = async () => {
    setError(null)
    try {
      const list = await api.noteBlocks.list()
      setBlocks(list)
      if (list.length && !selectedBlockId) setSelectedBlockId(list[0].id)
    } catch {
      setError('No se pudo conectar con el backend. Asegúrate de ejecutar el API (dotnet run en src/NoteIT.API).')
      setBlocks([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    loadBlocks()
  }, [])

  useEffect(() => {
    if (stateBlockId) setSelectedBlockId(stateBlockId)
  }, [stateBlockId])

  useEffect(() => {
    if (!selectedBlockId) {
      setNotes([])
      return
    }
    api.notes.list(selectedBlockId).then(setNotes).catch(() => setNotes([]))
  }, [selectedBlockId])

  const addBlock = async () => {
    const title = prompt('Nombre del nuevo bloque de notas')
    if (!title?.trim()) return
    await api.noteBlocks.create(title.trim())
    await loadBlocks()
  }

  const addNote = async (content: string, tags?: string, attachmentUrl?: string) => {
    if (!selectedBlockId) return
    await api.notes.create(selectedBlockId, content, tags, attachmentUrl)
    const list = await api.notes.list(selectedBlockId)
    setNotes(list)
  }

  const updateNoteTags = async (noteId: string, tags: string) => {
    if (!selectedBlockId) return
    await api.notes.update(selectedBlockId, noteId, { tags: tags || undefined })
    const list = await api.notes.list(selectedBlockId)
    setNotes(list)
  }

  const onConverted = () => {
    if (selectedBlockId) api.notes.list(selectedBlockId).then(setNotes).catch(() => {})
    setConvertingNoteId(null)
  }

  const attachNoteToTicket = async (noteId: string, autotaskTicketId: number) => {
    if (!selectedBlockId) return
    await api.notes.attachToTicket(selectedBlockId, noteId, autotaskTicketId)
    const list = await api.notes.list(selectedBlockId)
    setNotes(list)
  }

  const openTemplateModal = () => {
    setTemplateModalOpen(true)
    api.templates.list().then(setTemplates).catch(() => setTemplates([]))
  }

  const createNoteFromTemplate = async (templateId: string) => {
    if (!selectedBlockId) return
    setTemplateLoading(true)
    try {
      await api.templates.createNoteFrom(selectedBlockId, templateId)
      const list = await api.notes.list(selectedBlockId)
      setNotes(list)
      setTemplateModalOpen(false)
    } finally {
      setTemplateLoading(false)
    }
  }

  if (loading) {
    return (
      <div className="flex items-center justify-center py-20">
        <div className="text-slate-400">Cargando bloques...</div>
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
          onClick={() => { setError(null); setLoading(true); loadBlocks(); }}
          className="mt-4 px-4 py-2 rounded-lg bg-amber-600 text-white text-sm font-medium hover:bg-amber-500"
        >
          Reintentar
        </button>
      </div>
    )
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between flex-wrap gap-2">
        <h2 className="text-2xl font-semibold text-white">Anotaciones</h2>
        <div className="flex gap-2">
          {selectedBlockId && (
            <button
              type="button"
              onClick={openTemplateModal}
              className="flex items-center gap-2 px-4 py-2 rounded-lg border border-slate-600 text-slate-300 font-medium hover:bg-slate-800/50 transition-colors"
            >
              Usar plantilla
            </button>
          )}
          <button
            type="button"
            onClick={addBlock}
            className="flex items-center gap-2 px-4 py-2 rounded-lg bg-brand-600 text-white font-medium hover:bg-brand-500 transition-colors"
          >
            <span className="text-lg leading-none">+</span> Nuevo bloque
          </button>
        </div>
      </div>

      {templateModalOpen && (
        <div className="fixed inset-0 z-20 flex items-center justify-center bg-black/60 p-4" role="dialog" aria-modal="true" aria-labelledby="template-modal-title">
          <div className="bg-slate-800 rounded-xl border border-slate-600 shadow-xl max-w-lg w-full max-h-[80vh] flex flex-col">
            <div className="p-4 border-b border-slate-700 flex items-center justify-between">
              <h3 id="template-modal-title" className="text-lg font-semibold text-white">Usar plantilla</h3>
              <button type="button" onClick={() => setTemplateModalOpen(false)} className="text-slate-400 hover:text-white">Cerrar</button>
            </div>
            <div className="p-4 overflow-auto flex-1">
              {templates.length === 0 ? (
                <p className="text-slate-500 text-sm">No hay plantillas. Crea una desde la API o espera las por defecto.</p>
              ) : (
                <ul className="space-y-2">
                  {templates.map((t) => (
                    <li key={t.id}>
                      <button
                        type="button"
                        onClick={() => createNoteFromTemplate(t.id)}
                        disabled={templateLoading}
                        className="w-full text-left px-4 py-3 rounded-lg border border-slate-600 bg-slate-800/50 text-slate-200 hover:bg-slate-700/50 disabled:opacity-50"
                      >
                        <span className="font-medium">{t.title}</span>
                        {t.category && <span className="block text-xs text-slate-500">{t.category}</span>}
                      </button>
                    </li>
                  ))}
                </ul>
              )}
            </div>
          </div>
        </div>
      )}

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <aside className="lg:col-span-1 space-y-2">
          <p className="text-sm text-slate-400 mb-2">Bloques</p>
          {blocks.length === 0 ? (
            <p className="text-slate-500 text-sm">Crea un bloque con el botón +</p>
          ) : (
            blocks.map((b) => (
              <button
                key={b.id}
                type="button"
                onClick={() => setSelectedBlockId(b.id)}
                className={`w-full text-left px-4 py-3 rounded-xl border transition-colors ${
                  selectedBlockId === b.id
                    ? 'border-brand-500 bg-brand-500/10 text-white'
                    : 'border-slate-700 text-slate-300 hover:border-slate-600 hover:bg-slate-800/50'
                }`}
              >
                <span className="font-medium">{b.title}</span>
                <span className="block text-xs text-slate-500 mt-0.5">{b.notesCount} notas</span>
              </button>
            ))
          )}
        </aside>

        <div className="lg:col-span-2 space-y-4">
          {selectedBlockId && (
            <>
              <ConsultaIA noteBlockId={selectedBlockId} />
              <NuevaNota onAdd={addNote} />
              <div className="space-y-3">
                <p className="text-sm text-slate-400">Notas en este bloque</p>
                {notes.map((n) => (
                  <NoteCard
                    key={n.id}
                    note={n}
                    blockId={selectedBlockId}
                    onConvertClick={() => setConvertingNoteId(n.id)}
                    onCancelConvert={() => setConvertingNoteId(null)}
                    onConverted={onConverted}
                    convertingNoteId={convertingNoteId}
                    onUpdateTags={updateNoteTags}
                    onAttachToTicket={attachNoteToTicket}
                  />
                ))}
                {notes.length === 0 && (
                  <p className="text-slate-500 text-sm py-4">Aún no hay notas. Añade una arriba.</p>
                )}
              </div>
            </>
          )}
          {!selectedBlockId && blocks.length > 0 && (
            <p className="text-slate-500">Selecciona un bloque a la izquierda.</p>
          )}
        </div>
      </div>
    </div>
  )
}

function NoteCard({
  note,
  blockId,
  onConvertClick,
  onCancelConvert,
  onConverted,
  convertingNoteId,
  onUpdateTags,
  onAttachToTicket,
}: {
  note: NoteDto
  blockId: string
  onConvertClick: () => void
  onCancelConvert: () => void
  onConverted: () => void
  convertingNoteId: string | null
  onUpdateTags: (noteId: string, tags: string) => Promise<void>
  onAttachToTicket: (noteId: string, autotaskTicketId: number) => Promise<void>
}) {
  const [editingTags, setEditingTags] = useState(false)
  const [tagsValue, setTagsValue] = useState(note.tags ?? '')
  const [attachModalOpen, setAttachModalOpen] = useState(false)
  const [attachTickets, setAttachTickets] = useState<AutotaskTicketPickerDto[]>([])
  const [attachTicketsLoading, setAttachTicketsLoading] = useState(false)
  const [attachFilter, setAttachFilter] = useState('')
  const [attachLoading, setAttachLoading] = useState(false)
  const [attachError, setAttachError] = useState('')
  const attachQuerySeqRef = useRef(0)
  const attachLastQueryRef = useRef('')
  const attachDebounceRef = useRef<number | null>(null)

  const saveTags = async () => {
    await onUpdateTags(note.id, tagsValue)
    setEditingTags(false)
  }

  const openAttachModal = () => {
    setAttachModalOpen(true)
    setAttachError('')
    setAttachFilter('')
    setAttachTicketsLoading(true)
    api.autotask
      .tickets()
      .then(setAttachTickets)
      .catch(() => setAttachTickets([]))
      .finally(() => setAttachTicketsLoading(false))
  }

  const filteredAttachTickets = attachFilter.trim()
    ? attachTickets.filter(
        (t) =>
          (t.ticketNumber && t.ticketNumber.toLowerCase().includes(attachFilter.trim().toLowerCase())) ||
          t.companyName.toLowerCase().includes(attachFilter.trim().toLowerCase()) ||
          (t.contact && t.contact.toLowerCase().includes(attachFilter.trim().toLowerCase()))
      )
    : attachTickets

  const attachToTicket = async (autotaskTicketId: number) => {
    setAttachLoading(true)
    setAttachError('')
    try {
      await onAttachToTicket(note.id, autotaskTicketId)
      setAttachModalOpen(false)
    } catch (e) {
      setAttachError(e instanceof Error ? e.message : 'Error al anexar al ticket')
    } finally {
      setAttachLoading(false)
    }
  }

  return (
    <div className="p-4 rounded-xl border border-slate-700 bg-slate-800/30 flex flex-col gap-2">
      <p className="text-slate-200 whitespace-pre-wrap">{note.content}</p>
      {note.attachmentUrl && (
        <a href={note.attachmentUrl} target="_blank" rel="noopener noreferrer" className="text-sm text-brand-400 hover:underline">Ver evidencia / adjunto</a>
      )}
      {note.linkedAutotaskTicketId != null && (
        <p className="text-sm text-emerald-400/90">Anexado a ticket Autotask #{note.linkedAutotaskTicketId}</p>
      )}
      {note.tags && !editingTags && (
        <div className="flex flex-wrap gap-1">
          {note.tags.split(',').map((t) => t.trim()).filter(Boolean).map((t) => (
            <span key={t} className="px-2 py-0.5 rounded text-xs bg-slate-600/50 text-slate-400">{t}</span>
          ))}
        </div>
      )}
      {editingTags && (
        <div className="flex gap-2 items-center">
          <input
            type="text"
            value={tagsValue}
            onChange={(e) => setTagsValue(e.target.value)}
            placeholder="Etiquetas separadas por comas"
            className="flex-1 px-2 py-1 rounded border border-slate-600 bg-slate-800 text-white text-sm"
          />
          <button type="button" onClick={saveTags} className="text-brand-400 text-sm">Guardar</button>
          <button type="button" onClick={() => { setEditingTags(false); setTagsValue(note.tags ?? ''); }} className="text-slate-500 text-sm">Cancelar</button>
        </div>
      )}
      <div className="flex items-center justify-between text-xs text-slate-500 flex-wrap gap-1">
        <span>{new Date(note.createdAt).toLocaleString('es')}</span>
        <div className="flex gap-2">
          {!editingTags && (
            <button type="button" onClick={() => setEditingTags(true)} className="text-slate-400 hover:text-white">
              {note.tags ? 'Editar etiquetas' : 'Añadir etiquetas'}
            </button>
          )}
          {note.linkedAutotaskTicketId == null && (
            <button type="button" onClick={openAttachModal} className="text-slate-400 hover:text-white">
              Anexar a ticket existente
            </button>
          )}
          {!note.convertedToTicket && (
            <button type="button" onClick={onConvertClick} className="text-brand-400 hover:text-brand-300 font-medium">
              Convertir a ticket
            </button>
          )}
          {note.convertedToTicket && <span className="text-emerald-500/80">Convertido a ticket</span>}
        </div>
      </div>
      {attachModalOpen && (
        <div className="fixed inset-0 z-20 flex items-center justify-center bg-black/60 p-4" role="dialog" aria-modal="true" aria-labelledby="attach-ticket-modal-title">
          <div className="bg-slate-800 rounded-xl border border-slate-600 shadow-xl max-w-lg w-full max-h-[80vh] flex flex-col p-4">
            <h3 id="attach-ticket-modal-title" className="text-lg font-semibold text-white mb-2">Anexar esta anotación a un ticket de Autotask</h3>
            <p className="text-slate-400 text-sm mb-3">El contenido de la nota se agregará como nota al ticket en Autotask sin tener que entrar en Autotask. Elige un ticket:</p>
            {attachError && <p className="text-red-400 text-sm mb-2">{attachError}</p>}
            <input
              type="text"
              value={attachFilter}
              onChange={async (e) => {
                const value = e.target.value
                setAttachFilter(value)
                const trimmed = value.trim()
                if (attachDebounceRef.current) {
                  window.clearTimeout(attachDebounceRef.current)
                }
                if (trimmed.length >= 4) {
                  attachDebounceRef.current = window.setTimeout(async () => {
                    setAttachTicketsLoading(true)
                    setAttachError('')
                    const currentSeq = attachQuerySeqRef.current + 1
                    attachQuerySeqRef.current = currentSeq
                    attachLastQueryRef.current = trimmed
                    try {
                      const list = await api.autotask.tickets(undefined, trimmed)
                      // Evita sobrescribir resultados si llegó una respuesta vieja.
                      if (currentSeq === attachQuerySeqRef.current && trimmed === attachLastQueryRef.current) {
                        setAttachTickets(list)
                      }
                    } catch {
                      setAttachTickets([])
                    } finally {
                      setAttachTicketsLoading(false)
                    }
                  }, 350)
                }
              }}
              placeholder="Escribe el número de ticket (ej. T20250930.0020) o filtra por empresa/contacto..."
              className="mb-3 px-3 py-2 rounded-lg border border-slate-600 bg-slate-800 text-white text-sm placeholder-slate-500"
              aria-label="Buscar tickets por número o por texto"
            />
            <div className="overflow-auto flex-1 space-y-1 mb-3">
              {attachTicketsLoading && <p className="text-slate-500 text-sm">Cargando tickets desde Autotask...</p>}
              {!attachTicketsLoading && filteredAttachTickets.length === 0 && (
                <p className="text-slate-500 text-sm">
                  {attachTickets.length === 0 ? 'No hay tickets abiertos o no se pudo cargar la lista.' : 'Ningún ticket coincide con el filtro.'}
                </p>
              )}
              {!attachTicketsLoading &&
                filteredAttachTickets.map((t) => (
                  <button
                    key={t.id}
                    type="button"
                    onClick={() => attachToTicket(t.id)}
                    disabled={attachLoading}
                    className="w-full text-left px-3 py-2 rounded-lg border border-slate-600 bg-slate-700/50 text-slate-200 hover:bg-slate-600 disabled:opacity-50 text-sm"
                  >
                    <span className="font-medium">{t.ticketNumber ?? `#${t.id}`}</span> — {t.companyName} / {t.contact} ({t.statusLabel ?? t.status})
                  </button>
                ))}
            </div>
            <button type="button" onClick={() => setAttachModalOpen(false)} className="px-4 py-2 rounded-lg border border-slate-600 text-slate-400 text-sm hover:bg-slate-700/50">
              Cancelar
            </button>
          </div>
        </div>
      )}
      {convertingNoteId === note.id && (
        <ConvertirATicket
          noteId={note.id}
          noteContent={note.content}
          onDone={onConverted}
          onCancel={onCancelConvert}
        />
      )}
    </div>
  )
}
