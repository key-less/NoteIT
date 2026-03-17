import { useState } from 'react'
import { api } from '../../api/client'

type Props = { noteBlockId: string }

export function ConsultaIA({ noteBlockId }: Props) {
  const [query, setQuery] = useState('')
  const [answer, setAnswer] = useState('')
  const [loading, setLoading] = useState(false)

  const ask = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!query.trim() || loading) return
    setLoading(true)
    setAnswer('')
    try {
      const res = await api.ai.query(noteBlockId, query.trim())
      setAnswer(res.answer)
    } catch (err) {
      setAnswer('Error al consultar. Revisa que el backend y OpenAI estén configurados.')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="p-4 rounded-xl border border-slate-700 bg-slate-800/30">
      <p className="text-sm text-slate-400 mb-2">
        Consulta a la IA sobre tus anotaciones (estilo Copilot: usa el contexto del bloque)
      </p>
      <form onSubmit={ask} className="flex gap-2 mb-2">
        <input
          type="text"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          placeholder="Ej: ¿Qué pendientes tengo de contraseñas?"
          className="flex-1 px-4 py-2 rounded-lg border border-slate-600 bg-slate-800/50 text-white placeholder-slate-500 focus:outline-none focus:ring-2 focus:ring-brand-500"
        />
        <button
          type="submit"
          disabled={!query.trim() || loading}
          className="px-4 py-2 rounded-lg bg-brand-600 text-white text-sm font-medium hover:bg-brand-500 disabled:opacity-50"
        >
          {loading ? '...' : 'Preguntar'}
        </button>
      </form>
      {answer && (
        <div className="mt-2 p-3 rounded-lg bg-slate-900/50 text-slate-300 text-sm whitespace-pre-wrap">
          {answer}
        </div>
      )}
    </div>
  )
}
