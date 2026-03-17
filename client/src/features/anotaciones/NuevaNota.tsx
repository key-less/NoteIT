import { useState } from 'react'

type Props = { onAdd: (content: string, tags?: string, attachmentUrl?: string) => Promise<void> }

export function NuevaNota({ onAdd }: Props) {
  const [content, setContent] = useState('')
  const [tags, setTags] = useState('')
  const [attachmentUrl, setAttachmentUrl] = useState('')
  const [sending, setSending] = useState(false)

  const submit = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!content.trim() || sending) return
    setSending(true)
    try {
      await onAdd(content.trim(), tags.trim() || undefined, attachmentUrl.trim() || undefined)
      setContent('')
      setTags('')
      setAttachmentUrl('')
    } finally {
      setSending(false)
    }
  }

  return (
    <form onSubmit={submit} className="space-y-2">
      <div className="flex gap-2">
        <input
          type="text"
          value={content}
          onChange={(e) => setContent(e.target.value)}
          placeholder="Escribe una anotación..."
          className="flex-1 px-4 py-3 rounded-xl border border-slate-600 bg-slate-800/50 text-white placeholder-slate-500 focus:outline-none focus:ring-2 focus:ring-brand-500 focus:border-transparent"
        />
        <button
          type="submit"
          disabled={!content.trim() || sending}
          className="px-5 py-3 rounded-xl bg-brand-600 text-white font-medium hover:bg-brand-500 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
        >
          {sending ? '...' : '+'}
        </button>
      </div>
      <input
        type="text"
        value={tags}
        onChange={(e) => setTags(e.target.value)}
        placeholder="Etiquetas (separadas por comas)"
        className="w-full px-4 py-2 rounded-lg border border-slate-600 bg-slate-800/50 text-white text-sm placeholder-slate-500 focus:outline-none focus:ring-2 focus:ring-brand-500"
      />
      <input
        type="url"
        value={attachmentUrl}
        onChange={(e) => setAttachmentUrl(e.target.value)}
        placeholder="Link a evidencia (screenshot, log)..."
        className="w-full px-4 py-2 rounded-lg border border-slate-600 bg-slate-800/50 text-white text-sm placeholder-slate-500 focus:outline-none focus:ring-2 focus:ring-brand-500"
      />
    </form>
  )
}
