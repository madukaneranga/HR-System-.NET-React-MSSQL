import { useEffect, useState, useCallback } from 'react'
import { userService } from '../services/api'
import Modal from '../components/Modal'

const initialForm = { username: '', password: '', roleId: 2 }

export default function UsersPage() {
  const [users,     setUsers]     = useState([])
  const [roles,     setRoles]     = useState([])
  const [loading,   setLoading]   = useState(true)
  const [error,     setError]     = useState('')
  const [modalOpen, setModalOpen] = useState(false)
  const [form,      setForm]      = useState(initialForm)
  const [formError, setFormError] = useState('')
  const [saving,    setSaving]    = useState(false)
  const [showPass,  setShowPass]  = useState(false)

  const load = useCallback(async () => {
    setLoading(true)
    try {
      const [usersRes, rolesRes] = await Promise.all([
        userService.getAll(),
        userService.getRoles(),
      ])
      setUsers(usersRes.data || [])
      setRoles(rolesRes.data || [])
    } catch {
      setError('Could not load user accounts right now. Please retry in a few seconds.')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => { load() }, [load])

  const handleCreate = async (e) => {
    e.preventDefault()
    setFormError('')
    setSaving(true)
    try {
      await userService.create({
        username: form.username.trim(),
        password: form.password,
        roleId:   parseInt(form.roleId),
      })
      setModalOpen(false)
      setForm(initialForm)
      load()
    } catch (err) {
      setFormError(err.response?.data?.message || 'Failed to create user.')
    } finally {
      setSaving(false)
    }
  }

  const toggleStatus = async (user) => {
    const msg = user.isActive
      ? `Deactivate user "${user.username}"?`
      : `Activate user "${user.username}"?`
    if (!window.confirm(msg)) return
    try {
      await userService.updateStatus(user.userId, { isActive: !user.isActive })
      load()
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to update user status.')
    }
  }

  const handleDelete = async (user) => {
    if (user.username === 'admin') return
    if (!window.confirm(`Permanently delete user "${user.username}"?`)) return
    try {
      await userService.delete(user.userId)
      load()
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to delete user.')
    }
  }

  return (
    <div className="space-y-6 animate-fade-in">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-black">User Management</h1>
          <p className="text-black text-sm mt-0.5">
            {users.length} user account{users.length !== 1 ? 's' : ''} •{' '}
            <span className="badge badge-admin inline">Admin Only</span>
          </p>
        </div>
        <button
          id="btn-add-user"
          onClick={() => {
            setForm(initialForm)
            setFormError('')
            setShowPass(false)
            setModalOpen(true)
          }}
          className="btn-primary"
        >
          + New User
        </button>
      </div>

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
            Loading users...
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr>
                  <th className="table-header">#</th>
                  <th className="table-header">Username</th>
                  <th className="table-header">Role</th>
                  <th className="table-header">Status</th>
                  <th className="table-header">Created</th>
                  <th className="table-header text-right">Actions</th>
                </tr>
              </thead>
              <tbody>
                {users.map((user, idx) => (
                  <tr key={user.userId} className="table-row">
                    <td className="table-cell text-black">{idx + 1}</td>
                    <td className="table-cell">
                      <div className="flex items-center gap-3">
                        <div className="w-8 h-8 rounded-full bg-gradient-to-br
                                        from-white to-black flex items-center
                                        justify-center text-black text-xs font-bold">
                          {user.username[0]?.toUpperCase()}
                        </div>
                        <div>
                          <span className="font-semibold text-black">{user.username}</span>
                          {user.username === 'admin' && (
                            <span className="ml-2 badge badge-active text-xs">System</span>
                          )}
                        </div>
                      </div>
                    </td>
                    <td className="table-cell">
                      <span className={`badge ${
                        user.roleName === 'Admin' ? 'badge-admin'
                        : user.roleName === 'HR'  ? 'badge-hr'
                        : 'badge-user'
                      }`}>
                        {user.roleName}
                      </span>
                    </td>
                    <td className="table-cell">
                      <span className={`badge ${user.isActive ? 'badge-active' : 'badge-inactive'}`}>
                        {user.isActive ? '● Active' : '○ Inactive'}
                      </span>
                    </td>
                    <td className="table-cell text-black text-xs">
                      {user.createdAt
                        ? new Date(user.createdAt).toLocaleDateString()
                        : '—'}
                    </td>
                    <td className="table-cell text-right">
                      <div className="flex items-center justify-end gap-2">
                        <button
                          onClick={() => toggleStatus(user)}
                          disabled={user.username === 'admin'}
                          className={`btn text-xs py-1 px-3 ${
                            user.isActive
                              ? 'btn-secondary'
                              : 'btn-success'
                          } disabled:opacity-30 disabled:cursor-not-allowed`}
                        >
                          {user.isActive ? 'Deactivate' : 'Activate'}
                        </button>
                        <button
                          onClick={() => handleDelete(user)}
                          disabled={user.username === 'admin'}
                          className="btn-danger text-xs py-1 px-3
                                     disabled:opacity-30 disabled:cursor-not-allowed"
                        >
                          🗑️
                        </button>
                      </div>
                    </td>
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
        title="Create New User"
        size="sm"
      >
        <form onSubmit={handleCreate} className="space-y-4" noValidate>
          {formError && (
            <div className="p-3 rounded-lg bg-black text-white text-sm">
              {formError}
            </div>
          )}

          <div>
            <label className="label" htmlFor="user-username">Username *</label>
            <input
              id="user-username"
              value={form.username}
              onChange={e => setForm(f => ({...f, username: e.target.value}))}
              className="input"
              placeholder="e.g. jane.smith"
              minLength={3}
              maxLength={100}
              required
            />
          </div>

          <div>
            <label className="label" htmlFor="user-password">Password *</label>
            <div className="relative">
              <input
                id="user-password"
                type={showPass ? 'text' : 'password'}
                value={form.password}
                onChange={e => setForm(f => ({...f, password: e.target.value}))}
                className="input pr-12"
                placeholder="Min 8 chars, uppercase, number, special"
                minLength={8}
                required
              />
              <button
                type="button"
                onClick={() => setShowPass(v => !v)}
                className="absolute right-3 top-1/2 -translate-y-1/2 text-black
                           hover:text-black transition-colors text-sm"
              >
                {showPass ? '🙈' : '👁️'}
              </button>
            </div>
            <p className="text-xs text-black mt-1">
              Must include uppercase, lowercase, number, and special character (@$!%*?&#)
            </p>
          </div>

          <div>
            <label className="label" htmlFor="user-role">Role *</label>
            <select
              id="user-role"
              value={form.roleId}
              onChange={e => setForm(f => ({...f, roleId: e.target.value}))}
              className="input"
              required
            >
              {roles.map(role => (
                <option key={role.roleId} value={role.roleId}>
                  {role.roleName}
                </option>
              ))}
            </select>
          </div>

          <div className="flex gap-3 pt-2">
            <button type="submit" className="btn-primary flex-1 justify-center" disabled={saving}>
              {saving ? 'Creating...' : 'Create User'}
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

