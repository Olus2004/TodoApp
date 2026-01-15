<template>
  <AdminLayout>
    <PageBreadcrumb title="Projects" subtitle="Quản lý dự án & nhóm" />

    <!-- Stats Overview -->
    <div class="mb-6 grid grid-cols-2 gap-4 md:grid-cols-4">
      <div class="rounded-lg border border-gray-200 bg-white p-4 dark:border-gray-800 dark:bg-gray-900/40">
        <div class="text-2xl font-bold text-gray-900 dark:text-white">{{ projects.length }}</div>
        <div class="text-sm text-gray-500 dark:text-gray-400">Tổng dự án</div>
      </div>
      <div class="rounded-lg border border-gray-200 bg-white p-4 dark:border-gray-800 dark:bg-gray-900/40">
        <div class="text-2xl font-bold text-blue-600 dark:text-blue-400">{{ activeProjects }}</div>
        <div class="text-sm text-gray-500 dark:text-gray-400">Đang thực hiện</div>
      </div>
      <div class="rounded-lg border border-gray-200 bg-white p-4 dark:border-gray-800 dark:bg-gray-900/40">
        <div class="text-2xl font-bold text-emerald-600 dark:text-emerald-400">{{ completedProjects }}</div>
        <div class="text-sm text-gray-500 dark:text-gray-400">Hoàn thành</div>
      </div>
      <div class="rounded-lg border border-gray-200 bg-white p-4 dark:border-gray-800 dark:bg-gray-900/40">
        <div class="text-2xl font-bold text-amber-600 dark:text-amber-400">{{ avgProgress }}%</div>
        <div class="text-sm text-gray-500 dark:text-gray-400">Tiến độ TB</div>
      </div>
    </div>

    <ComponentCard title="Danh sách dự án" subtitle="projects, project_members, teams, team_members">
      <div class="mb-4 flex flex-col gap-3 md:flex-row md:items-center md:justify-between">
        <div class="flex flex-1 gap-2">
          <input
            v-model="search"
            type="text"
            placeholder="Tìm theo tên, mã dự án, trưởng dự án..."
            class="dark:bg-dark-900 h-10 flex-1 rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90 dark:placeholder:text-white/30"
          />
          <select
            v-model.number="filterStatus"
            class="h-10 rounded-lg border border-gray-300 bg-transparent px-3 text-sm dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
          >
            <option :value="-1">Tất cả trạng thái</option>
            <option :value="0">Chưa bắt đầu</option>
            <option :value="1">Đang thực hiện</option>
            <option :value="2">Hoàn thành</option>
            <option :value="3">Tạm dừng</option>
          </select>
        </div>
        <button
          type="button"
          class="inline-flex items-center justify-center rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white shadow-theme-xs hover:bg-brand-600"
          @click="createProject"
        >
          + Dự án mới
        </button>
      </div>

      <div class="overflow-x-auto rounded-lg border border-gray-200 dark:border-gray-800">
        <table class="min-w-full divide-y divide-gray-200 dark:divide-gray-800">
          <thead class="bg-gray-50 dark:bg-gray-900/40">
            <tr>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Dự án
              </th>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Trạng thái
              </th>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Thời gian / Ngân sách
              </th>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Trưởng dự án
              </th>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Tiến độ
              </th>
              <th class="px-4 py-3 text-center text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Thao tác
              </th>
            </tr>
          </thead>
          <tbody class="divide-y divide-gray-100 bg-white dark:divide-gray-800 dark:bg-gray-900/40">
            <tr
              v-for="p in filteredProjects"
              :key="p.projectId"
              class="hover:bg-gray-50/80 dark:hover:bg-gray-900/80"
            >
              <td class="px-4 py-3 text-sm">
                <div class="flex items-center gap-2">
                  <div
                    class="h-3 w-3 rounded-full"
                    :style="{ backgroundColor: p.colorCode || '#4f46e5' }"
                  ></div>
                  <div>
                    <router-link
                      :to="`/projects/${p.projectId}`"
                      class="font-medium text-gray-900 hover:text-brand-500 dark:text-white/90"
                    >
                      {{ p.projectName }}
                    </router-link>
                    <div class="mt-0.5 text-xs text-gray-500 dark:text-gray-400">
                      {{ p.projectCode || '—' }} · {{ p.description || 'Không có mô tả' }}
                    </div>
                  </div>
                </div>
              </td>
              <td class="px-4 py-3">
                <span
                  class="inline-flex rounded-full px-2 py-0.5 text-xs font-medium"
                  :class="getStatusClass(p.status)"
                >
                  {{ getStatusText(p.status) }}
                </span>
              </td>
              <td class="px-4 py-3 text-sm text-gray-700 dark:text-gray-300">
                <div class="flex items-center gap-1">
                  <span>{{ formatDate(p.startDate) }}</span>
                  <span class="text-gray-400">→</span>
                  <span>{{ formatDate(p.endDate) }}</span>
                </div>
                <div class="text-xs text-gray-500 dark:text-gray-400">
                  Ngân sách: {{ formatCurrency(p.budget) }}
                </div>
              </td>
              <td class="px-4 py-3 text-sm text-gray-700 dark:text-gray-300">
                {{ p.managerName || '—' }}
              </td>
              <td class="px-4 py-3 text-sm text-gray-700 dark:text-gray-300">
                <div class="flex items-center gap-2">
                  <div class="h-1.5 w-24 rounded-full bg-gray-100 dark:bg-gray-800">
                    <div
                      class="h-1.5 rounded-full"
                      :class="getProgressColor(p.progressPercentage || 0)"
                      :style="{ width: `${p.progressPercentage || 0}%` }"
                    ></div>
                  </div>
                  <span class="text-xs font-medium" :class="getProgressColor(p.progressPercentage || 0).replace('bg-', 'text-')">
                    {{ p.progressPercentage || 0 }}%
                  </span>
                </div>
              </td>
              <td class="px-4 py-3 text-center">
                <div class="flex items-center justify-center gap-2">
                  <router-link
                    :to="`/projects/${p.projectId}`"
                    class="text-xs text-brand-500 hover:text-brand-700"
                  >
                    Chi tiết
                  </router-link>
                  <button
                    v-if="canDeleteProject"
                    type="button"
                    class="text-xs text-red-500 hover:text-red-700"
                    @click="handleDelete(p.projectId)"
                  >
                    Xóa
                  </button>
                </div>
              </td>
            </tr>
            <tr v-if="!isLoading && filteredProjects.length === 0">
              <td colspan="6" class="px-4 py-6 text-center text-sm text-gray-500 dark:text-gray-400">
                Không có dự án phù hợp.
              </td>
            </tr>
            <tr v-if="isLoading">
              <td colspan="6" class="px-4 py-6 text-center text-sm text-gray-500 dark:text-gray-400">
                Đang tải danh sách dự án...
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </ComponentCard>

    <!-- Milestones Section -->
    <ComponentCard title="Cột mốc (Milestones)" subtitle="Quản lý cột mốc cho tất cả dự án">
      <div v-if="isLoadingMilestones" class="py-4 text-center text-sm text-gray-500 dark:text-gray-400">
        Đang tải danh sách cột mốc...
      </div>
      <div v-else-if="allMilestones.length === 0" class="py-4 text-center text-sm text-gray-500 dark:text-gray-400">
        Chưa có cột mốc nào
      </div>
      <div v-else class="space-y-3">
        <div
          v-for="ms in allMilestones"
          :key="`${ms.projectId}-${ms.milestoneId}`"
          class="flex flex-col sm:flex-row items-start sm:items-center gap-3 rounded-lg border border-gray-200 p-3 dark:border-gray-700"
        >
          <button
            type="button"
            class="flex h-6 w-6 shrink-0 items-center justify-center rounded-full border-2 transition-all hover:scale-110"
            :class="ms.status === 2 ? 'border-emerald-500 bg-emerald-500 text-white hover:bg-emerald-600' : 'border-gray-300 dark:border-gray-600 hover:border-emerald-400'"
            @click="toggleMilestoneStatus(ms)"
            :title="ms.status === 2 ? 'Hủy đánh dấu hoàn thành' : 'Đánh dấu hoàn thành'"
          >
            <span v-if="ms.status === 2" class="text-sm font-bold">✓</span>
          </button>
          <div class="flex-1 min-w-0">
            <div class="flex items-center gap-2">
              <router-link
                :to="`/projects/${ms.projectId}`"
                class="text-xs font-medium text-brand-500 hover:text-brand-700"
              >
                {{ getProjectName(ms.projectId) }}
              </router-link>
              <span class="text-gray-300 dark:text-gray-600">•</span>
              <div class="text-sm font-medium break-words" :class="ms.status === 2 ? 'text-gray-400 line-through' : 'text-gray-900 dark:text-white'">
                {{ ms.milestoneName }}
              </div>
            </div>
            <div v-if="ms.dueDate" class="mt-1 text-xs text-gray-500 dark:text-gray-400">
              Hạn: {{ new Date(ms.dueDate).toLocaleDateString('vi-VN') }}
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
      </div>
    </ComponentCard>

    <!-- Popup thông báo không có quyền -->
    <div
      v-if="showPermissionModal"
      class="fixed inset-0 z-50 flex items-center justify-center bg-black/50"
      @click="showPermissionModal = false"
    >
      <div
        class="w-full max-w-md rounded-lg bg-white p-6 shadow-xl dark:bg-gray-800"
        @click.stop
      >
        <div class="mb-4 flex items-center gap-3">
          <div class="flex h-12 w-12 items-center justify-center rounded-full bg-red-100 dark:bg-red-900/30">
            <svg class="h-6 w-6 text-red-600 dark:text-red-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
            </svg>
          </div>
          <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Không có quyền</h3>
        </div>
        <p class="mb-6 text-sm text-gray-600 dark:text-gray-300">
          Bạn không có quyền tạo dự án mới. Chỉ có người dùng với vai trò Admin, Manager hoặc Project Manager mới có thể tạo dự án.
        </p>
        <div class="flex justify-end">
          <button
            type="button"
            @click="showPermissionModal = false"
            class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
          >
            Đã hiểu
          </button>
        </div>
      </div>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import { getProjects, deleteProject, projectService, type Project, type Milestone } from '@/services/projectService'
import { authService } from '@/services/authService'
import { getUserRoles } from '@/services/roleService'

const router = useRouter()
const projects = ref<Project[]>([])
const isLoading = ref(false)
const search = ref('')
const filterStatus = ref(-1)
const showPermissionModal = ref(false)
const userRoles = ref<number[]>([])
const allMilestones = ref<(Milestone & { projectId: number })[]>([])
const isLoadingMilestones = ref(false)

const load = async () => {
  isLoading.value = true
  try {
    const current = authService.getCurrentUser()
    const managerId = current?.userId || 0
    projects.value = await getProjects(managerId)
    
    // Load user roles để kiểm tra quyền
    if (managerId > 0) {
      try {
        const roles = await getUserRoles(managerId)
        userRoles.value = roles.map(r => r.roleId)
      } catch (error) {
        console.error('Error loading user roles:', error)
        userRoles.value = []
      }
    }
  } finally {
    isLoading.value = false
  }
}

const canCreateProject = computed(() => {
  // Chỉ cho phép role_id = 1, 2, 3
  return userRoles.value.some(roleId => [1, 2, 3].includes(roleId))
})

const canDeleteProject = computed(() => {
  // Chỉ cho phép role_id = 1, 2, 3
  return userRoles.value.some(roleId => [1, 2, 3].includes(roleId))
})

const filteredProjects = computed(() => {
  let result = projects.value

  // Filter by status
  if (filterStatus.value >= 0) {
    result = result.filter((p) => p.status === filterStatus.value)
  }

  // Filter by search
  const keyword = search.value.toLowerCase().trim()
  if (keyword) {
    result = result.filter((p) => {
      return (
        p.projectName.toLowerCase().includes(keyword) ||
        (p.projectCode || '').toLowerCase().includes(keyword) ||
        (p.managerName || '').toLowerCase().includes(keyword) ||
        (p.description || '').toLowerCase().includes(keyword)
      )
    })
  }

  return result
})

// Stats
const activeProjects = computed(() => projects.value.filter((p) => p.status === 1).length)
const completedProjects = computed(() => projects.value.filter((p) => p.status === 2).length)
const avgProgress = computed(() => {
  if (projects.value.length === 0) return 0
  const total = projects.value.reduce((sum, p) => sum + (p.progressPercentage || 0), 0)
  return Math.round(total / projects.value.length)
})

const createProject = () => {
  if (!canCreateProject.value) {
    showPermissionModal.value = true
    return
  }
  router.push('/projects/new')
}

const handleDelete = async (projectId: number) => {
  if (confirm('Bạn có chắc muốn xóa dự án này?')) {
    await deleteProject(projectId)
    await load()
    await loadMilestones()
  }
}

const getProjectName = (projectId: number) => {
  const project = projects.value.find(p => p.projectId === projectId)
  return project?.projectName || `Dự án #${projectId}`
}

const getMilestoneStatusText = (status: number) => {
  switch (status) {
    case 0: return 'Chờ'
    case 1: return 'Đang làm'
    case 2: return 'Xong'
    default: return '—'
  }
}

const loadMilestones = async () => {
  isLoadingMilestones.value = true
  try {
    const milestonesList: (Milestone & { projectId: number })[] = []
    
    // Load milestones cho từng project
    for (const project of projects.value) {
      try {
        const response = await projectService.getMilestones(project.projectId)
        const projectMilestones = (response.data || []).map(ms => ({
          ...ms,
          projectId: project.projectId,
        }))
        milestonesList.push(...projectMilestones)
      } catch (error) {
        console.error(`Error loading milestones for project ${project.projectId}:`, error)
      }
    }
    
    // Sắp xếp theo dueDate (nếu có) hoặc theo projectId
    allMilestones.value = milestonesList.sort((a, b) => {
      if (a.dueDate && b.dueDate) {
        return new Date(a.dueDate).getTime() - new Date(b.dueDate).getTime()
      }
      return a.projectId - b.projectId
    })
  } catch (error) {
    console.error('Error loading milestones:', error)
    allMilestones.value = []
  } finally {
    isLoadingMilestones.value = false
  }
}

const toggleMilestoneStatus = async (ms: Milestone & { projectId: number }) => {
  // Toggle giữa hoàn thành (2) và chưa hoàn thành (0)
  const newStatus = ms.status === 2 ? 0 : 2
  try {
    // Backend yêu cầu đầy đủ thông tin milestone, không chỉ status
    await projectService.updateMilestone(ms.projectId, ms.milestoneId, {
      milestoneName: ms.milestoneName,
      description: ms.description,
      dueDate: ms.dueDate,
      status: newStatus,
    })
    await loadMilestones()
  } catch (error) {
    console.error('Error updating milestone:', error)
    alert('Không thể cập nhật trạng thái cột mốc. Vui lòng thử lại.')
  }
}

const getStatusText = (status: number) => {
  switch (status) {
    case 0: return 'Chưa bắt đầu'
    case 1: return 'Đang thực hiện'
    case 2: return 'Hoàn thành'
    case 3: return 'Tạm dừng'
    default: return '—'
  }
}

const getStatusClass = (status: number) => {
  switch (status) {
    case 0: return 'bg-gray-100 text-gray-600 dark:bg-gray-800 dark:text-gray-400'
    case 1: return 'bg-blue-100 text-blue-600 dark:bg-blue-900/30 dark:text-blue-400'
    case 2: return 'bg-emerald-100 text-emerald-600 dark:bg-emerald-900/30 dark:text-emerald-400'
    case 3: return 'bg-amber-100 text-amber-600 dark:bg-amber-900/30 dark:text-amber-400'
    default: return 'bg-gray-100 text-gray-600'
  }
}

const getProgressColor = (progress: number) => {
  if (progress >= 80) return 'bg-emerald-500'
  if (progress >= 50) return 'bg-blue-500'
  if (progress >= 25) return 'bg-amber-500'
  return 'bg-gray-400'
}

const formatDate = (date?: string) => {
  if (!date) return '—'
  return new Date(date).toLocaleDateString('vi-VN')
}

const formatCurrency = (value?: number) => {
  const number = value ?? 0
  return number.toLocaleString('vi-VN', {
    style: 'currency',
    currency: 'VND',
    maximumFractionDigits: 0,
  })
}

onMounted(async () => {
  await load()
  await loadMilestones()
})
</script>
