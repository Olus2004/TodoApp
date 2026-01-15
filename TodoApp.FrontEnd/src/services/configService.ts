import { apiService } from './api'

export interface SystemConfig {
  configId: number
  configKey: string
  configValue?: string
  description?: string
  dataType?: string
  isPublic: boolean
  updatedAt?: string
  updatedBy?: number
}

export interface CreateConfigRequest {
  configKey: string
  configValue?: string
  description?: string
  dataType?: string
  isPublic?: boolean
}

export interface UpdateConfigRequest {
  configValue?: string
  description?: string
  dataType?: string
  isPublic?: boolean
}

export const configService = {
  async getAllConfigs() {
    return apiService.get<SystemConfig[]>('/system-configs')
  },

  async getConfigById(id: number) {
    return apiService.get<SystemConfig>(`/system-configs/${id}`)
  },

  async getConfigByKey(key: string) {
    return apiService.get<SystemConfig>(`/system-configs/key/${key}`)
  },

  async createConfig(config: CreateConfigRequest) {
    return apiService.post<SystemConfig>('/system-configs', config)
  },

  async updateConfig(id: number, config: UpdateConfigRequest) {
    return apiService.put<SystemConfig>(`/system-configs/${id}`, config)
  },

  async deleteConfig(id: number) {
    return apiService.delete(`/system-configs/${id}`)
  },
}

// Helper functions
export async function getAllConfigs(): Promise<SystemConfig[]> {
  const response = await configService.getAllConfigs()
  return response.data || []
}

export async function getConfigByKey(key: string): Promise<SystemConfig | null> {
  const response = await configService.getConfigByKey(key)
  return response.data || null
}


