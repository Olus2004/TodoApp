<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Lịch làm việc</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Quản lý lịch làm việc cá nhân của bạn</p>
        </div>
        <button
          @click="showScheduleModal = true"
          class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 transition-colors"
        >
          <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
          </svg>
          Thêm lịch làm việc
        </button>
      </div>

      <!-- Current Schedule -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
        <h2 class="text-lg font-semibold text-gray-900 dark:text-white mb-4">Lịch làm việc hiện tại</h2>
        <div v-if="loading" class="flex items-center justify-center py-8">
          <div class="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
        </div>
        <div v-else-if="!currentSchedule" class="text-center py-8 text-gray-500 dark:text-gray-400">
          <svg class="mx-auto h-12 w-12 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
          </svg>
          <p>Chưa có lịch làm việc. Hãy tạo lịch làm việc của bạn!</p>
        </div>
        <div v-else class="space-y-4">
          <div class="grid grid-cols-1 md:grid-cols-7 gap-4">
            <div
              v-for="day in daysOfWeek"
              :key="day.value"
              class="p-4 border border-gray-200 dark:border-gray-700 rounded-lg"
              :class="{
                'bg-blue-50 dark:bg-blue-900 border-blue-300 dark:border-blue-700': currentSchedule.workDays?.includes(day.value),
              }"
            >
              <div class="text-center">
                <p class="font-semibold text-gray-900 dark:text-white mb-2">{{ day.label }}</p>
                <div v-if="currentSchedule.workDays?.includes(day.value)" class="space-y-1">
                  <p class="text-sm text-gray-600 dark:text-gray-400">
                    {{ formatTime(currentSchedule.startTime) }}
                  </p>
                  <p class="text-sm text-gray-400 dark:text-gray-500">-</p>
                  <p class="text-sm text-gray-600 dark:text-gray-400">
                    {{ formatTime(currentSchedule.endTime) }}
                  </p>
                </div>
                <p v-else class="text-sm text-gray-400 dark:text-gray-500">Nghỉ</p>
              </div>
            </div>
          </div>
          <div class="flex items-center justify-end space-x-2 pt-4 border-t border-gray-200 dark:border-gray-700">
            <button
              @click="editSchedule(currentSchedule)"
              class="px-4 py-2 text-sm font-medium text-blue-700 bg-blue-50 rounded-lg hover:bg-blue-100 dark:bg-blue-900 dark:text-blue-200 dark:hover:bg-blue-800 transition-colors"
            >
              Chỉnh sửa
            </button>
            <button
              @click="deleteSchedule(currentSchedule.scheduleId)"
              class="px-4 py-2 text-sm font-medium text-red-700 bg-red-50 rounded-lg hover:bg-red-100 dark:bg-red-900 dark:text-red-200 dark:hover:bg-red-800 transition-colors"
            >
              Xóa
            </button>
          </div>
        </div>
      </div>

      <!-- Schedule Modal -->
      <div
        v-if="showScheduleModal"
        class="fixed inset-0 z-50 overflow-y-auto"
        @click.self="showScheduleModal = false"
      >
        <div class="flex items-center justify-center min-h-screen px-4 pt-4 pb-20 text-center sm:block sm:p-0">
          <div class="fixed inset-0 transition-opacity bg-gray-500 bg-opacity-75" @click="showScheduleModal = false"></div>
          <div class="inline-block align-bottom bg-white dark:bg-gray-800 rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-2xl sm:w-full">
            <div class="px-6 py-4 border-b border-gray-200 dark:border-gray-700">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">
                {{ editingSchedule ? 'Chỉnh sửa lịch làm việc' : 'Tạo lịch làm việc mới' }}
              </h3>
            </div>
            <form @submit.prevent="handleSaveSchedule" class="px-6 py-4 space-y-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Ngày làm việc</label>
                <div class="grid grid-cols-7 gap-2">
                  <label
                    v-for="day in daysOfWeek"
                    :key="day.value"
                    class="flex items-center justify-center p-3 border border-gray-300 rounded-lg cursor-pointer hover:bg-gray-50 dark:border-gray-600 dark:hover:bg-gray-700"
                    :class="{
                      'bg-blue-100 border-blue-500 dark:bg-blue-900 dark:border-blue-700': scheduleForm.workDays?.includes(day.value),
                    }"
                  >
                    <input
                      type="checkbox"
                      :value="day.value"
                      v-model="scheduleForm.workDays"
                      class="sr-only"
                    />
                    <span class="text-sm font-medium text-gray-700 dark:text-gray-300">{{ day.label }}</span>
                  </label>
                </div>
              </div>
              <div class="grid grid-cols-2 gap-4">
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Giờ bắt đầu</label>
                  <input
                    v-model="scheduleForm.startTime"
                    type="time"
                    required
                    class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  />
                </div>
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Giờ kết thúc</label>
                  <input
                    v-model="scheduleForm.endTime"
                    type="time"
                    required
                    class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  />
                </div>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Ghi chú</label>
                <textarea
                  v-model="scheduleForm.notes"
                  rows="3"
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  placeholder="Ghi chú về lịch làm việc..."
                ></textarea>
              </div>
              <div class="flex justify-end space-x-3 pt-4">
                <button
                  type="button"
                  @click="showScheduleModal = false"
                  class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-700 dark:text-gray-300 dark:border-gray-600"
                >
                  Hủy
                </button>
                <button
                  type="submit"
                  :disabled="saving"
                  class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 disabled:opacity-50"
                >
                  {{ saving ? 'Đang lưu...' : 'Lưu lịch' }}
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
import { ref, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { apiService } from '@/services/api'
import { getCurrentUserId } from '@/utils/auth'

interface WorkSchedule {
  scheduleId: number
  userId: number
  workDays: number[]
  startTime: string
  endTime: string
  notes?: string
  createdAt: string
}

const loading = ref(false)
const saving = ref(false)
const showScheduleModal = ref(false)
const editingSchedule = ref(false)
const currentSchedule = ref<WorkSchedule | null>(null)

const daysOfWeek = [
  { value: 0, label: 'CN' },
  { value: 1, label: 'T2' },
  { value: 2, label: 'T3' },
  { value: 3, label: 'T4' },
  { value: 4, label: 'T5' },
  { value: 5, label: 'T6' },
  { value: 6, label: 'T7' },
]

const scheduleForm = ref<Partial<WorkSchedule>>({
  workDays: [1, 2, 3, 4, 5],
  startTime: '09:00',
  endTime: '18:00',
  notes: '',
})

const formatTime = (timeString: string) => {
  if (!timeString) return ''
  const [hours, minutes] = timeString.split(':')
  return `${hours}:${minutes}`
}

const loadSchedule = async () => {
  loading.value = true
  try {
    const userId = getCurrentUserId()
    if (userId) {
      const response = await apiService.get<WorkSchedule>(`/users/${userId}/work-schedule`)
      if (response.data) {
        currentSchedule.value = response.data
      }
    }
  } catch (error) {
    console.error('Error loading schedule:', error)
    // Mock data for development
    currentSchedule.value = {
      scheduleId: 1,
      userId: getCurrentUserId() || 1,
      workDays: [1, 2, 3, 4, 5],
      startTime: '09:00:00',
      endTime: '18:00:00',
      notes: 'Lịch làm việc tiêu chuẩn',
      createdAt: new Date().toISOString(),
    }
  } finally {
    loading.value = false
  }
}

const handleSaveSchedule = async () => {
  saving.value = true
  try {
    const userId = getCurrentUserId()
    if (userId) {
      if (editingSchedule.value && currentSchedule.value) {
        await apiService.put(`/work-schedules/${currentSchedule.value.scheduleId}`, scheduleForm.value)
      } else {
        await apiService.post('/work-schedules', { ...scheduleForm.value, userId })
      }
      showScheduleModal.value = false
      editingSchedule.value = false
      scheduleForm.value = {
        workDays: [1, 2, 3, 4, 5],
        startTime: '09:00',
        endTime: '18:00',
        notes: '',
      }
      await loadSchedule()
    }
  } catch (error) {
    console.error('Error saving schedule:', error)
    alert('Có lỗi xảy ra khi lưu lịch làm việc')
  } finally {
    saving.value = false
  }
}

const editSchedule = (schedule: WorkSchedule) => {
  editingSchedule.value = true
  scheduleForm.value = {
    workDays: schedule.workDays,
    startTime: schedule.startTime.substring(0, 5),
    endTime: schedule.endTime.substring(0, 5),
    notes: schedule.notes,
  }
  showScheduleModal.value = true
}

const deleteSchedule = async (scheduleId: number) => {
  if (!confirm('Bạn có chắc chắn muốn xóa lịch làm việc này?')) return

  try {
    await apiService.delete(`/work-schedules/${scheduleId}`)
    currentSchedule.value = null
    await loadSchedule()
  } catch (error) {
    console.error('Error deleting schedule:', error)
    alert('Có lỗi xảy ra khi xóa lịch làm việc')
  }
}

onMounted(() => {
  loadSchedule()
})
</script>


