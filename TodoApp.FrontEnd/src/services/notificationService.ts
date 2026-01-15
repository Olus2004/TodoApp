import { apiService } from './api'

export interface Notification {
  notificationId: number
  userId: number
  title: string
  content?: string
  notificationType?: number // 1: task_assigned, 2: task_due, 3: comment, 4: mention, 5: status_change
  referenceType?: string // 'task', 'comment', 'user', etc.
  referenceId?: number // ID of the referenced entity
  isRead: boolean
  readAt?: string
  createdAt: string
  // Computed fields for convenience
  type?: string // Derived from notificationType
  relatedTaskId?: number // Derived from referenceType/ReferenceId
  relatedCommentId?: number // Derived from referenceType/ReferenceId
  relatedUserId?: number // Derived from referenceType/ReferenceId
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
  dailyReminderTime?: string // HH:mm format
}

export const notificationService = {
  async getNotifications(userId: number) {
    return apiService.get<Notification[]>(`/notifications/user/${userId}`)
  },

  async getUnreadCount(userId: number) {
    return apiService.get<number>(`/notifications/user/${userId}/unread-count`)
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

export async function getNotifications(userId: number): Promise<Notification[]> {
  console.log('[notificationService] getNotifications called for userId:', userId)
  const response = await notificationService.getNotifications(userId)
  console.log('[notificationService] Raw response:', response)
  if (response.error) {
    console.error('[notificationService] Error getting notifications:', response.error)
    throw new Error(response.error)
  }
  // Ensure response.data is an array
  if (Array.isArray(response.data)) {
    console.log('[notificationService] Returning array with', response.data.length, 'items')
    return response.data
  }
  console.warn('[notificationService] Response.data is not an array:', typeof response.data, response.data)
  return []
}

export async function getUnreadCount(userId: number): Promise<number> {
  const response = await notificationService.getUnreadCount(userId)
  if (response.error) {
    console.error('Error getting unread count:', response.error)
    throw new Error(response.error)
  }
  return response.data ?? 0
}

export async function getNotificationSettings(userId: number): Promise<NotificationSettings | null> {
  const response = await notificationService.getSettings(userId)
  return response.data || null
}

export async function updateNotificationSettings(userId: number, settings: Partial<NotificationSettings>): Promise<NotificationSettings | null> {
  const response = await notificationService.updateSettings(userId, settings)
  if (response.error) {
    console.error('Error updating notification settings:', response.error)
    throw new Error(response.error)
  }
  return response.data || null
}

export async function markAsRead(notificationId: number): Promise<boolean> {
  const response = await notificationService.markAsRead(notificationId)
  if (response.error) {
    console.error('Error marking notification as read:', response.error)
    throw new Error(response.error)
  }
  return true
}

export async function markAllAsRead(userId: number): Promise<boolean> {
  const response = await notificationService.markAllAsRead(userId)
  if (response.error) {
    console.error('Error marking all as read:', response.error)
    throw new Error(response.error)
  }
  return true
}

