<template>
  <AdminLayout>
    <PageBreadcrumb title="Notification Settings" />

    <ComponentCard title="Cài đặt thông báo">
      <div v-if="isLoading" class="py-12 text-center">
        <div class="h-8 w-8 animate-spin rounded-full border-4 border-brand-500 border-t-transparent mx-auto"></div>
      </div>

      <form v-else class="space-y-6" @submit.prevent="saveSettings">
        <!-- Notification Channels -->
        <div>
          <h3 class="mb-3 text-sm font-semibold text-gray-900 dark:text-white">Kênh thông báo</h3>
          <div class="space-y-3">
            <label class="flex items-center gap-3">
              <input
                v-model="settings.emailEnabled"
                type="checkbox"
                class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500"
              />
              <div>
                <div class="text-sm font-medium text-gray-900 dark:text-white">Email</div>
                <div class="text-xs text-gray-500 dark:text-gray-400">Nhận thông báo qua email</div>
              </div>
            </label>
            <label class="flex items-center gap-3">
              <input
                v-model="settings.pushEnabled"
                type="checkbox"
                class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500"
              />
              <div>
                <div class="text-sm font-medium text-gray-900 dark:text-white">Push Notification</div>
                <div class="text-xs text-gray-500 dark:text-gray-400">Thông báo đẩy trên trình duyệt</div>
              </div>
            </label>
            <label class="flex items-center gap-3">
              <input
                v-model="settings.inAppEnabled"
                type="checkbox"
                class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500"
              />
              <div>
                <div class="text-sm font-medium text-gray-900 dark:text-white">In-App</div>
                <div class="text-xs text-gray-500 dark:text-gray-400">Thông báo trong ứng dụng</div>
              </div>
            </label>
          </div>
        </div>

        <div class="border-t border-gray-200 dark:border-gray-700"></div>

        <!-- Notification Types -->
        <div>
          <h3 class="mb-3 text-sm font-semibold text-gray-900 dark:text-white">Loại thông báo</h3>
          <div class="space-y-3">
            <label class="flex items-center gap-3">
              <input
                v-model="settings.taskAssignedEnabled"
                type="checkbox"
                class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500"
              />
              <div>
                <div class="text-sm font-medium text-gray-900 dark:text-white">Công việc được giao</div>
                <div class="text-xs text-gray-500 dark:text-gray-400">Nhận thông báo khi có task mới được giao cho bạn</div>
              </div>
            </label>
            <label class="flex items-center gap-3">
              <input
                v-model="settings.taskDueEnabled"
                type="checkbox"
                class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500"
              />
              <div>
                <div class="text-sm font-medium text-gray-900 dark:text-white">Nhắc hạn hoàn thành</div>
                <div class="text-xs text-gray-500 dark:text-gray-400">Nhắc nhở khi task sắp đến hạn</div>
              </div>
            </label>
            <label class="flex items-center gap-3">
              <input
                v-model="settings.commentEnabled"
                type="checkbox"
                class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500"
              />
              <div>
                <div class="text-sm font-medium text-gray-900 dark:text-white">Bình luận mới</div>
                <div class="text-xs text-gray-500 dark:text-gray-400">Thông báo khi có bình luận mới trên task của bạn</div>
              </div>
            </label>
            <label class="flex items-center gap-3">
              <input
                v-model="settings.mentionEnabled"
                type="checkbox"
                class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500"
              />
              <div>
                <div class="text-sm font-medium text-gray-900 dark:text-white">Được gắn thẻ (@mention)</div>
                <div class="text-xs text-gray-500 dark:text-gray-400">Thông báo khi bạn được mention trong comment hoặc message</div>
              </div>
            </label>
            <label class="flex items-center gap-3">
              <input
                v-model="settings.statusChangeEnabled"
                type="checkbox"
                class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500"
              />
              <div>
                <div class="text-sm font-medium text-gray-900 dark:text-white">Thay đổi trạng thái</div>
                <div class="text-xs text-gray-500 dark:text-gray-400">Thông báo khi trạng thái task thay đổi</div>
              </div>
            </label>
          </div>
        </div>

        <div class="border-t border-gray-200 dark:border-gray-700"></div>

        <!-- Daily Reminder -->
        <div>
          <h3 class="mb-3 text-sm font-semibold text-gray-900 dark:text-white">Nhắc nhở hàng ngày</h3>
          <div class="space-y-3">
            <label class="flex items-center gap-3">
              <input
                v-model="settings.dailyReminderEnabled"
                type="checkbox"
                class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500"
              />
              <div>
                <div class="text-sm font-medium text-gray-900 dark:text-white">Bật nhắc nhở hàng ngày</div>
                <div class="text-xs text-gray-500 dark:text-gray-400">Nhận tóm tắt công việc hàng ngày</div>
              </div>
            </label>
            <div v-if="settings.dailyReminderEnabled" class="ml-7">
              <label class="block text-xs font-medium text-gray-600 dark:text-gray-300 mb-1">Thời gian nhắc nhở</label>
              <input
                v-model="settings.dailyReminderTime"
                type="time"
                class="h-9 rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              />
            </div>
          </div>
        </div>

        <div class="flex justify-end gap-2 pt-4">
          <button
            type="button"
            class="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 dark:border-gray-700 dark:text-gray-300 dark:hover:bg-gray-800"
            @click="resetSettings"
          >
            Đặt lại
          </button>
          <button
            type="submit"
            class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
            :disabled="isSaving"
          >
            {{ isSaving ? 'Đang lưu...' : 'Lưu cài đặt' }}
          </button>
        </div>
      </form>
    </ComponentCard>
  </AdminLayout>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import { getNotificationSettings, updateNotificationSettings, type NotificationSettings } from '@/services/notificationService'
import { authService } from '@/services/authService'

const currentUser = authService.getCurrentUser()
const isLoading = ref(true)
const isSaving = ref(false)

const defaultSettings: NotificationSettings = {
  userId: currentUser?.userId || 0,
  emailEnabled: true,
  pushEnabled: true,
  inAppEnabled: true,
  taskAssignedEnabled: true,
  taskDueEnabled: true,
  commentEnabled: true,
  mentionEnabled: true,
  statusChangeEnabled: true,
  dailyReminderEnabled: false,
  dailyReminderTime: '09:00',
}

const settings = reactive<NotificationSettings>({ ...defaultSettings })

const loadSettings = async () => {
  if (!currentUser) return
  isLoading.value = true
  try {
    const saved = await getNotificationSettings(currentUser.userId)
    if (saved) {
      Object.assign(settings, saved)
    } else {
      // Demo data - default settings
      Object.assign(settings, {
        userId: currentUser.userId,
        emailEnabled: true,
        pushEnabled: true,
        inAppEnabled: true,
        taskAssignedEnabled: true,
        taskDueEnabled: true,
        commentEnabled: true,
        mentionEnabled: true,
        statusChangeEnabled: true,
        dailyReminderEnabled: true,
        dailyReminderTime: '09:00',
      })
    }
  } catch (error) {
    console.error('Error loading settings:', error)
    // Demo data fallback
    Object.assign(settings, {
      userId: currentUser.userId,
      emailEnabled: true,
      pushEnabled: true,
      inAppEnabled: true,
      taskAssignedEnabled: true,
      taskDueEnabled: true,
      commentEnabled: true,
      mentionEnabled: true,
      statusChangeEnabled: true,
      dailyReminderEnabled: true,
      dailyReminderTime: '09:00',
    })
  } finally {
    isLoading.value = false
  }
}

const saveSettings = async () => {
  if (!currentUser) return
  isSaving.value = true
  try {
    const updated = await updateNotificationSettings(currentUser.userId, settings)
    if (updated) {
      alert('Cài đặt đã được lưu thành công!')
    } else {
      alert('Không thể lưu cài đặt. Vui lòng thử lại.')
    }
  } catch (error) {
    console.error('Error saving settings:', error)
    alert('Lỗi khi lưu cài đặt. Vui lòng thử lại.')
  } finally {
    isSaving.value = false
  }
}

const resetSettings = () => {
  if (window.confirm('Bạn có chắc muốn đặt lại tất cả cài đặt về mặc định?')) {
    Object.assign(settings, defaultSettings)
  }
}

onMounted(async () => {
  await loadSettings()
})
</script>
