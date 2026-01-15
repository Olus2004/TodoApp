<template>
  <DashboardLayout>
    <div class="p-4">
      <div class="flex items-center justify-between mb-6">
        <h1 class="text-2xl font-bold text-gray-900 dark:text-white">Đánh giá hiệu suất</h1>
        <button
          v-if="isManager"
          @click="showCreateModal = true"
          class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 dark:bg-blue-500 dark:hover:bg-blue-600"
        >
          <svg class="w-5 h-5 inline mr-2" fill="currentColor" viewBox="0 0 20 20">
            <path fill-rule="evenodd" d="M10 5a1 1 0 011 1v3h3a1 1 0 110 2h-3v3a1 1 0 11-2 0v-3H6a1 1 0 110-2h3V6a1 1 0 011-1z" clip-rule="evenodd"></path>
          </svg>
          Tạo đánh giá mới
        </button>
      </div>

      <!-- Filter Tabs -->
      <div class="mb-6">
        <div class="border-b border-gray-200 dark:border-gray-700">
          <nav class="flex -mb-px">
            <button
              @click="activeTab = 'my-reviews'"
              :class="[
                'px-4 py-2 text-sm font-medium border-b-2',
                activeTab === 'my-reviews'
                  ? 'border-blue-500 text-blue-600 dark:text-blue-400'
                  : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300 dark:text-gray-400 dark:hover:text-gray-300',
              ]"
            >
              Đánh giá của tôi
            </button>
            <button
              @click="activeTab = 'received'"
              :class="[
                'px-4 py-2 text-sm font-medium border-b-2',
                activeTab === 'received'
                  ? 'border-blue-500 text-blue-600 dark:text-blue-400'
                  : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300 dark:text-gray-400 dark:hover:text-gray-300',
              ]"
            >
              Đánh giá nhận được
            </button>
            <button
              v-if="isManager"
              @click="activeTab = 'team'"
              :class="[
                'px-4 py-2 text-sm font-medium border-b-2',
                activeTab === 'team'
                  ? 'border-blue-500 text-blue-600 dark:text-blue-400'
                  : 'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300 dark:text-gray-400 dark:hover:text-gray-300',
              ]"
            >
              Đánh giá nhóm
            </button>
          </nav>
        </div>
      </div>

      <!-- Reviews List -->
      <div class="space-y-4">
        <div
          v-for="review in filteredReviews"
          :key="review.reviewId"
          class="p-6 bg-white rounded-lg shadow dark:bg-gray-800"
        >
          <div class="flex items-start justify-between mb-4">
            <div>
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">
                {{ activeTab === 'my-reviews' ? `Đánh giá cho ${review.revieweeName}` : `Đánh giá từ ${review.reviewerName}` }}
              </h3>
              <p class="text-sm text-gray-500 dark:text-gray-400">
                Chu kỳ: {{ review.period }} | Ngày tạo: {{ formatDate(review.createdAt) }}
              </p>
            </div>
            <div class="flex items-center gap-2">
              <span
                class="px-3 py-1 text-sm font-medium rounded"
                :class="{
                  'text-yellow-800 bg-yellow-100 dark:bg-yellow-900 dark:text-yellow-200': review.status === 'draft',
                  'text-blue-800 bg-blue-100 dark:bg-blue-900 dark:text-blue-200': review.status === 'submitted',
                  'text-green-800 bg-green-100 dark:bg-green-900 dark:text-green-200': review.status === 'completed',
                }"
              >
                {{
                  review.status === 'draft'
                    ? 'Nháp'
                    : review.status === 'submitted'
                    ? 'Đã gửi'
                    : 'Hoàn thành'
                }}
              </span>
            </div>
          </div>

          <!-- Scores -->
          <div class="grid grid-cols-2 gap-4 mb-4 md:grid-cols-4">
            <div>
              <p class="text-sm text-gray-500 dark:text-gray-400">Năng suất</p>
              <div class="flex items-center gap-2">
                <div class="flex-1 bg-gray-200 rounded-full h-2 dark:bg-gray-700">
                  <div
                    class="h-2 rounded-full bg-blue-500"
                    :style="{ width: `${review.scores.productivity}%` }"
                  ></div>
                </div>
                <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ review.scores.productivity }}/100</span>
              </div>
            </div>
            <div>
              <p class="text-sm text-gray-500 dark:text-gray-400">Chất lượng</p>
              <div class="flex items-center gap-2">
                <div class="flex-1 bg-gray-200 rounded-full h-2 dark:bg-gray-700">
                  <div
                    class="h-2 rounded-full bg-green-500"
                    :style="{ width: `${review.scores.quality}%` }"
                  ></div>
                </div>
                <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ review.scores.quality }}/100</span>
              </div>
            </div>
            <div>
              <p class="text-sm text-gray-500 dark:text-gray-400">Hợp tác</p>
              <div class="flex items-center gap-2">
                <div class="flex-1 bg-gray-200 rounded-full h-2 dark:bg-gray-700">
                  <div
                    class="h-2 rounded-full bg-purple-500"
                    :style="{ width: `${review.scores.collaboration}%` }"
                  ></div>
                </div>
                <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ review.scores.collaboration }}/100</span>
              </div>
            </div>
            <div>
              <p class="text-sm text-gray-500 dark:text-gray-400">Đúng giờ</p>
              <div class="flex items-center gap-2">
                <div class="flex-1 bg-gray-200 rounded-full h-2 dark:bg-gray-700">
                  <div
                    class="h-2 rounded-full bg-yellow-500"
                    :style="{ width: `${review.scores.punctuality}%` }"
                  ></div>
                </div>
                <span class="text-sm font-semibold text-gray-900 dark:text-white">{{ review.scores.punctuality }}/100</span>
              </div>
            </div>
          </div>

          <!-- Overall Score -->
          <div class="p-4 mb-4 bg-gray-50 rounded-lg dark:bg-gray-700">
            <div class="flex items-center justify-between">
              <span class="font-medium text-gray-900 dark:text-white">Điểm tổng hợp</span>
              <span class="text-2xl font-bold text-blue-600 dark:text-blue-400">{{ review.overallScore }}/100</span>
            </div>
          </div>

          <!-- Comments -->
          <div v-if="review.comments" class="mb-4">
            <h4 class="mb-2 text-sm font-medium text-gray-900 dark:text-white">Nhận xét</h4>
            <p class="text-sm text-gray-600 dark:text-gray-400">{{ review.comments }}</p>
          </div>

          <!-- Strengths & Improvements -->
          <div class="grid grid-cols-1 gap-4 md:grid-cols-2">
            <div v-if="review.strengths">
              <h4 class="mb-2 text-sm font-medium text-green-700 dark:text-green-400">Điểm mạnh</h4>
              <ul class="text-sm text-gray-600 dark:text-gray-400 list-disc list-inside">
                <li v-for="strength in review.strengths" :key="strength">{{ strength }}</li>
              </ul>
            </div>
            <div v-if="review.improvements">
              <h4 class="mb-2 text-sm font-medium text-yellow-700 dark:text-yellow-400">Cần cải thiện</h4>
              <ul class="text-sm text-gray-600 dark:text-gray-400 list-disc list-inside">
                <li v-for="improvement in review.improvements" :key="improvement">{{ improvement }}</li>
              </ul>
            </div>
          </div>

          <!-- Actions -->
          <div class="flex gap-2 mt-4">
            <button
              @click="viewReview(review)"
              class="px-4 py-2 text-sm font-medium text-blue-600 bg-blue-50 rounded-lg hover:bg-blue-100 dark:bg-blue-900 dark:text-blue-200"
            >
              Xem chi tiết
            </button>
            <button
              v-if="review.status === 'draft' && activeTab === 'my-reviews'"
              @click="editReview(review)"
              class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-700 dark:text-gray-300"
            >
              Chỉnh sửa
            </button>
          </div>
        </div>

        <div v-if="filteredReviews.length === 0" class="p-12 text-center bg-white rounded-lg shadow dark:bg-gray-800">
          <svg class="w-12 h-12 mx-auto text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"></path>
          </svg>
          <h3 class="mt-4 text-lg font-medium text-gray-900 dark:text-white">Chưa có đánh giá nào</h3>
          <p class="mt-2 text-sm text-gray-500 dark:text-gray-400">Chưa có đánh giá hiệu suất nào được tạo</p>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { hasRole, getCurrentUserId } from '@/utils/auth'

interface ReviewScores {
  productivity: number
  quality: number
  collaboration: number
  punctuality: number
}

interface PerformanceReview {
  reviewId: number
  reviewerId: number
  reviewerName: string
  revieweeId: number
  revieweeName: string
  period: string
  status: 'draft' | 'submitted' | 'completed'
  scores: ReviewScores
  overallScore: number
  comments?: string
  strengths?: string[]
  improvements?: string[]
  createdAt: string
}

const reviews = ref<PerformanceReview[]>([])
const activeTab = ref<'my-reviews' | 'received' | 'team'>('my-reviews')
const showCreateModal = ref(false)
const isManager = ref(false)

const filteredReviews = computed(() => {
  const userId = getCurrentUserId()
  if (!userId) return []

  switch (activeTab.value) {
    case 'my-reviews':
      return reviews.value.filter((r) => r.reviewerId === userId)
    case 'received':
      return reviews.value.filter((r) => r.revieweeId === userId)
    case 'team':
      return reviews.value
    default:
      return []
  }
})

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('vi-VN')
}

const loadReviews = async () => {
  // TODO: Implement API call
}

const viewReview = (review: PerformanceReview) => {
  // TODO: Implement view modal
}

const editReview = (review: PerformanceReview) => {
  // TODO: Implement edit modal
}

onMounted(async () => {
  isManager.value = await hasRole('Leader') || await hasRole('Admin')
  loadReviews()
})
</script>

