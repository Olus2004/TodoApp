<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Thống kê hoạt động</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Theo dõi và phân tích hoạt động hàng ngày của bạn</p>
        </div>
        <div class="flex items-center space-x-3">
          <select
            v-model="dateRange"
            @change="loadStatistics"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-800 dark:border-gray-600 dark:text-white"
          >
            <option value="today">Hôm nay</option>
            <option value="week">Tuần này</option>
            <option value="month">Tháng này</option>
            <option value="year">Năm nay</option>
            <option value="all">Tất cả</option>
          </select>
          <button
            @click="loadStatistics"
            class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700 transition-colors"
          >
            <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
            </svg>
            Làm mới
          </button>
        </div>
      </div>

      <!-- Statistics Cards -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
        <div class="relative overflow-hidden bg-gradient-to-br from-blue-500 to-blue-600 rounded-xl shadow-lg p-6 text-white transform transition-all duration-300 hover:scale-105">
          <div class="absolute top-0 right-0 -mt-4 -mr-4 w-24 h-24 bg-white opacity-10 rounded-full"></div>
          <div class="relative">
            <div class="flex items-center justify-between mb-4">
              <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2" />
                </svg>
              </div>
            </div>
            <p class="text-4xl font-bold mb-1">{{ statistics.tasksCreated }}</p>
            <p class="text-sm opacity-75">Công việc đã tạo</p>
          </div>
        </div>

        <div class="relative overflow-hidden bg-gradient-to-br from-green-500 to-green-600 rounded-xl shadow-lg p-6 text-white transform transition-all duration-300 hover:scale-105">
          <div class="absolute top-0 right-0 -mt-4 -mr-4 w-24 h-24 bg-white opacity-10 rounded-full"></div>
          <div class="relative">
            <div class="flex items-center justify-between mb-4">
              <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
              </div>
            </div>
            <p class="text-4xl font-bold mb-1">{{ statistics.tasksCompleted }}</p>
            <p class="text-sm opacity-75">Công việc đã hoàn thành</p>
          </div>
        </div>

        <div class="relative overflow-hidden bg-gradient-to-br from-purple-500 to-purple-600 rounded-xl shadow-lg p-6 text-white transform transition-all duration-300 hover:scale-105">
          <div class="absolute top-0 right-0 -mt-4 -mr-4 w-24 h-24 bg-white opacity-10 rounded-full"></div>
          <div class="relative">
            <div class="flex items-center justify-between mb-4">
              <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
              </div>
            </div>
            <p class="text-4xl font-bold mb-1">{{ formatTime(statistics.workTimeMinutes) }}</p>
            <p class="text-sm opacity-75">Thời gian làm việc</p>
          </div>
        </div>

        <div class="relative overflow-hidden bg-gradient-to-br from-orange-500 to-orange-600 rounded-xl shadow-lg p-6 text-white transform transition-all duration-300 hover:scale-105">
          <div class="absolute top-0 right-0 -mt-4 -mr-4 w-24 h-24 bg-white opacity-10 rounded-full"></div>
          <div class="relative">
            <div class="flex items-center justify-between mb-4">
              <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z" />
                </svg>
              </div>
            </div>
            <p class="text-4xl font-bold mb-1">{{ statistics.commentsPosted }}</p>
            <p class="text-sm opacity-75">Bình luận đã đăng</p>
          </div>
        </div>
      </div>

      <!-- Additional Statistics -->
      <div class="grid grid-cols-1 gap-6 lg:grid-cols-2">
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <h2 class="text-lg font-semibold text-gray-900 dark:text-white mb-4">Hoạt động theo ngày</h2>
          <div class="space-y-4">
            <div v-for="day in dailyActivity" :key="day.date" class="flex items-center justify-between">
              <div class="flex-1">
                <div class="flex items-center justify-between mb-1">
                  <span class="text-sm font-medium text-gray-700 dark:text-gray-300">{{ formatDate(day.date) }}</span>
                  <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ day.tasksCompleted }} công việc</span>
                </div>
                <div class="w-full bg-gray-200 rounded-full h-2 dark:bg-gray-700">
                  <div
                    class="bg-gradient-to-r from-blue-500 to-blue-600 h-2 rounded-full transition-all duration-500"
                    :style="{ width: (day.tasksCompleted / maxDailyTasks) * 100 + '%' }"
                  ></div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <h2 class="text-lg font-semibold text-gray-900 dark:text-white mb-4">Tổng quan</h2>
          <div class="space-y-4">
            <div class="flex items-center justify-between p-4 bg-gray-50 dark:bg-gray-700 rounded-lg">
              <div class="flex items-center">
                <svg class="w-5 h-5 mr-3 text-blue-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M7 16a4 4 0 01-.88-7.903A5 5 0 1115.9 6L16 6a5 5 0 011 9.9M15 13l-3-3m0 0l-3 3m3-3v12" />
                </svg>
                <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Tệp đã tải lên</span>
              </div>
              <span class="text-lg font-bold text-gray-900 dark:text-white">{{ statistics.filesUploaded }}</span>
            </div>
            <div class="flex items-center justify-between p-4 bg-gray-50 dark:bg-gray-700 rounded-lg">
              <div class="flex items-center">
                <svg class="w-5 h-5 mr-3 text-green-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" />
                </svg>
                <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Tỷ lệ hoàn thành</span>
              </div>
              <span class="text-lg font-bold text-gray-900 dark:text-white">{{ completionRate }}%</span>
            </div>
            <div class="flex items-center justify-between p-4 bg-gray-50 dark:bg-gray-700 rounded-lg">
              <div class="flex items-center">
                <svg class="w-5 h-5 mr-3 text-purple-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 7h8m0 0v8m0-8l-8 8-4-4-6 6" />
                </svg>
                <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Năng suất trung bình</span>
              </div>
              <span class="text-lg font-bold text-gray-900 dark:text-white">{{ averageProductivity }}%</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { apiService } from '@/services/api'
import { getCurrentUserId } from '@/utils/auth'

interface ActivityStatistics {
  tasksCreated: number
  tasksCompleted: number
  workTimeMinutes: number
  commentsPosted: number
  filesUploaded: number
}

interface DailyActivity {
  date: string
  tasksCompleted: number
}

const loading = ref(false)
const dateRange = ref('month')
const statistics = ref<ActivityStatistics>({
  tasksCreated: 0,
  tasksCompleted: 0,
  workTimeMinutes: 0,
  commentsPosted: 0,
  filesUploaded: 0,
})

const dailyActivity = ref<DailyActivity[]>([])

const maxDailyTasks = computed(() => {
  return Math.max(...dailyActivity.value.map((d) => d.tasksCompleted), 1)
})

const completionRate = computed(() => {
  if (statistics.value.tasksCreated === 0) return 0
  return Math.round((statistics.value.tasksCompleted / statistics.value.tasksCreated) * 100)
})

const averageProductivity = computed(() => {
  if (dailyActivity.value.length === 0) return 0
  const avg = dailyActivity.value.reduce((sum, day) => sum + day.tasksCompleted, 0) / dailyActivity.value.length
  return Math.round(avg * 10)
})

const formatTime = (minutes: number) => {
  const hours = Math.floor(minutes / 60)
  const mins = minutes % 60
  if (hours > 0) {
    return `${hours}h ${mins}m`
  }
  return `${mins}m`
}

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit' })
}

const loadStatistics = async () => {
  loading.value = true
  try {
    const userId = getCurrentUserId()
    if (userId) {
      const response = await apiService.get<ActivityStatistics>(`/users/${userId}/activity-statistics?range=${dateRange.value}`)
      if (response.data) {
        statistics.value = response.data
      }

      const dailyResponse = await apiService.get<DailyActivity[]>(`/users/${userId}/daily-activity?range=${dateRange.value}`)
      if (dailyResponse.data) {
        dailyActivity.value = dailyResponse.data
      }
    }
  } catch (error) {
    console.error('Error loading statistics:', error)
    // Mock data for development
    statistics.value = {
      tasksCreated: 45,
      tasksCompleted: 32,
      workTimeMinutes: 1240,
      commentsPosted: 18,
      filesUploaded: 12,
    }
    dailyActivity.value = [
      { date: new Date(Date.now() - 6 * 86400000).toISOString(), tasksCompleted: 5 },
      { date: new Date(Date.now() - 5 * 86400000).toISOString(), tasksCompleted: 7 },
      { date: new Date(Date.now() - 4 * 86400000).toISOString(), tasksCompleted: 4 },
      { date: new Date(Date.now() - 3 * 86400000).toISOString(), tasksCompleted: 6 },
      { date: new Date(Date.now() - 2 * 86400000).toISOString(), tasksCompleted: 3 },
      { date: new Date(Date.now() - 1 * 86400000).toISOString(), tasksCompleted: 5 },
      { date: new Date().toISOString(), tasksCompleted: 2 },
    ]
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  loadStatistics()
})
</script>


