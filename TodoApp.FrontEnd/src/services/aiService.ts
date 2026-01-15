import { apiService } from './api'

export interface GenerateTaskRequest {
  userInput: string
  projectId?: number
  assignedTo?: number
}

export interface GenerateTaskResponse {
  title: string
  description: string
  priority: number
  dueDate?: string
  tags?: string
}

export interface TaskSuggestion {
  title: string
  description: string
  priority: number
  suggestedDueDate?: string
  reason: string
}

export interface ChatRequest {
  message: string
  userId: number
}

export interface ChatResponse {
  response: string
  timestamp: string
}

export interface ProjectInsights {
  summary: string
  recommendations: string[]
  metrics: Record<string, any>
}

export const aiService = {
  async generateTask(request: GenerateTaskRequest): Promise<GenerateTaskResponse> {
    const response = await apiService.post<GenerateTaskResponse>('/ai/generate-task', request)
    if (response.error) {
      throw new Error(response.error)
    }
    return response.data!
  },

  async getSuggestions(userId: number): Promise<TaskSuggestion[]> {
    const response = await apiService.get<TaskSuggestion[]>(`/ai/suggestions/${userId}`)
    if (response.error) {
      throw new Error(response.error)
    }
    return response.data || []
  },

  async chat(message: string, userId: number): Promise<ChatResponse> {
    const response = await apiService.post<ChatResponse>('/ai/chat', { message, userId })
    if (response.error) {
      throw new Error(response.error)
    }
    return response.data!
  },

  async analyzeProject(projectId: number): Promise<ProjectInsights> {
    const response = await apiService.get<ProjectInsights>(`/ai/analyze-project/${projectId}`)
    if (response.error) {
      throw new Error(response.error)
    }
    return response.data!
  }
}


