<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Phản hồi đồng nghiệp</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Đánh giá và nhận phản hồi từ các thành viên trong nhóm</p>
        </div>
        <button
          @click="showFeedbackModal = true"
          class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 transition-colors"
        >
          <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
          </svg>
          Gửi phản hồi
        </button>
      </div>

      <!-- Statistics -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-3">
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Phản hồi đã gửi</p>
              <p class="mt-2 text-3xl font-bold text-gray-900 dark:text-white">{{ sentFeedback.length }}</p>
            </div>
            <div class="p-3 bg-blue-100 dark:bg-blue-900 rounded-lg">
              <svg class="w-6 h-6 text-blue-600 dark:text-blue-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 19l9 2-9-18-9 18 9-2zm0 0v-8" />
              </svg>
            </div>
          </div>
        </div>
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Phản hồi đã nhận</p>
              <p class="mt-2 text-3xl font-bold text-gray-900 dark:text-white">{{ receivedFeedback.length }}</p>
            </div>
            <div class="p-3 bg-green-100 dark:bg-green-900 rounded-lg">
              <svg class="w-6 h-6 text-green-600 dark:text-green-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
              </svg>
            </div>
          </div>
        </div>
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Điểm trung bình</p>
              <p class="mt-2 text-3xl font-bold text-gray-900 dark:text-white">{{ averageRating.toFixed(1) }}</p>
            </div>
            <div class="p-3 bg-purple-100 dark:bg-purple-900 rounded-lg">
              <svg class="w-6 h-6 text-purple-600 dark:text-purple-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11.049 2.927c.3-.921 1.603-.921 1.902 0l1.519 4.674a1 1 0 00.95.69h4.915c.969 0 1.371 1.24.588 1.81l-3.976 2.888a1 1 0 00-.363 1.118l1.518 4.674c.3.922-.755 1.688-1.538 1.118l-3.976-2.888a1 1 0 00-1.176 0l-3.976 2.888c-.783.57-1.838-.197-1.538-1.118l1.518-4.674a1 1 0 00-.363-1.118l-3.976-2.888c-.784-.57-.38-1.81.588-1.81h4.914a1 1 0 00.951-.69l1.519-4.674z" />
              </svg>
            </div>
          </div>
        </div>
      </div>

      <!-- Tabs -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg">
        <div class="border-b border-gray-200 dark:border-gray-700">
          <nav class="flex -mb-px">
            <button
              v-for="tab in tabs"
              :key="tab.id"
              @click="activeTab = tab.id"
              :class="{
                'border-blue-500 text-blue-600 dark:text-blue-400': activeTab === tab.id,
                'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300 dark:text-gray-400 dark:hover:text-gray-300': activeTab !== tab.id,
              }"
              class="px-6 py-4 text-sm font-medium border-b-2 transition-colors"
            >
              {{ tab.label }}
            </button>
          </nav>
        </div>

        <div class="p-6">
          <!-- Received Feedback -->
          <div v-if="activeTab === 'received'" class="space-y-4">
            <div v-if="receivedFeedback.length === 0" class="text-center py-12 text-gray-500 dark:text-gray-400">
              <svg class="mx-auto h-12 w-12 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20 13V6a2 2 0 00-2-2H6a2 2 0 00-2 2v7m16 0v5a2 2 0 01-2 2H6a2 2 0 01-2-2v-5m16 0h-2.586a1 1 0 00-.707.293l-2.414 2.414a1 1 0 01-.707.293h-3.172a1 1 0 01-.707-.293l-2.414-2.414A1 1 0 006.586 13H4" />
              </svg>
              <p>Chưa có phản hồi nào được gửi đến bạn</p>
            </div>
            <div
              v-for="feedback in receivedFeedback"
              :key="feedback.feedbackId"
              class="border border-gray-200 dark:border-gray-700 rounded-lg p-6 hover:shadow-md transition-shadow"
            >
              <div class="flex items-start justify-between mb-4">
                <div class="flex items-center space-x-3">
                  <div
                    class="w-12 h-12 rounded-full bg-gradient-to-br from-blue-500 to-purple-600 flex items-center justify-center text-white font-bold"
                  >
                    {{ feedback.reviewerName?.charAt(0)?.toUpperCase() || 'A' }}
                  </div>
                  <div>
                    <p class="font-semibold text-gray-900 dark:text-white">{{ feedback.reviewerName }}</p>
                    <p class="text-sm text-gray-500 dark:text-gray-400">{{ formatDate(feedback.createdAt) }}</p>
                  </div>
                </div>
                <div class="flex items-center space-x-1">
                  <svg
                    v-for="i in 5"
                    :key="i"
                    class="w-5 h-5"
                    :class="i <= feedback.rating ? 'text-yellow-400' : 'text-gray-300 dark:text-gray-600'"
                    fill="currentColor"
                    viewBox="0 0 20 20"
                  >
                    <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                  </svg>
                </div>
              </div>
              <div class="space-y-3">
                <div>
                  <p class="text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Điểm mạnh</p>
                  <p class="text-gray-600 dark:text-gray-400">{{ feedback.strengths || '-' }}</p>
                </div>
                <div>
                  <p class="text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Điểm cần cải thiện</p>
                  <p class="text-gray-600 dark:text-gray-400">{{ feedback.areasForImprovement || '-' }}</p>
                </div>
                <div v-if="feedback.comments">
                  <p class="text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Nhận xét</p>
                  <p class="text-gray-600 dark:text-gray-400">{{ feedback.comments }}</p>
                </div>
              </div>
            </div>
          </div>

          <!-- Sent Feedback -->
          <div v-if="activeTab === 'sent'" class="space-y-4">
            <div v-if="sentFeedback.length === 0" class="text-center py-12 text-gray-500 dark:text-gray-400">
              <svg class="mx-auto h-12 w-12 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 19l9 2-9-18-9 18 9-2zm0 0v-8" />
              </svg>
              <p>Bạn chưa gửi phản hồi nào</p>
            </div>
            <div
              v-for="feedback in sentFeedback"
              :key="feedback.feedbackId"
              class="border border-gray-200 dark:border-gray-700 rounded-lg p-6 hover:shadow-md transition-shadow"
            >
              <div class="flex items-start justify-between mb-4">
                <div class="flex items-center space-x-3">
                  <div
                    class="w-12 h-12 rounded-full bg-gradient-to-br from-green-500 to-blue-600 flex items-center justify-center text-white font-bold"
                  >
                    {{ feedback.revieweeName?.charAt(0)?.toUpperCase() || 'U' }}
                  </div>
                  <div>
                    <p class="font-semibold text-gray-900 dark:text-white">Gửi đến: {{ feedback.revieweeName }}</p>
                    <p class="text-sm text-gray-500 dark:text-gray-400">{{ formatDate(feedback.createdAt) }}</p>
                  </div>
                </div>
                <div class="flex items-center space-x-1">
                  <svg
                    v-for="i in 5"
                    :key="i"
                    class="w-5 h-5"
                    :class="i <= feedback.rating ? 'text-yellow-400' : 'text-gray-300 dark:text-gray-600'"
                    fill="currentColor"
                    viewBox="0 0 20 20"
                  >
                    <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                  </svg>
                </div>
              </div>
              <div class="space-y-3">
                <div>
                  <p class="text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Điểm mạnh</p>
                  <p class="text-gray-600 dark:text-gray-400">{{ feedback.strengths || '-' }}</p>
                </div>
                <div>
                  <p class="text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Điểm cần cải thiện</p>
                  <p class="text-gray-600 dark:text-gray-400">{{ feedback.areasForImprovement || '-' }}</p>
                </div>
                <div v-if="feedback.comments">
                  <p class="text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Nhận xét</p>
                  <p class="text-gray-600 dark:text-gray-400">{{ feedback.comments }}</p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Feedback Modal -->
      <div
        v-if="showFeedbackModal"
        class="fixed inset-0 z-50 overflow-y-auto"
        @click.self="showFeedbackModal = false"
      >
        <div class="flex items-center justify-center min-h-screen px-4 pt-4 pb-20 text-center sm:block sm:p-0">
          <div class="fixed inset-0 transition-opacity bg-gray-500 bg-opacity-75" @click="showFeedbackModal = false"></div>
          <div class="inline-block align-bottom bg-white dark:bg-gray-800 rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-2xl sm:w-full">
            <div class="px-6 py-4 border-b border-gray-200 dark:border-gray-700">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Gửi phản hồi đồng nghiệp</h3>
            </div>
            <form @submit.prevent="handleSubmitFeedback" class="px-6 py-4 space-y-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Người nhận *</label>
                <select
                  v-model="feedbackForm.revieweeId"
                  required
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                >
                  <option value="">Chọn người nhận</option>
                  <option v-for="user in teamMembers" :key="user.userId" :value="user.userId">
                    {{ user.fullName }}
                  </option>
                </select>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Đánh giá *</label>
                <div class="flex items-center space-x-2">
                  <button
                    v-for="i in 5"
                    :key="i"
                    type="button"
                    @click="feedbackForm.rating = i"
                    class="focus:outline-none"
                  >
                    <svg
                      class="w-8 h-8"
                      :class="i <= feedbackForm.rating ? 'text-yellow-400' : 'text-gray-300 dark:text-gray-600'"
                      fill="currentColor"
                      viewBox="0 0 20 20"
                    >
                      <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
                    </svg>
                  </button>
                </div>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Điểm mạnh</label>
                <textarea
                  v-model="feedbackForm.strengths"
                  rows="3"
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  placeholder="Những điểm mạnh của đồng nghiệp..."
                ></textarea>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Điểm cần cải thiện</label>
                <textarea
                  v-model="feedbackForm.areasForImprovement"
                  rows="3"
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  placeholder="Những điểm cần cải thiện..."
                ></textarea>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Nhận xét</label>
                <textarea
                  v-model="feedbackForm.comments"
                  rows="4"
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  placeholder="Nhận xét chi tiết..."
                ></textarea>
              </div>
              <div>
                <label class="flex items-center">
                  <input
                    v-model="feedbackForm.isAnonymous"
                    type="checkbox"
                    class="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                  />
                  <span class="ml-2 text-sm text-gray-700 dark:text-gray-300">Gửi ẩn danh</span>
                </label>
              </div>
              <div class="flex justify-end space-x-3 pt-4">
                <button
                  type="button"
                  @click="showFeedbackModal = false"
                  class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-700 dark:text-gray-300 dark:border-gray-600"
                >
                  Hủy
                </button>
                <button
                  type="submit"
                  :disabled="submitting"
                  class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 disabled:opacity-50"
                >
                  {{ submitting ? 'Đang gửi...' : 'Gửi phản hồi' }}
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
import { apiService } from '@/services/api'
import { userService, type User } from '@/services/userService'
import { getCurrentUserId } from '@/utils/auth'

interface PeerFeedback {
  feedbackId: number
  reviewerId: number
  reviewerName?: string
  revieweeId: number
  revieweeName?: string
  rating: number
  strengths?: string
  areasForImprovement?: string
  comments?: string
  isAnonymous: boolean
  createdAt: string
}

const loading = ref(false)
const submitting = ref(false)
const activeTab = ref('received')
const showFeedbackModal = ref(false)
const receivedFeedback = ref<PeerFeedback[]>([])
const sentFeedback = ref<PeerFeedback[]>([])
const teamMembers = ref<User[]>([])

const tabs = [
  { id: 'received', label: 'Phản hồi nhận được' },
  { id: 'sent', label: 'Phản hồi đã gửi' },
]

const averageRating = computed(() => {
  if (receivedFeedback.value.length === 0) return 0
  const sum = receivedFeedback.value.reduce((acc, f) => acc + f.rating, 0)
  return sum / receivedFeedback.value.length
})

const feedbackForm = ref({
  revieweeId: '',
  rating: 0,
  strengths: '',
  areasForImprovement: '',
  comments: '',
  isAnonymous: false,
})

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  return date.toLocaleDateString('vi-VN', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  })
}

const loadFeedback = async () => {
  loading.value = true
  try {
    const userId = getCurrentUserId()
    if (userId) {
      const [receivedRes, sentRes] = await Promise.all([
        apiService.get<PeerFeedback[]>(`/users/${userId}/peer-feedback/received`),
        apiService.get<PeerFeedback[]>(`/users/${userId}/peer-feedback/sent`),
      ])

      if (receivedRes.data) {
        receivedFeedback.value = receivedRes.data
      }
      if (sentRes.data) {
        sentFeedback.value = sentRes.data
      }
    }
  } catch (error) {
    console.error('Error loading feedback:', error)
    // Mock data for development
    receivedFeedback.value = []
    sentFeedback.value = []
  } finally {
    loading.value = false
  }
}

const loadTeamMembers = async () => {
  try {
    const response = await userService.getAllUsers()
    if (response.data) {
      const currentUserId = getCurrentUserId()
      teamMembers.value = response.data.filter((u) => u.userId !== currentUserId)
    }
  } catch (error) {
    console.error('Error loading team members:', error)
  }
}

const handleSubmitFeedback = async () => {
  submitting.value = true
  try {
    const reviewerId = getCurrentUserId()
    if (reviewerId) {
      await apiService.post('/peer-feedback', {
        ...feedbackForm.value,
        reviewerId,
        revieweeId: parseInt(feedbackForm.value.revieweeId),
      })
      showFeedbackModal.value = false
      feedbackForm.value = {
        revieweeId: '',
        rating: 0,
        strengths: '',
        areasForImprovement: '',
        comments: '',
        isAnonymous: false,
      }
      await loadFeedback()
    }
  } catch (error) {
    console.error('Error submitting feedback:', error)
    alert('Có lỗi xảy ra khi gửi phản hồi')
  } finally {
    submitting.value = false
  }
}

onMounted(() => {
  loadFeedback()
  loadTeamMembers()
})
</script>


