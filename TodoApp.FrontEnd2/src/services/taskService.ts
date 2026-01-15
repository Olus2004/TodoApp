import { apiService } from './api'

export interface TodoTask {
  taskId: number
  title: string
  description?: string
  categoryId?: number
  categoryName?: string
  projectId?: number
  projectName?: string
  createdBy: number
  creatorName?: string
  assignedTo?: number
  assigneeName?: string
  priority: number
  status: number
  progressPercentage: number
  startDate?: string
  dueDate?: string
  completedAt?: string
  estimatedHours?: number
  actualHours?: number
  tags?: string
  isRecurring: boolean
  parentTaskId?: number
  createdAt: string
  updatedAt: string
}

export interface CreateTaskRequest {
  title: string
  description?: string
  categoryId?: number
  projectId?: number
  assignedTo?: number
  priority?: number
  startDate?: string
  dueDate?: string
  estimatedHours?: number
  tags?: string
  isRecurring?: boolean
  parentTaskId?: number
}

export interface UpdateTaskRequest {
  title?: string
  description?: string
  categoryId?: number
  projectId?: number
  assignedTo?: number
  priority?: number
  status?: number
  progressPercentage?: number
  startDate?: string
  dueDate?: string
  estimatedHours?: number
  actualHours?: number
  tags?: string
  isRecurring?: boolean
  parentTaskId?: number
}

export const taskService = {
  async getAllTasks() {
    return apiService.get<TodoTask[]>('/todotasks')
  },

  async getTaskById(id: number) {
    return apiService.get<TodoTask>(`/todotasks/${id}`)
  },

  async getTasksByUserId(userId: number) {
    return apiService.get<TodoTask[]>(`/todotasks/user/${userId}`)
  },

  async getTasksByProjectId(projectId: number) {
    return apiService.get<TodoTask[]>(`/todotasks/project/${projectId}`)
  },

  async createTask(task: CreateTaskRequest, createdBy: number) {
    return apiService.post<TodoTask>(`/todotasks?createdBy=${createdBy}`, task)
  },

  async updateTask(id: number, task: UpdateTaskRequest) {
    return apiService.put<TodoTask>(`/todotasks/${id}`, task)
  },

  async deleteTask(id: number) {
    return apiService.delete(`/todotasks/${id}`)
  },

  async completeTask(id: number, userId: number) {
    return apiService.post(`/todotasks/${id}/complete?userId=${userId}`)
  },
}


