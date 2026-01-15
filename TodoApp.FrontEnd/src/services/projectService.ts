import { apiService } from './api'

export interface Project {
  projectId: number
  projectName: string
  name?: string  // Alias for compatibility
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
  role: string // 'Leader' | 'Member' | 'Viewer'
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
  role: string // 'Leader' | 'Member'
  joinedAt?: string
}

export interface Milestone {
  milestoneId: number
  projectId: number
  milestoneName: string
  description?: string
  dueDate?: string
  status: number // 0: Pending, 1: In Progress, 2: Completed
  completedAt?: string
}

export interface ProjectStats {
  totalTasks: number
  completedTasks: number
  inProgressTasks: number
  pendingTasks: number
  totalMembers: number
  totalTeams: number
  completionRate: number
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

  // Project Members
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

  // Teams
  async getTeams(projectId: number) {
    return apiService.get<Team[]>(`/projects/${projectId}/teams`)
  },

  async createTeam(projectId: number, teamName: string, description?: string) {
    return apiService.post<Team>(`/projects/${projectId}/teams`, { teamName, description })
  },

  async updateTeam(projectId: number, teamId: number, teamName: string, description?: string) {
    return apiService.put<Team>(`/projects/${projectId}/teams/${teamId}`, { teamName, description })
  },

  async deleteTeam(projectId: number, teamId: number) {
    return apiService.delete(`/projects/${projectId}/teams/${teamId}`)
  },

  // Team Members
  async getTeamMembers(teamId: number) {
    return apiService.get<TeamMember[]>(`/teams/${teamId}/members`)
  },

  async addTeamMember(teamId: number, userId: number, role: string) {
    return apiService.post<TeamMember>(`/teams/${teamId}/members`, { userId, role })
  },

  async updateTeamMemberRole(teamId: number, memberId: number, role: string) {
    return apiService.put<TeamMember>(`/teams/${teamId}/members/${memberId}`, { role })
  },

  async removeTeamMember(teamId: number, memberId: number) {
    return apiService.delete(`/teams/${teamId}/members/${memberId}`)
  },

  // Milestones
  async getMilestones(projectId: number) {
    return apiService.get<Milestone[]>(`/projects/${projectId}/milestones`)
  },

  async createMilestone(projectId: number, milestone: Partial<Milestone>) {
    return apiService.post<Milestone>(`/projects/${projectId}/milestones`, milestone)
  },

  async updateMilestone(projectId: number, milestoneId: number, milestone: Partial<Milestone>) {
    return apiService.put<Milestone>(`/projects/${projectId}/milestones/${milestoneId}`, milestone)
  },

  async deleteMilestone(projectId: number, milestoneId: number) {
    return apiService.delete(`/projects/${projectId}/milestones/${milestoneId}`)
  },

  // Stats
  async getProjectStats(projectId: number) {
    return apiService.get<ProjectStats>(`/projects/${projectId}/stats`)
  },
}

// Helper functions for components
export async function getProjects(userId: number): Promise<Project[]> {
  const response = await projectService.getProjectsByManagerId(userId)
  return response.data || []
}

export async function getProjectById(id: number): Promise<Project | null> {
  const response = await projectService.getProjectById(id)
  return response.data || null
}

export async function createProject(project: CreateProjectRequest): Promise<Project | null> {
  const response = await projectService.createProject(project)
  return response.data || null
}

export async function updateProject(id: number, project: UpdateProjectRequest): Promise<Project | null> {
  const response = await projectService.updateProject(id, project)
  return response.data || null
}

export async function deleteProject(id: number): Promise<boolean> {
  const response = await projectService.deleteProject(id)
  return response.success
}

