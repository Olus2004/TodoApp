import { apiService } from './api'

export interface TimeEntry {
  timeTrackingId: number
  taskId: number
  taskTitle?: string
  projectId?: number
  projectName?: string
  userId: number
  userName?: string
  startTime: string
  endTime: string | null
  duration: number
  description?: string | null
}

export interface CreateTimeEntryRequest {
  taskId: number
  projectId?: number
  startTime: string
  endTime?: string
  description?: string
}

export interface UpdateTimeEntryRequest {
  taskId?: number
  projectId?: number
  startTime?: string
  endTime?: string
  description?: string
}

export const timeTrackingService = {
  async getAllTimeEntries() {
    return apiService.get<TimeEntry[]>('/timetracking')
  },

  async getTimeEntriesByUserId(userId: number) {
    return apiService.get<TimeEntry[]>(`/timetracking/user/${userId}`)
  },

  async getTimeEntryById(id: number) {
    return apiService.get<TimeEntry>(`/timetracking/${id}`)
  },

  async createTimeEntry(entry: CreateTimeEntryRequest, userId: number) {
    return apiService.post<TimeEntry>(`/timetracking?userId=${userId}`, entry)
  },

  async updateTimeEntry(id: number, entry: UpdateTimeEntryRequest) {
    return apiService.put<TimeEntry>(`/timetracking/${id}`, entry)
  },

  async deleteTimeEntry(id: number) {
    return apiService.delete(`/timetracking/${id}`)
  },

  async startTimer(taskId: number, userId: number) {
    return apiService.post<TimeEntry>(`/timetracking/start?taskId=${taskId}&userId=${userId}`)
  },

  async stopTimer(timeTrackingId: number, userId: number) {
    return apiService.post<TimeEntry>(`/timetracking/${timeTrackingId}/stop?userId=${userId}`)
  },

  async getActiveTimer(userId: number) {
    return apiService.get<TimeEntry | null>(`/timetracking/active/${userId}`)
  },
}


