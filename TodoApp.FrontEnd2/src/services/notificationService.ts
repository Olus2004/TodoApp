import { apiService } from './api'

export interface Notification {
  notificationId: number
  userId: number
  userName?: string
  userFullName?: string
  notificationType?: number
  title: string
  content?: string
  referenceType?: string
  referenceId?: number
  priority?: number
  isRead: boolean
  readAt?: string
  createdAt: string
}

export interface NotificationSettings {
  userId: number
  emailEnabled: boolean
  pushEnabled: boolean
  inAppEnabled: boolean
  taskAssignedEnabled: boolean
  taskDueEnabled: boolean
  commentEnabled: boolean
  mentionEnabled: boolean
  statusChangeEnabled: boolean
  dailyReminderEnabled: boolean
  dailyReminderTime?: string
}

export interface CreateNotificationRequest {
  title: string
  content?: string
  notificationType?: number
  referenceType?: string
  referenceId?: number
  priority?: number
}

export interface UpdateNotificationRequest {
  title: string
  content?: string
  notificationType?: number
  referenceType?: string
  referenceId?: number
  priority?: number
}

export const notificationService = {
  async getAllNotifications() {
    return apiService.get<Notification[]>('/notifications')
  },

  async getNotifications(userId: number) {
    return apiService.get<Notification[]>(`/notifications/user/${userId}`)
  },

  async getUnreadCount(userId: number) {
    return apiService.get<number>(`/notifications/user/${userId}/unread-count`)
  },

  async createNotification(userId: number, notification: CreateNotificationRequest) {
    return apiService.post<Notification>(`/notifications/user/${userId}`, notification)
  },

  async updateNotification(notificationId: number, notification: UpdateNotificationRequest) {
    return apiService.put<Notification>(`/notifications/${notificationId}`, notification)
  },

  async deleteNotification(notificationId: number) {
    return apiService.delete(`/notifications/${notificationId}`)
  },

  async markAsRead(notificationId: number) {
    return apiService.put<Notification>(`/notifications/${notificationId}/read`, {})
  },

  async markAllAsRead(userId: number) {
    return apiService.put(`/notifications/user/${userId}/read-all`, {})
  },

  async getSettings(userId: number) {
    return apiService.get<NotificationSettings>(`/notifications/settings/${userId}`)
  },

  async updateSettings(userId: number, settings: Partial<NotificationSettings>) {
    return apiService.put<NotificationSettings>(`/notifications/settings/${userId}`, settings)
  },
}

