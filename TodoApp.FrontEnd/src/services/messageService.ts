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
  mentions?: string // JSON array of user IDs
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
  async getConversation(userId: number, otherUserId: number) {
    return apiService.get<DirectMessage[]>(`/messages/conversation?userId=${userId}&otherUserId=${otherUserId}`)
  },

  async sendMessage(message: CreateMessageRequest, senderId: number) {
    return apiService.post<DirectMessage>(`/messages?senderId=${senderId}&receiverId=${message.receiverId}`, message.content)
  },

  async markAsRead(messageId: number) {
    return apiService.post(`/messages/${messageId}/read`, {})
  },
}

export async function getConversation(userId: number, otherUserId: number): Promise<DirectMessage[]> {
  const response = await messageService.getConversation(userId, otherUserId)
  return response.data || []
}

// Alias for backward compatibility
export async function getMessagesBetweenUsers(userId1: number, userId2: number): Promise<DirectMessage[]> {
  return getConversation(userId1, userId2)
}

export async function sendMessage(message: CreateMessageRequest, senderId: number): Promise<DirectMessage | null> {
  const response = await messageService.sendMessage(message, senderId)
  if (response.error) {
    console.error('Error sending message:', response.error)
    throw new Error(response.error)
  }
  return response.data || null
}

// Note: Backend doesn't have markConversationAsRead endpoint
// You can mark individual messages as read using markAsRead
export async function markConversationAsRead(userId: number, otherUserId: number): Promise<boolean> {
  // Get conversation and mark all messages as read
  const messages = await getConversation(userId, otherUserId)
  const unreadMessages = messages.filter(m => !m.isRead && m.receiverId === userId)
  
  for (const message of unreadMessages) {
    await messageService.markAsRead(message.messageId)
  }
  
  return true
}

