import { useEffect, useState, useRef, useId } from 'react'

type Option = { id: number; label: string }

type Props = {
  value: string
  onSelect: (id: number, label: string) => void
  onSearch: (query: string) => Promise<Option[]>
  placeholder: string
  disabled?: boolean
  onFocus?: () => void
  onBlur?: () => void
  'aria-label'?: string
}

export function AutocompleteLookup({ value, onSelect, onSearch, placeholder, disabled, onFocus, onBlur, 'aria-label': ariaLabel }: Props) {
  const [query, setQuery] = useState(value)
  const [options, setOptions] = useState<Option[]>([])
  const [open, setOpen] = useState(false)
  const [loading, setLoading] = useState(false)
  const debounceRef = useRef<ReturnType<typeof setTimeout>>()
  const containerRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    setQuery(value)
  }, [value])

  useEffect(() => {
    if (disabled) return
    clearTimeout(debounceRef.current)
    if (!query.trim()) {
      setOptions([])
      setOpen(false)
      return
    }
    debounceRef.current = setTimeout(() => {
      setLoading(true)
      onSearch(query.trim())
        .then((list) => {
          setOptions(list)
          setOpen(list.length > 0)
        })
        .catch(() => setOptions([]))
        .finally(() => setLoading(false))
    }, 300)
    return () => clearTimeout(debounceRef.current)
  }, [query, disabled, onSearch])

  useEffect(() => {
    function handleClickOutside(e: MouseEvent) {
      if (containerRef.current && !containerRef.current.contains(e.target as Node)) setOpen(false)
    }
    document.addEventListener('mousedown', handleClickOutside)
    return () => document.removeEventListener('mousedown', handleClickOutside)
  }, [])

  const baseId = useId()
  const inputId = baseId.replace(/:/g, '-') || 'autocomplete-lookup'
  const listboxId = inputId + '-listbox'
  const accessibleName = ariaLabel ?? placeholder ?? 'Campo de búsqueda'

  return (
    <div ref={containerRef} className="relative">
      <label htmlFor={inputId} className="sr-only">
        {accessibleName}
      </label>
      <input
        id={inputId}
        type="text"
        value={query}
        onChange={(e) => setQuery(e.target.value)}
        onFocus={() => { if (query.trim() && options.length > 0) setOpen(true); onFocus?.() }}
        onBlur={() => { onBlur?.() }}
        placeholder={placeholder}
        disabled={disabled}
        className="w-full px-3 py-2 rounded-lg border border-slate-600 bg-slate-800 text-white text-sm focus:outline-none focus:ring-2 focus:ring-brand-500 disabled:opacity-50"
        aria-label={accessibleName}
        title={accessibleName}
        autoComplete="off"
      />
      {loading && (
        <span className="absolute right-3 top-1/2 -translate-y-1/2 text-xs text-slate-500" aria-hidden="true">...</span>
      )}
      {open && options.length > 0 && (
        <ul
          id={listboxId}
          className="absolute z-10 mt-1 w-full max-h-48 overflow-auto rounded-lg border border-slate-600 bg-slate-800 py-1 shadow-lg"
          role="listbox"
          aria-label={accessibleName}
        >
          {options.map((opt) => (
            <li
              key={opt.id}
              role="option"
              tabIndex={0}
              className="px-3 py-2 text-sm text-slate-200 hover:bg-slate-700 cursor-pointer"
              onMouseDown={() => {
                onSelect(opt.id, opt.label)
                setQuery(opt.label)
                setOpen(false)
              }}
            >
              {opt.label}
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}
