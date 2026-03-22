import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../contexts/AuthContext'
import { departmentService, employeeService } from '../services/api'

function StatCard({ icon, label, value, color, link }) {
  const navigate = useNavigate()
  return (
    <div
      className="stat-card cursor-pointer"
      onClick={() => navigate(link)}
      role="button"
      tabIndex={0}
    >
      <div className={`w-14 h-14 rounded-2xl ${color} flex items-center justify-center
                       text-2xl flex-shrink-0 shadow-lg`}>
        {icon}
      </div>
      <div>
        <p className="text-sm text-black font-medium">{label}</p>
        <p className="text-3xl font-bold text-black mt-0.5">{value ?? '—'}</p>
      </div>
    </div>
  )
}

export default function Dashboard() {
  const { auth, isAdmin, isHR } = useAuth()
  const [deptCount, setDeptCount] = useState(null)
  const [empCount,  setEmpCount]  = useState(null)
  const [loading,   setLoading]   = useState(true)

  useEffect(() => {
    Promise.all([
      departmentService.getAll(),
      employeeService.getAll(),
    ]).then(([depts, emps]) => {
      setDeptCount(depts.data?.length ?? 0)
      setEmpCount(emps.data?.length ?? 0)
    }).catch(() => {}).finally(() => setLoading(false))
  }, [])

  const hour = new Date().getHours()
  const greeting =
    hour < 12 ? 'Good morning' :
    hour < 18 ? 'Good afternoon' :
    'Good evening'

  return (
    <div className="space-y-8 animate-fade-in">
      {/* Header */}
      <div>
        <h1 className="text-3xl font-bold text-black">
          {greeting},{' '}
          <span className="text-gradient capitalize">{auth?.username}</span> 👋
        </h1>
        <p className="text-black mt-1">
          Welcome to TechNova HR Management System
        </p>
      </div>

      {/* Role banner */}
      <div className="glass-card p-4 flex items-center gap-4">
        <div className="w-10 h-10 rounded-xl bg-gradient-to-br from-white to-black
                        flex items-center justify-center text-black text-sm font-bold">
          {auth?.username?.[0]?.toUpperCase()}
        </div>
        <div>
          <p className="text-black font-semibold">{auth?.username}</p>
          <div className="flex items-center gap-2 mt-0.5">
            <span className={`badge ${
              auth?.role === 'Admin' ? 'badge-admin'
              : auth?.role === 'HR' ? 'badge-hr'
              : 'badge-user'
            }`}>
              {auth?.role} Role
            </span>
            <span className="text-xs text-black">
              {auth?.role === 'Admin' ? 'Full system access'
               : auth?.role === 'HR' ? 'Manage departments & employees'
               : 'Read-only access'}
            </span>
          </div>
        </div>
      </div>

      {/* Stats Grid */}
      <div>
        <h2 className="text-lg font-semibold text-black mb-4">System Overview</h2>
        {loading ? (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
            {[1,2,3].map(i => (
              <div key={i} className="card p-6 h-24 animate-pulse-soft bg-white" />
            ))}
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
            <StatCard
              icon="🏢" label="Total Departments" value={deptCount}
              color="bg-black" link="/departments"
            />
            <StatCard
              icon="👥" label="Total Employees" value={empCount}
              color="bg-black" link="/employees"
            />
            <StatCard
              icon="📊" label="Employee Report" value="View"
              color="bg-black" link="/report"
            />
          </div>
        )}
      </div>

      {/* Quick Access */}
      <div>
        <h2 className="text-lg font-semibold text-black mb-4">Quick Access</h2>
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          {(isAdmin || isHR) && (
            <>
              <QuickLink href="/departments" icon="🏢" title="Manage Departments"
                desc="Add, edit, and organize departments" />
              <QuickLink href="/employees" icon="👥" title="Manage Employees"
                desc="View, add, and edit employee records" />
            </>
          )}
          <QuickLink href="/report" icon="📊" title="Employee Report"
            desc="Comprehensive employee & department report" />
          {isAdmin && (
            <QuickLink href="/users" icon="🔐" title="User Management"
              desc="Create and manage system user accounts" />
          )}
        </div>
      </div>
    </div>
  )
}

function QuickLink({ href, icon, title, desc }) {
  const navigate = useNavigate()
  return (
    <button
      onClick={() => navigate(href)}
      className="card p-5 text-left flex items-start gap-4
                 hover:scale-[1.02] transition-all duration-200
                 hover:border-black group w-full"
    >
      <span className="text-2xl mt-0.5">{icon}</span>
      <div>
        <p className="font-semibold text-black group-hover:text-black
                      transition-colors">{title}</p>
        <p className="text-sm text-black mt-0.5">{desc}</p>
      </div>
    </button>
  )
}
