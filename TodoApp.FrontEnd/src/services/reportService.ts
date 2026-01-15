import { apiService } from './api'

export interface Report {
  reportId: number
  reportName: string
  reportType: string // 'project' | 'user' | 'time' | 'productivity'
  projectId?: number
  projectName?: string
  createdBy: number
  creatorName?: string
  startDate?: string
  endDate?: string
  generatedAt: string
  data?: any // JSON data
}

export interface CreateReportRequest {
  reportName: string
  reportType: string
  projectId?: number
  userId?: number
  startDate?: string
  endDate?: string
}

export interface TimeTracking {
  timeTrackingId: number
  taskId: number
  taskTitle?: string
  userId: number
  userName?: string
  fullName?: string
  startTime: string
  endTime?: string
  duration?: number // minutes
  description?: string
  createdAt: string
}

export interface CreateTimeTrackingRequest {
  taskId: number
  startTime: string
  endTime?: string
  description?: string
}

export const reportService = {
  async getReports(userId?: number) {
    const url = userId ? `/reports?userId=${userId}` : '/reports'
    return apiService.get<Report[]>(url)
  },

  async getReportById(reportId: number) {
    return apiService.get<Report>(`/reports/${reportId}`)
  },

  async createReport(report: CreateReportRequest, userId: number) {
    return apiService.post<Report>(`/reports?createdBy=${userId}`, report)
  },

  async deleteReport(reportId: number) {
    return apiService.delete(`/reports/${reportId}`)
  },

  async generateReport(reportId: number) {
    return apiService.post<Report>(`/reports/${reportId}/generate`, {})
  },

  // Time Tracking
  async getTimeTrackingByTask(taskId: number) {
    // TODO: Backend endpoint not implemented yet
    // Return empty array for now
    return { data: [] as TimeTracking[], error: undefined }
    // return apiService.get<TimeTracking[]>(`/tasks/${taskId}/time-tracking`)
  },

  async getTimeTrackingByUser(userId: number, startDate?: string, endDate?: string) {
    let url = `/time-tracking/user/${userId}`
    if (startDate && endDate) {
      url += `?startDate=${startDate}&endDate=${endDate}`
    }
    return apiService.get<TimeTracking[]>(url)
  },

  async createTimeTracking(tracking: CreateTimeTrackingRequest, userId: number) {
    return apiService.post<TimeTracking>(`/time-tracking?userId=${userId}`, tracking)
  },

  async updateTimeTracking(trackingId: number, tracking: Partial<CreateTimeTrackingRequest>) {
    return apiService.put<TimeTracking>(`/time-tracking/${trackingId}`, tracking)
  },

  async deleteTimeTracking(trackingId: number) {
    return apiService.delete(`/time-tracking/${trackingId}`)
  },

  // Statistics
  async getProjectStatistics(projectId: number, startDate?: string, endDate?: string) {
    let url = `/reports/project/${projectId}/statistics`
    if (startDate && endDate) {
      url += `?startDate=${startDate}&endDate=${endDate}`
    }
    return apiService.get<any>(url)
  },

  async getUserProductivity(userId: number, startDate?: string, endDate?: string) {
    let url = `/reports/user/${userId}/productivity`
    if (startDate && endDate) {
      url += `?startDate=${startDate}&endDate=${endDate}`
    }
    return apiService.get<any>(url)
  },
}

export async function getReports(userId?: number): Promise<Report[]> {
  const response = await reportService.getReports(userId)
  return response.data || []
}

export async function createReport(report: CreateReportRequest, userId: number): Promise<Report | null> {
  const response = await reportService.createReport(report, userId)
  if (response.error) {
    console.error('Error creating report:', response.error)
    throw new Error(response.error)
  }
  return response.data || null
}

export async function getTimeTrackingByTask(taskId: number): Promise<TimeTracking[]> {
  const response = await reportService.getTimeTrackingByTask(taskId)
  return response.data || []
}

export async function getTimeTrackingByUser(userId: number, startDate?: string, endDate?: string): Promise<TimeTracking[]> {
  const response = await reportService.getTimeTrackingByUser(userId, startDate, endDate)
  return response.data || []
}

export async function createTimeTracking(tracking: CreateTimeTrackingRequest, userId: number): Promise<TimeTracking | null> {
  const response = await reportService.createTimeTracking(tracking, userId)
  if (response.error) {
    console.error('Error creating time tracking:', response.error)
    throw new Error(response.error)
  }
  return response.data || null
}

export async function updateTimeTracking(trackingId: number, tracking: Partial<CreateTimeTrackingRequest>): Promise<TimeTracking | null> {
  const response = await reportService.updateTimeTracking(trackingId, tracking)
  if (response.error) {
    console.error('Error updating time tracking:', response.error)
    throw new Error(response.error)
  }
  return response.data || null
}



