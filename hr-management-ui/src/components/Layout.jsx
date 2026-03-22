import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../contexts/AuthContext'

const NavIcon = ({ icon }) => (
  <span className="text-lg leading-none">{icon}</span>
)

function SidebarItem({ to, icon, label, badge }) {
  return (
    <NavLink
      to={to}
      className={({ isActive }) =>
        isActive ? 'nav-item-active' : 'nav-item'
      }
    >
      <NavIcon icon={icon} />
      <span className="flex-1">{label}</span>
      {badge && <span className="badge badge-admin">{badge}</span>}
    </NavLink>
  )
}

export default function Layout() {
  const { auth, logout, isAdmin, canWrite } = useAuth()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  return (
    <div className="flex h-screen overflow-hidden bg-white">
      <aside className="w-64 flex-shrink-0 flex flex-col bg-white border-r border-black">
        {/* Logo */}
        <div className="p-6 border-b border-black">
          <div className="flex items-center gap-3">
            <div className="w-9 h-9 rounded-xl bg-gradient-to-br from-white to-black
                            flex items-center justify-center text-black font-bold text-sm shadow-lg">
              TN
            </div>
            <div>
              <p className="font-bold text-black text-sm leading-none">TechNova</p>
              <p className="text-xs text-black mt-0.5">HR Management</p>
            </div>
          </div>
        </div>

        {/* Navigation */}
        <nav className="flex-1 p-4 space-y-1 overflow-y-auto">
          <p className="text-xs font-semibold text-black uppercase tracking-widest px-3 py-2">
            Overview
          </p>
          <SidebarItem to="/dashboard"   icon="🏠" label="Dashboard" />

          <p className="text-xs font-semibold text-black uppercase tracking-widest px-3 py-2 mt-4">
            Management
          </p>
          <SidebarItem to="/departments" icon="🏢" label="Departments" />
          <SidebarItem to="/employees"   icon="👥" label="Employees" />
          <SidebarItem to="/report"      icon="📊" label="Report" />

          {isAdmin && (
            <>
              <p className="text-xs font-semibold text-black uppercase tracking-widest px-3 py-2 mt-4">
                Admin
              </p>
              <SidebarItem to="/users" icon="🔐" label="Users" badge="Admin" />
            </>
          )}
        </nav>

        {/* User info + logout */}
        <div className="p-4 border-t border-black">
          <div className="flex items-center gap-3 mb-3">
            <div className="w-9 h-9 rounded-full bg-gradient-to-br from-white to-black
                            flex items-center justify-center text-black font-semibold text-sm flex-shrink-0">
              {auth?.username?.[0]?.toUpperCase() || '?'}
            </div>
            <div className="min-w-0">
              <p className="text-sm font-semibold text-black truncate">{auth?.username}</p>
              <span className={`badge ${
                auth?.role === 'Admin' ? 'badge-admin'
                : auth?.role === 'HR' ? 'badge-hr'
                : 'badge-user'
              }`}>
                {auth?.role}
              </span>
            </div>
          </div>
          <button onClick={handleLogout} className="btn-secondary w-full justify-center text-xs">
            🚪 Sign Out
          </button>
        </div>
      </aside>

      <main className="flex-1 overflow-y-auto">
        <div className="p-8 animate-fade-in">
          <Outlet />
        </div>
      </main>
    </div>
  )
}
