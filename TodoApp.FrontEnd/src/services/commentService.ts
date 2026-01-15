import { apiService } from './api'

export interface Comment {
  commentId: number
  taskId: number
  userId: number
  userName?: string
  fullName?: string
  content: string
  parentCommentId?: number
  mentions?: string // JSON array of user IDs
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
    // TODO: Backend endpoint not implemented yet
    // Return empty array for now
    return { data: [] as Comment[], error: undefined }
    // return apiService.get<Comment[]>(`/tasks/${taskId}/comments`)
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

export async function getCommentsByTaskId(taskId: number): Promise<Comment[]> {
  const response = await commentService.getCommentsByTaskId(taskId)
  return response.data || []
}

export async function createComment(comment: CreateCommentRequest, userId: number): Promise<Comment | null> {
  const response = await commentService.createComment(comment, userId)
  if (response.error) {
    console.error('Error creating comment:', response.error)
    throw new Error(response.error)
  }
  return response.data || null
}

export async function deleteComment(commentId: number): Promise<boolean> {
  const response = await commentService.deleteComment(commentId)
  return !response.error
}

