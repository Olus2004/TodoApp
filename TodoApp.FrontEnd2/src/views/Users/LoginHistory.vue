<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Lịch sử đăng nhập</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Theo dõi các lần đăng nhập và hoạt động của bạn</p>
        </div>
        <button
          @click="loadLoginHistory"
          class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700 transition-colors"
        >
          <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
          </svg>
          Làm mới
        </button>
      </div>

      <!-- Filters -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-4">
        <div class="flex flex-col lg:flex-row gap-4">
          <div class="flex-1">
            <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Tìm kiếm theo địa chỉ IP</label>
            <input
              v-model="searchQuery"
              type="text"
              placeholder="Nhập địa chỉ IP..."
              class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
            />
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Thiết bị</label>
            <select
              v-model="deviceFilter"
              class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
            >
              <option value="">Tất cả thiết bị</option>
              <option value="Desktop">Desktop</option>
              <option value="Mobile">Mobile</option>
              <option value="Tablet">Tablet</option>
            </select>
          </div>
          <div>
            <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Trạng thái</label>
            <select
              v-model="statusFilter"
              class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
            >
              <option value="">Tất cả</option>
              <option value="success">Thành công</option>
              <option value="failed">Thất bại</option>
            </select>
          </div>
        </div>
      </div>

      <!-- Statistics Cards -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-4">
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Tổng số lần đăng nhập</p>
              <p class="mt-2 text-3xl font-bold text-gray-900 dark:text-white">{{ loginHistory.length }}</p>
            </div>
            <div class="p-3 bg-blue-100 dark:bg-blue-900 rounded-lg">
              <svg class="w-6 h-6 text-blue-600 dark:text-blue-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </div>
          </div>
        </div>
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Đăng nhập thành công</p>
              <p class="mt-2 text-3xl font-bold text-green-600 dark:text-green-400">{{ successfulLogins }}</p>
            </div>
            <div class="p-3 bg-green-100 dark:bg-green-900 rounded-lg">
              <svg class="w-6 h-6 text-green-600 dark:text-green-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </div>
          </div>
        </div>
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Đăng nhập thất bại</p>
              <p class="mt-2 text-3xl font-bold text-red-600 dark:text-red-400">{{ failedLogins }}</p>
            </div>
            <div class="p-3 bg-red-100 dark:bg-red-900 rounded-lg">
              <svg class="w-6 h-6 text-red-600 dark:text-red-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </div>
          </div>
        </div>
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Thiết bị khác nhau</p>
              <p class="mt-2 text-3xl font-bold text-purple-600 dark:text-purple-400">{{ uniqueDevices }}</p>
            </div>
            <div class="p-3 bg-purple-100 dark:bg-purple-900 rounded-lg">
              <svg class="w-6 h-6 text-purple-600 dark:text-purple-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 18h.01M8 21h8a2 2 0 002-2V5a2 2 0 00-2-2H8a2 2 0 00-2 2v14a2 2 0 002 2z" />
              </svg>
            </div>
          </div>
        </div>
      </div>

      <!-- Login History Table -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg overflow-hidden">
        <div v-if="loading" class="flex items-center justify-center py-12">
          <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
        </div>

        <div v-else-if="filteredHistory.length === 0" class="text-center py-12">
          <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
          </svg>
          <h3 class="mt-2 text-sm font-medium text-gray-900 dark:text-white">Không có lịch sử đăng nhập</h3>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Lịch sử đăng nhập sẽ được hiển thị ở đây</p>
        </div>

        <div v-else class="overflow-x-auto">
          <table class="min-w-full divide-y divide-gray-200 dark:divide-gray-700">
            <thead class="bg-gray-50 dark:bg-gray-700">
              <tr>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Thời gian</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Địa chỉ IP</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Thiết bị</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Trình duyệt</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Hệ điều hành</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Vị trí</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Trạng thái</th>
              </tr>
            </thead>
            <tbody class="bg-white dark:bg-gray-800 divide-y divide-gray-200 dark:divide-gray-700">
              <tr v-for="entry in filteredHistory" :key="entry.id" class="hover:bg-gray-50 dark:hover:bg-gray-700 transition-colors">
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                  {{ formatDateTime(entry.loginTime) }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white font-mono">
                  {{ entry.ipAddress }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                  <div class="flex items-center">
                    <svg class="w-5 h-5 mr-2 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 18h.01M8 21h8a2 2 0 002-2V5a2 2 0 00-2-2H8a2 2 0 00-2 2v14a2 2 0 002 2z" />
                    </svg>
                    {{ entry.deviceType }}
                  </div>
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                  {{ entry.browser }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                  {{ entry.operatingSystem }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                  {{ entry.location || 'Không xác định' }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span
                    :class="{
                      'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200': entry.status === 'success',
                      'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200': entry.status === 'failed',
                    }"
                    class="px-2 py-1 text-xs font-medium rounded-full"
                  >
                    {{ entry.status === 'success' ? 'Thành công' : 'Thất bại' }}
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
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

interface LoginHistoryEntry {
  id: number
  userId: number
  loginTime: string
  ipAddress: string
  deviceType: string
  browser: string
  operatingSystem: string
  location?: string
  status: 'success' | 'failed'
  userAgent?: string
}

const loading = ref(false)
const loginHistory = ref<LoginHistoryEntry[]>([])
const searchQuery = ref('')
const deviceFilter = ref('')
const statusFilter = ref('')

const filteredHistory = computed(() => {
  let result = loginHistory.value

  if (searchQuery.value) {
    const query = searchQuery.value.toLowerCase()
    result = result.filter((entry) => entry.ipAddress.toLowerCase().includes(query))
  }

  if (deviceFilter.value) {
    result = result.filter((entry) => entry.deviceType === deviceFilter.value)
  }

  if (statusFilter.value) {
    result = result.filter((entry) => entry.status === statusFilter.value)
  }

  return result.sort((a, b) => new Date(b.loginTime).getTime() - new Date(a.loginTime).getTime())
})

const successfulLogins = computed(() => {
  return loginHistory.value.filter((entry) => entry.status === 'success').length
})

const failedLogins = computed(() => {
  return loginHistory.value.filter((entry) => entry.status === 'failed').length
})

const uniqueDevices = computed(() => {
  const devices = new Set(loginHistory.value.map((entry) => entry.deviceType))
  return devices.size
})

const formatDateTime = (dateString: string) => {
  const date = new Date(dateString)
  return date.toLocaleString('vi-VN', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  })
}

const loadLoginHistory = async () => {
  loading.value = true
  try {
    const userId = getCurrentUserId()
    if (userId) {
      const response = await apiService.get<LoginHistoryEntry[]>(`/users/${userId}/login-history`)
      if (response.data) {
        loginHistory.value = response.data
      }
    }
  } catch (error) {
    console.error('Error loading login history:', error)
    // Mock data for development
    loginHistory.value = [
      {
        id: 1,
        userId: 1,
        loginTime: new Date().toISOString(),
        ipAddress: '192.168.1.100',
        deviceType: 'Desktop',
        browser: 'Chrome 120.0',
        operatingSystem: 'Windows 11',
        location: 'Hồ Chí Minh, Việt Nam',
        status: 'success',
      },
      {
        id: 2,
        userId: 1,
        loginTime: new Date(Date.now() - 86400000).toISOString(),
        ipAddress: '192.168.1.101',
        deviceType: 'Mobile',
        browser: 'Safari 17.0',
        operatingSystem: 'iOS 17',
        location: 'Hà Nội, Việt Nam',
        status: 'success',
      },
    ]
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  loadLoginHistory()
})
</script>


