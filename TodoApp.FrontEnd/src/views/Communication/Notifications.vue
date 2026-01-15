<template>
  <AdminLayout>
    <PageBreadcrumb title="Notifications" />

    <div class="mb-4 flex items-center justify-between">
      <div>
        <h2 class="text-xl font-bold text-gray-900 dark:text-white">Trung tâm thông báo</h2>
        <p class="text-sm text-gray-500 dark:text-gray-400">
          {{ unreadCount }} thông báo chưa đọc
        </p>
      </div>
      <button
        v-if="unreadCount > 0"
        type="button"
        class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
        @click="markAllAsRead"
      >
        Đánh dấu tất cả đã đọc
      </button>
    </div>

    <ComponentCard title="Danh sách thông báo">
      <div class="space-y-2">
        <div
          v-for="notif in notifications"
          :key="notif.notificationId"
          class="flex cursor-pointer items-start gap-3 rounded-lg border p-4 transition hover:bg-gray-50 dark:border-gray-700 dark:hover:bg-gray-800"
          :class="{ 'border-brand-500 bg-brand-50 dark:bg-brand-900/20': !notif.isRead }"
          @click="handleNotificationClick(notif)"
        >
          <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full"
            :class="getNotificationIconClass(notif)">
            <span class="text-lg">{{ getNotificationIcon(notif) }}</span>
          </div>
          <div class="flex-1 min-w-0">
            <div class="mb-1 flex items-center gap-2">
              <h3 class="text-sm font-medium text-gray-900 dark:text-white">{{ notif.title }}</h3>
              <span
                v-if="!notif.isRead"
                class="h-2 w-2 rounded-full bg-brand-500"
              ></span>
            </div>
            <p class="text-sm text-gray-600 dark:text-gray-300">{{ notif.content }}</p>
            <div class="mt-2 flex items-center gap-4 text-xs text-gray-500 dark:text-gray-400">
              <span>{{ formatDate(notif.createdAt) }}</span>
              <button
                v-if="notif.relatedTaskId"
                type="button"
                class="text-brand-500 hover:text-brand-600"
                @click.stop="goToTask(notif.relatedTaskId)"
              >
                Xem task
              </button>
            </div>
          </div>
          <button
            type="button"
            class="text-gray-400 hover:text-gray-600 dark:hover:text-gray-300"
            @click.stop="markAsRead(notif.notificationId)"
          >
            <svg class="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
            </svg>
          </button>
        </div>

        <div v-if="!isLoading && notifications.length === 0" class="py-12 text-center text-sm text-gray-500 dark:text-gray-400">
          Không có thông báo nào
        </div>
        <div v-if="isLoading" class="py-12 text-center text-sm text-gray-500 dark:text-gray-400">
          <div class="flex items-center justify-center">
            <div class="h-6 w-6 animate-spin rounded-full border-4 border-brand-500 border-t-transparent"></div>
            <span class="ml-2">Đang tải thông báo...</span>
          </div>
        </div>
      </div>
    </ComponentCard>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import { getNotifications, getUnreadCount, markAsRead as markAsReadAPI, markAllAsRead as markAllAsReadAPI, type Notification } from '@/services/notificationService'
import { authService } from '@/services/authService'

const router = useRouter()
const currentUser = authService.getCurrentUser()
const notifications = ref<Notification[]>([])
const unreadCount = ref(0)
const isLoading = ref(false)

const formatDate = (dateStr: string) => {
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
  const diff = now.getTime() - date.getTime()
  const minutes = Math.floor(diff / 60000)
  
  if (minutes < 1) return 'Vừa xong'
  if (minutes < 60) return `${minutes} phút trước`
  if (minutes < 1440) return `${Math.floor(minutes / 60)} giờ trước`
  if (minutes < 10080) return `${Math.floor(minutes / 1440)} ngày trước`
  
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })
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

const getNotificationIcon = (notification: Notification) => {
  const type = notification.type || (notification.notificationType === 1 ? 'task_assigned' :
    notification.notificationType === 2 ? 'task_due' :
    notification.notificationType === 3 ? 'comment' :
    notification.notificationType === 4 ? 'mention' :
    notification.notificationType === 5 ? 'status_change' : 'other')
  
  const icons: Record<string, string> = {
    task_assigned: '📋',
    task_due: '⏰',
    comment: '💬',
    mention: '🏷️',
    status_change: '🔄',
  }
  return icons[type] || '🔔'
}

const getNotificationIconClass = (notification: Notification) => {
  const type = notification.type || (notification.notificationType === 1 ? 'task_assigned' :
    notification.notificationType === 2 ? 'task_due' :
    notification.notificationType === 3 ? 'comment' :
    notification.notificationType === 4 ? 'mention' :
    notification.notificationType === 5 ? 'status_change' : 'other')
  
  const classes: Record<string, string> = {
    task_assigned: 'bg-blue-100 text-blue-600 dark:bg-blue-900/30 dark:text-blue-300',
    task_due: 'bg-amber-100 text-amber-600 dark:bg-amber-900/30 dark:text-amber-300',
    comment: 'bg-green-100 text-green-600 dark:bg-green-900/30 dark:text-green-300',
    mention: 'bg-purple-100 text-purple-600 dark:bg-purple-900/30 dark:text-purple-300',
    status_change: 'bg-gray-100 text-gray-600 dark:bg-gray-800 dark:text-gray-300',
  }
  return classes[type] || 'bg-gray-100 text-gray-600'
}

const loadNotifications = async () => {
  console.log('[Notifications] loadNotifications called')
  console.log('[Notifications] Current user:', currentUser)
  if (!currentUser) {
    console.warn('[Notifications] No current user found')
    return
  }
  isLoading.value = true
  try {
    console.log('[Notifications] Fetching notifications for userId:', currentUser.userId)
    const loaded = await getNotifications(currentUser.userId)
    console.log('[Notifications] Loaded notifications:', loaded)
    // Process notifications to add computed fields
    notifications.value = processNotifications(loaded || [])
    console.log('[Notifications] Processed notifications:', notifications.value.length)
    const count = await getUnreadCount(currentUser.userId)
    console.log('[Notifications] Unread count:', count)
    unreadCount.value = count
  } catch (error) {
    console.error('[Notifications] Exception loading notifications:', error)
    notifications.value = []
    unreadCount.value = 0
  } finally {
    isLoading.value = false
  }
}

const markAsRead = async (notificationId: number) => {
  try {
    await markAsReadAPI(notificationId)
    await loadNotifications()
  } catch (error) {
    console.error('Error marking as read:', error)
  }
}

const markAllAsRead = async () => {
  if (!currentUser) return
  try {
    await markAllAsReadAPI(currentUser.userId)
    await loadNotifications()
  } catch (error) {
    console.error('Error marking all as read:', error)
  }
}

const handleNotificationClick = async (notif: Notification) => {
  await markAsRead(notif.notificationId)
  if (notif.relatedTaskId) {
    router.push(`/tasks/${notif.relatedTaskId}`)
  }
}

const goToTask = (taskId: number) => {
  router.push(`/tasks/${taskId}`)
}


onMounted(async () => {
  console.log('[Notifications] Component mounted')
  await loadNotifications()
  // Refresh every 30 seconds
  setInterval(loadNotifications, 30000)
})
</script>
