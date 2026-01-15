<template>
  <div class="relative" ref="dropdownRef">
    <button
      class="relative flex items-center justify-center text-gray-500 transition-colors bg-white border border-gray-200 rounded-full hover:text-dark-900 h-11 w-11 hover:bg-gray-100 hover:text-gray-700 dark:border-gray-800 dark:bg-gray-900 dark:text-gray-400 dark:hover:bg-gray-800 dark:hover:text-white"
      @click="toggleDropdown"
    >
      <span
        :class="{ hidden: !notifying, flex: notifying }"
        class="absolute right-0 top-0.5 z-1 h-2 w-2 rounded-full bg-orange-400"
      >
        <span
          class="absolute inline-flex w-full h-full bg-orange-400 rounded-full opacity-75 -z-1 animate-ping"
        ></span>
      </span>
      <svg
        class="fill-current"
        width="20"
        height="20"
        viewBox="0 0 20 20"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
      >
        <path
          fill-rule="evenodd"
          clip-rule="evenodd"
          d="M10.75 2.29248C10.75 1.87827 10.4143 1.54248 10 1.54248C9.58583 1.54248 9.25004 1.87827 9.25004 2.29248V2.83613C6.08266 3.20733 3.62504 5.9004 3.62504 9.16748V14.4591H3.33337C2.91916 14.4591 2.58337 14.7949 2.58337 15.2091C2.58337 15.6234 2.91916 15.9591 3.33337 15.9591H4.37504H15.625H16.6667C17.0809 15.9591 17.4167 15.6234 17.4167 15.2091C17.4167 14.7949 17.0809 14.4591 16.6667 14.4591H16.375V9.16748C16.375 5.9004 13.9174 3.20733 10.75 2.83613V2.29248ZM14.875 14.4591V9.16748C14.875 6.47509 12.6924 4.29248 10 4.29248C7.30765 4.29248 5.12504 6.47509 5.12504 9.16748V14.4591H14.875ZM8.00004 17.7085C8.00004 18.1228 8.33583 18.4585 8.75004 18.4585H11.25C11.6643 18.4585 12 18.1228 12 17.7085C12 17.2943 11.6643 16.9585 11.25 16.9585H8.75004C8.33583 16.9585 8.00004 17.2943 8.00004 17.7085Z"
          fill=""
        />
      </svg>
    </button>

    <!-- Dropdown Start -->
    <div
      v-if="dropdownOpen"
      class="absolute -right-[240px] mt-[17px] flex h-[480px] w-[350px] flex-col rounded-2xl border border-gray-200 bg-white p-3 shadow-theme-lg dark:border-gray-800 dark:bg-gray-dark sm:w-[361px] lg:right-0"
    >
      <div
        class="flex items-center justify-between pb-3 mb-3 border-b border-gray-100 dark:border-gray-800"
      >
        <h5 class="text-lg font-semibold text-gray-800 dark:text-white/90">Notification</h5>

        <button @click="closeDropdown" class="text-gray-500 dark:text-gray-400">
          <svg
            class="fill-current"
            width="24"
            height="24"
            viewBox="0 0 24 24"
            fill="none"
            xmlns="http://www.w3.org/2000/svg"
          >
            <path
              fill-rule="evenodd"
              clip-rule="evenodd"
              d="M6.21967 7.28131C5.92678 6.98841 5.92678 6.51354 6.21967 6.22065C6.51256 5.92775 6.98744 5.92775 7.28033 6.22065L11.999 10.9393L16.7176 6.22078C17.0105 5.92789 17.4854 5.92788 17.7782 6.22078C18.0711 6.51367 18.0711 6.98855 17.7782 7.28144L13.0597 12L17.7782 16.7186C18.0711 17.0115 18.0711 17.4863 17.7782 17.7792C17.4854 18.0721 17.0105 18.0721 16.7176 17.7792L11.999 13.0607L7.28033 17.7794C6.98744 18.0722 6.51256 18.0722 6.21967 17.7794C5.92678 17.4865 5.92678 17.0116 6.21967 16.7187L10.9384 12L6.21967 7.28131Z"
              fill=""
            />
          </svg>
        </button>
      </div>

      <div v-if="isLoading" class="flex items-center justify-center py-8">
        <div class="h-8 w-8 animate-spin rounded-full border-4 border-brand-500 border-t-transparent"></div>
      </div>
      <ul v-else class="flex flex-col h-auto overflow-y-auto custom-scrollbar">
        <li v-if="!isLoading && notifications.length === 0" class="py-8 text-center text-sm text-gray-500 dark:text-gray-400">
          Không có thông báo nào
        </li>
        <li 
          v-for="notification in notifications" 
          :key="notification.notificationId" 
          @click="handleItemClick(notification)"
          :class="[
            'flex gap-3 rounded-lg border-b border-gray-100 p-3 px-4.5 py-3 cursor-pointer transition-colors',
            notification.isRead 
              ? 'hover:bg-gray-50 dark:border-gray-800 dark:hover:bg-white/5' 
              : 'bg-blue-50 hover:bg-blue-100 dark:bg-blue-900/20 dark:border-gray-800 dark:hover:bg-blue-900/30'
          ]"
        >
          <span class="relative block w-full h-10 rounded-full z-1 max-w-10 flex-shrink-0">
            <div class="h-10 w-10 rounded-full bg-brand-500 flex items-center justify-center text-white font-semibold text-sm">
              {{ (notification.type || 'N').charAt(0).toUpperCase() }}
            </div>
            <span
              v-if="!notification.isRead"
              class="absolute top-0 right-0 z-10 h-2.5 w-2.5 rounded-full bg-orange-400 border-2 border-white dark:border-gray-900"
            ></span>
          </span>

          <span class="block flex-1 min-w-0">
            <span class="mb-1.5 block text-theme-sm" :class="notification.isRead ? 'text-gray-500 dark:text-gray-400' : 'text-gray-800 dark:text-white/90 font-medium'">
              {{ notification.title }}
            </span>
            <span v-if="notification.content" class="mb-1 block text-xs text-gray-600 dark:text-gray-400 line-clamp-2">
              {{ notification.content }}
            </span>
            <span class="flex items-center gap-2 text-gray-500 text-theme-xs dark:text-gray-400">
              <span>{{ formatNotificationType(notification) }}</span>
              <span class="w-1 h-1 bg-gray-400 rounded-full"></span>
              <span>{{ formatTimeAgo(notification.createdAt) }}</span>
            </span>
          </span>
        </li>
      </ul>

      <div class="mt-3 flex gap-2">
        <router-link
          to="/notifications"
          class="flex-1 flex justify-center rounded-lg border border-gray-300 bg-white p-3 text-theme-sm font-medium text-gray-700 shadow-theme-xs hover:bg-gray-50 hover:text-gray-800 dark:border-gray-700 dark:bg-gray-800 dark:text-gray-400 dark:hover:bg-white/[0.03] dark:hover:text-gray-200"
          @click="handleViewAllClick"
        >
          Xem tất cả
        </router-link>
        <button
          v-if="notifications.some(n => !n.isRead)"
          @click="handleMarkAllRead"
          class="flex justify-center rounded-lg border border-gray-300 bg-white p-3 text-theme-sm font-medium text-gray-700 shadow-theme-xs hover:bg-gray-50 hover:text-gray-800 dark:border-gray-700 dark:bg-gray-800 dark:text-gray-400 dark:hover:bg-white/[0.03] dark:hover:text-gray-200"
        >
          Đánh dấu đã đọc
        </button>
      </div>
    </div>
    <!-- Dropdown End -->
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter, RouterLink } from 'vue-router'
import { notificationService, type Notification } from '@/services/notificationService'
import { authService } from '@/services/authService'

const router = useRouter()
const dropdownOpen = ref(false)
const notifying = ref(false)
const dropdownRef = ref<HTMLElement | null>(null)
const notifications = ref<Notification[]>([])
const isLoading = ref(false)

// Format notification type to Vietnamese
const formatNotificationType = (notification: Notification) => {
  // Map notificationType number to string type
  const type = notification.type || (notification.notificationType === 1 ? 'task_assigned' :
    notification.notificationType === 2 ? 'task_due' :
    notification.notificationType === 3 ? 'comment' :
    notification.notificationType === 4 ? 'mention' :
    notification.notificationType === 5 ? 'status_change' : 'other')
  
  const typeMap: Record<string, string> = {
    'task_assigned': 'Task',
    'task_due': 'Task',
    'comment': 'Bình luận',
    'mention': 'Nhắc đến',
    'status_change': 'Thay đổi trạng thái',
  }
  return typeMap[type] || 'Thông báo'
}

// Process notifications to add computed fields
const processNotifications = (notifications: Notification[]): Notification[] => {
  return notifications.map(n => {
    // Map notificationType to type string
    const type = n.notificationType === 1 ? 'task_assigned' :
      n.notificationType === 2 ? 'task_due' :
      n.notificationType === 3 ? 'comment' :
      n.notificationType === 4 ? 'mention' :
      n.notificationType === 5 ? 'status_change' : 'other'
    
    // Extract related IDs from referenceType/ReferenceId
    const relatedTaskId = n.referenceType === 'task' ? n.referenceId : undefined
    const relatedCommentId = n.referenceType === 'comment' ? n.referenceId : undefined
    const relatedUserId = n.referenceType === 'user' ? n.referenceId : undefined
    
    return {
      ...n,
      type,
      relatedTaskId,
      relatedCommentId,
      relatedUserId,
    }
  })
}

// Format time ago
const formatTimeAgo = (dateStr: string) => {
  if (!dateStr) return ''
  
  // Parse date string - nếu không có timezone indicator, giả định là UTC
  let date: Date
  if (dateStr.endsWith('Z') || dateStr.includes('+') || dateStr.includes('-', 10)) {
    // Có timezone indicator, parse trực tiếp
    date = new Date(dateStr)
  } else {
    // Không có timezone, giả định là UTC và thêm 'Z'
    date = new Date(dateStr.endsWith('Z') ? dateStr : dateStr + 'Z')
  }
  
  // Kiểm tra date hợp lệ
  if (isNaN(date.getTime())) {
    console.warn('Invalid date:', dateStr)
    return dateStr
  }
  
  const now = new Date()
  const diffMs = now.getTime() - date.getTime()
  const diffMins = Math.floor(diffMs / 60000)
  const diffHours = Math.floor(diffMs / 3600000)
  const diffDays = Math.floor(diffMs / 86400000)

  if (diffMins < 1) return 'Vừa xong'
  if (diffMins < 60) return `${diffMins} phút trước`
  if (diffHours < 24) return `${diffHours} giờ trước`
  if (diffDays < 7) return `${diffDays} ngày trước`
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })
}

const loadNotifications = async () => {
  console.log('[NotificationMenu] loadNotifications called')
  const current = authService.getCurrentUser()
  console.log('[NotificationMenu] Current user:', current)
  if (!current) {
    console.warn('[NotificationMenu] No current user found')
    return
  }

  isLoading.value = true
  try {
    console.log('[NotificationMenu] Fetching notifications for userId:', current.userId)
    const response = await notificationService.getNotifications(current.userId)
    console.log('[NotificationMenu] Response received:', response)
    if (response.error) {
      console.error('[NotificationMenu] Error loading notifications:', response.error)
      notifications.value = []
      notifying.value = false
      return
    }
    if (response.data) {
      console.log('[NotificationMenu] Notifications data:', response.data)
      // Process notifications to add computed fields
      notifications.value = processNotifications(response.data)
      // Check if there are unread notifications
      const unreadCount = response.data.filter(n => !n.isRead).length
      notifying.value = unreadCount > 0
      console.log('[NotificationMenu] Processed notifications:', notifications.value.length, 'Unread:', unreadCount)
    } else {
      console.warn('[NotificationMenu] No data in response')
      notifications.value = []
      notifying.value = false
    }
  } catch (error) {
    console.error('[NotificationMenu] Exception loading notifications:', error)
    notifications.value = []
    notifying.value = false
  } finally {
    isLoading.value = false
  }
}

const loadUnreadCount = async () => {
  console.log('[NotificationMenu] loadUnreadCount called')
  const current = authService.getCurrentUser()
  console.log('[NotificationMenu] Current user for unread count:', current)
  if (!current) {
    console.warn('[NotificationMenu] No current user for unread count')
    return
  }

  try {
    console.log('[NotificationMenu] Fetching unread count for userId:', current.userId)
    const response = await notificationService.getUnreadCount(current.userId)
    console.log('[NotificationMenu] Unread count response:', response)
    if (response.error) {
      console.error('[NotificationMenu] Error loading unread count:', response.error)
      notifying.value = false
      return
    }
    if (response.data !== undefined) {
      notifying.value = response.data > 0
      console.log('[NotificationMenu] Unread count:', response.data, 'Notifying:', notifying.value)
    } else {
      console.warn('[NotificationMenu] No data in unread count response')
      notifying.value = false
    }
  } catch (error) {
    console.error('[NotificationMenu] Exception loading unread count:', error)
    notifying.value = false
  }
}

const toggleDropdown = async () => {
  dropdownOpen.value = !dropdownOpen.value
  if (dropdownOpen.value) {
    await loadNotifications()
  }
}

const closeDropdown = () => {
  dropdownOpen.value = false
}

const handleClickOutside = (event: MouseEvent) => {
  if (dropdownRef.value && !dropdownRef.value.contains(event.target as Node)) {
    closeDropdown()
  }
}

const handleItemClick = async (notification: Notification) => {
  // Mark as read if not already read
  if (!notification.isRead) {
    try {
      const response = await notificationService.markAsRead(notification.notificationId)
      if (response.error) {
        console.error('Error marking notification as read:', response.error)
      } else {
        notification.isRead = true
        await loadUnreadCount()
      }
    } catch (error) {
      console.error('Error marking notification as read:', error)
    }
  }

  // Navigate to related task if available
  if (notification.relatedTaskId) {
    router.push(`/tasks/${notification.relatedTaskId}`)
  }
  
  closeDropdown()
}

const handleViewAllClick = () => {
  router.push('/notifications')
  closeDropdown()
}

const handleMarkAllRead = async () => {
  const current = authService.getCurrentUser()
  if (!current) return

  try {
    const response = await notificationService.markAllAsRead(current.userId)
    if (response.error) {
      console.error('Error marking all as read:', response.error)
    } else {
      notifications.value.forEach(n => n.isRead = true)
      notifying.value = false
    }
  } catch (error) {
    console.error('Error marking all as read:', error)
  }
}

let unreadCountInterval: number | null = null

onMounted(() => {
  console.log('[NotificationMenu] Component mounted')
  document.addEventListener('click', handleClickOutside)
  loadUnreadCount()
  // Refresh unread count every 30 seconds
  unreadCountInterval = window.setInterval(loadUnreadCount, 30000)
})

onUnmounted(() => {
  document.removeEventListener('click', handleClickOutside)
  if (unreadCountInterval) {
    clearInterval(unreadCountInterval)
  }
})
</script>
