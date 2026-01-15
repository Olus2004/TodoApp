import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { authService, type AuthResponse } from '@/services/authService'

const user = ref<AuthResponse | null>(authService.getCurrentUser())
const isLoading = ref(false)
const error = ref<string | null>(null)

export const useAuth = () => {
  const router = useRouter()

  const isAuthenticated = computed(() => {
    return !!user.value && authService.isAuthenticated()
  })

  const login = async (usernameOrEmail: string, password: string) => {
    isLoading.value = true
    error.value = null

    try {
      const response = await authService.login({ usernameOrEmail, password })
      
      if (response.data) {
        user.value = response.data
        router.push('/')
        return { success: true }
      } else {
        error.value = response.error || 'Login failed'
        return { success: false, error: error.value }
      }
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'An error occurred'
      return { success: false, error: error.value }
    } finally {
      isLoading.value = false
    }
  }

  const register = async (userData: {
    username: string
    email: string
    password: string
    fullName: string
    phone?: string
  }) => {
    isLoading.value = true
    error.value = null

    try {
      const response = await authService.register(userData)
      
      if (response.data) {
        user.value = response.data
        router.push('/')
        return { success: true }
      } else {
        error.value = response.error || 'Registration failed'
        return { success: false, error: error.value }
      }
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'An error occurred'
      return { success: false, error: error.value }
    } finally {
      isLoading.value = false
    }
  }

  const logout = async () => {
    isLoading.value = true
    try {
      await authService.logout()
      user.value = null
      router.push('/signin')
    } catch (err) {
      error.value = err instanceof Error ? err.message : 'Logout failed'
    } finally {
      isLoading.value = false
    }
  }

  return {
    user,
    isLoading,
    error,
    isAuthenticated,
    login,
    register,
    logout,
  }
}

