<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Quản lý dự án</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Tổng quan và quản lý tất cả dự án của bạn</p>
        </div>
        <button
          @click="showCreateModal = true"
          class="inline-flex items-center px-4 py-2 text-sm font-medium text-white bg-gradient-to-r from-blue-600 to-blue-700 rounded-lg hover:from-blue-700 hover:to-blue-800 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 shadow-lg hover:shadow-xl transition-all duration-200"
        >
          <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
          </svg>
          Tạo dự án mới
        </button>
      </div>

      <!-- Statistics Cards -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
        <div class="bg-gradient-to-br from-blue-500 to-blue-600 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-4">
            <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
              <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" />
              </svg>
            </div>
            <span class="text-sm font-medium opacity-90">Tổng dự án</span>
          </div>
          <p class="text-4xl font-bold">{{ stats.totalProjects }}</p>
        </div>

        <div class="bg-gradient-to-br from-green-500 to-green-600 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-4">
            <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
              <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </div>
            <span class="text-sm font-medium opacity-90">Hoàn thành</span>
          </div>
          <p class="text-4xl font-bold">{{ stats.completedProjects }}</p>
        </div>

        <div class="bg-gradient-to-br from-yellow-500 to-orange-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-4">
            <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
              <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </div>
            <span class="text-sm font-medium opacity-90">Đang thực hiện</span>
          </div>
          <p class="text-4xl font-bold">{{ stats.inProgressProjects }}</p>
        </div>

        <div class="bg-gradient-to-br from-purple-500 to-pink-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-4">
            <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
              <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
              </svg>
            </div>
            <span class="text-sm font-medium opacity-90">Tổng thành viên</span>
          </div>
          <p class="text-4xl font-bold">{{ stats.totalMembers }}</p>
        </div>
      </div>

      <!-- Filters and Search -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-4">
        <div class="flex flex-col lg:flex-row gap-4">
          <div class="flex-1">
            <div class="relative">
              <div class="absolute inset-y-0 left-0 flex items-center pl-3 pointer-events-none">
                <svg class="w-5 h-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
                </svg>
              </div>
              <input
                v-model="searchQuery"
                type="text"
                placeholder="Tìm kiếm dự án..."
                class="block w-full pl-10 pr-3 py-2 border border-gray-300 rounded-lg bg-gray-50 text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:placeholder-gray-400 dark:text-white"
              />
            </div>
          </div>
          <select
            v-model="statusFilter"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả trạng thái</option>
            <option value="0">Chưa bắt đầu</option>
            <option value="1">Đang thực hiện</option>
            <option value="2">Hoàn thành</option>
            <option value="3">Tạm dừng</option>
            <option value="4">Đã hủy</option>
          </select>
          <select
            v-model="priorityFilter"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả mức độ</option>
            <option value="1">Thấp</option>
            <option value="2">Trung bình</option>
            <option value="3">Cao</option>
            <option value="4">Khẩn cấp</option>
          </select>
        </div>
      </div>

      <!-- Projects Grid -->
      <div v-if="loading" class="flex items-center justify-center py-12">
        <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>

      <div v-else-if="filteredProjects.length === 0" class="text-center py-12 bg-white dark:bg-gray-800 rounded-xl shadow-lg">
        <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" />
        </svg>
        <h3 class="mt-2 text-sm font-medium text-gray-900 dark:text-white">Không có dự án</h3>
        <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Bắt đầu bằng cách tạo dự án mới</p>
      </div>

      <div v-else class="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-3">
        <div
          v-for="project in filteredProjects"
          :key="project.projectId"
          @click="viewProject(project.projectId)"
          class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6 cursor-pointer hover:shadow-xl transition-all duration-200 border border-gray-200 dark:border-gray-700 hover:border-blue-300 dark:hover:border-blue-600"
        >
          <!-- Project Header -->
          <div class="flex items-start justify-between mb-4">
            <div class="flex-1">
              <div class="flex items-center gap-2 mb-2">
                <div
                  v-if="project.colorCode"
                  class="w-4 h-4 rounded-full"
                  :style="{ backgroundColor: project.colorCode }"
                ></div>
                <h3 class="text-lg font-semibold text-gray-900 dark:text-white">{{ project.projectName }}</h3>
              </div>
              <p v-if="project.projectCode" class="text-xs text-gray-500 dark:text-gray-400 mb-1">{{ project.projectCode }}</p>
              <p v-if="project.description" class="text-sm text-gray-600 dark:text-gray-400 line-clamp-2">{{ project.description }}</p>
            </div>
            <div class="ml-2">
              <span
                :class="{
                  'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200': project.priority === 4,
                  'bg-orange-100 text-orange-800 dark:bg-orange-900 dark:text-orange-200': project.priority === 3,
                  'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': project.priority === 2,
                  'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200': project.priority === 1,
                }"
                class="px-2 py-1 text-xs font-medium rounded-full"
              >
                {{ getPriorityLabel(project.priority) }}
              </span>
            </div>
          </div>

          <!-- Progress Bar -->
          <div class="mb-4">
            <div class="flex items-center justify-between mb-1">
              <span class="text-xs font-medium text-gray-700 dark:text-gray-300">Tiến độ</span>
              <span class="text-xs font-semibold text-gray-900 dark:text-white">{{ project.progressPercentage || 0 }}%</span>
            </div>
            <div class="w-full bg-gray-200 rounded-full h-2 dark:bg-gray-700">
              <div
                class="bg-gradient-to-r from-blue-500 to-blue-600 h-2 rounded-full transition-all duration-300"
                :style="{ width: (project.progressPercentage || 0) + '%' }"
              ></div>
            </div>
          </div>

          <!-- Project Info -->
          <div class="space-y-2 text-sm text-gray-600 dark:text-gray-400 mb-4">
            <div class="flex items-center">
              <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
              </svg>
              <span>Trưởng dự án: {{ project.managerName || 'Chưa chỉ định' }}</span>
            </div>
            <div v-if="project.startDate && project.endDate" class="flex items-center">
              <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
              </svg>
              <span>{{ formatDate(project.startDate) }} - {{ formatDate(project.endDate) }}</span>
            </div>
            <div v-if="project.budget" class="flex items-center">
              <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
              <span>{{ formatCurrency(project.budget) }}</span>
            </div>
          </div>

          <!-- Status Badge -->
          <div class="flex items-center justify-between pt-4 border-t border-gray-200 dark:border-gray-700">
            <span
              :class="{
                'bg-gray-100 text-gray-800 dark:bg-gray-700 dark:text-gray-300': project.status === 0,
                'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200': project.status === 1,
                'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200': project.status === 2,
                'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': project.status === 3,
                'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200': project.status === 4,
              }"
              class="inline-flex items-center px-3 py-1 rounded-full text-xs font-medium"
            >
              <span
                :class="{
                  'bg-gray-400': project.status === 0,
                  'bg-blue-400': project.status === 1,
                  'bg-green-400': project.status === 2,
                  'bg-yellow-400': project.status === 3,
                  'bg-red-400': project.status === 4,
                }"
                class="w-2 h-2 rounded-full mr-2"
              ></span>
              {{ getStatusLabel(project.status) }}
            </span>
            <div class="flex items-center space-x-2">
              <button
                @click.stop="editProject(project)"
                class="p-1.5 text-gray-500 hover:text-blue-600 hover:bg-blue-50 dark:hover:bg-blue-900/20 rounded-lg transition-colors"
              >
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                </svg>
              </button>
              <button
                @click.stop="deleteProject(project.projectId)"
                class="p-1.5 text-gray-500 hover:text-red-600 hover:bg-red-50 dark:hover:bg-red-900/20 rounded-lg transition-colors"
              >
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                </svg>
              </button>
            </div>
          </div>
        </div>
      </div>

      <!-- Create Project Modal -->
      <div
        v-if="showCreateModal"
        class="fixed inset-0 z-50 overflow-y-auto"
        @click.self="showCreateModal = false"
      >
        <div class="flex items-center justify-center min-h-screen px-4 pt-4 pb-20 text-center sm:block sm:p-0">
          <div class="fixed inset-0 transition-opacity bg-gray-500 bg-opacity-75" @click="showCreateModal = false"></div>
          <div class="inline-block align-bottom bg-white dark:bg-gray-800 rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-2xl sm:w-full">
            <div class="px-6 py-4 border-b border-gray-200 dark:border-gray-700 bg-gradient-to-r from-blue-600 to-purple-600">
              <h3 class="text-lg font-semibold text-white">Tạo dự án mới</h3>
            </div>
            <form @submit.prevent="handleCreateProject" class="px-6 py-4 space-y-4">
              <div class="grid grid-cols-2 gap-4">
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Tên dự án *</label>
                  <input
                    v-model="newProject.projectName"
                    type="text"
                    required
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  />
                </div>
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Mã dự án</label>
                  <input
                    v-model="newProject.projectCode"
                    type="text"
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  />
                </div>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Mô tả</label>
                <textarea
                  v-model="newProject.description"
                  rows="3"
                  class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                ></textarea>
              </div>
              <div class="grid grid-cols-2 gap-4">
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Trưởng dự án *</label>
                  <select
                    v-model="newProject.managerId"
                    required
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  >
                    <option value="">Chọn trưởng dự án</option>
                    <!-- TODO: Load users -->
                  </select>
                </div>
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Mức độ ưu tiên</label>
                  <select
                    v-model="newProject.priority"
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  >
                    <option :value="1">Thấp</option>
                    <option :value="2">Trung bình</option>
                    <option :value="3">Cao</option>
                    <option :value="4">Khẩn cấp</option>
                  </select>
                </div>
              </div>
              <div class="grid grid-cols-2 gap-4">
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Ngày bắt đầu</label>
                  <input
                    v-model="newProject.startDate"
                    type="date"
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  />
                </div>
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Ngày kết thúc</label>
                  <input
                    v-model="newProject.endDate"
                    type="date"
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  />
                </div>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Ngân sách (VND)</label>
                <input
                  v-model.number="newProject.budget"
                  type="number"
                  min="0"
                  class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                />
              </div>
              <div class="flex justify-end space-x-3 pt-4">
                <button
                  type="button"
                  @click="showCreateModal = false"
                  class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-700 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-600"
                >
                  Hủy
                </button>
                <button
                  type="submit"
                  :disabled="creating"
                  class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 disabled:opacity-50"
                >
                  {{ creating ? 'Đang tạo...' : 'Tạo dự án' }}
                </button>
              </div>
            </form>
          </div>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { projectService, type Project, type CreateProjectRequest } from '@/services/projectService'
import { getCurrentUserId } from '@/utils/auth'

const router = useRouter()
const loading = ref(false)
const creating = ref(false)
const projects = ref<Project[]>([])
const searchQuery = ref('')
const statusFilter = ref('')
const priorityFilter = ref('')
const showCreateModal = ref(false)
const newProject = ref<CreateProjectRequest>({
  projectName: '',
  description: '',
  projectCode: '',
  managerId: getCurrentUserId() || 0,
  priority: 2,
  startDate: '',
  endDate: '',
  budget: 0,
})

const stats = computed(() => {
  const total = projects.value.length
  const completed = projects.value.filter((p) => p.status === 2).length
  const inProgress = projects.value.filter((p) => p.status === 1).length
  const totalMembers = new Set(projects.value.flatMap((p) => [p.managerId].filter(Boolean))).size
  return {
    totalProjects: total,
    completedProjects: completed,
    inProgressProjects: inProgress,
    totalMembers,
  }
})

const filteredProjects = computed(() => {
  let result = projects.value

  if (searchQuery.value) {
    const query = searchQuery.value.toLowerCase()
    result = result.filter(
      (project) =>
        project.projectName.toLowerCase().includes(query) ||
        project.description?.toLowerCase().includes(query) ||
        project.projectCode?.toLowerCase().includes(query)
    )
  }

  if (statusFilter.value !== '') {
    result = result.filter((project) => project.status === parseInt(statusFilter.value))
  }

  if (priorityFilter.value !== '') {
    result = result.filter((project) => project.priority === parseInt(priorityFilter.value))
  }

  return result
})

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

const loadProjects = async () => {
  loading.value = true
  try {
    const response = await projectService.getAllProjects()
    projects.value = response.data || []
  } catch (error) {
    console.error('Error loading projects:', error)
  } finally {
    loading.value = false
  }
}

const handleCreateProject = async () => {
  creating.value = true
  try {
    await projectService.createProject(newProject.value)
    showCreateModal.value = false
    newProject.value = {
      projectName: '',
      description: '',
      projectCode: '',
      managerId: getCurrentUserId() || 0,
      priority: 2,
      startDate: '',
      endDate: '',
      budget: 0,
    }
    await loadProjects()
  } catch (error) {
    console.error('Error creating project:', error)
    alert('Có lỗi xảy ra khi tạo dự án')
  } finally {
    creating.value = false
  }
}

const viewProject = (projectId: number) => {
  router.push(`/projects/${projectId}`)
}

const editProject = (project: Project) => {
  // TODO: Implement edit functionality
  console.log('Edit project:', project)
}

const deleteProject = async (projectId: number) => {
  if (confirm('Bạn có chắc chắn muốn xóa dự án này?')) {
    try {
      await projectService.deleteProject(projectId)
      await loadProjects()
    } catch (error) {
      console.error('Error deleting project:', error)
    }
  }
}

onMounted(() => {
  loadProjects()
})
</script>
