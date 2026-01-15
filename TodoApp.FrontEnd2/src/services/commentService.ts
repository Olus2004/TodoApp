import { apiService } from './api'

export interface Comment {
  commentId: number
  taskId: number
  userId: number
  userName?: string
  fullName?: string
  content: string
  parentCommentId?: number
  mentions?: string
  createdAt: string
  updatedAt?: string
}

export interface CreateCommentRequest {
  taskId: number
  content: string
  parentCommentId?: number
  mentions?: number[]
}

export const commentService = {
  async getCommentsByTaskId(taskId: number) {
    return apiService.get<Comment[]>(`/tasks/${taskId}/comments`)
  },

  async createComment(comment: CreateCommentRequest, userId: number) {
    return apiService.post<Comment>(`/comments?userId=${userId}`, comment)
  },

  async updateComment(commentId: number, content: string) {
    return apiService.put<Comment>(`/comments/${commentId}`, { content })
  },

  async deleteComment(commentId: number) {
    return apiService.delete(`/comments/${commentId}`)
  },
}


