<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Tin nhắn</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">
            {{ isAdminView ? 'Xem tất cả tin nhắn trong hệ thống' : 'Quản lý tin nhắn của bạn' }}
          </p>
        </div>
      </div>

      <!-- Filters -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-4">
        <div class="flex flex-col lg:flex-row gap-4">
          <div class="flex-1">
            <input
              v-model="searchQuery"
              type="text"
              placeholder="Tìm kiếm theo nội dung, người gửi, người nhận..."
              class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
            />
          </div>
          <select
            v-if="isAdminView"
            v-model="selectedSender"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả người gửi</option>
            <option v-for="user in uniqueSenders" :key="user.userId" :value="user.userId">
              {{ user.fullName || user.username }}
            </option>
          </select>
          <select
            v-if="isAdminView"
            v-model="selectedReceiver"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả người nhận</option>
            <option v-for="user in uniqueReceivers" :key="user.userId" :value="user.userId">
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
        </div>
      </div>

      <!-- Messages List -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg overflow-hidden">
        <div v-if="loading" class="flex items-center justify-center py-12">
          <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
        </div>

        <div v-else-if="filteredMessages.length === 0" class="text-center py-12">
          <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z" />
          </svg>
          <h3 class="mt-2 text-sm font-medium text-gray-900 dark:text-white">Không có tin nhắn</h3>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Chưa có tin nhắn nào</p>
        </div>

        <div v-else class="overflow-x-auto">
          <table class="min-w-full divide-y divide-gray-200 dark:divide-gray-700">
            <thead class="bg-gray-50 dark:bg-gray-700">
              <tr>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Người gửi</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Người nhận</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Nội dung</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Công việc</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Trạng thái</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Thời gian</th>
                <th v-if="isAdminView" class="px-6 py-3 text-right text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Thao tác</th>
              </tr>
            </thead>
            <tbody class="bg-white dark:bg-gray-800 divide-y divide-gray-200 dark:divide-gray-700">
              <tr
                v-for="message in filteredMessages"
                :key="message.messageId"
                class="hover:bg-gray-50 dark:hover:bg-gray-700 transition-colors"
                :class="{ 'bg-blue-50 dark:bg-blue-900/20': !message.isRead }"
              >
                <td class="px-6 py-4 whitespace-nowrap">
                  <div class="flex items-center">
                    <div class="flex-shrink-0 h-10 w-10 rounded-full bg-gradient-to-br from-blue-500 to-purple-600 flex items-center justify-center text-white font-bold">
                      {{ (message.senderFullName || message.senderName || 'U').charAt(0).toUpperCase() }}
                    </div>
                    <div class="ml-4">
                      <div class="text-sm font-medium text-gray-900 dark:text-white">
                        {{ message.senderFullName || message.senderName || `User #${message.senderId}` }}
                      </div>
                      <div class="text-sm text-gray-500 dark:text-gray-400">{{ message.senderName }}</div>
                    </div>
                  </div>
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <div class="flex items-center">
                    <div class="flex-shrink-0 h-10 w-10 rounded-full bg-gradient-to-br from-green-500 to-teal-600 flex items-center justify-center text-white font-bold">
                      {{ (message.receiverFullName || message.receiverName || 'U').charAt(0).toUpperCase() }}
                    </div>
                    <div class="ml-4">
                      <div class="text-sm font-medium text-gray-900 dark:text-white">
                        {{ message.receiverFullName || message.receiverName || `User #${message.receiverId}` }}
                      </div>
                      <div class="text-sm text-gray-500 dark:text-gray-400">{{ message.receiverName }}</div>
                    </div>
                  </div>
                </td>
                <td class="px-6 py-4">
                  <div class="text-sm text-gray-900 dark:text-white max-w-md truncate">
                    {{ message.content }}
                  </div>
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500 dark:text-gray-400">
                  {{ message.taskTitle || '-' }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span
                    :class="{
                      'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200': message.isRead,
                      'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': !message.isRead,
                    }"
                    class="px-2 py-1 text-xs font-medium rounded-full"
                  >
                    {{ message.isRead ? 'Đã đọc' : 'Chưa đọc' }}
                  </span>
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-500 dark:text-gray-400">
                  {{ formatDateTime(message.createdAt) }}
                </td>
                <td v-if="isAdminView" class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                  <button
                    @click="deleteMessage(message.messageId)"
                    class="text-red-600 hover:text-red-900 dark:text-red-400 dark:hover:text-red-300"
                  >
                    Xóa
                  </button>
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
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Tổng tin nhắn</p>
              <p class="mt-2 text-3xl font-bold text-gray-900 dark:text-white">{{ messages.length }}</p>
            </div>
            <div class="p-3 bg-blue-100 dark:bg-blue-900 rounded-lg">
              <svg class="w-6 h-6 text-blue-600 dark:text-blue-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z" />
              </svg>
            </div>
          </div>
        </div>
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Đã đọc</p>
              <p class="mt-2 text-3xl font-bold text-green-600 dark:text-green-400">{{ readMessages }}</p>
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
              <p class="mt-2 text-3xl font-bold text-yellow-600 dark:text-yellow-400">{{ unreadMessages }}</p>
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
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { messageService, type DirectMessage } from '@/services/messageService'
import { getCurrentUserId, isAdmin } from '@/utils/auth'

const loading = ref(false)
const messages = ref<DirectMessage[]>([])
const searchQuery = ref('')
const selectedSender = ref('')
const selectedReceiver = ref('')
const readFilter = ref('')
const isAdminView = ref(false)

const filteredMessages = computed(() => {
  let result = messages.value

  if (searchQuery.value) {
    const query = searchQuery.value.toLowerCase()
    result = result.filter(
      (msg) =>
        msg.content.toLowerCase().includes(query) ||
        (msg.senderFullName || msg.senderName || '').toLowerCase().includes(query) ||
        (msg.receiverFullName || msg.receiverName || '').toLowerCase().includes(query) ||
        (msg.taskTitle || '').toLowerCase().includes(query)
    )
  }

  if (selectedSender.value) {
    result = result.filter((msg) => msg.senderId === parseInt(selectedSender.value))
  }

  if (selectedReceiver.value) {
    result = result.filter((msg) => msg.receiverId === parseInt(selectedReceiver.value))
  }

  if (readFilter.value === 'read') {
    result = result.filter((msg) => msg.isRead)
  } else if (readFilter.value === 'unread') {
    result = result.filter((msg) => !msg.isRead)
  }

  return result.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
})

const uniqueSenders = computed(() => {
  const sendersMap = new Map<number, { userId: number; username: string; fullName?: string }>()
  messages.value.forEach((msg) => {
    if (!sendersMap.has(msg.senderId)) {
      sendersMap.set(msg.senderId, {
        userId: msg.senderId,
        username: msg.senderName || `User #${msg.senderId}`,
        fullName: msg.senderFullName,
      })
    }
  })
  return Array.from(sendersMap.values())
})

const uniqueReceivers = computed(() => {
  const receiversMap = new Map<number, { userId: number; username: string; fullName?: string }>()
  messages.value.forEach((msg) => {
    if (!receiversMap.has(msg.receiverId)) {
      receiversMap.set(msg.receiverId, {
        userId: msg.receiverId,
        username: msg.receiverName || `User #${msg.receiverId}`,
        fullName: msg.receiverFullName,
      })
    }
  })
  return Array.from(receiversMap.values())
})

const uniqueUsersCount = computed(() => {
  const usersSet = new Set<number>()
  messages.value.forEach((msg) => {
    usersSet.add(msg.senderId)
    usersSet.add(msg.receiverId)
  })
  return usersSet.size
})

const readMessages = computed(() => {
  return messages.value.filter((msg) => msg.isRead).length
})

const unreadMessages = computed(() => {
  return messages.value.filter((msg) => !msg.isRead).length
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

const loadMessages = async () => {
  loading.value = true
  try {
    const userId = getCurrentUserId()
    if (!userId) return

    // Kiểm tra xem user có phải admin không
    const userIsAdmin = await isAdmin()
    isAdminView.value = userIsAdmin

    if (userIsAdmin) {
      // Nếu là admin, lấy tất cả tin nhắn
      const response = await messageService.getAllMessages()
      messages.value = response.data || []
    } else {
      // Nếu không phải admin, lấy conversations của user hiện tại
      const response = await messageService.getConversations(userId)
      messages.value = response.data || []
    }
  } catch (error) {
    console.error('Error loading messages:', error)
  } finally {
    loading.value = false
  }
}

const deleteMessage = async (messageId: number) => {
  if (!confirm('Bạn có chắc chắn muốn xóa tin nhắn này?')) return

  try {
    await messageService.deleteMessage(messageId)
    await loadMessages()
  } catch (error) {
    console.error('Error deleting message:', error)
    alert('Có lỗi xảy ra khi xóa tin nhắn')
  }
}

onMounted(() => {
  loadMessages()
})
</script>

