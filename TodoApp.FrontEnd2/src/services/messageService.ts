import { apiService } from './api'

export interface DirectMessage {
  messageId: number
  senderId: number
  senderName?: string
  senderFullName?: string
  receiverId: number
  receiverName?: string
  receiverFullName?: string
  content: string
  taskId?: number
  taskTitle?: string
  mentions?: string
  isRead: boolean
  readAt?: string
  createdAt: string
}

export interface CreateMessageRequest {
  receiverId: number
  content: string
  taskId?: number
  mentions?: number[]
}

export const messageService = {
  async getAllMessages() {
    return apiService.get<DirectMessage[]>('/messages')
  },

  async getConversations(userId: number) {
    return apiService.get<DirectMessage[]>(`/messages/conversations/${userId}`)
  },

  async getMessagesBetweenUsers(userId1: number, userId2: number) {
    return apiService.get<DirectMessage[]>(`/messages/between/${userId1}/${userId2}`)
  },

  async sendMessage(message: CreateMessageRequest, senderId: number) {
    return apiService.post<DirectMessage>(`/messages?senderId=${senderId}`, message)
  },

  async markAsRead(messageId: number) {
    return apiService.put<DirectMessage>(`/messages/${messageId}/read`, {})
  },

  async markConversationAsRead(userId: number, otherUserId: number) {
    return apiService.put(`/messages/conversations/${userId}/${otherUserId}/read`, {})
  },

  async deleteMessage(messageId: number) {
    return apiService.delete(`/messages/${messageId}`)
  },
}

