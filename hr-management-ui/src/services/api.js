import axios from 'axios'

const API_BASE = import.meta.env.VITE_API_URL || '/api'

const api = axios.create({
  baseURL: API_BASE,
  headers: { 'Content-Type': 'application/json' },
})

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('tn_hr_token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

api.interceptors.response.use(
  (res) => res,
  (err) => {
    if (err.response?.status === 401) {
      localStorage.removeItem('tn_hr_token')
      window.location.href = '/login'
    }
    return Promise.reject(err)
  }
)

export const authService = {
  login: (username, password) =>
    api.post('/auth/login', { username, password }).then(r => r.data),
  me: () => api.get('/auth/me').then(r => r.data),
}

export const departmentService = {
  getAll:    ()         => api.get('/departments').then(r => r.data),
  getById:   (id)       => api.get(`/departments/${id}`).then(r => r.data),
  create:    (dto)      => api.post('/departments', dto).then(r => r.data),
  update:    (id, dto)  => api.put(`/departments/${id}`, dto).then(r => r.data),
  delete:    (id)       => api.delete(`/departments/${id}`).then(r => r.data),
}

export const employeeService = {
  getAll:          ()         => api.get('/employees').then(r => r.data),
  getById:         (id)       => api.get(`/employees/${id}`).then(r => r.data),
  getDepartments:  (id)       => api.get(`/employees/${id}/departments`).then(r => r.data),
  create:          (dto)      => api.post('/employees', dto).then(r => r.data),
  update:          (id, dto)  => api.put(`/employees/${id}`, dto).then(r => r.data),
  delete:          (id)       => api.delete(`/employees/${id}`).then(r => r.data),
}

export const reportService = {
  getEmployeeReport: () => api.get('/report/employees').then(r => r.data),
}

export const userService = {
  getAll:       ()         => api.get('/users').then(r => r.data),
  getById:      (id)       => api.get(`/users/${id}`).then(r => r.data),
  create:       (dto)      => api.post('/users', dto).then(r => r.data),
  updateStatus: (id, dto)  => api.patch(`/users/${id}/status`, dto).then(r => r.data),
  delete:       (id)       => api.delete(`/users/${id}`).then(r => r.data),
  getRoles:     ()         => api.get('/users/roles').then(r => r.data),
}

export default api
