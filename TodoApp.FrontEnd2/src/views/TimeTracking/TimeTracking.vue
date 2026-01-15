<template>
  <DashboardLayout>
    <div class="p-4">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-900 dark:text-white">Theo dõi thời gian</h1>
        <button
          @click="showAddModal = true"
          class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 dark:bg-blue-500 dark:hover:bg-blue-600"
        >
          <svg class="w-5 h-5 inline mr-2" fill="currentColor" viewBox="0 0 20 20">
            <path fill-rule="evenodd" d="M10 5a1 1 0 011 1v3h3a1 1 0 110 2h-3v3a1 1 0 11-2 0v-3H6a1 1 0 110-2h3V6a1 1 0 011-1z" clip-rule="evenodd"></path>
          </svg>
          Bắt đầu theo dõi
        </button>
      </div>

      <!-- Active Timer -->
      <div v-if="activeTimer" class="p-6 mb-6 bg-white rounded-lg shadow dark:bg-gray-800">
        <div class="flex items-center justify-between">
          <div>
            <h3 class="text-lg font-semibold text-gray-900 dark:text-white">{{ activeTimer.taskTitle }}</h3>
            <p class="text-sm text-gray-500 dark:text-gray-400">{{ activeTimer.projectName }}</p>
          </div>
          <div class="text-center">
            <div class="text-3xl font-bold text-blue-600 dark:text-blue-400">{{ formatTime(activeTimer.duration) }}</div>
            <div class="flex gap-2 mt-4">
              <button
                @click="stopTimer"
                class="px-4 py-2 text-sm font-medium text-white bg-red-600 rounded-lg hover:bg-red-700"
              >
                Dừng
              </button>
            </div>
          </div>
        </div>
      </div>

      <!-- Time Entries List -->
      <div class="bg-white rounded-lg shadow dark:bg-gray-800">
        <div class="p-4 border-b border-gray-200 dark:border-gray-700">
          <div class="flex items-center justify-between">
            <h2 class="text-lg font-semibold text-gray-900 dark:text-white">Lịch sử thời gian</h2>
            <div class="flex gap-2">
              <select
                v-model="filterProject"
                class="px-3 py-2 text-sm border border-gray-300 rounded-lg dark:bg-gray-700 dark:border-gray-600 dark:text-white"
              >
                <option value="">Tất cả dự án</option>
                <option v-for="project in projects" :key="project.projectId" :value="project.projectId">
                  {{ project.projectName }}
                </option>
              </select>
              <input
                v-model="filterDate"
                type="date"
                class="px-3 py-2 text-sm border border-gray-300 rounded-lg dark:bg-gray-700 dark:border-gray-600 dark:text-white"
              />
            </div>
          </div>
        </div>
        <div class="overflow-x-auto">
          <table class="w-full text-sm text-left text-gray-500 dark:text-gray-400">
            <thead class="text-xs text-gray-700 uppercase bg-gray-50 dark:bg-gray-700 dark:text-gray-400">
              <tr>
                <th class="px-6 py-3">Công việc</th>
                <th class="px-6 py-3">Dự án</th>
                <th class="px-6 py-3">Người dùng</th>
                <th class="px-6 py-3">Ngày</th>
                <th class="px-6 py-3">Thời gian bắt đầu</th>
                <th class="px-6 py-3">Thời gian kết thúc</th>
                <th class="px-6 py-3">Tổng thời gian</th>
                <th class="px-6 py-3">Ghi chú</th>
                <th class="px-6 py-3">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              <tr
                v-for="entry in filteredTimeEntries"
                :key="entry.timeTrackingId"
                class="bg-white border-b dark:bg-gray-800 dark:border-gray-700 hover:bg-gray-50 dark:hover:bg-gray-700"
              >
                <td class="px-6 py-4 font-medium text-gray-900 dark:text-white">
                  {{ entry.taskTitle || 'N/A' }}
                </td>
                <td class="px-6 py-4">{{ entry.projectName || '-' }}</td>
                <td class="px-6 py-4">{{ entry.userName || `User #${entry.userId}` }}</td>
                <td class="px-6 py-4">{{ formatDate(entry.startTime) }}</td>
                <td class="px-6 py-4">{{ formatDateTime(entry.startTime) }}</td>
                <td class="px-6 py-4">{{ entry.endTime ? formatDateTime(entry.endTime) : '-' }}</td>
                <td class="px-6 py-4 font-semibold">{{ formatDuration(entry.duration) }}</td>
                <td class="px-6 py-4">{{ entry.description || '-' }}</td>
                <td class="px-6 py-4">
                  <button
                    @click="editEntry(entry)"
                    class="text-blue-600 hover:text-blue-800 dark:text-blue-400"
                  >
                    Sửa
                  </button>
                </td>
              </tr>
              <tr v-if="filteredTimeEntries.length === 0">
                <td colspan="9" class="px-6 py-4 text-center text-gray-500 dark:text-gray-400">
                  Không có dữ liệu
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Summary Stats -->
      <div class="grid grid-cols-1 gap-4 mt-6 md:grid-cols-4">
        <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
          <div class="text-sm font-medium text-gray-500 dark:text-gray-400">Tổng thời gian hôm nay</div>
          <div class="mt-2 text-2xl font-bold text-gray-900 dark:text-white">{{ formatDuration(todayTotal) }}</div>
        </div>
        <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
          <div class="text-sm font-medium text-gray-500 dark:text-gray-400">Tổng thời gian tuần này</div>
          <div class="mt-2 text-2xl font-bold text-gray-900 dark:text-white">{{ formatDuration(weekTotal) }}</div>
        </div>
        <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
          <div class="text-sm font-medium text-gray-500 dark:text-gray-400">Tổng thời gian tháng này</div>
          <div class="mt-2 text-2xl font-bold text-gray-900 dark:text-white">{{ formatDuration(monthTotal) }}</div>
        </div>
        <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
          <div class="text-sm font-medium text-gray-500 dark:text-gray-400">Số công việc đã theo dõi</div>
          <div class="mt-2 text-2xl font-bold text-gray-900 dark:text-white">{{ timeEntries.length }}</div>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { timeTrackingService, type TimeEntry } from '@/services/timeTrackingService'
import { projectService } from '@/services/projectService'
import { getCurrentUserId, isAdmin } from '@/utils/auth'

const timeEntries = ref<TimeEntry[]>([])
const projects = ref<any[]>([])
const activeTimer = ref<TimeEntry | null>(null)
const showAddModal = ref(false)
const filterProject = ref('')
const filterDate = ref('')
const timerInterval = ref<number | null>(null)

const filteredTimeEntries = computed(() => {
  let filtered = timeEntries.value
  if (filterProject.value) {
    filtered = filtered.filter((e) => e.projectId.toString() === filterProject.value)
  }
  if (filterDate.value) {
    filtered = filtered.filter((e) => e.startTime.startsWith(filterDate.value))
  }
  return filtered.sort((a, b) => new Date(b.startTime).getTime() - new Date(a.startTime).getTime())
})

const todayTotal = computed(() => {
  const today = new Date().toISOString().split('T')[0]
  return timeEntries.value
    .filter((e) => e.startTime.startsWith(today))
    .reduce((sum, e) => sum + e.duration, 0)
})

const weekTotal = computed(() => {
  const weekAgo = new Date()
  weekAgo.setDate(weekAgo.getDate() - 7)
  return timeEntries.value
    .filter((e) => new Date(e.startTime) >= weekAgo)
    .reduce((sum, e) => sum + e.duration, 0)
})

const monthTotal = computed(() => {
  const monthAgo = new Date()
  monthAgo.setMonth(monthAgo.getMonth() - 1)
  return timeEntries.value
    .filter((e) => new Date(e.startTime) >= monthAgo)
    .reduce((sum, e) => sum + e.duration, 0)
})

const formatTime = (seconds: number) => {
  const hours = Math.floor(seconds / 3600)
  const minutes = Math.floor((seconds % 3600) / 60)
  const secs = seconds % 60
  return `${hours.toString().padStart(2, '0')}:${minutes.toString().padStart(2, '0')}:${secs.toString().padStart(2, '0')}`
}

const formatDuration = (seconds: number) => {
  const hours = Math.floor(seconds / 3600)
  const minutes = Math.floor((seconds % 3600) / 60)
  return `${hours}h ${minutes}m`
}

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('vi-VN')
}

const formatDateTime = (dateString: string) => {
  return new Date(dateString).toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' })
}

const loadTimeEntries = async () => {
  try {
    const userId = getCurrentUserId()
    if (!userId) return

    // Kiểm tra xem user có phải admin không
    const userIsAdmin = await isAdmin()
    
    // Nếu là admin, lấy tất cả time entries của tất cả users
    // Nếu không phải admin, chỉ lấy time entries của user hiện tại
    const response = userIsAdmin 
      ? await timeTrackingService.getAllTimeEntries()
      : await timeTrackingService.getTimeEntriesByUserId(userId)
    
    timeEntries.value = response.data || []

    // Load active timer nếu có
    if (!userIsAdmin) {
      const activeTimerResponse = await timeTrackingService.getActiveTimer(userId)
      if (activeTimerResponse.data) {
        activeTimer.value = activeTimerResponse.data
      }
    }
  } catch (error) {
    console.error('Error loading time entries:', error)
  }
}

const loadProjects = async () => {
  try {
    const response = await projectService.getAllProjects()
    projects.value = response.data || []
  } catch (error) {
    console.error('Error loading projects:', error)
  }
}

const startTimer = () => {
  showAddModal.value = true
}

const stopTimer = async () => {
  try {
    const userId = getCurrentUserId()
    if (!userId || !activeTimer.value) return

    await timeTrackingService.stopTimer(activeTimer.value.timeTrackingId, userId)
    activeTimer.value = null
    if (timerInterval.value) {
      clearInterval(timerInterval.value)
      timerInterval.value = null
    }
    await loadTimeEntries()
  } catch (error) {
    console.error('Error stopping timer:', error)
    alert('Có lỗi xảy ra khi dừng timer')
  }
}

const editEntry = (entry: TimeEntry) => {
  // TODO: Implement edit modal
}

onMounted(async () => {
  await loadProjects()
  await loadTimeEntries()
  
  // Update active timer every second
  if (activeTimer.value) {
    timerInterval.value = setInterval(() => {
      if (activeTimer.value) {
        const now = Math.floor(Date.now() / 1000)
        const start = Math.floor(new Date(activeTimer.value.startTime).getTime() / 1000)
        activeTimer.value.duration = now - start
      }
    }, 1000) as unknown as number
  }
})

onUnmounted(() => {
  if (timerInterval.value) {
    clearInterval(timerInterval.value)
  }
})
</script>

