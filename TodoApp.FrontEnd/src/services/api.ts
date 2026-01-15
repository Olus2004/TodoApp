const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5289/api'

export interface ApiResponse<T> {
  data?: T
  error?: string
  message?: string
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
    console.log('[apiService] Making request to:', url)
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
      console.log('[apiService] Token present')
    } else {
      console.warn('[apiService] No token found')
    }

    // Thêm X-User-Id header từ localStorage nếu có
    const userId = this.getUserIdFromStorage()
    if (userId) {
      headers['X-User-Id'] = userId
      console.log('[apiService] X-User-Id header:', userId)
    }

    try {
      console.log('[apiService] Request options:', { method: options.method, headers })
      const response = await fetch(url, {
        ...options,
        headers,
      })
      console.log('[apiService] Response status:', response.status, response.statusText)

      // Xử lý NoContent (204)
      if (response.status === 204) {
        return { data: null as any }
      }

      // Kiểm tra Content-Type trước khi parse JSON
      const contentType = response.headers.get('content-type')
      let data: any = null
      
      // Đọc response body một lần
      const responseText = await response.text()
      console.log('[apiService] Response text length:', responseText.length, 'First 200 chars:', responseText.substring(0, 200))
      
      if (contentType && contentType.includes('application/json')) {
        try {
          if (responseText && responseText.trim()) {
            data = JSON.parse(responseText)
            console.log('[apiService] Parsed JSON data:', data)
          } else {
            // Empty response body
            console.warn('[apiService] Empty response body')
            data = null
          }
        } catch (parseError) {
          console.error('[apiService] Error parsing JSON response:', parseError, 'URL:', url, 'Response text:', responseText.substring(0, 200))
          return {
            error: `Failed to parse JSON response: ${parseError instanceof Error ? parseError.message : 'Unknown error'}`,
          }
        }
      } else if (contentType && contentType.includes('text/')) {
        data = { message: responseText }
      } else if (responseText && responseText.trim()) {
        // Try to parse as JSON even if content-type is not set
        try {
          data = JSON.parse(responseText)
          console.log('[apiService] Parsed JSON data (no content-type):', data)
        } catch {
          data = { message: responseText }
        }
      }

      if (!response.ok) {
        console.error('[apiService] Response not OK:', response.status, data)
        return {
          error: data?.message || data?.error || `HTTP error! status: ${response.status}`,
        }
      }

      console.log('[apiService] Returning success response with data:', data)
      return { data }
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

