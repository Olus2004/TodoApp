<template>
  <DashboardLayout>
    <div class="p-4">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-900 dark:text-white">Cột mốc dự án</h1>
        <button
          @click="showCreateModal = true"
          class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 dark:bg-blue-500 dark:hover:bg-blue-600"
        >
          <svg class="w-5 h-5 inline mr-2" fill="currentColor" viewBox="0 0 20 20">
            <path fill-rule="evenodd" d="M10 5a1 1 0 011 1v3h3a1 1 0 110 2h-3v3a1 1 0 11-2 0v-3H6a1 1 0 110-2h3V6a1 1 0 011-1z" clip-rule="evenodd"></path>
          </svg>
          Tạo cột mốc mới
        </button>
      </div>

      <!-- Filter -->
      <div class="mb-6">
        <div class="flex gap-4">
          <select
            v-model="filterProject"
            class="px-4 py-2 border border-gray-300 rounded-lg dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả dự án</option>
            <option v-for="project in projects" :key="project.projectId" :value="project.projectId">
              {{ project.projectName }}
            </option>
          </select>
          <select
            v-model="filterStatus"
            class="px-4 py-2 border border-gray-300 rounded-lg dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả trạng thái</option>
            <option value="pending">Chưa bắt đầu</option>
            <option value="in_progress">Đang thực hiện</option>
            <option value="completed">Hoàn thành</option>
            <option value="cancelled">Đã hủy</option>
          </select>
        </div>
      </div>

      <!-- Milestones List -->
      <div class="space-y-4">
        <div
          v-for="milestone in filteredMilestones"
          :key="milestone.milestoneId"
          class="p-6 bg-white rounded-lg shadow dark:bg-gray-800"
        >
          <div class="flex items-start justify-between">
            <div class="flex-1">
              <div class="flex items-center gap-3 mb-2">
                <h3 class="text-lg font-semibold text-gray-900 dark:text-white">{{ milestone.milestoneName }}</h3>
                <span
                  class="px-2 py-1 text-xs font-medium rounded"
                  :class="{
                    'text-yellow-800 bg-yellow-100 dark:bg-yellow-900 dark:text-yellow-200': milestone.status === 'pending',
                    'text-blue-800 bg-blue-100 dark:bg-blue-900 dark:text-blue-200': milestone.status === 'in_progress',
                    'text-green-800 bg-green-100 dark:bg-green-900 dark:text-green-200': milestone.status === 'completed',
                    'text-red-800 bg-red-100 dark:bg-red-900 dark:text-red-200': milestone.status === 'cancelled',
                  }"
                >
                  {{
                    milestone.status === 'pending'
                      ? 'Chưa bắt đầu'
                      : milestone.status === 'in_progress'
                      ? 'Đang thực hiện'
                      : milestone.status === 'completed'
                      ? 'Hoàn thành'
                      : 'Đã hủy'
                  }}
                </span>
              </div>
              <p class="mb-3 text-gray-600 dark:text-gray-400">{{ milestone.description }}</p>
              <div class="flex items-center gap-6 text-sm text-gray-500 dark:text-gray-400">
                <div>
                  <span class="font-medium">Dự án:</span> {{ milestone.projectName }}
                </div>
                <div>
                  <span class="font-medium">Ngày bắt đầu:</span> {{ formatDate(milestone.startDate) }}
                </div>
                <div>
                  <span class="font-medium">Ngày kết thúc:</span> {{ formatDate(milestone.endDate) }}
                </div>
                <div>
                  <span class="font-medium">Tiến độ:</span> {{ milestone.progress }}%
                </div>
              </div>
              <!-- Progress Bar -->
              <div class="mt-4">
                <div class="w-full bg-gray-200 rounded-full h-2.5 dark:bg-gray-700">
                  <div
                    class="h-2.5 rounded-full transition-all"
                    :class="{
                      'bg-yellow-500': milestone.status === 'pending',
                      'bg-blue-500': milestone.status === 'in_progress',
                      'bg-green-500': milestone.status === 'completed',
                      'bg-red-500': milestone.status === 'cancelled',
                    }"
                    :style="{ width: `${milestone.progress}%` }"
                  ></div>
                </div>
              </div>
            </div>
            <div class="ml-4">
              <button
                @click="editMilestone(milestone)"
                class="p-2 text-gray-500 hover:text-gray-700 dark:text-gray-400 dark:hover:text-gray-200"
              >
                <svg class="w-5 h-5" fill="currentColor" viewBox="0 0 20 20">
                  <path d="M13.586 3.586a2 2 0 112.828 2.828l-.793.793-2.828-2.828.793-.793zM11.379 5.793L3 14.172V17h2.828l8.38-8.379-2.83-2.828z"></path>
                </svg>
              </button>
            </div>
          </div>
        </div>

        <div v-if="filteredMilestones.length === 0" class="p-12 text-center bg-white rounded-lg shadow dark:bg-gray-800">
          <svg class="w-12 h-12 mx-auto text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"></path>
          </svg>
          <h3 class="mt-4 text-lg font-medium text-gray-900 dark:text-white">Chưa có cột mốc nào</h3>
          <p class="mt-2 text-sm text-gray-500 dark:text-gray-400">Tạo cột mốc đầu tiên để theo dõi tiến độ dự án</p>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'

interface Milestone {
  milestoneId: number
  milestoneName: string
  description?: string
  projectId: number
  projectName: string
  startDate: string
  endDate: string
  status: 'pending' | 'in_progress' | 'completed' | 'cancelled'
  progress: number
}

const milestones = ref<Milestone[]>([])
const projects = ref<any[]>([])
const filterProject = ref('')
const filterStatus = ref('')
const showCreateModal = ref(false)

const filteredMilestones = computed(() => {
  let filtered = milestones.value
  if (filterProject.value) {
    filtered = filtered.filter((m) => m.projectId.toString() === filterProject.value)
  }
  if (filterStatus.value) {
    filtered = filtered.filter((m) => m.status === filterStatus.value)
  }
  return filtered.sort((a, b) => new Date(b.endDate).getTime() - new Date(a.endDate).getTime())
})

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('vi-VN')
}

const loadMilestones = async () => {
  // TODO: Implement API call
}

const loadProjects = async () => {
  // TODO: Implement API call
}

const editMilestone = (milestone: Milestone) => {
  // TODO: Implement edit modal
}

onMounted(() => {
  loadMilestones()
  loadProjects()
})
</script>


