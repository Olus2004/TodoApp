import { getUserRoles } from '@/services/roleService'

export interface User {
  userId: number
  username: string
  email: string
  fullName?: string
}

export function getCurrentUser(): User | null {
  const userStr = localStorage.getItem('user')
  if (!userStr) return null
  try {
    return JSON.parse(userStr) as User
  } catch {
    return null
  }
}

export function getCurrentUserId(): number | null {
  const user = getCurrentUser()
  return user?.userId || null
}

export async function isAdmin(): Promise<boolean> {
  const userId = getCurrentUserId()
  if (!userId) return false

  try {
    const userRoles = await getUserRoles(userId)
    return userRoles.some((ur) => ur.roleId === 1 || ur.roleId === 2)
  } catch (error) {
    console.error('Error checking admin role:', error)
    return false
  }
}

export async function hasRole(roleName: string): Promise<boolean> {
  const userId = getCurrentUserId()
  if (!userId) return false

  try {
    const userRoles = await getUserRoles(userId)
    return userRoles.some((ur) => ur.role?.roleName?.toLowerCase() === roleName.toLowerCase())
  } catch (error) {
    console.error('Error checking role:', error)
    return false
  }
}

export async function hasPermission(permissionName: string): Promise<boolean> {
  const userId = getCurrentUserId()
  if (!userId) return false

  try {
    const { roleService } = await import('@/services/roleService')
    const response = await roleService.getUserPermissions(userId)
    const permissions = response.data || []
    return permissions.some((p) => p.permissionName === permissionName)
  } catch (error) {
    console.error('Error checking permission:', error)
    return false
  }
}
