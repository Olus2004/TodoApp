import { apiService } from './api'

export interface Report {
  reportId: number
  reportName: string
  reportType: string
  projectId?: number
  projectName?: string
  createdBy: number
  creatorName?: string
  startDate?: string
  endDate?: string
  generatedAt: string
  data?: any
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
  duration?: number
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

  async getTimeTrackingByTask(taskId: number) {
    return apiService.get<TimeTracking[]>(`/tasks/${taskId}/time-tracking`)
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


