<template>
  <nav class="fixed top-0 left-0 right-0 z-30 w-full bg-white/80 dark:bg-gray-800/80 backdrop-blur-lg border-b border-gray-200 dark:border-gray-700 shadow-sm">
    <div class="px-4 py-3 lg:px-6 lg:pl-3">
      <div class="flex items-center justify-between">
        <div class="flex items-center justify-start">
          <button
            @click="toggleSidebar"
            class="p-2 text-gray-600 rounded-lg cursor-pointer lg:hidden hover:text-gray-900 hover:bg-gray-100 dark:text-gray-400 dark:hover:bg-gray-700 dark:hover:text-white transition-colors"
          >
            <svg class="w-6 h-6" fill="currentColor" viewBox="0 0 20 20">
              <path fill-rule="evenodd" d="M3 5a1 1 0 011-1h12a1 1 0 110 2H4a1 1 0 01-1-1zM3 10a1 1 0 011-1h6a1 1 0 110 2H4a1 1 0 01-1-1zM3 15a1 1 0 011-1h12a1 1 0 110 2H4a1 1 0 01-1-1z" clip-rule="evenodd"></path>
            </svg>
          </button>
          <router-link to="/" class="flex items-center ml-2 md:mr-24 group">
            <div class="flex items-center justify-center w-10 h-10 bg-gradient-to-br from-blue-600 to-purple-600 rounded-xl mr-3 group-hover:scale-110 transition-transform">
              <svg class="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2" />
              </svg>
            </div>
            <span class="self-center text-xl font-bold bg-gradient-to-r from-blue-600 to-purple-600 bg-clip-text text-transparent whitespace-nowrap">TodoApp</span>
          </router-link>
        </div>
        <div class="flex items-center space-x-3">
          <!-- Notifications -->
          <div class="relative">
            <button
              type="button"
              @click="showNotifications = !showNotifications"
              class="relative p-2 text-gray-500 rounded-lg hover:text-gray-900 hover:bg-gray-100 dark:text-gray-400 dark:hover:bg-gray-700 dark:hover:text-white transition-all duration-200"
            >
              <svg class="w-6 h-6" fill="currentColor" viewBox="0 0 20 20">
                <path d="M10 2a6 6 0 00-6 6v3.586l-.707.707A1 1 0 004 14h12a1 1 0 00.707-1.707L16 11.586V8a6 6 0 00-6-6zM10 18a3 3 0 01-3-3h6a3 3 0 01-3 3z"></path>
              </svg>
              <span
                v-if="unreadCount > 0"
                class="absolute top-0 right-0 inline-flex items-center justify-center w-5 h-5 text-xs font-bold text-white bg-red-500 rounded-full transform translate-x-1/2 -translate-y-1/2 animate-pulse"
              >
                {{ unreadCount > 9 ? '9+' : unreadCount }}
              </span>
            </button>
            <!-- Notifications Dropdown -->
            <div
              v-if="showNotifications"
              class="absolute right-0 mt-2 w-80 bg-white dark:bg-gray-800 rounded-xl shadow-2xl border border-gray-200 dark:border-gray-700 overflow-hidden z-50"
            >
              <div class="p-4 border-b border-gray-200 dark:border-gray-700">
                <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Thông báo</h3>
              </div>
              <div class="max-h-96 overflow-y-auto">
                <div class="p-4 text-center text-sm text-gray-500 dark:text-gray-400">
                  Không có thông báo mới
                </div>
              </div>
            </div>
          </div>

          <!-- User Menu -->
          <div class="relative">
            <button
              type="button"
              @click="showUserMenu = !showUserMenu"
              class="flex items-center space-x-2 p-1.5 rounded-lg hover:bg-gray-100 dark:hover:bg-gray-700 transition-colors focus:ring-2 focus:ring-blue-500"
            >
              <img
                class="w-9 h-9 rounded-full ring-2 ring-gray-200 dark:ring-gray-600"
                :src="userAvatar"
                alt="user photo"
              >
              <svg class="w-4 h-4 text-gray-500 dark:text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
              </svg>
            </button>
            <div
              v-if="showUserMenu"
              class="absolute right-0 mt-2 w-56 bg-white dark:bg-gray-800 rounded-xl shadow-2xl border border-gray-200 dark:border-gray-700 overflow-hidden z-50"
            >
              <div class="px-4 py-3 border-b border-gray-200 dark:border-gray-700">
                <p class="text-sm font-semibold text-gray-900 dark:text-white">{{ currentUser?.fullName || currentUser?.username }}</p>
                <p class="text-sm text-gray-500 truncate dark:text-gray-400">{{ currentUser?.email }}</p>
              </div>
              <ul class="py-1">
                <li>
                  <router-link
                    to="/profile"
                    @click="showUserMenu = false"
                    class="flex items-center px-4 py-2 text-sm text-gray-700 hover:bg-gray-100 dark:text-gray-300 dark:hover:bg-gray-700 transition-colors"
                  >
                    <svg class="w-5 h-5 mr-3 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                    </svg>
                    Hồ sơ cá nhân
                  </router-link>
                </li>
                <li>
                  <router-link
                    to="/settings"
                    @click="showUserMenu = false"
                    class="flex items-center px-4 py-2 text-sm text-gray-700 hover:bg-gray-100 dark:text-gray-300 dark:hover:bg-gray-700 transition-colors"
                  >
                    <svg class="w-5 h-5 mr-3 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z" />
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                    </svg>
                    Cài đặt
                  </router-link>
                </li>
                <li class="border-t border-gray-200 dark:border-gray-700">
                  <a
                    @click="handleLogout"
                    class="flex items-center px-4 py-2 text-sm text-red-600 hover:bg-red-50 dark:text-red-400 dark:hover:bg-red-900/20 cursor-pointer transition-colors"
                  >
                    <svg class="w-5 h-5 mr-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1" />
                    </svg>
                    Đăng xuất
                  </a>
                </li>
              </ul>
            </div>
          </div>
        </div>
      </div>
    </div>
  </nav>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { authService } from '@/services/authService'
import { notificationService } from '@/services/notificationService'
import { getCurrentUserId } from '@/utils/auth'

const router = useRouter()
const showUserMenu = ref(false)
const showNotifications = ref(false)
const unreadCount = ref(0)

const currentUser = computed(() => authService.getCurrentUser())

const userAvatar = computed(() => {
  return currentUser.value?.avatarUrl || 'https://ui-avatars.com/api/?name=' + encodeURIComponent(currentUser.value?.fullName || currentUser.value?.username || 'User') + '&background=6366f1&color=fff'
})

const toggleSidebar = () => {
  const sidebar = document.getElementById('sidebar')
  const backdrop = document.getElementById('sidebarBackdrop')
  if (sidebar && backdrop) {
    sidebar.classList.toggle('hidden')
    backdrop.classList.toggle('hidden')
  }
}

const handleLogout = async () => {
  await authService.logout()
  router.push('/signin')
}

const loadUnreadCount = async () => {
  const userId = getCurrentUserId()
  if (userId) {
    try {
      const response = await notificationService.getUnreadCount(userId)
      unreadCount.value = response.data || 0
    } catch (error) {
      console.error('Error loading unread count:', error)
    }
  }
}

let intervalId: number | null = null

onMounted(() => {
  loadUnreadCount()
  intervalId = window.setInterval(loadUnreadCount, 30000) // Refresh every 30 seconds

  // Close menus when clicking outside
  const handleClickOutside = (event: MouseEvent) => {
    const target = event.target as HTMLElement
    if (!target.closest('.user-menu-button') && !target.closest('.user-menu-dropdown')) {
      showUserMenu.value = false
    }
    if (!target.closest('.notification-button') && !target.closest('.notification-dropdown')) {
      showNotifications.value = false
    }
  }

  document.addEventListener('click', handleClickOutside)
  
  onUnmounted(() => {
    if (intervalId) {
      clearInterval(intervalId)
    }
    document.removeEventListener('click', handleClickOutside)
  })
})
</script>
