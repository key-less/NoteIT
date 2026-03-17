import { useState, useEffect, useRef } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, type NoteSearchResultDto } from '../api/client'

export function SearchNotesBar() {
  const [query, setQuery] = useState('')
  const [results, setResults] = useState<NoteSearchResultDto[]>([])
  const [open, setOpen] = useState(false)
  const [loading, setLoading] = useState(false)
  const debounceRef = useRef<ReturnType<typeof setTimeout>>()
  const containerRef = useRef<HTMLDivElement>(null)
  const navigate = useNavigate()

  useEffect(() => {
    clearTimeout(debounceRef.current)
    if (!query.trim()) {
      setResults([])
      setOpen(false)
      return
    }
    debounceRef.current = setTimeout(() => {
      setLoading(true)
      api.search.notes(query.trim())
        .then((list) => {
          setResults(list)
          setOpen(list.length > 0)
        })
        .catch(() => setResults([]))
        .finally(() => setLoading(false))
    }, 300)
    return () => clearTimeout(debounceRef.current)
  }, [query])

  useEffect(() => {
    function handleClickOutside(e: MouseEvent) {
      if (containerRef.current && !containerRef.current.contains(e.target as Node)) setOpen(false)
    }
    document.addEventListener('mousedown', handleClickOutside)
    return () => document.removeEventListener('mousedown', handleClickOutside)
  }, [])

  const goToBlock = (blockId: string) => {
    setOpen(false)
    setQuery('')
    navigate('/', { state: { blockId } })
  }

  return (
    <div ref={containerRef} className="relative w-full max-w-xs">
      <input
        type="search"
        value={query}
        onChange={(e) => setQuery(e.target.value)}
        placeholder="Buscar en notas..."
        className="w-full px-3 py-1.5 rounded-lg border border-slate-600 bg-slate-800 text-white text-sm placeholder-slate-500 focus:outline-none focus:ring-2 focus:ring-brand-500"
        aria-label="Buscar en notas"
      />
      {loading && <span className="absolute right-3 top-1/2 -translate-y-1/2 text-xs text-slate-500">...</span>}
      {open && results.length > 0 && (
        <ul className="absolute z-30 mt-1 w-full max-h-64 overflow-auto rounded-lg border border-slate-600 bg-slate-800 py-1 shadow-xl">
          {results.map((r) => (
            <li key={r.noteId}>
              <button
                type="button"
                onClick={() => goToBlock(r.noteBlockId)}
                className="w-full text-left px-3 py-2 hover:bg-slate-700 border-b border-slate-700/50 last:border-0"
              >
                <span className="text-xs text-slate-500 block">{r.blockTitle}</span>
                <span className="text-sm text-slate-200 line-clamp-2">{r.contentSnippet}</span>
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
