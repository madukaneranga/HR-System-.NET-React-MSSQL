import { useEffect, useState, useCallback } from 'react'
import { useAuth } from '../contexts/AuthContext'
import { departmentService } from '../services/api'
import Modal from '../components/Modal'

const initialForm = { departmentCode: '', departmentName: '' }

export default function DepartmentsPage() {
  const { canWrite, isAdmin } = useAuth()
  const [departments, setDepartments] = useState([])
  const [loading,     setLoading]     = useState(true)
  const [error,       setError]       = useState('')
  const [search,      setSearch]      = useState('')
  const [modalOpen,   setModalOpen]   = useState(false)
  const [editItem,    setEditItem]    = useState(null)
  const [form,        setForm]        = useState(initialForm)
  const [formError,   setFormError]   = useState('')
  const [saving,      setSaving]      = useState(false)
  const [deleteId,    setDeleteId]    = useState(null)

  const load = useCallback(async () => {
    setLoading(true)
    try {
      const res = await departmentService.getAll()
      setDepartments(res.data || [])
    } catch {
      setError('Could not load department data at this time. Please refresh soon.')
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

  const openEdit = (dept) => {
    setEditItem(dept)
    setForm({ departmentCode: dept.departmentCode, departmentName: dept.departmentName })
    setFormError('')
    setModalOpen(true)
  }

  const handleSubmit = async (e) => {
    e.preventDefault()
    setFormError('')
    setSaving(true)
    try {
      const dto = {
        departmentCode: form.departmentCode.toUpperCase().trim(),
        departmentName: form.departmentName.trim(),
      }
      if (editItem) {
        await departmentService.update(editItem.departmentId, dto)
      } else {
        await departmentService.create(dto)
      }
      setModalOpen(false)
      load()
    } catch (err) {
      setFormError(err.response?.data?.message || 'Failed to save department.')
    } finally {
      setSaving(false)
    }
  }

  const handleDelete = async (id) => {
    if (!window.confirm('Delete this department? Employees will be unassigned.')) return
    try {
      await departmentService.delete(id)
      load()
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to delete department.')
    }
  }

  const filtered = departments.filter(d =>
    d.departmentCode.toLowerCase().includes(search.toLowerCase()) ||
    d.departmentName.toLowerCase().includes(search.toLowerCase())
  )

  return (
    <div className="space-y-6 animate-fade-in">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-black">Departments</h1>
          <p className="text-black text-sm mt-0.5">
            {departments.length} department{departments.length !== 1 ? 's' : ''}
          </p>
        </div>
        {canWrite && (
          <button id="btn-add-department" onClick={openCreate} className="btn-primary">
            + Add Department
          </button>
        )}
      </div>

      <input
        type="search"
        value={search}
        onChange={e => setSearch(e.target.value)}
        className="input max-w-xs"
        placeholder="🔍 Search departments..."
        id="dept-search"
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
            Loading departments...
          </div>
        ) : filtered.length === 0 ? (
          <div className="flex flex-col items-center justify-center h-48 text-black">
            <span className="text-4xl mb-2">🏢</span>
            <p>{search ? 'No results found.' : 'No departments yet. Add your first one!'}</p>
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr>
                  <th className="table-header" style={{width:'60px'}}>#</th>
                  <th className="table-header">Code</th>
                  <th className="table-header">Department Name</th>
                  <th className="table-header">Created</th>
                  {canWrite && <th className="table-header text-right">Actions</th>}
                </tr>
              </thead>
              <tbody>
                {filtered.map((dept, idx) => (
                  <tr key={dept.departmentId} className="table-row">
                    <td className="table-cell text-black">{idx + 1}</td>
                    <td className="table-cell">
                      <span className="font-mono text-white font-semibold text-sm
                                       bg-black px-2 py-0.5 rounded">
                        {dept.departmentCode}
                      </span>
                    </td>
                    <td className="table-cell font-medium text-black">
                      {dept.departmentName}
                    </td>
                    <td className="table-cell text-black text-xs">
                      {dept.createdAt
                        ? new Date(dept.createdAt).toLocaleDateString()
                        : '—'}
                    </td>
                    {canWrite && (
                      <td className="table-cell text-right">
                        <div className="flex items-center justify-end gap-2">
                          <button
                            onClick={() => openEdit(dept)}
                            className="btn-secondary text-xs py-1 px-3"
                          >
                            ✏️ Edit
                          </button>
                          {isAdmin && (
                            <button
                              onClick={() => handleDelete(dept.departmentId)}
                              className="btn-danger text-xs py-1 px-3"
                            >
                              🗑️ Delete
                            </button>
                          )}
                        </div>
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      <Modal
        isOpen={modalOpen}
        onClose={() => setModalOpen(false)}
        title={editItem ? 'Edit Department' : 'Add Department'}
        size="sm"
      >
        <form onSubmit={handleSubmit} className="space-y-4" noValidate>
          {formError && (
            <div className="p-3 rounded-lg bg-black
                            text-white text-sm">
              {formError}
            </div>
          )}
          <div>
            <label className="label" htmlFor="dept-code">Department Code *</label>
            <input
              id="dept-code"
              value={form.departmentCode}
              onChange={e => setForm(f => ({ ...f, departmentCode: e.target.value }))}
              className="input font-mono uppercase"
              placeholder="e.g. ENG"
              maxLength={20}
              required
            />
            <p className="text-xs text-black mt-1">
              Uppercase letters, numbers, hyphens, underscores
            </p>
          </div>
          <div>
            <label className="label" htmlFor="dept-name">Department Name *</label>
            <input
              id="dept-name"
              value={form.departmentName}
              onChange={e => setForm(f => ({ ...f, departmentName: e.target.value }))}
              className="input"
              placeholder="e.g. Engineering"
              maxLength={100}
              required
            />
          </div>
          <div className="flex gap-3 pt-2">
            <button type="submit" className="btn-primary flex-1 justify-center" disabled={saving}>
              {saving ? 'Saving...' : (editItem ? 'Update' : 'Create')}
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
