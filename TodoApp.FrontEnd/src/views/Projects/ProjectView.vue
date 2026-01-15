<template>
  <AdminLayout>
    <PageBreadcrumb :title="project?.projectName || 'Chi tiết dự án'" />

    <div v-if="isLoading" class="flex items-center justify-center py-12">
      <div class="h-8 w-8 animate-spin rounded-full border-4 border-brand-500 border-t-transparent"></div>
    </div>

    <div v-else-if="!project" class="py-12 text-center">
      <p class="text-gray-500 dark:text-gray-400">Không tìm thấy dự án</p>
    </div>

    <div v-else class="grid grid-cols-1 gap-6 lg:grid-cols-3">
      <!-- Left Column: Project Info & Details -->
      <div class="space-y-4 lg:col-span-2">
        <!-- Project Header -->
        <ComponentCard>
          <div class="flex items-start justify-between">
            <div class="flex items-start gap-4">
              <div
                class="h-4 w-4 rounded-full shrink-0 mt-1"
                :style="{ backgroundColor: project.colorCode || '#4f46e5' }"
              ></div>
              <div>
                <h1 class="text-2xl font-bold text-gray-900 dark:text-white">{{ project.projectName }}</h1>
                <p v-if="project.projectCode" class="mt-1 text-sm text-gray-500 dark:text-gray-400">
                  Mã: {{ project.projectCode }}
                </p>
                <p v-if="project.description" class="mt-2 text-sm text-gray-600 dark:text-gray-300">
                  {{ project.description }}
                </p>
              </div>
            </div>
            <div class="flex gap-2">
              <button
                type="button"
                class="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 dark:border-gray-700 dark:text-gray-300 dark:hover:bg-gray-800"
                @click="goToEdit"
              >
                Chỉnh sửa
              </button>
            </div>
          </div>

          <div class="mt-6 grid grid-cols-2 gap-4 md:grid-cols-4">
            <div>
              <div class="text-xs text-gray-500 dark:text-gray-400">Trạng thái</div>
              <div class="mt-1">
                <span
                  class="inline-flex items-center rounded-full px-2.5 py-1 text-xs font-medium"
                  :class="statusClass(project.status)"
                >
                  {{ statusLabel(project.status) }}
                </span>
              </div>
            </div>
            <div>
              <div class="text-xs text-gray-500 dark:text-gray-400">Độ ưu tiên</div>
              <div class="mt-1">
                <span
                  class="inline-flex items-center rounded-full px-2.5 py-1 text-xs font-medium"
                  :class="priorityClass(project.priority)"
                >
                  {{ priorityLabel(project.priority) }}
                </span>
              </div>
            </div>
            <div>
              <div class="text-xs text-gray-500 dark:text-gray-400">Ngày bắt đầu</div>
              <div class="mt-1 text-sm font-medium text-gray-900 dark:text-white">
                {{ project.startDate ? formatDate(project.startDate) : '—' }}
              </div>
            </div>
            <div>
              <div class="text-xs text-gray-500 dark:text-gray-400">Ngày kết thúc</div>
              <div class="mt-1 text-sm font-medium text-gray-900 dark:text-white">
                {{ project.endDate ? formatDate(project.endDate) : '—' }}
              </div>
            </div>
          </div>

          <div v-if="project.budget" class="mt-4">
            <div class="text-xs text-gray-500 dark:text-gray-400">Ngân sách</div>
            <div class="mt-1 text-sm font-medium text-gray-900 dark:text-white">
              {{ formatCurrency(project.budget) }}
            </div>
          </div>
        </ComponentCard>

        <!-- Project Members Section -->
        <ComponentCard title="Thành viên dự án">
          <div class="overflow-x-auto rounded-lg border border-gray-200 dark:border-gray-800">
            <table class="min-w-full divide-y divide-gray-200 dark:divide-gray-800">
              <thead class="bg-gray-50 dark:bg-gray-900/40">
                <tr>
                  <th class="px-3 py-2 text-left text-xs font-medium uppercase text-gray-500 dark:text-gray-400">Thành viên</th>
                  <th class="px-3 py-2 text-left text-xs font-medium uppercase text-gray-500 dark:text-gray-400">Vai trò</th>
                  <th class="px-3 py-2 text-left text-xs font-medium uppercase text-gray-500 dark:text-gray-400">Ngày tham gia</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-gray-100 bg-white dark:divide-gray-800 dark:bg-gray-900/40">
                <tr v-for="m in projectMembers" :key="m.projectMemberId">
                  <td class="px-3 py-2 text-sm text-gray-700 dark:text-gray-300">
                    {{ m.fullName || m.userName }}
                  </td>
                  <td class="px-3 py-2">
                    <span
                      class="inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium"
                      :class="roleClass(m.role)"
                    >
                      {{ m.role }}
                    </span>
                  </td>
                  <td class="px-3 py-2 text-xs text-gray-500 dark:text-gray-400">
                    {{ m.joinedAt ? formatDate(m.joinedAt) : '—' }}
                  </td>
                </tr>
                <tr v-if="projectMembers.length === 0">
                  <td colspan="3" class="px-3 py-4 text-center text-sm text-gray-500 dark:text-gray-400">
                    Chưa có thành viên nào
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </ComponentCard>

        <!-- Member Progress Section -->
        <ComponentCard title="Tiến độ từng thành viên">
          <div class="space-y-4">
            <div
              v-for="memberProgress in memberProgressList"
              :key="memberProgress.userId"
              class="rounded-lg border border-gray-200 p-4 dark:border-gray-700"
            >
              <div class="mb-3 flex items-center justify-between">
                <div class="flex items-center gap-3">
                  <div class="flex h-10 w-10 items-center justify-center rounded-full bg-brand-100 text-sm font-medium text-brand-600 dark:bg-brand-900/30 dark:text-brand-300">
                    {{ memberProgress.memberName.charAt(0).toUpperCase() }}
                  </div>
                  <div>
                    <div class="font-medium text-gray-900 dark:text-white">{{ memberProgress.memberName }}</div>
                    <div class="text-xs text-gray-500 dark:text-gray-400">{{ memberProgress.role }}</div>
                  </div>
                </div>
                <div class="text-right">
                  <div class="text-lg font-bold text-gray-900 dark:text-white">{{ memberProgress.completionRate }}%</div>
                  <div class="text-xs text-gray-500 dark:text-gray-400">Hoàn thành</div>
                </div>
              </div>

              <!-- Progress Bar -->
              <div class="mb-3">
                <div class="h-2 w-full rounded-full bg-gray-100 dark:bg-gray-800">
                  <div
                    class="h-2 rounded-full transition-all"
                    :class="getProgressColor(memberProgress.completionRate)"
                    :style="{ width: `${memberProgress.completionRate}%` }"
                  ></div>
                </div>
              </div>

              <!-- Task Statistics -->
              <div class="grid grid-cols-4 gap-2 text-center">
                <div class="rounded bg-blue-50 p-2 dark:bg-blue-900/20">
                  <div class="text-lg font-bold text-blue-600 dark:text-blue-400">{{ memberProgress.totalTasks }}</div>
                  <div class="text-[10px] text-gray-600 dark:text-gray-400">Tổng</div>
                </div>
                <div class="rounded bg-emerald-50 p-2 dark:bg-emerald-900/20">
                  <div class="text-lg font-bold text-emerald-600 dark:text-emerald-400">{{ memberProgress.completedTasks }}</div>
                  <div class="text-[10px] text-gray-600 dark:text-gray-400">Xong</div>
                </div>
                <div class="rounded bg-amber-50 p-2 dark:bg-amber-900/20">
                  <div class="text-lg font-bold text-amber-600 dark:text-amber-400">{{ memberProgress.inProgressTasks }}</div>
                  <div class="text-[10px] text-gray-600 dark:text-gray-400">Đang làm</div>
                </div>
                <div class="rounded bg-gray-50 p-2 dark:bg-gray-800">
                  <div class="text-lg font-bold text-gray-600 dark:text-gray-400">{{ memberProgress.pendingTasks }}</div>
                  <div class="text-[10px] text-gray-600 dark:text-gray-400">Chờ</div>
                </div>
              </div>
            </div>

            <div v-if="memberProgressList.length === 0" class="py-8 text-center text-sm text-gray-500 dark:text-gray-400">
              Chưa có dữ liệu tiến độ
            </div>
          </div>
        </ComponentCard>

        <!-- Teams Section -->
        <ComponentCard title="Nhóm làm việc">
          <div class="space-y-3">
            <div
              v-for="team in teams"
              :key="team.teamId"
              class="rounded-lg border border-gray-200 p-3 dark:border-gray-700"
            >
              <div class="mb-2 flex items-center justify-between">
                <h4 class="font-medium text-gray-900 dark:text-white">{{ team.teamName }}</h4>
              </div>
              <p v-if="team.description" class="mb-2 text-xs text-gray-500 dark:text-gray-400">
                {{ team.description }}
              </p>
              <div class="flex flex-wrap gap-1">
                <span
                  v-for="tm in getTeamMembersList(team.teamId)"
                  :key="tm.teamMemberId"
                  class="inline-flex items-center rounded-full px-2 py-0.5 text-xs"
                  :class="tm.role === 'Leader' ? 'bg-amber-100 text-amber-700 dark:bg-amber-900/30 dark:text-amber-400' : 'bg-gray-100 text-gray-700 dark:bg-gray-800 dark:text-gray-300'"
                >
                  {{ tm.fullName || tm.userName }}
                  <span v-if="tm.role === 'Leader'" class="ml-1">★</span>
                </span>
                <span v-if="getTeamMembersList(team.teamId).length === 0" class="text-xs text-gray-400">
                  Chưa có thành viên
                </span>
              </div>
            </div>
            <div v-if="teams.length === 0" class="py-4 text-center text-sm text-gray-500 dark:text-gray-400">
              Chưa có nhóm làm việc nào
            </div>
          </div>
        </ComponentCard>
      </div>

      <!-- Right Column: Stats & Milestones -->
      <div class="space-y-4">
        <!-- Project Stats -->
        <ComponentCard title="Thống kê dự án">
          <div class="space-y-4">
            <!-- Completion Rate -->
            <div class="text-center">
              <div class="relative mx-auto h-32 w-32">
                <svg class="h-full w-full -rotate-90" viewBox="0 0 36 36">
                  <path
                    class="text-gray-200 dark:text-gray-700"
                    stroke="currentColor"
                    stroke-width="3"
                    fill="none"
                    d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"
                  />
                  <path
                    class="text-emerald-500"
                    stroke="currentColor"
                    stroke-width="3"
                    fill="none"
                    stroke-linecap="round"
                    :stroke-dasharray="`${stats.completionRate}, 100`"
                    d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"
                  />
                </svg>
                <span class="absolute inset-0 flex items-center justify-center text-2xl font-bold text-gray-900 dark:text-white">
                  {{ stats.completionRate }}%
                </span>
              </div>
              <p class="mt-2 text-sm text-gray-600 dark:text-gray-400">Tỷ lệ hoàn thành</p>
            </div>

            <!-- Task Statistics -->
            <div class="grid grid-cols-2 gap-3">
              <div class="rounded-lg bg-blue-50 p-3 text-center dark:bg-blue-900/20">
                <div class="text-2xl font-bold text-blue-600 dark:text-blue-400">{{ stats.totalTasks }}</div>
                <div class="text-xs text-gray-600 dark:text-gray-400">Tổng công việc</div>
              </div>
              <div class="rounded-lg bg-emerald-50 p-3 text-center dark:bg-emerald-900/20">
                <div class="text-2xl font-bold text-emerald-600 dark:text-emerald-400">{{ stats.completedTasks }}</div>
                <div class="text-xs text-gray-600 dark:text-gray-400">Hoàn thành</div>
              </div>
              <div class="rounded-lg bg-amber-50 p-3 text-center dark:bg-amber-900/20">
                <div class="text-2xl font-bold text-amber-600 dark:text-amber-400">{{ stats.inProgressTasks }}</div>
                <div class="text-xs text-gray-600 dark:text-gray-400">Đang làm</div>
              </div>
              <div class="rounded-lg bg-gray-50 p-3 text-center dark:bg-gray-800">
                <div class="text-2xl font-bold text-gray-600 dark:text-gray-400">{{ stats.pendingTasks }}</div>
                <div class="text-xs text-gray-600 dark:text-gray-400">Chờ xử lý</div>
              </div>
            </div>

            <!-- Status Breakdown -->
            <div class="border-t border-gray-200 pt-3 dark:border-gray-700">
              <div class="mb-2 text-xs font-medium text-gray-600 dark:text-gray-400">Trạng thái công việc</div>
              <div class="space-y-2">
                <div class="flex items-center justify-between text-xs">
                  <span class="text-gray-500 dark:text-gray-400">Hoàn thành</span>
                  <span class="font-medium text-gray-900 dark:text-white">{{ stats.completedTasks }}</span>
                </div>
                <div class="flex items-center justify-between text-xs">
                  <span class="text-gray-500 dark:text-gray-400">Đang làm</span>
                  <span class="font-medium text-gray-900 dark:text-white">{{ stats.inProgressTasks }}</span>
                </div>
                <div class="flex items-center justify-between text-xs">
                  <span class="text-gray-500 dark:text-gray-400">Chờ xử lý</span>
                  <span class="font-medium text-gray-900 dark:text-white">{{ stats.pendingTasks }}</span>
                </div>
              </div>
            </div>

            <!-- Project Info -->
            <div class="border-t border-gray-200 pt-3 dark:border-gray-700">
              <div class="flex justify-between text-sm">
                <span class="text-gray-600 dark:text-gray-400">Thành viên:</span>
                <span class="font-medium text-gray-900 dark:text-white">{{ stats.totalMembers }}</span>
              </div>
              <div class="flex justify-between text-sm">
                <span class="text-gray-600 dark:text-gray-400">Nhóm:</span>
                <span class="font-medium text-gray-900 dark:text-white">{{ stats.totalTeams }}</span>
              </div>
            </div>
          </div>
        </ComponentCard>

        <!-- Milestones -->
        <ComponentCard title="Cột mốc (Milestones)">
          <div class="space-y-2">
            <div
              v-for="ms in milestones"
              :key="ms.milestoneId"
              class="flex flex-col sm:flex-row items-start sm:items-center gap-2 rounded-lg border border-gray-200 p-2 dark:border-gray-700"
            >
              <button
                type="button"
                class="flex h-5 w-5 items-center justify-center rounded-full border-2 shrink-0"
                :class="ms.status === 2 ? 'border-emerald-500 bg-emerald-500 text-white' : 'border-gray-300 dark:border-gray-600'"
              >
                <span v-if="ms.status === 2" class="text-xs">✓</span>
              </button>
              <div class="flex-1 min-w-0">
                <div class="text-sm font-medium break-words" :class="ms.status === 2 ? 'text-gray-400 line-through' : 'text-gray-900 dark:text-white'">
                  {{ ms.milestoneName }}
                </div>
                <div v-if="ms.dueDate" class="text-xs text-gray-500 dark:text-gray-400">
                  {{ formatDate(ms.dueDate) }}
                </div>
              </div>
              <span
                class="rounded-full px-2 py-0.5 text-xs shrink-0"
                :class="{
                  'bg-gray-100 text-gray-600 dark:bg-gray-800 dark:text-gray-400': ms.status === 0,
                  'bg-blue-100 text-blue-600 dark:bg-blue-900/30 dark:text-blue-400': ms.status === 1,
                  'bg-emerald-100 text-emerald-600 dark:bg-emerald-900/30 dark:text-emerald-400': ms.status === 2,
                }"
              >
                {{ getMilestoneStatusText(ms.status) }}
              </span>
            </div>
            <div v-if="milestones.length === 0" class="py-4 text-center text-sm text-gray-500 dark:text-gray-400">
              Chưa có cột mốc nào
            </div>
          </div>
        </ComponentCard>
      </div>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import {
  projectService,
  getProjectById,
  type Project,
  type ProjectMember,
  type Team,
  type TeamMember,
  type Milestone,
  type ProjectStats,
} from '@/services/projectService'
import { taskService, type TodoTask } from '@/services/taskService'

const route = useRoute()
const router = useRouter()
const projectId = Number(route.params.id)

const isLoading = ref(true)
const project = ref<Project | null>(null)
const projectMembers = ref<ProjectMember[]>([])
const teams = ref<Team[]>([])
const teamMembersMap = ref<Record<number, TeamMember[]>>({})
const milestones = ref<Milestone[]>([])
const stats = ref<ProjectStats>({
  totalTasks: 0,
  completedTasks: 0,
  inProgressTasks: 0,
  pendingTasks: 0,
  totalMembers: 0,
  totalTeams: 0,
  completionRate: 0,
})

interface MemberProgress {
  userId: number
  memberName: string
  role: string
  totalTasks: number
  completedTasks: number
  inProgressTasks: number
  pendingTasks: number
  completionRate: number
}

const memberProgressList = ref<MemberProgress[]>([])
const projectTasks = ref<TodoTask[]>([])

const getTeamMembersList = (teamId: number) => {
  return teamMembersMap.value[teamId] || []
}

const getMilestoneStatusText = (status: number) => {
  switch (status) {
    case 0: return 'Chờ'
    case 1: return 'Đang làm'
    case 2: return 'Xong'
    default: return '—'
  }
}

const statusLabel = (status: number) => {
  const labels: Record<number, string> = {
    0: 'Chưa bắt đầu',
    1: 'Đang thực hiện',
    2: 'Hoàn thành',
    3: 'Tạm dừng',
  }
  return labels[status] || '—'
}

const statusClass = (status: number) => {
  const classes: Record<number, string> = {
    0: 'bg-gray-100 text-gray-600 dark:bg-gray-800 dark:text-gray-300',
    1: 'bg-blue-50 text-blue-600 dark:bg-blue-900/30 dark:text-blue-300',
    2: 'bg-emerald-50 text-emerald-600 dark:bg-emerald-900/30 dark:text-emerald-300',
    3: 'bg-amber-50 text-amber-600 dark:bg-amber-900/30 dark:text-amber-300',
  }
  return classes[status] || ''
}

const priorityLabel = (priority: number) => {
  const labels: Record<number, string> = {
    1: 'Thấp',
    2: 'Trung bình',
    3: 'Cao',
  }
  return labels[priority] || '—'
}

const priorityClass = (priority: number) => {
  const classes: Record<number, string> = {
    1: 'bg-sky-50 text-sky-600 dark:bg-sky-900/30 dark:text-sky-300',
    2: 'bg-amber-50 text-amber-600 dark:bg-amber-900/30 dark:text-amber-300',
    3: 'bg-rose-50 text-rose-600 dark:bg-rose-900/30 dark:text-rose-300',
  }
  return classes[priority] || ''
}

const roleClass = (role: string) => {
  const classes: Record<string, string> = {
    Leader: 'bg-amber-100 text-amber-700 dark:bg-amber-900/30 dark:text-amber-400',
    Member: 'bg-blue-100 text-blue-700 dark:bg-blue-900/30 dark:text-blue-400',
    Viewer: 'bg-gray-100 text-gray-700 dark:bg-gray-800 dark:text-gray-300',
  }
  return classes[role] || 'bg-gray-100 text-gray-700'
}

const formatDate = (dateStr: string) => {
  return new Date(dateStr).toLocaleDateString('vi-VN')
}

const formatCurrency = (amount: number) => {
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount)
}

const getProgressColor = (rate: number) => {
  if (rate >= 80) return 'bg-emerald-500'
  if (rate >= 50) return 'bg-blue-500'
  if (rate >= 20) return 'bg-amber-500'
  return 'bg-gray-400'
}

const calculateMemberProgress = () => {
  const progressMap = new Map<number, MemberProgress>()

  // Initialize progress for each member
  projectMembers.value.forEach((member) => {
    progressMap.set(member.userId, {
      userId: member.userId,
      memberName: member.fullName || member.userName || 'Unknown',
      role: member.role,
      totalTasks: 0,
      completedTasks: 0,
      inProgressTasks: 0,
      pendingTasks: 0,
      completionRate: 0,
    })
  })

  // Calculate progress from tasks
  projectTasks.value.forEach((task) => {
    if (task.assignedTo) {
      const progress = progressMap.get(task.assignedTo)
      if (progress) {
        progress.totalTasks++
        if (task.status === 3) {
          progress.completedTasks++
        } else if (task.status === 1 || task.status === 2) {
          progress.inProgressTasks++
        } else {
          progress.pendingTasks++
        }
      }
    }
  })

  // Calculate completion rate for each member
  progressMap.forEach((progress) => {
    if (progress.totalTasks > 0) {
      progress.completionRate = Math.round((progress.completedTasks / progress.totalTasks) * 100)
    }
  })

  // Convert to array and sort by completion rate (descending)
  memberProgressList.value = Array.from(progressMap.values()).sort(
    (a, b) => b.completionRate - a.completionRate
  )
}

const goToEdit = () => {
  router.push(`/projects/${projectId}/edit`)
}

const loadProject = async () => {
  isLoading.value = true
  try {
    project.value = await getProjectById(projectId)
    if (!project.value) {
      router.push('/projects')
      return
    }
  } catch (e) {
    console.error('Error loading project:', e)
    router.push('/projects')
  } finally {
    isLoading.value = false
  }
}

const loadProjectData = async () => {
  try {
    const [membersRes, teamsRes, milestonesRes, statsRes, tasksRes] = await Promise.all([
      projectService.getProjectMembers(projectId),
      projectService.getTeams(projectId),
      projectService.getMilestones(projectId),
      projectService.getProjectStats(projectId),
      taskService.getTasksByProjectId(projectId),
    ])
    projectMembers.value = membersRes.data || []
    teams.value = teamsRes.data || []
    milestones.value = milestonesRes.data || []
    projectTasks.value = tasksRes.data || []
    if (statsRes.data) stats.value = statsRes.data

    // Load team members for each team
    for (const team of teams.value) {
      const tmRes = await projectService.getTeamMembers(team.teamId)
      teamMembersMap.value[team.teamId] = tmRes.data || []
    }

    // Calculate member progress
    calculateMemberProgress()
  } catch (e) {
    console.error('Error loading project data:', e)
  }
}

onMounted(async () => {
  await loadProject()
  await loadProjectData()
})
</script>

