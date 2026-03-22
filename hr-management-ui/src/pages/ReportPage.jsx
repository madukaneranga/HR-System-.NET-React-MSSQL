import { useEffect, useState, useCallback } from 'react'
import { reportService } from '../services/api'

const calcAge = (dob) => {
  if (!dob) return 0
  const today = new Date()
  const birth = new Date(dob)
  let age = today.getFullYear() - birth.getFullYear()
  const m = today.getMonth() - birth.getMonth()
  if (m < 0 || (m === 0 && today.getDate() < birth.getDate())) age--
  return age
}

export default function ReportPage() {
  const [report,  setReport]  = useState([])
  const [loading, setLoading] = useState(true)
  const [error,   setError]   = useState('')
  const [search,  setSearch]  = useState('')
  const [sortKey, setSortKey] = useState('fullName')
  const [sortDir, setSortDir] = useState('asc')

  const load = useCallback(async () => {
    setLoading(true)
    setError('')
    try {
      const res = await reportService.getEmployeeReport()
      setReport(res.data || [])
    } catch {
      setError('Unable to fetch the employee report right now. Please try again in a moment.')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => { load() }, [load])

  const handleSort = (key) => {
    if (sortKey === key) {
      setSortDir(d => d === 'asc' ? 'desc' : 'asc')
    } else {
      setSortKey(key)
      setSortDir('asc')
    }
  }

  const SortArrow = ({ col }) => (
    <span className="ml-1 text-xs">
      {sortKey === col ? (sortDir === 'asc' ? '↑' : '↓') : '↕'}
    </span>
  )

  const Th = ({ label, col, align = '' }) => (
    <th
      className={`table-header cursor-pointer hover:text-black transition-colors select-none ${align}`}
      onClick={() => handleSort(col)}
    >
      {label}<SortArrow col={col} />
    </th>
  )

  const filtered = report
    .filter(r => {
      const s = search.toLowerCase()
      return (
        r.fullName.toLowerCase().includes(s) ||
        r.emailAddress.toLowerCase().includes(s) ||
        r.departmentInfo?.toLowerCase().includes(s)
      )
    })
    .sort((a, b) => {
      let av = a[sortKey], bv = b[sortKey]
      if (typeof av === 'string') av = av.toLowerCase()
      if (typeof bv === 'string') bv = bv.toLowerCase()
      if (av < bv) return sortDir === 'asc' ? -1 : 1
      if (av > bv) return sortDir === 'asc' ? 1 : -1
      return 0
    })

  const avgSalary = report.length
    ? (report.reduce((s, r) => s + r.salary, 0) / report.length)
    : 0

  return (
    <div className="space-y-6 animate-fade-in">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-black">Employee Report</h1>
          <p className="text-black text-sm mt-0.5">
            Read-only view • {report.length} record{report.length !== 1 ? 's' : ''}
          </p>
        </div>
        <button
          onClick={load}
          className="btn-secondary text-sm"
          disabled={loading}
          id="report-refresh-btn"
        >
          🔄 Refresh
        </button>
      </div>

      {!loading && report.length > 0 && (
        <div className="grid grid-cols-3 gap-4">
          <div className="card p-4 text-center">
            <p className="text-3xl font-bold text-black">{report.length}</p>
            <p className="text-xs text-black mt-1">Total Employees</p>
          </div>
          <div className="card p-4 text-center">
            <p className="text-3xl font-bold text-black mt-1">
              LKR {Math.round(avgSalary).toLocaleString()}
            </p>
            <p className="text-xs text-black mt-1">Avg. Salary</p>
          </div>
          <div className="card p-4 text-center">
            <p className="text-3xl font-bold text-black">
              {Math.round(report.reduce((s, r) => s + calcAge(r.dateOfBirth), 0) / report.length)}
            </p>
            <p className="text-xs text-black mt-1">Avg. Age</p>
          </div>
        </div>
      )}

      <input
        type="search"
        value={search}
        onChange={e => setSearch(e.target.value)}
        className="input max-w-xs"
        placeholder="🔍 Search report..."
        id="report-search"
      />

      {error && (
        <div className="p-3 rounded-lg bg-black text-white text-sm">
          {error}
        </div>
      )}

      <div className="card overflow-hidden">
        {loading ? (
          <div className="flex items-center justify-center h-64 text-black">
            <span className="w-6 h-6 border-2 border-black border-t-transparent
                             rounded-full animate-spin mr-3" />
            Generating report...
          </div>
        ) : filtered.length === 0 ? (
          <div className="flex flex-col items-center justify-center h-48 text-black">
            <span className="text-4xl mb-2">📊</span>
            <p>{search ? 'No results match your search.' : 'No data available.'}</p>
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full" id="employee-report-table">
              <thead>
                <tr>
                  <th className="table-header">#</th>
                  <Th label="Full Name"    col="fullName" />
                  <Th label="Email"        col="emailAddress" />
                  <Th label="Date of Birth" col="dateOfBirth" />
                  <Th label="Age"          col="age" />
                  <Th label="Salary"       col="salary" />
                  <Th label="Depts."       col="departmentCount" />
                  <th className="table-header">Department Info</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map((row, idx) => {
                  const age = calcAge(row.dateOfBirth)
                  return (
                    <tr key={row.employeeId} className="table-row">
                      <td className="table-cell text-black">{idx + 1}</td>
                      <td className="table-cell">
                        <div className="flex items-center gap-3">
                          <div className="w-8 h-8 rounded-full bg-gradient-to-br
                                          from-white to-black flex items-center
                                          justify-center text-black text-xs font-bold flex-shrink-0">
                            {row.fullName.split(' ').map(n => n[0]).join('').slice(0, 2)}
                          </div>
                          <span className="font-medium text-black text-sm">{row.fullName}</span>
                        </div>
                      </td>
                      <td className="table-cell text-black text-sm">
                        {row.emailAddress}
                      </td>
                      <td className="table-cell text-sm">
                        {row.dateOfBirth
                          ? new Date(row.dateOfBirth).toLocaleDateString()
                          : '—'}
                      </td>
                      <td className="table-cell">
                        <span className={`badge ${
                          age < 30 ? 'badge-active'
                          : age < 50 ? 'badge-hr'
                          : 'badge-user'
                        }`}>
                          {age} yrs
                        </span>
                      </td>
                      <td className="table-cell font-semibold text-black">
                        LKR {Number(row.salary).toLocaleString()}
                      </td>
                      <td className="table-cell text-center">
                        <span className="badge badge-admin">{row.departmentCount}</span>
                      </td>
                      <td className="table-cell text-xs text-black max-w-xs">
                        <div className="flex flex-wrap gap-1">
                          {row.departmentInfo !== 'Unassigned'
                            ? row.departmentInfo?.split(' | ').map(d => (
                                <span key={d} className="badge badge-admin text-xs">{d}</span>
                              ))
                            : <span className="text-black italic">Unassigned</span>
                          }
                        </div>
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>

      <p className="text-xs text-black text-right">
        * Age is calculated dynamically from Date of Birth — not stored in database
      </p>
    </div>
  )
}
