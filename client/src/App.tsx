import { Routes, Route, NavLink } from 'react-router-dom'
import { SearchNotesBar } from './components/SearchNotesBar'
import { Anotaciones } from './features/anotaciones/Anotaciones'
import { Tickets } from './features/tickets/Tickets'
import { Historial } from './features/historial/Historial'
import { Resumen } from './features/dashboard/Resumen'

function App() {
  return (
    <div className="min-h-screen flex flex-col">
      <header className="border-b border-slate-700/60 bg-ink-900/80 backdrop-blur sticky top-0 z-10">
        <div className="max-w-6xl mx-auto px-4 py-3 flex items-center justify-between gap-4 flex-wrap">
          <h1 className="text-xl font-semibold text-white tracking-tight">
            NoteIT
          </h1>
          <div className="flex-1 min-w-[200px] max-w-sm">
            <SearchNotesBar />
          </div>
          <nav className="flex gap-1">
            <NavLink
              to="/resumen"
              className={({ isActive }) =>
                `px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
                  isActive
                    ? 'bg-brand-600 text-white'
                    : 'text-slate-400 hover:text-white hover:bg-slate-700/50'
                }`
              }
            >
              Resumen
            </NavLink>
            <NavLink
              to="/"
              className={({ isActive }) =>
                `px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
                  isActive
                    ? 'bg-brand-600 text-white'
                    : 'text-slate-400 hover:text-white hover:bg-slate-700/50'
                }`
              }
            >
              Anotaciones
            </NavLink>
            <NavLink
              to="/tickets"
              className={({ isActive }) =>
                `px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
                  isActive
                    ? 'bg-brand-600 text-white'
                    : 'text-slate-400 hover:text-white hover:bg-slate-700/50'
                }`
              }
            >
              Tickets
            </NavLink>
            <NavLink
              to="/historial"
              className={({ isActive }) =>
                `px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
                  isActive
                    ? 'bg-brand-600 text-white'
                    : 'text-slate-400 hover:text-white hover:bg-slate-700/50'
                }`
              }
            >
              Historial
            </NavLink>
          </nav>
        </div>
      </header>
      <main className="flex-1 max-w-6xl w-full mx-auto px-4 py-6">
        <Routes>
          <Route path="/resumen" element={<Resumen />} />
          <Route path="/" element={<Anotaciones />} />
          <Route path="/tickets" element={<Tickets />} />
          <Route path="/historial" element={<Historial />} />
        </Routes>
      </main>
    </div>
  )
}

export default App
