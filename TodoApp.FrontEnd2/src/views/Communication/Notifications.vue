<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Thông báo</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">
            {{ isAdminView ? 'Quản lý tất cả thông báo trong hệ thống' : 'Xem thông báo của bạn' }}
          </p>
        </div>
        <button
          v-if="isAdminView"
          @click="showCreateModal = true"
          class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 transition-colors"
        >
          <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
          </svg>
          Tạo thông báo
        </button>
      </div>

      <!-- Filters -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-4">
        <div class="flex flex-col lg:flex-row gap-4">
          <div class="flex-1">
            <input
              v-model="searchQuery"
              type="text"
              placeholder="Tìm kiếm theo tiêu đề, nội dung..."
              class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
            />
          </div>
          <select
            v-if="isAdminView"
            v-model="selectedUser"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả người dùng</option>
            <option v-for="user in uniqueUsers" :key="user.userId" :value="user.userId">
              {{ user.fullName || user.username }}
            </option>
          </select>
          <select
            v-model="readFilter"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả</option>
            <option value="read">Đã đọc</option>
            <option value="unread">Chưa đọc</option>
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

      <!-- Notifications List -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg overflow-hidden">
        <div v-if="loading" class="flex items-center justify-center py-12">
          <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
        </div>

        <div v-else-if="filteredNotifications.length === 0" class="text-center py-12">
          <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" />
          </svg>
          <h3 class="mt-2 text-sm font-medium text-gray-900 dark:text-white">Không có thông báo</h3>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Chưa có thông báo nào</p>
        </div>

        <div v-else class="overflow-x-auto">
          <table class="min-w-full divide-y divide-gray-200 dark:divide-gray-700">
            <thead class="bg-gray-50 dark:bg-gray-700">
              <tr>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Người dùng</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Tiêu đề</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Nội dung</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Mức độ</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Trạng thái</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Thời gian</th>
                <th class="px-6 py-3 text-right text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Thao tác</th>
              </tr>
            </thead>
            <tbody class="bg-white dark:bg-gray-800 divide-y divide-gray-200 dark:divide-gray-700">
              <tr
                v-for="notification in filteredNotifications"
                :key="notification.notificationId"
                class="hover:bg-gray-50 dark:hover:bg-gray-700 transition-colors"
                :class="{ 'bg-blue-50 dark:bg-blue-900/20': !notification.isRead }"
              >
                <td class="px-6 py-4 whitespace-nowrap">
                  <div v-if="isAdminView" class="text-sm text-gray-900 dark:text-white">
                    {{ notification.userFullName || notification.userName || `User #${notification.userId}` }}
                  </div>
                  <div v-else class="text-sm text-gray-500 dark:text-gray-400">Bạn</div>
                </td>
                <td class="px-6 py-4">
                  <div class="text-sm font-medium text-gray-900 dark:text-white">{{ notification.title }}</div>
                </td>
                <td class="px-6 py-4">
                  <div class="text-sm text-gray-500 dark:text-gray-400 max-w-md truncate">
                    {{ notification.content || '-' }}
                  </div>
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span
                    :class="{
                      'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200': notification.priority === 4,
                      'bg-orange-100 text-orange-800 dark:bg-orange-900 dark:text-orange-200': notification.priority === 3,
                      'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': notification.priority === 2,
                      'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200': notification.priority === 1,
                    }"
                    class="px-2 py-1 text-xs font-medium rounded-full"
                  >
                    {{ getPriorityLabel(notification.priority || 2) }}
                  </span>
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span
                    :class="{
                      'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200': notification.isRead,
                      'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': !notification.isRead,
                    }"
                    class="px-2 py-1 text-xs font-medium rounded-full"
                  >
                    {{ notification.isRead ? 'Đã đọc' : 'Chưa đọc' }}
                  </span>
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500 dark:text-gray-400">
                  {{ formatDateTime(notification.createdAt) }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                  <div class="flex items-center justify-end space-x-2">
                    <button
                      v-if="!notification.isRead"
                      @click="markAsRead(notification.notificationId)"
                      class="text-blue-600 hover:text-blue-900 dark:text-blue-400 dark:hover:text-blue-300"
                    >
                      Đánh dấu đọc
                    </button>
                    <button
                      v-if="isAdminView"
                      @click="editNotification(notification)"
                      class="text-green-600 hover:text-green-900 dark:text-green-400 dark:hover:text-green-300"
                    >
                      Sửa
                    </button>
                    <button
                      v-if="isAdminView"
                      @click="deleteNotification(notification.notificationId)"
                      class="text-red-600 hover:text-red-900 dark:text-red-400 dark:hover:text-red-300"
                    >
                      Xóa
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Statistics -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-4">
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Tổng thông báo</p>
              <p class="mt-2 text-3xl font-bold text-gray-900 dark:text-white">{{ notifications.length }}</p>
            </div>
            <div class="p-3 bg-blue-100 dark:bg-blue-900 rounded-lg">
              <svg class="w-6 h-6 text-blue-600 dark:text-blue-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" />
              </svg>
            </div>
          </div>
        </div>
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Đã đọc</p>
              <p class="mt-2 text-3xl font-bold text-green-600 dark:text-green-400">{{ readNotifications }}</p>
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
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Chưa đọc</p>
              <p class="mt-2 text-3xl font-bold text-yellow-600 dark:text-yellow-400">{{ unreadNotifications }}</p>
            </div>
            <div class="p-3 bg-yellow-100 dark:bg-yellow-900 rounded-lg">
              <svg class="w-6 h-6 text-yellow-600 dark:text-yellow-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
              </svg>
            </div>
          </div>
        </div>
        <div v-if="isAdminView" class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Người dùng</p>
              <p class="mt-2 text-3xl font-bold text-purple-600 dark:text-purple-400">{{ uniqueUsersCount }}</p>
            </div>
            <div class="p-3 bg-purple-100 dark:bg-purple-900 rounded-lg">
              <svg class="w-6 h-6 text-purple-600 dark:text-purple-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
              </svg>
            </div>
          </div>
        </div>
      </div>

      <!-- Create/Edit Modal -->
      <div
        v-if="showCreateModal || editingNotification"
        class="fixed inset-0 z-50 overflow-y-auto"
        @click.self="closeModal"
      >
        <div class="flex items-center justify-center min-h-screen px-4 pt-4 pb-20 text-center sm:block sm:p-0">
          <div class="fixed inset-0 transition-opacity bg-gray-500 bg-opacity-75" @click="closeModal"></div>
          <div class="inline-block align-bottom bg-white dark:bg-gray-800 rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-2xl sm:w-full">
            <div class="px-6 py-4 border-b border-gray-200 dark:border-gray-700">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">
                {{ editingNotification ? 'Chỉnh sửa thông báo' : 'Tạo thông báo mới' }}
              </h3>
            </div>
            <form @submit.prevent="handleSaveNotification" class="px-6 py-4 space-y-4">
              <div v-if="!editingNotification">
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Người nhận *</label>
                <select
                  v-model="notificationForm.userId"
                  required
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                >
                  <option value="">Chọn người dùng</option>
                  <option v-for="user in uniqueUsers" :key="user.userId" :value="user.userId">
                    {{ user.fullName || user.username }}
                  </option>
                </select>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Tiêu đề *</label>
                <input
                  v-model="notificationForm.title"
                  type="text"
                  required
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                />
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Nội dung</label>
                <textarea
                  v-model="notificationForm.content"
                  rows="4"
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                ></textarea>
              </div>
              <div class="grid grid-cols-2 gap-4">
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Mức độ ưu tiên</label>
                  <select
                    v-model="notificationForm.priority"
                    class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  >
                    <option :value="1">Thấp</option>
                    <option :value="2">Trung bình</option>
                    <option :value="3">Cao</option>
                    <option :value="4">Khẩn cấp</option>
                  </select>
                </div>
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Loại thông báo</label>
                  <input
                    v-model.number="notificationForm.notificationType"
                    type="number"
                    class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  />
                </div>
              </div>
              <div class="flex justify-end space-x-3 pt-4">
                <button
                  type="button"
                  @click="closeModal"
                  class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-700 dark:text-gray-300 dark:border-gray-600"
                >
                  Hủy
                </button>
                <button
                  type="submit"
                  :disabled="saving"
                  class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 disabled:opacity-50"
                >
                  {{ saving ? 'Đang lưu...' : 'Lưu' }}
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
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { notificationService, type Notification, type CreateNotificationRequest, type UpdateNotificationRequest } from '@/services/notificationService'
import { userService } from '@/services/userService'
import { getCurrentUserId, isAdmin } from '@/utils/auth'

const loading = ref(false)
const saving = ref(false)
const notifications = ref<Notification[]>([])
const users = ref<any[]>([])
const searchQuery = ref('')
const selectedUser = ref('')
const readFilter = ref('')
const priorityFilter = ref('')
const showCreateModal = ref(false)
const editingNotification = ref<Notification | null>(null)
const isAdminView = ref(false)

const notificationForm = ref<CreateNotificationRequest & { userId?: number }>({
  userId: undefined,
  title: '',
  content: '',
  notificationType: undefined,
  priority: 2,
})

const filteredNotifications = computed(() => {
  let result = notifications.value

  if (searchQuery.value) {
    const query = searchQuery.value.toLowerCase()
    result = result.filter(
      (notif) =>
        notif.title.toLowerCase().includes(query) ||
        (notif.content || '').toLowerCase().includes(query)
    )
  }

  if (selectedUser.value) {
    result = result.filter((notif) => notif.userId === parseInt(selectedUser.value))
  }

  if (readFilter.value === 'read') {
    result = result.filter((notif) => notif.isRead)
  } else if (readFilter.value === 'unread') {
    result = result.filter((notif) => !notif.isRead)
  }

  if (priorityFilter.value) {
    result = result.filter((notif) => (notif.priority || 2) === parseInt(priorityFilter.value))
  }

  return result.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
})

const uniqueUsers = computed(() => {
  const usersMap = new Map<number, { userId: number; username: string; fullName?: string }>()
  notifications.value.forEach((notif) => {
    if (!usersMap.has(notif.userId)) {
      usersMap.set(notif.userId, {
        userId: notif.userId,
        username: notif.userName || `User #${notif.userId}`,
        fullName: notif.userFullName,
      })
    }
  })
  return Array.from(usersMap.values())
})

const uniqueUsersCount = computed(() => {
  const usersSet = new Set<number>()
  notifications.value.forEach((notif) => {
    usersSet.add(notif.userId)
  })
  return usersSet.size
})

const readNotifications = computed(() => {
  return notifications.value.filter((notif) => notif.isRead).length
})

const unreadNotifications = computed(() => {
  return notifications.value.filter((notif) => !notif.isRead).length
})

const getPriorityLabel = (priority: number) => {
  const labels: Record<number, string> = {
    1: 'Thấp',
    2: 'Trung bình',
    3: 'Cao',
    4: 'Khẩn cấp',
  }
  return labels[priority] || 'Trung bình'
}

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

const loadNotifications = async () => {
  loading.value = true
  try {
    const userId = getCurrentUserId()
    if (!userId) return

    // Kiểm tra xem user có phải admin không
    const userIsAdmin = await isAdmin()
    isAdminView.value = userIsAdmin

    if (userIsAdmin) {
      // Nếu là admin, lấy tất cả notifications
      const response = await notificationService.getAllNotifications()
      notifications.value = response.data || []
      
      // Load users để hiển thị trong form
      const usersResponse = await userService.getAllUsers()
      users.value = usersResponse.data || []
    } else {
      // Nếu không phải admin, chỉ lấy notifications của user hiện tại
      const response = await notificationService.getNotifications(userId)
      notifications.value = response.data || []
    }
  } catch (error) {
    console.error('Error loading notifications:', error)
  } finally {
    loading.value = false
  }
}

const handleSaveNotification = async () => {
  saving.value = true
  try {
    if (editingNotification.value) {
      const updateData: UpdateNotificationRequest = {
        title: notificationForm.value.title,
        content: notificationForm.value.content,
        notificationType: notificationForm.value.notificationType,
        priority: notificationForm.value.priority,
      }
      await notificationService.updateNotification(editingNotification.value.notificationId, updateData)
    } else {
      if (!notificationForm.value.userId) {
        alert('Vui lòng chọn người nhận')
        return
      }
      const createData: CreateNotificationRequest = {
        title: notificationForm.value.title,
        content: notificationForm.value.content,
        notificationType: notificationForm.value.notificationType,
        priority: notificationForm.value.priority,
      }
      await notificationService.createNotification(notificationForm.value.userId, createData)
    }
    closeModal()
    await loadNotifications()
  } catch (error) {
    console.error('Error saving notification:', error)
    alert('Có lỗi xảy ra khi lưu thông báo')
  } finally {
    saving.value = false
  }
}

const editNotification = (notification: Notification) => {
  editingNotification.value = notification
  notificationForm.value = {
    title: notification.title,
    content: notification.content || '',
    notificationType: notification.notificationType,
    priority: notification.priority || 2,
  }
  showCreateModal.value = true
}

const deleteNotification = async (notificationId: number) => {
  if (!confirm('Bạn có chắc chắn muốn xóa thông báo này?')) return

  try {
    await notificationService.deleteNotification(notificationId)
    await loadNotifications()
  } catch (error) {
    console.error('Error deleting notification:', error)
    alert('Có lỗi xảy ra khi xóa thông báo')
  }
}

const markAsRead = async (notificationId: number) => {
  try {
    await notificationService.markAsRead(notificationId)
    await loadNotifications()
  } catch (error) {
    console.error('Error marking as read:', error)
  }
}

const closeModal = () => {
  showCreateModal.value = false
  editingNotification.value = null
  notificationForm.value = {
    userId: undefined,
    title: '',
    content: '',
    notificationType: undefined,
    priority: 2,
  }
}

onMounted(() => {
  loadNotifications()
})
</script>
