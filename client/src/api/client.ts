const BASE = '/api'

const API_CONNECTION_ERROR =
  'No se pudo conectar con la API. Comprueba que el backend esté en ejecución (por ejemplo: ejecuta el proyecto NoteIT.API en el puerto 5001).'

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  let res: Response
  try {
    res = await fetch(BASE + path, {
      headers: { 'Content-Type': 'application/json', ...options?.headers },
      ...options,
    })
  } catch (err) {
    const msg = err instanceof Error ? err.message : String(err)
    if (msg === 'Failed to fetch' || msg.includes('Load failed') || msg.includes('NetworkError'))
      throw new Error(API_CONNECTION_ERROR)
    throw err
  }
  if (!res.ok) {
    const text = await res.text().catch(() => res.statusText)
    try {
      const json = JSON.parse(text) as { error?: string }
      if (typeof json?.error === 'string') throw new Error(json.error)
    } catch (e) {
      if (e instanceof Error && e.message !== text) throw e
    }
    if (res.status === 502 || res.status === 503 || res.status === 504)
      throw new Error(API_CONNECTION_ERROR)
    throw new Error(text)
  }
  if (res.status === 204) return undefined as T
  return res.json()
}

export const api = {
  noteBlocks: {
    list: () => request<NoteBlockDto[]>('/NoteBlocks'),
    create: (title: string) =>
      request<{ id: string }>('/NoteBlocks', {
        method: 'POST',
        body: JSON.stringify({ title }),
      }),
  },
  notes: {
    list: (blockId: string) => request<NoteDto[]>(`/blocks/${blockId}/notes`),
    create: (blockId: string, content: string, tags?: string, attachmentUrl?: string) =>
      request<{ id: string }>(`/blocks/${blockId}/notes`, {
        method: 'POST',
        body: JSON.stringify({ content, tags: tags ?? null, attachmentUrl: attachmentUrl ?? null }),
      }),
    update: (blockId: string, noteId: string, body: { content?: string; tags?: string; attachmentUrl?: string }) =>
      request<void>(`/blocks/${blockId}/notes/${noteId}`, {
        method: 'PUT',
        body: JSON.stringify(body),
      }),
    attachToTicket: (blockId: string, noteId: string, autotaskTicketId: number) =>
      request<void>(`/blocks/${blockId}/notes/${noteId}/attach-to-ticket`, {
        method: 'POST',
        body: JSON.stringify({ autotaskTicketId }),
      }),
  },
  tickets: {
    list: (status?: string) =>
      request<TicketDto[]>(status ? `/Tickets?status=${encodeURIComponent(status)}` : '/Tickets'),
    convert: (body: ConvertNoteToTicketRequest) =>
      request<TicketDto>('/Tickets/convert', { method: 'POST', body: JSON.stringify(body) }),
    retryAutotask: (ticketId: string) =>
      request<TicketDto>(`/Tickets/${ticketId}/retry-autotask`, { method: 'POST' }),
    sync: () => request<{ updated: number }>('/Tickets/sync', { method: 'POST' }),
  },
  ai: {
    enrich: (noteContent: string) =>
      request<{ clearDescription: string; stepsToReproduce: string }>('/Ai/enrich', {
        method: 'POST',
        body: JSON.stringify({ noteContent }),
      }),
    query: (noteBlockId: string | null, userQuery: string) =>
      request<{ answer: string }>('/Ai/query', {
        method: 'POST',
        body: JSON.stringify({ noteBlockId, userQuery }),
      }),
  },
  autotask: {
    companies: (q?: string) =>
      request<CompanyLookupDto[]>(`/Autotask/companies?${q != null ? `q=${encodeURIComponent(q)}&` : ''}limit=20`),
    contacts: (companyId: number, q?: string) =>
      request<ContactLookupDto[]>(`/Autotask/companies/${companyId}/contacts?${q != null ? `q=${encodeURIComponent(q)}&` : ''}limit=30`),
    resources: () => request<ResourceLookupDto[]>('/Autotask/resources?limit=100'),
    recent: () => request<{ companies: { id: number; name: string }[]; contacts: { id: number; name: string }[] }>('/Autotask/recent'),
    tickets: (status?: string, ticketNumber?: string) =>
      request<AutotaskTicketPickerDto[]>(
        `/Autotask/tickets?limit=50${status ? `&status=${encodeURIComponent(status)}` : ''}${
          ticketNumber ? `&ticketNumber=${encodeURIComponent(ticketNumber)}` : ''
        }`
      ),
    queues: () => request<AutotaskQueueDto[]>('/Autotask/queues'),
  },
  dashboard: {
    summary: () => request<DashboardSummaryDto>('/Dashboard/summary'),
  },
  search: {
    notes: (q: string, blockId?: string, tag?: string) =>
      request<NoteSearchResultDto[]>(
        `/Search/notes?q=${encodeURIComponent(q)}&limit=50${blockId ? `&blockId=${blockId}` : ''}${tag ? `&tag=${encodeURIComponent(tag)}` : ''}`
      ),
  },
  templates: {
    list: () => request<TemplateDto[]>('/Templates'),
    create: (body: { title: string; body: string; steps?: string; category?: string }) =>
      request<TemplateDto>('/Templates', { method: 'POST', body: JSON.stringify(body) }),
    createNoteFrom: (noteBlockId: string, templateId: string) =>
      request<{ noteId: string }>('/Templates/create-note', {
        method: 'POST',
        body: JSON.stringify({ noteBlockId, templateId }),
      }),
  },
}

export interface DashboardSummaryDto {
  ticketsCreatedToday: number
  ticketsClosedToday: number
  ticketsInProgress: number
  ticketsWaitingCustomer: number
  ticketsWaitingVendor: number
  ticketsOnHold: number
  notesCreatedToday: number
}

export interface NoteSearchResultDto {
  noteId: string
  noteBlockId: string
  blockTitle: string
  contentSnippet: string
  createdAt: string
}

export interface TemplateDto {
  id: string
  title: string
  body: string
  steps: string | null
  category: string | null
  createdAt: string
}

export interface CompanyLookupDto {
  id: number
  companyName: string
}

export interface ContactLookupDto {
  id: number
  firstName: string
  lastName: string
  email: string | null
}

export interface ResourceLookupDto {
  id: number
  name: string
}

export interface NoteBlockDto {
  id: string
  title: string
  createdAt: string
  updatedAt: string | null
  notesCount: number
}

export interface NoteDto {
  id: string
  noteBlockId: string
  content: string
  tags: string | null
  attachmentUrl: string | null
  createdAt: string
  updatedAt: string | null
  convertedToTicket: boolean
  linkedAutotaskTicketId: number | null
  linkedAt: string | null
}

export interface AutotaskTicketPickerDto {
  id: number
  ticketNumber: string | null
  companyName: string
  contact: string
  status: string
  statusLabel?: string | null
}

export interface AutotaskQueueDto {
  id: number
  name: string
}

export interface TicketDto {
  id: string
  noteId: string | null
  companyName: string
  resource: string
  contact: string
  status: string
  priority: string
  dueDate: string | null
  description: string
  stepsToReproduce: string | null
  autotaskTicketId: number | null
  createdAt: string
  lastSyncedAt: string | null
  isClosed: boolean
}

export interface ConvertNoteToTicketRequest {
  noteId: string
  companyName: string
  companyId: number | null
  resource: string
  resourceId: number | null
  contact: string
  contactId: number | null
  status: string | null
  priority: 1 | 2 | 3
  useAiToEnrich: boolean
  dueDate: string | null
  queueId?: number | null
}
