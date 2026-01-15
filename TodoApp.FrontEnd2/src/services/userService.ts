import { apiService } from './api'

export interface UserAddress {
  country?: string
  city?: string
  state?: string
  postalCode?: string
  taxId?: string
  street?: string
}

export interface UserSocialLinks {
  facebook?: string
  twitter?: string
  linkedin?: string
  instagram?: string
}

export interface User {
  userId: number
  username: string
  email: string
  fullName: string
  phone?: string
  avatarUrl?: string
  department?: string
  position?: string
  bio?: string
  status: number
  createdAt: string
  lastLogin?: string
  address?: UserAddress
  socialLinks?: UserSocialLinks
}

export interface CreateUserRequest {
  username: string
  email: string
  password: string
  fullName: string
  phone?: string
  department?: string
  position?: string
}

export interface UpdateUserRequest {
  fullName?: string
  phone?: string
  avatarUrl?: string
  department?: string
  position?: string
  bio?: string
  status?: number
  address?: UserAddress
  socialLinks?: UserSocialLinks
}

export interface ChangePasswordRequest {
  currentPassword: string
  newPassword: string
  confirmPassword: string
}

export const userService = {
  async getAllUsers() {
    return apiService.get<User[]>('/users')
  },

  async getUserById(id: number) {
    return apiService.get<User>(`/users/${id}`)
  },

  async getCurrentUserProfile() {
    return apiService.get<User>('/users/me')
  },

  async createUser(user: CreateUserRequest) {
    return apiService.post<User>('/users', user)
  },

  async updateUser(id: number, user: UpdateUserRequest) {
    return apiService.put<User>(`/users/${id}`, user)
  },

  async updateCurrentUserProfile(user: UpdateUserRequest) {
    return apiService.put<User>('/users/me', user)
  },

  async uploadAvatar(file: File) {
    const formData = new FormData()
    formData.append('file', file)
    
    const userStr = localStorage.getItem('user')
    let userId = ''
    if (userStr) {
      try {
        const user = JSON.parse(userStr)
        if (user.userId) {
          userId = user.userId.toString()
        }
      } catch (e) {
        // Ignore parse error
      }
    }

    const url = `${apiService.baseURL}/users/me/avatar`
    const token = localStorage.getItem('accessToken')
    
    const headers: HeadersInit = {}
    if (token) {
      headers['Authorization'] = `Bearer ${token}`
    }
    if (userId) {
      headers['X-User-Id'] = userId
    }
    
    const response = await fetch(url, {
      method: 'POST',
      headers,
      body: formData,
    })

    if (!response.ok) {
      const error = await response.json()
      return { error: error.message || 'Upload failed' }
    }

    const data = await response.json()
    return { data }
  },

  async changePassword(passwordData: ChangePasswordRequest) {
    return apiService.post('/users/me/change-password', passwordData)
  },

  async deleteUser(id: number) {
    return apiService.delete(`/users/${id}`)
  },
}


