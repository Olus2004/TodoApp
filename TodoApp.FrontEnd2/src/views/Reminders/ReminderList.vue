<template>
  <DashboardLayout>
    <div class="p-4">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-900 dark:text-white">Nhắc nhở</h1>
        <button
          @click="showCreateModal = true"
          class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 dark:bg-blue-500 dark:hover:bg-blue-600"
        >
          <svg class="w-5 h-5 inline mr-2" fill="currentColor" viewBox="0 0 20 20">
            <path fill-rule="evenodd" d="M10 5a1 1 0 011 1v3h3a1 1 0 110 2h-3v3a1 1 0 11-2 0v-3H6a1 1 0 110-2h3V6a1 1 0 011-1z" clip-rule="evenodd"></path>
          </svg>
          Tạo nhắc nhở mới
        </button>
      </div>

      <div class="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <!-- Upcoming Reminders -->
        <div class="lg:col-span-2">
          <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
            <h2 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Nhắc nhở sắp tới</h2>
            <div class="space-y-3">
              <div
                v-for="reminder in upcomingReminders"
                :key="reminder.reminderId"
                class="flex items-center justify-between p-4 border border-gray-200 rounded-lg dark:border-gray-700"
              >
                <div class="flex items-start">
                  <div
                    class="flex items-center justify-center w-10 h-10 rounded-full"
                    :class="{
                      'bg-red-100 dark:bg-red-900': reminder.priority === 'high',
                      'bg-yellow-100 dark:bg-yellow-900': reminder.priority === 'medium',
                      'bg-blue-100 dark:bg-blue-900': reminder.priority === 'low',
                    }"
                  >
                    <svg class="w-5 h-5" :class="{
                      'text-red-600 dark:text-red-300': reminder.priority === 'high',
                      'text-yellow-600 dark:text-yellow-300': reminder.priority === 'medium',
                      'text-blue-600 dark:text-blue-300': reminder.priority === 'low',
                    }" fill="currentColor" viewBox="0 0 20 20">
                      <path fill-rule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm1-12a1 1 0 10-2 0v4a1 1 0 00.293.707l2.828 2.829a1 1 0 101.415-1.415L11 9.586V6z" clip-rule="evenodd"></path>
                    </svg>
                  </div>
                  <div class="ml-4">
                    <h3 class="font-medium text-gray-900 dark:text-white">{{ reminder.title }}</h3>
                    <p class="text-sm text-gray-500 dark:text-gray-400">{{ reminder.description }}</p>
                    <p class="mt-1 text-xs text-gray-500 dark:text-gray-400">
                      {{ formatDateTime(reminder.reminderTime) }}
                    </p>
                  </div>
                </div>
                <div class="flex items-center gap-2">
                  <button
                    @click="markAsCompleted(reminder.reminderId)"
                    class="p-2 text-green-600 hover:text-green-800"
                  >
                    <svg class="w-5 h-5" fill="currentColor" viewBox="0 0 20 20">
                      <path fill-rule="evenodd" d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z" clip-rule="evenodd"></path>
                    </svg>
                  </button>
                  <button
                    @click="editReminder(reminder)"
                    class="p-2 text-gray-500 hover:text-gray-700 dark:text-gray-400 dark:hover:text-gray-200"
                  >
                    <svg class="w-5 h-5" fill="currentColor" viewBox="0 0 20 20">
                      <path d="M13.586 3.586a2 2 0 112.828 2.828l-.793.793-2.828-2.828.793-.793zM11.379 5.793L3 14.172V17h2.828l8.38-8.379-2.83-2.828z"></path>
                    </svg>
                  </button>
                </div>
              </div>
            </div>
          </div>

          <!-- Completed Reminders -->
          <div class="p-6 mt-6 bg-white rounded-lg shadow dark:bg-gray-800">
            <h2 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Đã hoàn thành</h2>
            <div class="space-y-3">
              <div
                v-for="reminder in completedReminders"
                :key="reminder.reminderId"
                class="flex items-center justify-between p-4 bg-gray-50 border border-gray-200 rounded-lg dark:bg-gray-700 dark:border-gray-600"
              >
                <div class="flex items-center">
                  <svg class="w-5 h-5 text-green-600 dark:text-green-400" fill="currentColor" viewBox="0 0 20 20">
                    <path fill-rule="evenodd" d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z" clip-rule="evenodd"></path>
                  </svg>
                  <div class="ml-4">
                    <h3 class="font-medium text-gray-500 line-through dark:text-gray-400">{{ reminder.title }}</h3>
                    <p class="text-xs text-gray-400 dark:text-gray-500">
                      {{ formatDateTime(reminder.reminderTime) }}
                    </p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Reminder Settings -->
        <div class="space-y-6">
          <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
            <h3 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Cài đặt</h3>
            <div class="space-y-4">
              <label class="flex items-center">
                <input type="checkbox" v-model="settings.emailReminders" class="rounded" />
                <span class="ml-2 text-sm text-gray-700 dark:text-gray-300">Nhắc nhở qua email</span>
              </label>
              <label class="flex items-center">
                <input type="checkbox" v-model="settings.pushReminders" class="rounded" />
                <span class="ml-2 text-sm text-gray-700 dark:text-gray-300">Thông báo đẩy</span>
              </label>
              <label class="flex items-center">
                <input type="checkbox" v-model="settings.dailyDigest" class="rounded" />
                <span class="ml-2 text-sm text-gray-700 dark:text-gray-300">Tóm tắt hàng ngày</span>
              </label>
            </div>
          </div>

          <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
            <h3 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Thống kê</h3>
            <div class="space-y-3">
              <div>
                <p class="text-sm text-gray-500 dark:text-gray-400">Tổng nhắc nhở</p>
                <p class="text-2xl font-bold text-gray-900 dark:text-white">{{ reminders.length }}</p>
              </div>
              <div>
                <p class="text-sm text-gray-500 dark:text-gray-400">Sắp tới</p>
                <p class="text-2xl font-bold text-gray-900 dark:text-white">{{ upcomingReminders.length }}</p>
              </div>
              <div>
                <p class="text-sm text-gray-500 dark:text-gray-400">Đã hoàn thành</p>
                <p class="text-2xl font-bold text-gray-900 dark:text-white">{{ completedReminders.length }}</p>
              </div>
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

interface Reminder {
  reminderId: number
  title: string
  description?: string
  reminderTime: string
  priority: 'high' | 'medium' | 'low'
  isCompleted: boolean
  taskId?: number
  projectId?: number
}

const reminders = ref<Reminder[]>([])
const showCreateModal = ref(false)
const settings = ref({
  emailReminders: true,
  pushReminders: true,
  dailyDigest: false,
})

const upcomingReminders = computed(() => {
  return reminders.value
    .filter((r) => !r.isCompleted && new Date(r.reminderTime) >= new Date())
    .sort((a, b) => new Date(a.reminderTime).getTime() - new Date(b.reminderTime).getTime())
})

const completedReminders = computed(() => {
  return reminders.value
    .filter((r) => r.isCompleted)
    .sort((a, b) => new Date(b.reminderTime).getTime() - new Date(a.reminderTime).getTime())
    .slice(0, 10)
})

const formatDateTime = (dateString: string) => {
  return new Date(dateString).toLocaleString('vi-VN')
}

const loadReminders = async () => {
  // TODO: Implement API call
}

const markAsCompleted = async (reminderId: number) => {
  // TODO: Implement API call
  await loadReminders()
}

const editReminder = (reminder: Reminder) => {
  // TODO: Implement edit modal
}

onMounted(() => {
  loadReminders()
})
</script>


