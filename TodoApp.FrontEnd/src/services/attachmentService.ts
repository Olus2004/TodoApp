import { apiService } from './api'

export interface Attachment {
  attachmentId: number
  taskId: number
  fileName: string
  filePath: string
  fileSize?: number
  fileType?: string
  uploadedBy: number
  uploadedAt: string
}

export const getAttachmentsByTaskId = async (taskId: number): Promise<Attachment[]> => {
  const response = await apiService.get<Attachment[]>(`/attachments/task/${taskId}`)
  if (response.error) {
    throw new Error(response.error)
  }
  return response.data || []
}

export const uploadAttachment = async (
  taskId: number,
  uploadedBy: number,
  file: File
): Promise<Attachment> => {
  const formData = new FormData()
  formData.append('file', file)

  const response = await apiService.post<Attachment>(
    `/attachments/task/${taskId}?uploadedBy=${uploadedBy}`,
    formData
  )
  if (response.error) {
    throw new Error(response.error)
  }
  return response.data!
}

export const deleteAttachment = async (attachmentId: number): Promise<void> => {
  const response = await apiService.delete(`/attachments/${attachmentId}`)
  if (response.error) {
    throw new Error(response.error)
  }
}

export const downloadAttachment = async (attachmentId: number): Promise<Blob> => {
  const url = `${apiService.baseURL}/attachments/${attachmentId}/download`
  const token = localStorage.getItem('accessToken')
  
  const headers: HeadersInit = {}
  if (token) {
    headers['Authorization'] = `Bearer ${token}`
  }
  
  const response = await fetch(url, { headers })
  if (!response.ok) {
    throw new Error(`HTTP error! status: ${response.status}`)
  }
  return await response.blob()
}

