<template>
  <DashboardLayout>
    <div v-if="loading" class="flex items-center justify-center min-h-screen">
      <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
    </div>

    <div v-else-if="!project" class="p-6 text-center">
      <p class="text-gray-500 dark:text-gray-400">Không tìm thấy dự án</p>
    </div>

    <div v-else class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex flex-col lg:flex-row lg:items-center lg:justify-between gap-4">
        <div class="flex-1">
          <div class="flex items-center gap-3 mb-2">
            <div
              v-if="project.colorCode"
              class="w-5 h-5 rounded-full"
              :style="{ backgroundColor: project.colorCode }"
            ></div>
            <h1 class="text-3xl font-bold text-gray-900 dark:text-white">{{ project.projectName }}</h1>
            <span
              :class="{
                'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200': project.priority === 4,
                'bg-orange-100 text-orange-800 dark:bg-orange-900 dark:text-orange-200': project.priority === 3,
                'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': project.priority === 2,
                'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200': project.priority === 1,
              }"
              class="px-3 py-1 text-xs font-medium rounded-full"
            >
              {{ getPriorityLabel(project.priority) }}
            </span>
          </div>
          <p v-if="project.description" class="text-gray-600 dark:text-gray-400">{{ project.description }}</p>
        </div>
        <div class="flex items-center space-x-3">
          <button
            @click="showEditModal = true"
            class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700"
          >
            <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
            </svg>
            Chỉnh sửa
          </button>
        </div>
      </div>

      <!-- Statistics Cards -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
        <div class="bg-gradient-to-br from-blue-500 to-blue-600 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Tiến độ</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ project.progressPercentage || 0 }}%</p>
        </div>
        <div class="bg-gradient-to-br from-green-500 to-green-600 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Thành viên</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ members.length }}</p>
        </div>
        <div class="bg-gradient-to-br from-purple-500 to-pink-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Nhóm</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ teams.length }}</p>
        </div>
        <div class="bg-gradient-to-br from-orange-500 to-red-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Cột mốc</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ milestones.length }}</p>
        </div>
      </div>

      <!-- Tabs -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg">
        <div class="border-b border-gray-200 dark:border-gray-700">
          <nav class="flex -mb-px">
            <button
              v-for="tab in tabs"
              :key="tab.id"
              @click="activeTab = tab.id"
              :class="{
                'border-blue-500 text-blue-600 dark:text-blue-400': activeTab === tab.id,
                'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300 dark:text-gray-400 dark:hover:text-gray-300': activeTab !== tab.id,
              }"
              class="px-6 py-4 text-sm font-medium border-b-2 transition-colors"
            >
              {{ tab.label }}
            </button>
          </nav>
        </div>

        <div class="p-6">
          <!-- Overview Tab -->
          <div v-if="activeTab === 'overview'" class="space-y-6">
            <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">
              <!-- Project Info -->
              <div class="space-y-4">
                <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Thông tin dự án</h3>
                <dl class="space-y-3">
                  <div class="flex justify-between">
                    <dt class="text-sm font-medium text-gray-500 dark:text-gray-400">Trưởng dự án</dt>
                    <dd class="text-sm text-gray-900 dark:text-white">{{ project.managerName || 'Chưa chỉ định' }}</dd>
                  </div>
                  <div v-if="project.startDate && project.endDate" class="flex justify-between">
                    <dt class="text-sm font-medium text-gray-500 dark:text-gray-400">Thời gian</dt>
                    <dd class="text-sm text-gray-900 dark:text-white">{{ formatDate(project.startDate) }} - {{ formatDate(project.endDate) }}</dd>
                  </div>
                  <div v-if="project.budget" class="flex justify-between">
                    <dt class="text-sm font-medium text-gray-500 dark:text-gray-400">Ngân sách</dt>
                    <dd class="text-sm text-gray-900 dark:text-white">{{ formatCurrency(project.budget) }}</dd>
                  </div>
                  <div class="flex justify-between">
                    <dt class="text-sm font-medium text-gray-500 dark:text-gray-400">Trạng thái</dt>
                    <dd>
                      <span
                        :class="{
                          'bg-gray-100 text-gray-800 dark:bg-gray-700 dark:text-gray-300': project.status === 0,
                          'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200': project.status === 1,
                          'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200': project.status === 2,
                          'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': project.status === 3,
                          'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200': project.status === 4,
                        }"
                        class="px-2 py-1 text-xs font-medium rounded-full"
                      >
                        {{ getStatusLabel(project.status) }}
                      </span>
                    </dd>
                  </div>
                </dl>
              </div>

              <!-- Progress Chart -->
              <div>
                <h3 class="text-lg font-semibold text-gray-900 dark:text-white mb-4">Tiến độ dự án</h3>
                <div class="space-y-4">
                  <div>
                    <div class="flex items-center justify-between mb-2">
                      <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Hoàn thành</span>
                      <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ project.progressPercentage || 0 }}%</span>
                    </div>
                    <div class="w-full bg-gray-200 rounded-full h-4 dark:bg-gray-700">
                      <div
                        class="bg-gradient-to-r from-blue-500 to-blue-600 h-4 rounded-full transition-all duration-500"
                        :style="{ width: (project.progressPercentage || 0) + '%' }"
                      ></div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          <!-- Members Tab -->
          <div v-if="activeTab === 'members'" class="space-y-4">
            <div class="flex items-center justify-between">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Thành viên dự án</h3>
              <button
                @click="showAddMemberModal = true"
                class="inline-flex items-center px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700"
              >
                <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
                </svg>
                Thêm thành viên
              </button>
            </div>
            <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              <div
                v-for="member in members"
                :key="member.projectMemberId"
                class="flex items-center p-4 bg-gray-50 dark:bg-gray-700 rounded-lg"
              >
                <img
                  :src="`https://ui-avatars.com/api/?name=${encodeURIComponent(member.fullName || member.userName || 'User')}&background=6366f1&color=fff`"
                  :alt="member.fullName || member.userName"
                  class="w-10 h-10 rounded-full mr-3"
                />
                <div class="flex-1">
                  <p class="text-sm font-medium text-gray-900 dark:text-white">{{ member.fullName || member.userName }}</p>
                  <p class="text-xs text-gray-500 dark:text-gray-400">{{ member.role }}</p>
                </div>
                <button
                  @click="removeMember(member.projectMemberId)"
                  class="p-1.5 text-red-600 hover:bg-red-50 dark:hover:bg-red-900/20 rounded-lg"
                >
                  <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                  </svg>
                </button>
              </div>
            </div>
          </div>

          <!-- Teams Tab -->
          <div v-if="activeTab === 'teams'" class="space-y-4">
            <div class="flex items-center justify-between">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Nhóm làm việc</h3>
              <button
                @click="showCreateTeamModal = true"
                class="inline-flex items-center px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700"
              >
                <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
                </svg>
                Tạo nhóm mới
              </button>
            </div>
            <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              <div
                v-for="team in teams"
                :key="team.teamId"
                @click="$router.push(`/teams/${team.teamId}`)"
                class="p-4 bg-gray-50 dark:bg-gray-700 rounded-lg cursor-pointer hover:bg-gray-100 dark:hover:bg-gray-600 transition-colors"
              >
                <h4 class="font-semibold text-gray-900 dark:text-white mb-1">{{ team.teamName }}</h4>
                <p v-if="team.description" class="text-sm text-gray-600 dark:text-gray-400 line-clamp-2">{{ team.description }}</p>
              </div>
            </div>
          </div>

          <!-- Milestones Tab -->
          <div v-if="activeTab === 'milestones'" class="space-y-4">
            <div class="flex items-center justify-between">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Cột mốc dự án</h3>
              <button
                @click="showCreateMilestoneModal = true"
                class="inline-flex items-center px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700"
              >
                <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
                </svg>
                Tạo cột mốc
              </button>
            </div>
            <div class="space-y-3">
              <div
                v-for="milestone in milestones"
                :key="milestone.milestoneId"
                class="flex items-center justify-between p-4 bg-gray-50 dark:bg-gray-700 rounded-lg"
              >
                <div class="flex-1">
                  <h4 class="font-semibold text-gray-900 dark:text-white">{{ milestone.milestoneName }}</h4>
                  <p v-if="milestone.description" class="text-sm text-gray-600 dark:text-gray-400 mt-1">{{ milestone.description }}</p>
                  <p v-if="milestone.dueDate" class="text-xs text-gray-500 dark:text-gray-400 mt-1">
                    Hạn: {{ formatDate(milestone.dueDate) }}
                  </p>
                </div>
                <span
                  :class="{
                    'bg-gray-100 text-gray-800 dark:bg-gray-600 dark:text-gray-300': milestone.status === 0,
                    'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': milestone.status === 1,
                    'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200': milestone.status === 2,
                  }"
                  class="px-3 py-1 text-xs font-medium rounded-full"
                >
                  {{ milestone.status === 0 ? 'Chưa bắt đầu' : milestone.status === 1 ? 'Đang làm' : 'Hoàn thành' }}
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Modals sẽ được thêm sau -->
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { projectService, type Project, type ProjectMember, type Team, type Milestone } from '@/services/projectService'

const route = useRoute()
const router = useRouter()
const loading = ref(false)
const project = ref<Project | null>(null)
const members = ref<ProjectMember[]>([])
const teams = ref<Team[]>([])
const milestones = ref<Milestone[]>([])
const activeTab = ref('overview')
const showEditModal = ref(false)
const showAddMemberModal = ref(false)
const showCreateTeamModal = ref(false)
const showCreateMilestoneModal = ref(false)

const tabs = [
  { id: 'overview', label: 'Tổng quan' },
  { id: 'members', label: 'Thành viên' },
  { id: 'teams', label: 'Nhóm' },
  { id: 'milestones', label: 'Cột mốc' },
]

const getStatusLabel = (status: number) => {
  const labels: Record<number, string> = {
    0: 'Chưa bắt đầu',
    1: 'Đang thực hiện',
    2: 'Hoàn thành',
    3: 'Tạm dừng',
    4: 'Đã hủy',
  }
  return labels[status] || 'Không xác định'
}

const getPriorityLabel = (priority: number) => {
  const labels: Record<number, string> = {
    1: 'Thấp',
    2: 'Trung bình',
    3: 'Cao',
    4: 'Khẩn cấp',
  }
  return labels[priority] || 'Không xác định'
}

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })
}

const formatCurrency = (amount: number) => {
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount)
}

const loadProject = async () => {
  loading.value = true
  try {
    const projectId = parseInt(route.params.id as string)
    const [projectRes, membersRes, teamsRes, milestonesRes] = await Promise.all([
      projectService.getProjectById(projectId),
      projectService.getProjectMembers(projectId),
      projectService.getTeams(projectId),
      projectService.getMilestones(projectId),
    ])
    project.value = projectRes.data || null
    members.value = membersRes.data || []
    teams.value = teamsRes.data || []
    milestones.value = milestonesRes.data || []
  } catch (error) {
    console.error('Error loading project:', error)
  } finally {
    loading.value = false
  }
}

const removeMember = async (memberId: number) => {
  if (confirm('Bạn có chắc chắn muốn xóa thành viên này?')) {
    try {
      const projectId = parseInt(route.params.id as string)
      await projectService.removeProjectMember(projectId, memberId)
      await loadProject()
    } catch (error) {
      console.error('Error removing member:', error)
    }
  }
}

onMounted(() => {
  loadProject()
})
</script>
