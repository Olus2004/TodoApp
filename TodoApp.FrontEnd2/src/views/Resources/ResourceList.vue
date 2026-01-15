<template>
  <DashboardLayout>
    <div class="p-4">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-900 dark:text-white">Tài nguyên</h1>
        <div class="flex gap-2">
          <router-link
            to="/resources/bookings"
            class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-700 dark:text-gray-300"
          >
            Đặt lịch
          </router-link>
          <button
            v-if="isAdmin"
            @click="showCreateModal = true"
            class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700"
          >
            Thêm tài nguyên
          </button>
        </div>
      </div>

      <!-- Filter -->
      <div class="mb-6">
        <div class="flex gap-4">
          <select
            v-model="filterType"
            class="px-4 py-2 border border-gray-300 rounded-lg dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả loại</option>
            <option value="meeting_room">Phòng họp</option>
            <option value="equipment">Thiết bị</option>
            <option value="tool">Công cụ</option>
            <option value="vehicle">Phương tiện</option>
          </select>
          <select
            v-model="filterStatus"
            class="px-4 py-2 border border-gray-300 rounded-lg dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả trạng thái</option>
            <option value="available">Có sẵn</option>
            <option value="booked">Đã đặt</option>
            <option value="maintenance">Bảo trì</option>
          </select>
        </div>
      </div>

      <!-- Resources Grid -->
      <div class="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-3">
        <div
          v-for="resource in filteredResources"
          :key="resource.resourceId"
          class="p-6 bg-white rounded-lg shadow dark:bg-gray-800"
        >
          <div class="flex items-start justify-between mb-4">
            <div>
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">{{ resource.resourceName }}</h3>
              <p class="text-sm text-gray-500 dark:text-gray-400">{{ resource.resourceType }}</p>
            </div>
            <span
              class="px-2 py-1 text-xs font-medium rounded"
              :class="{
                'text-green-800 bg-green-100 dark:bg-green-900 dark:text-green-200': resource.status === 'available',
                'text-blue-800 bg-blue-100 dark:bg-blue-900 dark:text-blue-200': resource.status === 'booked',
                'text-red-800 bg-red-100 dark:bg-red-900 dark:text-red-200': resource.status === 'maintenance',
              }"
            >
              {{
                resource.status === 'available'
                  ? 'Có sẵn'
                  : resource.status === 'booked'
                  ? 'Đã đặt'
                  : 'Bảo trì'
              }}
            </span>
          </div>
          <p class="mb-4 text-sm text-gray-600 dark:text-gray-400">{{ resource.description }}</p>
          <div class="space-y-2 text-sm">
            <div class="flex justify-between">
              <span class="text-gray-500 dark:text-gray-400">Vị trí:</span>
              <span class="font-medium text-gray-900 dark:text-white">{{ resource.location }}</span>
            </div>
            <div class="flex justify-between">
              <span class="text-gray-500 dark:text-gray-400">Giá:</span>
              <span class="font-medium text-gray-900 dark:text-white">{{ formatPrice(resource.hourlyRate) }}/giờ</span>
            </div>
            <div v-if="resource.currentBooking" class="p-2 bg-yellow-50 rounded dark:bg-yellow-900">
              <p class="text-xs text-yellow-800 dark:text-yellow-200">
                Đã đặt: {{ formatDateTime(resource.currentBooking.startTime) }} - {{ formatDateTime(resource.currentBooking.endTime) }}
              </p>
            </div>
          </div>
          <div class="flex gap-2 mt-4">
            <button
              v-if="resource.status === 'available'"
              @click="bookResource(resource)"
              class="flex-1 px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700"
            >
              Đặt ngay
            </button>
            <button
              v-if="isAdmin"
              @click="editResource(resource)"
              class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50"
            >
              Sửa
            </button>
          </div>
        </div>
      </div>

      <div v-if="filteredResources.length === 0" class="p-12 text-center bg-white rounded-lg shadow dark:bg-gray-800">
        <svg class="w-12 h-12 mx-auto text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20 7l-8-4-8 4m16 0l-8 4m8-4v10l-8 4m0-10L4 7m8 4v10M4 7v10l8 4"></path>
        </svg>
        <h3 class="mt-4 text-lg font-medium text-gray-900 dark:text-white">Không có tài nguyên nào</h3>
        <p class="mt-2 text-sm text-gray-500 dark:text-gray-400">Chưa có tài nguyên nào được thêm vào hệ thống</p>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { isAdmin as checkAdmin } from '@/utils/auth'

interface ResourceBooking {
  startTime: string
  endTime: string
}

interface Resource {
  resourceId: number
  resourceName: string
  resourceType: string
  description?: string
  location: string
  status: 'available' | 'booked' | 'maintenance'
  hourlyRate: number
  currentBooking?: ResourceBooking
}

const resources = ref<Resource[]>([])
const filterType = ref('')
const filterStatus = ref('')
const showCreateModal = ref(false)
const isAdmin = ref(false)

const filteredResources = computed(() => {
  let filtered = resources.value
  if (filterType.value) {
    filtered = filtered.filter((r) => r.resourceType === filterType.value)
  }
  if (filterStatus.value) {
    filtered = filtered.filter((r) => r.status === filterStatus.value)
  }
  return filtered
})

const formatPrice = (amount: number) => {
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount)
}

const formatDateTime = (dateString: string) => {
  return new Date(dateString).toLocaleString('vi-VN', { hour: '2-digit', minute: '2-digit' })
}

const loadResources = async () => {
  // TODO: Implement API call
}

const bookResource = (resource: Resource) => {
  // TODO: Navigate to booking page
}

const editResource = (resource: Resource) => {
  // TODO: Implement edit modal
}

onMounted(async () => {
  isAdmin.value = await checkAdmin()
  loadResources()
})
</script>


