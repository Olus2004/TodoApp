import { apiService } from './api'

export interface LoginRequest {
  usernameOrEmail: string
  password: string
}

export interface RegisterRequest {
  username: string
  email: string
  password: string
  fullName: string
  phone?: string
}

export interface AuthResponse {
  userId: number
  username: string
  email: string
  fullName: string
  accessToken: string
  refreshToken: string
  expiresAt: string
}

export const authService = {
  async login(credentials: LoginRequest) {
    const response = await apiService.post<AuthResponse>('/auth/login', credentials)
    if (response.data) {
      apiService.setToken(response.data.accessToken)
      localStorage.setItem('refreshToken', response.data.refreshToken)
      localStorage.setItem('user', JSON.stringify(response.data))
    }
    return response
  },

  async register(userData: RegisterRequest) {
    const response = await apiService.post<AuthResponse>('/auth/register', userData)
    if (response.data) {
      apiService.setToken(response.data.accessToken)
      localStorage.setItem('refreshToken', response.data.refreshToken)
      localStorage.setItem('user', JSON.stringify(response.data))
    }
    return response
  },

  async logout() {
    const token = localStorage.getItem('accessToken')
    if (token) {
      try {
        await fetch(`${apiService['baseURL']}/auth/logout`, {
          method: 'POST',
          headers: {
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json',
          },
        })
      } catch (err) {
        console.error('Logout error:', err)
      }
    }
    apiService.setToken(null)
    localStorage.removeItem('refreshToken')
    localStorage.removeItem('user')
  },

  async refreshToken() {
    const refreshToken = localStorage.getItem('refreshToken')
    if (!refreshToken) {
      throw new Error('No refresh token available')
    }

    const response = await apiService.post<AuthResponse>('/auth/refresh', {
      refreshToken,
    })

    if (response.data) {
      apiService.setToken(response.data.accessToken)
      localStorage.setItem('refreshToken', response.data.refreshToken)
      localStorage.setItem('user', JSON.stringify(response.data))
    }

    return response
  },

  getCurrentUser(): AuthResponse | null {
    const userStr = localStorage.getItem('user')
    return userStr ? JSON.parse(userStr) : null
  },

  isAuthenticated(): boolean {
    return !!localStorage.getItem('accessToken')
  },
}

