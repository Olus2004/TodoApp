const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5289/api'

export interface ApiResponse<T> {
  data?: T
  error?: string
  message?: string
  success?: boolean
}

class ApiService {
  public baseURL: string
  private token: string | null = null

  constructor(baseURL: string) {
    this.baseURL = baseURL
    this.loadToken()
  }

  private loadToken() {
    this.token = localStorage.getItem('accessToken')
  }

  setToken(token: string | null) {
    this.token = token
    if (token) {
      localStorage.setItem('accessToken', token)
    } else {
      localStorage.removeItem('accessToken')
    }
  }

  private getUserIdFromStorage(): string | null {
    const userStr = localStorage.getItem('user')
    if (userStr) {
      try {
        const user = JSON.parse(userStr)
        if (user.userId) {
          return user.userId.toString()
        }
      } catch (e) {
        // Ignore parse error
      }
    }
    return null
  }

  private async request<T>(
    endpoint: string,
    options: RequestInit = {}
  ): Promise<ApiResponse<T>> {
    const url = `${this.baseURL}${endpoint}`
    const headers: HeadersInit = {
      ...options.headers,
    }

    // Chỉ thêm Content-Type nếu không phải FormData
    const isFormData = options.body instanceof FormData
    if (!isFormData && !headers['Content-Type']) {
      headers['Content-Type'] = 'application/json'
    }

    if (this.token) {
      headers['Authorization'] = `Bearer ${this.token}`
    }

    // Thêm X-User-Id header từ localStorage nếu có
    const userId = this.getUserIdFromStorage()
    if (userId) {
      headers['X-User-Id'] = userId
    }

    try {
      const response = await fetch(url, {
        ...options,
        headers,
      })

      const data = await response.json()

      if (!response.ok) {
        return {
          error: data.message || `HTTP error! status: ${response.status}`,
        }
      }

      return { data, success: true }
    } catch (error) {
      return {
        error: error instanceof Error ? error.message : 'An unknown error occurred',
      }
    }
  }

  async get<T>(endpoint: string): Promise<ApiResponse<T>> {
    return this.request<T>(endpoint, { method: 'GET' })
  }

  async post<T>(endpoint: string, body?: any): Promise<ApiResponse<T>> {
    return this.request<T>(endpoint, {
      method: 'POST',
      body: body instanceof FormData ? body : JSON.stringify(body),
    })
  }

  async put<T>(endpoint: string, body?: any): Promise<ApiResponse<T>> {
    return this.request<T>(endpoint, {
      method: 'PUT',
      body: JSON.stringify(body),
    })
  }

  async delete<T>(endpoint: string): Promise<ApiResponse<T>> {
    return this.request<T>(endpoint, { method: 'DELETE' })
  }
}

export const apiService = new ApiService(API_BASE_URL)
