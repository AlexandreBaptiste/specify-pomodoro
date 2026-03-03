import axios from 'axios'

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000',
  headers: {
    'Content-Type': 'application/json'
  }
})

// Add auth token to requests if available
apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// Handle response errors
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      // Don't auto-redirect on account deletion (wrong PIN returns 401)
      const isAccountDeletion = error.config?.url?.includes('/api/auth/account')
      if (!isAccountDeletion) {
        localStorage.removeItem('token')
        localStorage.removeItem('user')
        window.location.href = '/profile'
      }
    }
    return Promise.reject(error)
  }
)

export default apiClient
