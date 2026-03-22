import { useEffect, useState, useCallback } from 'react'
import { useAuth } from '../contexts/AuthContext'
import { employeeService, departmentService } from '../services/api'
import Modal from '../components/Modal'

const calcAge = (dob) => {
  if (!dob) return 0
  const today = new Date()
  const birth = new Date(dob)
  let age = today.getFullYear() - birth.getFullYear()
  const m = today.getMonth() - birth.getMonth()
  if (m < 0 || (m === 0 && today.getDate() < birth.getDate())) age--
  return age
}

const initialForm = {
  firstName: '', lastName: '', emailAddress: '',
  dateOfBirth: '', salary: '', departmentIds: []
}

export default function EmployeesPage() {
  const { canWrite, isAdmin } = useAuth()
  const [employees,    setEmployees]    = useState([])
  const [departments,  setDepartments]  = useState([])
  const [loading,      setLoading]      = useState(true)
  const [error,        setError]        = useState('')
  const [search,       setSearch]       = useState('')
  const [modalOpen,    setModalOpen]    = useState(false)
  const [editItem,     setEditItem]     = useState(null)
  const [form,         setForm]         = useState(initialForm)
  const [formError,    setFormError]    = useState('')
  const [saving,       setSaving]       = useState(false)

  const load = useCallback(async () => {
    setLoading(true)
    try {
      const [empRes, deptRes] = await Promise.all([
        employeeService.getAll(),
        departmentService.getAll(),
      ])
      setEmployees(empRes.data || [])
      setDepartments(deptRes.data || [])
    } catch {
      setError('Could not fetch employees right now. Please refresh or try again in a moment.')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => { load() }, [load])

  const openCreate = () => {
    setEditItem(null)
    setForm(initialForm)
    setFormError('')
    setModalOpen(true)
  }

  const openEdit = (emp) => {
    const deptIds = emp.departmentIds
      ? emp.departmentIds.split(',').filter(Boolean).map(Number)
      : []
    setEditItem(emp)
    setForm({
      firstName:     emp.firstName,
      lastName:      emp.lastName,
      emailAddress:  emp.emailAddress,
      dateOfBirth:   emp.dateOfBirth?.split('T')[0] || '',
      salary:        emp.salary?.toString() || '',
      departmentIds: deptIds,
    })
    setFormError('')
    setModalOpen(true)
  }

  const toggleDept = (id) => {
    setForm(f => ({
      ...f,
      departmentIds: f.departmentIds.includes(id)
        ? f.departmentIds.filter(d => d !== id)
        : [...f.departmentIds, id]
    }))
  }

  const handleSubmit = async (e) => {
    e.preventDefault()
    setFormError('')

    const age = calcAge(form.dateOfBirth)
    if (age < 16 || age > 100) {
      setFormError('Employee must be between 16 and 100 years old.')
      return
    }

    setSaving(true)
    try {
      const dto = {
        firstName:     form.firstName.trim(),
        lastName:      form.lastName.trim(),
        emailAddress:  form.emailAddress.trim().toLowerCase(),
        dateOfBirth:   form.dateOfBirth,
        salary:        parseFloat(form.salary),
        departmentIds: form.departmentIds,
      }
      if (editItem) {
        await employeeService.update(editItem.employeeId, dto)
      } else {
        await employeeService.create(dto)
      }
      setModalOpen(false)
      load()
    } catch (err) {
      setFormError(err.response?.data?.message || 'Failed to save employee.')
    } finally {
      setSaving(false)
    }
  }

  const handleDelete = async (id) => {
    if (!window.confirm('Delete this employee? This cannot be undone.')) return
    try {
      await employeeService.delete(id)
      load()
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to delete employee.')
    }
  }

  const filtered = employees.filter(e => {
    const s = search.toLowerCase()
    return (
      e.firstName.toLowerCase().includes(s) ||
      e.lastName.toLowerCase().includes(s) ||
      e.emailAddress.toLowerCase().includes(s) ||
      e.departments?.toLowerCase().includes(s)
    )
  })

  return (
    <div className="space-y-6 animate-fade-in">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-black">Employees</h1>
          <p className="text-black text-sm mt-0.5">
            {employees.length} employee{employees.length !== 1 ? 's' : ''}
          </p>
        </div>
        {canWrite && (
          <button id="btn-add-employee" onClick={openCreate} className="btn-primary">
            + Add Employee
          </button>
        )}
      </div>

      <input
        type="search"
        value={search}
        onChange={e => setSearch(e.target.value)}
        className="input max-w-xs"
        placeholder="🔍 Search employees..."
        id="emp-search"
      />

      {error && (
        <div className="p-3 rounded-lg bg-black text-white text-sm">
          {error}
        </div>
      )}

      <div className="card overflow-hidden">
        {loading ? (
          <div className="flex items-center justify-center h-48 text-black">
            <span className="w-6 h-6 border-2 border-black border-t-transparent
                             rounded-full animate-spin mr-3" />
            Loading employees...
          </div>
        ) : filtered.length === 0 ? (
          <div className="flex flex-col items-center justify-center h-48 text-black">
            <span className="text-4xl mb-2">👥</span>
            <p>{search ? 'No results found.' : 'No employees yet.'}</p>
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr>
                  <th className="table-header">#</th>
                  <th className="table-header">Employee</th>
                  <th className="table-header">Email</th>
                  <th className="table-header">Age</th>
                  <th className="table-header">Salary</th>
                  <th className="table-header">Departments</th>
                  {canWrite && <th className="table-header text-right">Actions</th>}
                </tr>
              </thead>
              <tbody>
                {filtered.map((emp, idx) => {
                  const age = calcAge(emp.dateOfBirth)
                  return (
                    <tr key={emp.employeeId} className="table-row">
                      <td className="table-cell text-black">{idx + 1}</td>
                      <td className="table-cell">
                        <div className="flex items-center gap-3">
                          <div className="w-8 h-8 rounded-full bg-gradient-to-br
                                          from-white to-black flex items-center
                                          justify-center text-black text-xs font-bold flex-shrink-0">
                            {emp.firstName[0]}{emp.lastName[0]}
                          </div>
                          <div>
                            <p className="font-medium text-black text-sm">
                              {emp.firstName} {emp.lastName}
                            </p>
                          </div>
                        </div>
                      </td>
                      <td className="table-cell text-black text-sm">
                        {emp.emailAddress}
                      </td>
                      <td className="table-cell">
                        <span className="badge badge-user">{age} yrs</span>
                      </td>
                      <td className="table-cell font-semibold text-black">
                        LKR {Number(emp.salary).toLocaleString()}
                      </td>
                      <td className="table-cell">
                        {emp.departments ? (
                          <div className="flex flex-wrap gap-1">
                            {emp.departments.split(', ').map(d => (
                              <span key={d} className="badge badge-admin text-xs">{d}</span>
                            ))}
                          </div>
                        ) : (
                          <span className="text-black text-xs">Unassigned</span>
                        )}
                      </td>
                      {canWrite && (
                        <td className="table-cell text-right">
                          <div className="flex items-center justify-end gap-2">
                            <button
                              onClick={() => openEdit(emp)}
                              className="btn-secondary text-xs py-1 px-3"
                            >
                              ✏️ Edit
                            </button>
                            {isAdmin && (
                              <button
                                onClick={() => handleDelete(emp.employeeId)}
                                className="btn-danger text-xs py-1 px-3"
                              >
                                🗑️
                              </button>
                            )}
                          </div>
                        </td>
                      )}
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>

      <Modal
        isOpen={modalOpen}
        onClose={() => setModalOpen(false)}
        title={editItem ? 'Edit Employee' : 'Add Employee'}
        size="lg"
      >
        <form onSubmit={handleSubmit} className="space-y-4" noValidate>
          {formError && (
            <div className="p-3 rounded-lg bg-black text-white text-sm">
              {formError}
            </div>
          )}

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="label" htmlFor="emp-first">First Name *</label>
              <input id="emp-first" value={form.firstName}
                onChange={e => setForm(f => ({...f, firstName: e.target.value}))}
                className="input" placeholder="John" maxLength={50} required />
            </div>
            <div>
              <label className="label" htmlFor="emp-last">Last Name *</label>
              <input id="emp-last" value={form.lastName}
                onChange={e => setForm(f => ({...f, lastName: e.target.value}))}
                className="input" placeholder="Doe" maxLength={50} required />
            </div>
          </div>

          <div>
            <label className="label" htmlFor="emp-email">Email Address *</label>
            <input id="emp-email" type="email" value={form.emailAddress}
              onChange={e => setForm(f => ({...f, emailAddress: e.target.value}))}
              className="input" placeholder="john.doe@company.com" required />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="label" htmlFor="emp-dob">Date of Birth *</label>
              <input id="emp-dob" type="date" value={form.dateOfBirth}
                onChange={e => setForm(f => ({...f, dateOfBirth: e.target.value}))}
                className="input" max={new Date().toISOString().split('T')[0]}
                required />
              {form.dateOfBirth && (
                <p className="text-xs text-black mt-1">
                  Age: {calcAge(form.dateOfBirth)} years
                </p>
              )}
            </div>
            <div>
              <label className="label" htmlFor="emp-salary">Salary (LKR) *</label>
              <input id="emp-salary" type="number" min="1" step="0.01" value={form.salary}
                onChange={e => setForm(f => ({...f, salary: e.target.value}))}
                className="input" placeholder="75000" required />
            </div>
          </div>

          {/* Department multi-select */}
          <div>
            <label className="label">Departments</label>
            <div className="grid grid-cols-2 gap-2 max-h-40 overflow-y-auto
                            bg-white border border-black rounded-lg p-3">
              {departments.map(dept => (
                <label key={dept.departmentId}
                  className="flex items-center gap-2 cursor-pointer group">
                  <input
                    type="checkbox"
                    checked={form.departmentIds.includes(dept.departmentId)}
                    onChange={() => toggleDept(dept.departmentId)}
                    className="accent-brand-500 w-4 h-4"
                    id={`dept-check-${dept.departmentId}`}
                  />
                  <span className="text-sm text-black group-hover:text-black transition-colors">
                    <span className="font-mono text-xs text-black mr-1">
                      {dept.departmentCode}
                    </span>
                    {dept.departmentName}
                  </span>
                </label>
              ))}
              {departments.length === 0 && (
                <p className="text-black text-sm col-span-2">
                  No departments available.
                </p>
              )}
            </div>
          </div>

          <div className="flex gap-3 pt-2">
            <button type="submit" className="btn-primary flex-1 justify-center" disabled={saving}>
              {saving ? 'Saving...' : (editItem ? 'Update Employee' : 'Add Employee')}
            </button>
            <button type="button" onClick={() => setModalOpen(false)} className="btn-secondary">
              Cancel
            </button>
          </div>
        </form>
      </Modal>
    </div>
  )
}
