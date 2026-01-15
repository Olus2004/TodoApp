<template>
  <DashboardLayout>
    <div class="p-4">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-900 dark:text-white">Đặt lịch tài nguyên</h1>
        <button
          @click="showCreateModal = true"
          class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700"
        >
          Đặt lịch mới
        </button>
      </div>

      <!-- My Bookings -->
      <div class="mb-6">
        <h2 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Lịch đặt của tôi</h2>
        <div class="space-y-3">
          <div
            v-for="booking in myBookings"
            :key="booking.bookingId"
            class="p-4 bg-white border border-gray-200 rounded-lg dark:bg-gray-800 dark:border-gray-700"
          >
            <div class="flex items-center justify-between">
              <div>
                <h3 class="font-medium text-gray-900 dark:text-white">{{ booking.resourceName }}</h3>
                <p class="text-sm text-gray-500 dark:text-gray-400">
                  {{ formatDateTime(booking.startTime) }} - {{ formatDateTime(booking.endTime) }}
                </p>
                <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">{{ booking.purpose }}</p>
              </div>
              <div class="flex items-center gap-2">
                <span
                  class="px-2 py-1 text-xs font-medium rounded"
                  :class="{
                    'text-yellow-800 bg-yellow-100 dark:bg-yellow-900 dark:text-yellow-200': booking.status === 'pending',
                    'text-green-800 bg-green-100 dark:bg-green-900 dark:text-green-200': booking.status === 'approved',
                    'text-red-800 bg-red-100 dark:bg-red-900 dark:text-red-200': booking.status === 'rejected',
                  }"
                >
                  {{
                    booking.status === 'pending'
                      ? 'Chờ duyệt'
                      : booking.status === 'approved'
                      ? 'Đã duyệt'
                      : 'Từ chối'
                  }}
                </span>
                <button
                  @click="cancelBooking(booking.bookingId)"
                  class="text-red-600 hover:text-red-800"
                >
                  Hủy
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Calendar View -->
      <div class="bg-white rounded-lg shadow dark:bg-gray-800">
        <div class="p-4 border-b border-gray-200 dark:border-gray-700">
          <h2 class="text-lg font-semibold text-gray-900 dark:text-white">Lịch đặt</h2>
        </div>
        <div class="p-4">
          <!-- Calendar component would go here -->
          <p class="text-gray-500 dark:text-gray-400">Lịch đặt sẽ được hiển thị ở đây</p>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { getCurrentUserId } from '@/utils/auth'

interface Booking {
  bookingId: number
  resourceId: number
  resourceName: string
  userId: number
  startTime: string
  endTime: string
  purpose: string
  status: 'pending' | 'approved' | 'rejected'
}

const bookings = ref<Booking[]>([])
const showCreateModal = ref(false)
const currentUserId = getCurrentUserId()

const myBookings = computed(() => {
  return bookings.value
    .filter((b) => b.userId === currentUserId)
    .sort((a, b) => new Date(a.startTime).getTime() - new Date(b.startTime).getTime())
})

const formatDateTime = (dateString: string) => {
  return new Date(dateString).toLocaleString('vi-VN')
}

const loadBookings = async () => {
  // TODO: Implement API call
}

const cancelBooking = async (bookingId: number) => {
  // TODO: Implement API call
  await loadBookings()
}

onMounted(() => {
  loadBookings()
})
</script>


