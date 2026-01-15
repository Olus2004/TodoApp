<template>
  <DashboardLayout>
    <div class="p-4">
      <button
        @click="$router.back()"
        class="mb-4 text-sm text-gray-500 hover:text-gray-700"
      >
        ← Quay lại
      </button>

      <div class="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <!-- Main Content -->
        <div class="lg:col-span-2">
          <!-- Ticket Info -->
          <div class="p-6 mb-6 bg-white rounded-lg shadow dark:bg-gray-800">
            <div class="flex items-start justify-between mb-4">
              <div>
                <h1 class="text-2xl font-bold text-gray-900 dark:text-white">{{ ticket?.subject }}</h1>
                <p class="mt-2 text-gray-500 dark:text-gray-400">ID: #{{ ticket?.ticketId }}</p>
              </div>
              <div class="flex gap-2">
                <span
                  class="px-3 py-1 text-sm font-medium rounded"
                  :class="{
                    'text-red-800 bg-red-100 dark:bg-red-900 dark:text-red-200': ticket?.priority === 'high',
                    'text-yellow-800 bg-yellow-100 dark:bg-yellow-900 dark:text-yellow-200': ticket?.priority === 'medium',
                    'text-blue-800 bg-blue-100 dark:bg-blue-900 dark:text-blue-200': ticket?.priority === 'low',
                  }"
                >
                  {{ ticket?.priority === 'high' ? 'Cao' : ticket?.priority === 'medium' ? 'Trung bình' : 'Thấp' }}
                </span>
                <span
                  class="px-3 py-1 text-sm font-medium rounded"
                  :class="{
                    'text-yellow-800 bg-yellow-100 dark:bg-yellow-900 dark:text-yellow-200': ticket?.status === 'open',
                    'text-blue-800 bg-blue-100 dark:bg-blue-900 dark:text-blue-200': ticket?.status === 'in_progress',
                    'text-green-800 bg-green-100 dark:bg-green-900 dark:text-green-200': ticket?.status === 'resolved',
                  }"
                >
                  {{
                    ticket?.status === 'open'
                      ? 'Mở'
                      : ticket?.status === 'in_progress'
                      ? 'Đang xử lý'
                      : 'Đã giải quyết'
                  }}
                </span>
              </div>
            </div>
            <div class="prose dark:prose-invert">
              <p class="text-gray-700 dark:text-gray-300">{{ ticket?.description }}</p>
            </div>
          </div>

          <!-- Responses -->
          <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
            <h2 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Phản hồi</h2>
            <div class="space-y-4">
              <div
                v-for="response in responses"
                :key="response.responseId"
                class="p-4 border border-gray-200 rounded-lg dark:border-gray-700"
              >
                <div class="flex items-start justify-between mb-2">
                  <div>
                    <p class="font-medium text-gray-900 dark:text-white">{{ response.userName }}</p>
                    <p class="text-sm text-gray-500 dark:text-gray-400">{{ formatDateTime(response.createdAt) }}</p>
                  </div>
                  <span
                    v-if="response.isStaff"
                    class="px-2 py-1 text-xs font-medium text-blue-800 bg-blue-100 rounded dark:bg-blue-900 dark:text-blue-200"
                  >
                    Nhân viên hỗ trợ
                  </span>
                </div>
                <p class="text-gray-700 dark:text-gray-300">{{ response.content }}</p>
              </div>
            </div>

            <!-- Add Response -->
            <div class="mt-6">
              <textarea
                v-model="newResponse"
                rows="4"
                class="w-full px-4 py-2 border border-gray-300 rounded-lg dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                placeholder="Nhập phản hồi của bạn..."
              ></textarea>
              <button
                @click="addResponse"
                class="px-4 py-2 mt-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700"
              >
                Gửi phản hồi
              </button>
            </div>
          </div>
        </div>

        <!-- Sidebar -->
        <div class="space-y-6">
          <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
            <h3 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Thông tin</h3>
            <div class="space-y-3 text-sm">
              <div>
                <span class="text-gray-500 dark:text-gray-400">Ngày tạo:</span>
                <span class="ml-2 text-gray-900 dark:text-white">{{ formatDate(ticket?.createdAt) }}</span>
              </div>
              <div>
                <span class="text-gray-500 dark:text-gray-400">Người tạo:</span>
                <span class="ml-2 text-gray-900 dark:text-white">{{ ticket?.userName }}</span>
              </div>
              <div v-if="ticket?.assignedToName">
                <span class="text-gray-500 dark:text-gray-400">Người phụ trách:</span>
                <span class="ml-2 text-gray-900 dark:text-white">{{ ticket.assignedToName }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'

interface TicketResponse {
  responseId: number
  ticketId: number
  userId: number
  userName: string
  content: string
  isStaff: boolean
  createdAt: string
}

interface SupportTicket {
  ticketId: number
  subject: string
  description: string
  priority: 'high' | 'medium' | 'low'
  status: 'open' | 'in_progress' | 'resolved'
  userId: number
  userName: string
  assignedTo?: number
  assignedToName?: string
  createdAt: string
}

const route = useRoute()
const ticket = ref<SupportTicket | null>(null)
const responses = ref<TicketResponse[]>([])
const newResponse = ref('')

const formatDate = (dateString?: string) => {
  if (!dateString) return ''
  return new Date(dateString).toLocaleDateString('vi-VN')
}

const formatDateTime = (dateString: string) => {
  return new Date(dateString).toLocaleString('vi-VN')
}

const loadTicket = async () => {
  const ticketId = route.params.id
  // TODO: Implement API call
}

const loadResponses = async () => {
  const ticketId = route.params.id
  // TODO: Implement API call
}

const addResponse = async () => {
  if (!newResponse.value.trim()) return
  // TODO: Implement API call
  newResponse.value = ''
  await loadResponses()
}

onMounted(() => {
  loadTicket()
  loadResponses()
})
</script>


