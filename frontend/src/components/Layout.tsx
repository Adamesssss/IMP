import type { ReactNode } from 'react'
import { Link, NavLink, Outlet, useLocation } from 'react-router'
import { useAuth } from '../authContext'

// Položky menu podle designu.
const MENU = [
  { label: 'Hlavní stránka', to: null },
  { label: 'Tréninky', to: '/treninky' },
  { label: 'Cviky', to: '/cviky' },
  { label: 'Statistiky', to: null },
  { label: 'AI trenér', to: '/ai-trener' },
  { label: 'Profil', to: '/profil' },
]

// Spodní lišta na mobilu podle mobilního návrhu (pět položek s ikonou).
const MOBILE_MENU = [
  { label: 'Hlavní', to: null, icon: <HomeIcon /> },
  { label: 'Tréninky', to: '/treninky', icon: <BarbellIcon /> },
  { label: 'Statistiky', to: null, icon: <ChartIcon /> },
  { label: 'Trenér', to: '/ai-trener', icon: <ChatIcon /> },
  { label: 'Profil', to: '/profil', icon: <UserIcon /> },
]

export default function Layout() {
  const { user, logout } = useAuth()
  const { pathname } = useLocation()

  // Databáze cviků patří na mobilu pod Tréninky, proto se Tréninky zvýrazní i na stránce Cviky.
  function isActive(to: string) {
    return pathname.startsWith(to) || (to === '/treninky' && pathname.startsWith('/cviky'))
  }

  return (
    <div className="app">
      {/* Horní lišta jen pro mobil: logo a ikona profilu. */}
      <header className="mobile-header">
        <Link to="/treninky" className="mobile-logo">
          <BarbellIcon />
          MyWorkout
        </Link>
        <Link to="/profil" className="avatar-btn" aria-label="Profil">
          <UserIcon />
        </Link>
      </header>

      <aside className="sidebar">
        <div className="logo">
          My<span>Workout</span>
        </div>
        <nav>
          {MENU.map((item) =>
            item.to ? (
              <NavLink key={item.label} to={item.to} className="menu-item">
                {item.label}
              </NavLink>
            ) : (
              <span key={item.label} className="menu-item disabled" title="Připravujeme">
                {item.label}
              </span>
            ),
          )}
        </nav>
        <div className="sidebar-user">
          <div className="muted small">Přihlášen</div>
          <div className="bold">{user?.displayName}</div>
          <button className="btn btn-secondary btn-small" onClick={logout}>
            Odhlásit se
          </button>
        </div>
      </aside>

      <main className="content">
        <Outlet />
      </main>

      {/* Spodní navigační lišta jen pro mobil. */}
      <nav className="bottom-nav" aria-label="Hlavní menu">
        {MOBILE_MENU.map((item) =>
          item.to ? (
            <Link key={item.label} to={item.to} className={isActive(item.to) ? 'bottom-item active' : 'bottom-item'}>
              {item.icon}
              <span>{item.label}</span>
            </Link>
          ) : (
            <span key={item.label} className="bottom-item disabled" title="Připravujeme">
              {item.icon}
              <span>{item.label}</span>
            </span>
          ),
        )}
      </nav>
    </div>
  )
}

// Jednoduché obrysové ikony (SVG). Barvu přebírají z textu (currentColor).
function Icon({ children }: { children: ReactNode }) {
  return (
    <svg
      viewBox="0 0 24 24"
      width="22"
      height="22"
      fill="none"
      stroke="currentColor"
      strokeWidth="1.8"
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      {children}
    </svg>
  )
}

function HomeIcon() {
  return (
    <Icon>
      <path d="M4 10.5 12 4l8 6.5V20h-5.5v-6h-5v6H4z" />
    </Icon>
  )
}

function BarbellIcon() {
  return (
    <Icon>
      <path d="M2.5 12h19M6 8v8M9 6.5v11M15 6.5v11M18 8v8" />
    </Icon>
  )
}

function ChartIcon() {
  return (
    <Icon>
      <path d="M4 20h16M7 20v-6M12 20V8M17 20v-9" />
    </Icon>
  )
}

function ChatIcon() {
  return (
    <Icon>
      <path d="M4 5h16v11H9l-5 4z" />
    </Icon>
  )
}

function UserIcon() {
  return (
    <Icon>
      <circle cx="12" cy="8" r="4" />
      <path d="M4.5 20c1.2-3.6 4-5.5 7.5-5.5s6.3 1.9 7.5 5.5" />
    </Icon>
  )
}