import { apiService } from './api'

export interface AuditLog {
  logId: number
  userId?: number
  actionType: string
  tableName?: string
  recordId?: number
  oldValue?: string
  newValue?: string
  ipAddress?: string
  userAgent?: string
  createdAt: string
  userName?: string
}

export interface AuditLogFilter {
  userId?: number
  actionType?: string
  tableName?: string
  startDate?: string
  endDate?: string
  page?: number
  pageSize?: number
}

export interface AuditLogResponse {
  logs: AuditLog[]
  total: number
  page: number
  pageSize: number
}

export const auditService = {
  async getAuditLogs(filter?: AuditLogFilter) {
    const params = new URLSearchParams()
    if (filter?.userId) params.append('userId', filter.userId.toString())
    if (filter?.actionType) params.append('actionType', filter.actionType)
    if (filter?.tableName) params.append('tableName', filter.tableName)
    if (filter?.startDate) params.append('startDate', filter.startDate)
    if (filter?.endDate) params.append('endDate', filter.endDate)
    if (filter?.page) params.append('page', filter.page.toString())
    if (filter?.pageSize) params.append('pageSize', filter.pageSize.toString())

    const query = params.toString()
    return apiService.get<AuditLogResponse>(`/audit-logs${query ? `?${query}` : ''}`)
  },

  async getAuditLogById(id: number) {
    return apiService.get<AuditLog>(`/audit-logs/${id}`)
  },

  async getAuditLogsByUser(userId: number, filter?: Omit<AuditLogFilter, 'userId'>) {
    return this.getAuditLogs({ ...filter, userId })
  },
}

// Helper functions
export async function getAuditLogs(filter?: AuditLogFilter): Promise<AuditLogResponse> {
  const response = await auditService.getAuditLogs(filter)
  return response.data || { logs: [], total: 0, page: 1, pageSize: 20 }
}


