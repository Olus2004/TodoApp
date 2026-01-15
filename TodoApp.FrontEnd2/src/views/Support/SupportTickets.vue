<template>
  <DashboardLayout>
    <div class="p-4">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-900 dark:text-white">Hỗ trợ kỹ thuật</h1>
        <div class="flex gap-2">
          <router-link
            to="/support/documentation"
            class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50"
          >
            Tài liệu
          </router-link>
          <router-link
            to="/support/faqs"
            class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50"
          >
            FAQ
          </router-link>
          <button
            @click="showCreateModal = true"
            class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700"
          >
            Tạo yêu cầu hỗ trợ
          </button>
        </div>
      </div>

      <!-- Filter Tabs -->
      <div class="mb-6">
        <div class="border-b border-gray-200 dark:border-gray-700">
          <nav class="flex -mb-px">
            <button
              @click="activeTab = 'all'"
              :class="[
                'px-4 py-2 text-sm font-medium border-b-2',
                activeTab === 'all'
                  ? 'border-blue-500 text-blue-600 dark:text-blue-400'
                  : 'border-transparent text-gray-500 hover:text-gray-700',
              ]"
            >
              Tất cả
            </button>
            <button
              @click="activeTab = 'open'"
              :class="[
                'px-4 py-2 text-sm font-medium border-b-2',
                activeTab === 'open'
                  ? 'border-blue-500 text-blue-600 dark:text-blue-400'
                  : 'border-transparent text-gray-500 hover:text-gray-700',
              ]"
            >
              Đang mở
            </button>
            <button
              @click="activeTab = 'in_progress'"
              :class="[
                'px-4 py-2 text-sm font-medium border-b-2',
                activeTab === 'in_progress'
                  ? 'border-blue-500 text-blue-600 dark:text-blue-400'
                  : 'border-transparent text-gray-500 hover:text-gray-700',
              ]"
            >
              Đang xử lý
            </button>
            <button
              @click="activeTab = 'resolved'"
              :class="[
                'px-4 py-2 text-sm font-medium border-b-2',
                activeTab === 'resolved'
                  ? 'border-blue-500 text-blue-600 dark:text-blue-400'
                  : 'border-transparent text-gray-500 hover:text-gray-700',
              ]"
            >
              Đã giải quyết
            </button>
          </nav>
        </div>
      </div>

      <!-- Tickets List -->
      <div class="space-y-3">
        <div
          v-for="ticket in filteredTickets"
          :key="ticket.ticketId"
          class="p-6 bg-white rounded-lg shadow dark:bg-gray-800 hover:shadow-lg transition-shadow cursor-pointer"
          @click="$router.push(`/support/tickets/${ticket.ticketId}`)"
        >
          <div class="flex items-start justify-between">
            <div class="flex-1">
              <div class="flex items-center gap-3 mb-2">
                <h3 class="text-lg font-semibold text-gray-900 dark:text-white">{{ ticket.subject }}</h3>
                <span
                  class="px-2 py-1 text-xs font-medium rounded"
                  :class="{
                    'text-red-800 bg-red-100 dark:bg-red-900 dark:text-red-200': ticket.priority === 'high',
                    'text-yellow-800 bg-yellow-100 dark:bg-yellow-900 dark:text-yellow-200': ticket.priority === 'medium',
                    'text-blue-800 bg-blue-100 dark:bg-blue-900 dark:text-blue-200': ticket.priority === 'low',
                  }"
                >
                  {{
                    ticket.priority === 'high' ? 'Cao' : ticket.priority === 'medium' ? 'Trung bình' : 'Thấp'
                  }}
                </span>
                <span
                  class="px-2 py-1 text-xs font-medium rounded"
                  :class="{
                    'text-yellow-800 bg-yellow-100 dark:bg-yellow-900 dark:text-yellow-200': ticket.status === 'open',
                    'text-blue-800 bg-blue-100 dark:bg-blue-900 dark:text-blue-200': ticket.status === 'in_progress',
                    'text-green-800 bg-green-100 dark:bg-green-900 dark:text-green-200': ticket.status === 'resolved',
                    'text-gray-800 bg-gray-100 dark:bg-gray-700 dark:text-gray-300': ticket.status === 'closed',
                  }"
                >
                  {{
                    ticket.status === 'open'
                      ? 'Mở'
                      : ticket.status === 'in_progress'
                      ? 'Đang xử lý'
                      : ticket.status === 'resolved'
                      ? 'Đã giải quyết'
                      : 'Đã đóng'
                  }}
                </span>
              </div>
              <p class="mb-3 text-gray-600 dark:text-gray-400 line-clamp-2">{{ ticket.description }}</p>
              <div class="flex items-center gap-4 text-sm text-gray-500 dark:text-gray-400">
                <span>ID: #{{ ticket.ticketId }}</span>
                <span>Ngày tạo: {{ formatDate(ticket.createdAt) }}</span>
                <span v-if="ticket.assignedTo">Người phụ trách: {{ ticket.assignedToName }}</span>
                <span v-if="ticket.responseCount > 0">{{ ticket.responseCount }} phản hồi</span>
              </div>
            </div>
          </div>
        </div>

        <div v-if="filteredTickets.length === 0" class="p-12 text-center bg-white rounded-lg shadow dark:bg-gray-800">
          <svg class="w-12 h-12 mx-auto text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8.228 9c.549-1.165 2.03-2 3.772-2 2.21 0 4 1.343 4 3 0 1.4-1.278 2.575-3.006 2.907-.542.104-.994.54-.994 1.093m0 3h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"></path>
          </svg>
          <h3 class="mt-4 text-lg font-medium text-gray-900 dark:text-white">Chưa có yêu cầu hỗ trợ nào</h3>
          <p class="mt-2 text-sm text-gray-500 dark:text-gray-400">Tạo yêu cầu đầu tiên để nhận hỗ trợ</p>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { getCurrentUserId } from '@/utils/auth'

interface SupportTicket {
  ticketId: number
  subject: string
  description: string
  priority: 'high' | 'medium' | 'low'
  status: 'open' | 'in_progress' | 'resolved' | 'closed'
  userId: number
  assignedTo?: number
  assignedToName?: string
  responseCount: number
  createdAt: string
}

const tickets = ref<SupportTicket[]>([])
const activeTab = ref<'all' | 'open' | 'in_progress' | 'resolved'>('all')
const showCreateModal = ref(false)
const currentUserId = getCurrentUserId()

const filteredTickets = computed(() => {
  let filtered = tickets.value
  if (activeTab.value !== 'all') {
    filtered = filtered.filter((t) => t.status === activeTab.value)
  }
  return filtered.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
})

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('vi-VN')
}

const loadTickets = async () => {
  // TODO: Implement API call
}

onMounted(() => {
  loadTickets()
})
</script>


