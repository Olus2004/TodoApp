import { apiService } from './api'

export interface Role {
  roleId: number
  roleName: string
  description?: string
  isSystemRole: boolean
  createdAt: string
}

export interface Permission {
  permissionId: number
  permissionName: string
  resource?: string
  action?: string
  description?: string
  createdAt: string
}

export interface RolePermission {
  rolePermissionId: number
  roleId: number
  permissionId: number
  grantedAt: string
  role?: Role
  permission?: Permission
}

export interface UserRole {
  userRoleId: number
  userId: number
  roleId: number
  assignedBy?: number
  assignedAt: string
  role?: Role
}

export interface CreateRoleRequest {
  roleName: string
  description?: string
  isSystemRole?: boolean
}

export interface UpdateRoleRequest {
  roleName?: string
  description?: string
}

export interface CreatePermissionRequest {
  permissionName: string
  resource?: string
  action?: string
  description?: string
}

export const roleService = {
  async getAllRoles() {
    return apiService.get<Role[]>('/roles')
  },

  async getRoleById(id: number) {
    return apiService.get<Role>(`/roles/${id}`)
  },

  async createRole(role: CreateRoleRequest) {
    return apiService.post<Role>('/roles', role)
  },

  async updateRole(id: number, role: UpdateRoleRequest) {
    return apiService.put<Role>(`/roles/${id}`, role)
  },

  async deleteRole(id: number) {
    return apiService.delete(`/roles/${id}`)
  },

  async getAllPermissions() {
    return apiService.get<Permission[]>('/permissions')
  },

  async getPermissionById(id: number) {
    return apiService.get<Permission>(`/permissions/${id}`)
  },

  async createPermission(permission: CreatePermissionRequest) {
    return apiService.post<Permission>('/permissions', permission)
  },

  async getRolePermissions(roleId: number) {
    return apiService.get<RolePermission[]>(`/roles/${roleId}/permissions`)
  },

  async grantPermissionToRole(roleId: number, permissionId: number) {
    return apiService.post<RolePermission>(`/roles/${roleId}/permissions`, { permissionId })
  },

  async revokePermissionFromRole(roleId: number, permissionId: number) {
    return apiService.delete(`/roles/${roleId}/permissions/${permissionId}`)
  },

  async getUserRoles(userId: number) {
    return apiService.get<UserRole[]>(`/users/${userId}/roles`)
  },

  async assignRoleToUser(userId: number, roleId: number) {
    return apiService.post<UserRole>(`/users/${userId}/roles`, { roleId })
  },

  async removeRoleFromUser(userId: number, roleId: number) {
    return apiService.delete(`/users/${userId}/roles/${roleId}`)
  },

  async getUserPermissions(userId: number) {
    return apiService.get<Permission[]>(`/users/${userId}/permissions`)
  },
}

export async function getUserRoles(userId: number): Promise<UserRole[]> {
  const response = await roleService.getUserRoles(userId)
  return response.data || []
}
