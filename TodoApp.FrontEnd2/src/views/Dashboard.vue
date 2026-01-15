<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Dashboard</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Tổng quan về công việc và dự án của bạn</p>
        </div>
        <div class="flex items-center space-x-3">
          <button class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700 transition-colors">
            <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 10v6m0 0l-3-3m3 3l3-3m2 8H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
            </svg>
            Xuất báo cáo
          </button>
        </div>
      </div>

      <!-- Statistics Cards -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
        <!-- Total Tasks Card -->
        <div class="relative overflow-hidden bg-gradient-to-br from-blue-500 to-blue-600 rounded-xl shadow-lg p-6 text-white transform transition-all duration-300 hover:scale-105">
          <div class="absolute top-0 right-0 -mt-4 -mr-4 w-24 h-24 bg-white opacity-10 rounded-full"></div>
          <div class="relative">
            <div class="flex items-center justify-between mb-4">
              <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2" />
                </svg>
              </div>
              <span class="text-sm font-medium opacity-90">Tổng công việc</span>
            </div>
            <p class="text-4xl font-bold mb-1">{{ stats.totalTasks }}</p>
            <p class="text-sm opacity-75">Tất cả công việc</p>
          </div>
        </div>

        <!-- Completed Tasks Card -->
        <div class="relative overflow-hidden bg-gradient-to-br from-green-500 to-green-600 rounded-xl shadow-lg p-6 text-white transform transition-all duration-300 hover:scale-105">
          <div class="absolute top-0 right-0 -mt-4 -mr-4 w-24 h-24 bg-white opacity-10 rounded-full"></div>
          <div class="relative">
            <div class="flex items-center justify-between mb-4">
              <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
              </div>
              <span class="text-sm font-medium opacity-90">Hoàn thành</span>
            </div>
            <p class="text-4xl font-bold mb-1">{{ stats.completedTasks }}</p>
            <p class="text-sm opacity-75">{{ stats.totalTasks > 0 ? Math.round((stats.completedTasks / stats.totalTasks) * 100) : 0 }}% hoàn thành</p>
          </div>
        </div>

        <!-- In Progress Tasks Card -->
        <div class="relative overflow-hidden bg-gradient-to-br from-yellow-500 to-orange-500 rounded-xl shadow-lg p-6 text-white transform transition-all duration-300 hover:scale-105">
          <div class="absolute top-0 right-0 -mt-4 -mr-4 w-24 h-24 bg-white opacity-10 rounded-full"></div>
          <div class="relative">
            <div class="flex items-center justify-between mb-4">
              <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
              </div>
              <span class="text-sm font-medium opacity-90">Đang làm</span>
            </div>
            <p class="text-4xl font-bold mb-1">{{ stats.inProgressTasks }}</p>
            <p class="text-sm opacity-75">Cần hoàn thành</p>
          </div>
        </div>

        <!-- Total Projects Card -->
        <div class="relative overflow-hidden bg-gradient-to-br from-purple-500 to-pink-500 rounded-xl shadow-lg p-6 text-white transform transition-all duration-300 hover:scale-105">
          <div class="absolute top-0 right-0 -mt-4 -mr-4 w-24 h-24 bg-white opacity-10 rounded-full"></div>
          <div class="relative">
            <div class="flex items-center justify-between mb-4">
              <div class="p-3 bg-white bg-opacity-20 rounded-lg backdrop-blur-sm">
                <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" />
                </svg>
              </div>
              <span class="text-sm font-medium opacity-90">Dự án</span>
            </div>
            <p class="text-4xl font-bold mb-1">{{ stats.totalProjects }}</p>
            <p class="text-sm opacity-75">Đang quản lý</p>
          </div>
        </div>
      </div>

      <!-- Charts and Recent Activity -->
      <div class="grid grid-cols-1 gap-6 lg:grid-cols-2">
        <!-- Task Progress Chart -->
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between mb-4">
            <h2 class="text-lg font-semibold text-gray-900 dark:text-white">Tiến độ công việc</h2>
            <button class="text-sm text-primary-600 hover:text-primary-700 dark:text-primary-400">Xem chi tiết</button>
          </div>
          <div class="space-y-4">
            <div>
              <div class="flex items-center justify-between mb-2">
                <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Hoàn thành</span>
                <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ stats.totalTasks > 0 ? Math.round((stats.completedTasks / stats.totalTasks) * 100) : 0 }}%</span>
              </div>
              <div class="w-full bg-gray-200 rounded-full h-3 dark:bg-gray-700">
                <div class="bg-gradient-to-r from-green-500 to-green-600 h-3 rounded-full transition-all duration-500" :style="{ width: stats.totalTasks > 0 ? (stats.completedTasks / stats.totalTasks) * 100 + '%' : '0%' }"></div>
              </div>
            </div>
            <div>
              <div class="flex items-center justify-between mb-2">
                <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Đang làm</span>
                <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ stats.totalTasks > 0 ? Math.round((stats.inProgressTasks / stats.totalTasks) * 100) : 0 }}%</span>
              </div>
              <div class="w-full bg-gray-200 rounded-full h-3 dark:bg-gray-700">
                <div class="bg-gradient-to-r from-yellow-500 to-orange-500 h-3 rounded-full transition-all duration-500" :style="{ width: stats.totalTasks > 0 ? (stats.inProgressTasks / stats.totalTasks) * 100 + '%' : '0%' }"></div>
              </div>
            </div>
            <div>
              <div class="flex items-center justify-between mb-2">
                <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Chưa bắt đầu</span>
                <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ stats.totalTasks > 0 ? Math.round(((stats.totalTasks - stats.completedTasks - stats.inProgressTasks) / stats.totalTasks) * 100) : 0 }}%</span>
              </div>
              <div class="w-full bg-gray-200 rounded-full h-3 dark:bg-gray-700">
                <div class="bg-gradient-to-r from-gray-400 to-gray-500 h-3 rounded-full transition-all duration-500" :style="{ width: stats.totalTasks > 0 ? ((stats.totalTasks - stats.completedTasks - stats.inProgressTasks) / stats.totalTasks) * 100 + '%' : '0%' }"></div>
              </div>
            </div>
          </div>
        </div>

        <!-- Quick Actions -->
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <h2 class="text-lg font-semibold text-gray-900 dark:text-white mb-4">Thao tác nhanh</h2>
          <div class="grid grid-cols-2 gap-4">
            <router-link to="/tasks" class="flex flex-col items-center justify-center p-4 bg-gradient-to-br from-blue-50 to-blue-100 dark:from-blue-900 dark:to-blue-800 rounded-lg hover:shadow-md transition-all duration-200 group">
              <div class="p-3 bg-blue-500 rounded-lg mb-2 group-hover:scale-110 transition-transform">
                <svg class="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
                </svg>
              </div>
              <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Tạo công việc</span>
            </router-link>
            <router-link to="/projects" class="flex flex-col items-center justify-center p-4 bg-gradient-to-br from-purple-50 to-purple-100 dark:from-purple-900 dark:to-purple-800 rounded-lg hover:shadow-md transition-all duration-200 group">
              <div class="p-3 bg-purple-500 rounded-lg mb-2 group-hover:scale-110 transition-transform">
                <svg class="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" />
                </svg>
              </div>
              <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Tạo dự án</span>
            </router-link>
            <router-link to="/calendar" class="flex flex-col items-center justify-center p-4 bg-gradient-to-br from-green-50 to-green-100 dark:from-green-900 dark:to-green-800 rounded-lg hover:shadow-md transition-all duration-200 group">
              <div class="p-3 bg-green-500 rounded-lg mb-2 group-hover:scale-110 transition-transform">
                <svg class="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                </svg>
              </div>
              <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Xem lịch</span>
            </router-link>
            <router-link to="/reports" class="flex flex-col items-center justify-center p-4 bg-gradient-to-br from-orange-50 to-orange-100 dark:from-orange-900 dark:to-orange-800 rounded-lg hover:shadow-md transition-all duration-200 group">
              <div class="p-3 bg-orange-500 rounded-lg mb-2 group-hover:scale-110 transition-transform">
                <svg class="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" />
                </svg>
              </div>
              <span class="text-sm font-medium text-gray-700 dark:text-gray-300">Báo cáo</span>
            </router-link>
          </div>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { taskService } from '@/services/taskService'
import { projectService } from '@/services/projectService'
import { getCurrentUserId, isAdmin } from '@/utils/auth'

const stats = ref({
  totalTasks: 0,
  completedTasks: 0,
  inProgressTasks: 0,
  totalProjects: 0,
})

const loadStats = async () => {
  const userId = getCurrentUserId()
  if (!userId) return

  try {
    // Kiểm tra xem user có phải admin không
    const userIsAdmin = await isAdmin()
    
    // Nếu là admin, lấy tất cả tasks của tất cả users
    // Nếu không phải admin, chỉ lấy tasks của user hiện tại
    const tasksPromise = userIsAdmin 
      ? taskService.getAllTasks()
      : taskService.getTasksByUserId(userId)
    
    const [tasksRes, projectsRes] = await Promise.all([
      tasksPromise,
      projectService.getAllProjects(),
    ])

    const tasks = tasksRes.data || []
    const projects = projectsRes.data || []

    stats.value = {
      totalTasks: tasks.length,
      completedTasks: tasks.filter((t) => t.status === 2).length,
      inProgressTasks: tasks.filter((t) => t.status === 1).length,
      totalProjects: projects.length,
    }
  } catch (error) {
    console.error('Error loading stats:', error)
  }
}

onMounted(() => {
  loadStats()
})
</script>
