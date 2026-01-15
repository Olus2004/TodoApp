import { apiService } from './api'

export interface Project {
  projectId: number
  projectName: string
  name?: string
  description?: string
  projectCode?: string
  managerId?: number
  managerName?: string
  status: number
  priority: number
  startDate?: string
  endDate?: string
  budget?: number
  progressPercentage: number
  colorCode?: string
  isArchived?: boolean
  createdAt?: string
  updatedAt?: string
}

export interface ProjectMember {
  projectMemberId: number
  projectId: number
  userId: number
  userName?: string
  fullName?: string
  role: string
  joinedAt?: string
}

export interface Team {
  teamId: number
  teamName: string
  description?: string
  projectId?: number
  createdAt?: string
}

export interface TeamMember {
  teamMemberId: number
  teamId: number
  userId: number
  userName?: string
  fullName?: string
  role: string
  joinedAt?: string
}

export interface Milestone {
  milestoneId: number
  projectId: number
  milestoneName: string
  description?: string
  dueDate?: string
  status: number
  completedAt?: string
}

export interface CreateProjectRequest {
  projectName: string
  description?: string
  projectCode?: string
  managerId: number
  priority?: number
  startDate?: string
  endDate?: string
  budget?: number
  colorCode?: string
}

export interface UpdateProjectRequest {
  projectName?: string
  description?: string
  projectCode?: string
  managerId?: number
  status?: number
  priority?: number
  startDate?: string
  endDate?: string
  budget?: number
  progressPercentage?: number
  colorCode?: string
  isArchived?: boolean
}

export const projectService = {
  async getAllProjects() {
    return apiService.get<Project[]>('/projects')
  },

  async getProjectById(id: number) {
    return apiService.get<Project>(`/projects/${id}`)
  },

  async getProjectsByManagerId(managerId: number) {
    return apiService.get<Project[]>(`/projects/manager/${managerId}`)
  },

  async createProject(project: CreateProjectRequest) {
    return apiService.post<Project>('/projects', project)
  },

  async updateProject(id: number, project: UpdateProjectRequest) {
    return apiService.put<Project>(`/projects/${id}`, project)
  },

  async deleteProject(id: number) {
    return apiService.delete(`/projects/${id}`)
  },

  async getProjectMembers(projectId: number) {
    return apiService.get<ProjectMember[]>(`/projects/${projectId}/members`)
  },

  async addProjectMember(projectId: number, userId: number, role: string) {
    return apiService.post<ProjectMember>(`/projects/${projectId}/members`, { userId, role })
  },

  async updateProjectMemberRole(projectId: number, memberId: number, role: string) {
    return apiService.put<ProjectMember>(`/projects/${projectId}/members/${memberId}`, { role })
  },

  async removeProjectMember(projectId: number, memberId: number) {
    return apiService.delete(`/projects/${projectId}/members/${memberId}`)
  },

  async getTeams(projectId: number) {
    return apiService.get<Team[]>(`/projects/${projectId}/teams`)
  },

  async createTeam(projectId: number, teamName: string, description?: string) {
    return apiService.post<Team>(`/projects/${projectId}/teams`, { teamName, description })
  },

  async getMilestones(projectId: number) {
    return apiService.get<Milestone[]>(`/projects/${projectId}/milestones`)
  },

  async createMilestone(projectId: number, milestone: Partial<Milestone>) {
    return apiService.post<Milestone>(`/projects/${projectId}/milestones`, milestone)
  },
}


