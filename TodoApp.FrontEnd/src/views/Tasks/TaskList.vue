<template>
  <AdminLayout>
    <PageBreadcrumb title="Quản lý công việc (Task)" />

    <!-- Stats Cards -->
    <div class="mb-6 grid grid-cols-2 gap-4 md:grid-cols-4 lg:grid-cols-6">
      <div class="rounded-xl border border-gray-200 bg-white p-4 dark:border-gray-800 dark:bg-gray-900">
        <div class="text-2xl font-bold text-gray-900 dark:text-white">{{ stats.total }}</div>
        <div class="text-xs text-gray-500 dark:text-gray-400">Tổng công việc</div>
      </div>
      <div class="rounded-xl border border-blue-200 bg-blue-50 p-4 dark:border-blue-800 dark:bg-blue-900/20">
        <div class="text-2xl font-bold text-blue-600 dark:text-blue-400">{{ stats.new }}</div>
        <div class="text-xs text-blue-600 dark:text-blue-400">Mới</div>
      </div>
      <div class="rounded-xl border border-amber-200 bg-amber-50 p-4 dark:border-amber-800 dark:bg-amber-900/20">
        <div class="text-2xl font-bold text-amber-600 dark:text-amber-400">{{ stats.inProgress }}</div>
        <div class="text-xs text-amber-600 dark:text-amber-400">Đang làm</div>
      </div>
      <div class="rounded-xl border border-emerald-200 bg-emerald-50 p-4 dark:border-emerald-800 dark:bg-emerald-900/20">
        <div class="text-2xl font-bold text-emerald-600 dark:text-emerald-400">{{ stats.completed }}</div>
        <div class="text-xs text-emerald-600 dark:text-emerald-400">Hoàn thành</div>
      </div>
      <div class="rounded-xl border border-purple-200 bg-purple-50 p-4 dark:border-purple-800 dark:bg-purple-900/20">
        <div class="text-2xl font-bold text-purple-600 dark:text-purple-400">{{ stats.recurring }}</div>
        <div class="text-xs text-purple-600 dark:text-purple-400">Lặp lại</div>
      </div>
      <div class="rounded-xl border border-rose-200 bg-rose-50 p-4 dark:border-rose-800 dark:bg-rose-900/20">
        <div class="text-2xl font-bold text-rose-600 dark:text-rose-400">{{ stats.highPriority }}</div>
        <div class="text-xs text-rose-600 dark:text-rose-400">Ưu tiên cao</div>
      </div>
    </div>

    <!-- Filters & Actions -->
    <ComponentCard title="Danh sách công việc" subtitle="Tạo, chỉnh sửa, xóa, phân loại theo danh mục, ưu tiên, tiến độ, trạng thái">
      <div class="mb-4 grid grid-cols-1 gap-3 md:grid-cols-6">
        <div class="md:col-span-2">
          <input
            v-model="search"
            type="text"
            placeholder="Tìm theo tiêu đề, dự án, người được giao, tags..."
            class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
          />
        </div>
        <select
          v-model="statusFilter"
          class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
        >
          <option value="">Tất cả trạng thái</option>
          <option value="0">Mới</option>
          <option value="1">Đang làm</option>
          <option value="2">Đang review</option>
          <option value="3">Hoàn thành</option>
          <option value="4">Tạm hoãn</option>
          <option value="5">Hủy</option>
        </select>
        <select
          v-model="priorityFilter"
          class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
        >
          <option value="">Tất cả ưu tiên</option>
          <option value="4">Khẩn cấp</option>
          <option value="3">Cao</option>
          <option value="2">Trung bình</option>
          <option value="1">Thấp</option>
        </select>
        <select
          v-model="categoryFilter"
          class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
        >
          <option value="">Tất cả danh mục</option>
          <option v-for="cat in categories" :key="cat.categoryId" :value="cat.categoryId">
            {{ cat.categoryName }}
          </option>
        </select>
        <button
          type="button"
          class="inline-flex items-center justify-center gap-2 rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white shadow-theme-xs hover:bg-brand-600"
          @click="openCreate"
        >
          <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
          </svg>
          Tạo công việc
        </button>
      </div>

      <!-- Task Table -->
      <div class="overflow-x-auto rounded-lg border border-gray-200 dark:border-gray-800">
        <table class="min-w-full divide-y divide-gray-200 dark:divide-gray-800">
          <thead class="bg-gray-50 dark:bg-gray-900/40">
            <tr>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Công việc / Danh mục / Tags
              </th>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Trạng thái / Tiến độ
              </th>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Ưu tiên
              </th>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Người được giao
              </th>
              <th class="px-4 py-3 text-left text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Thời gian
              </th>
              <th class="px-4 py-3 text-right text-xs font-medium uppercase tracking-wide text-gray-500 dark:text-gray-400">
                Thao tác
              </th>
            </tr>
          </thead>
          <tbody class="divide-y divide-gray-100 bg-white dark:divide-gray-800 dark:bg-gray-900/40">
            <tr
              v-for="task in filteredTasks"
              :key="task.taskId"
              class="hover:bg-gray-50/80 dark:hover:bg-gray-900/80"
              :class="{ 'bg-gray-50/50 dark:bg-gray-800/30': task.parentTaskId }"
            >
              <!-- Task Info -->
              <td class="px-4 py-3 text-sm">
                <div class="flex items-start gap-2">
                  <div v-if="task.parentTaskId" class="mt-1 text-gray-400">
                    <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 5l7 7-7 7M5 5l7 7-7 7" />
                    </svg>
                  </div>
                  <div class="flex-1">
                    <router-link
                      :to="`/tasks/${task.taskId}`"
                      class="font-medium text-gray-900 hover:text-brand-500 dark:text-white/90"
                    >
                      {{ task.title }}
                    </router-link>
                    <div v-if="task.description" class="mt-0.5 text-xs text-gray-500 dark:text-gray-400 line-clamp-1">
                      {{ task.description }}
                    </div>
                    <!-- Tags & Badges -->
                    <div class="mt-1.5 flex flex-wrap gap-1">
                      <span v-if="task.categoryName" class="inline-flex items-center gap-1 rounded-full bg-gray-100 px-2 py-0.5 text-[10px] font-medium text-gray-600 dark:bg-gray-800 dark:text-gray-300">
                        <svg class="h-3 w-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M7 7h.01M7 3h5c.512 0 1.024.195 1.414.586l7 7a2 2 0 010 2.828l-7 7a2 2 0 01-2.828 0l-7-7A1.994 1.994 0 013 12V7a4 4 0 014-4z" />
                        </svg>
                        {{ task.categoryName }}
                      </span>
                      <span
                        v-for="tag in parseTags(task.tags)"
                        :key="tag"
                        class="rounded-full bg-blue-50 px-2 py-0.5 text-[10px] font-medium text-blue-600 dark:bg-blue-900/30 dark:text-blue-300"
                      >
                        #{{ tag }}
                      </span>
                      <span
                        v-if="task.isRecurring"
                        class="inline-flex items-center gap-1 rounded-full bg-purple-50 px-2 py-0.5 text-[10px] font-medium text-purple-600 dark:bg-purple-900/30 dark:text-purple-300"
                      >
                        <svg class="h-3 w-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
                        </svg>
                        Recurring
                      </span>
                      <span
                        v-if="task.parentTaskId"
                        class="rounded-full bg-indigo-50 px-2 py-0.5 text-[10px] font-medium text-indigo-600 dark:bg-indigo-900/30 dark:text-indigo-300"
                      >
                        Subtask
                      </span>
                    </div>
                  </div>
                </div>
              </td>

              <!-- Status & Progress -->
              <td class="px-4 py-3 text-sm">
                <span
                  class="inline-flex items-center rounded-full px-2.5 py-1 text-[11px] font-medium"
                  :class="statusClass(task.status)"
                >
                  {{ statusLabel(task.status) }}
                </span>
                <div class="mt-2 flex items-center gap-2">
                  <div class="h-1.5 w-20 rounded-full bg-gray-100 dark:bg-gray-800">
                    <div
                      class="h-1.5 rounded-full transition-all"
                      :class="progressColor(task.progressPercentage)"
                      :style="{ width: `${task.progressPercentage || 0}%` }"
                    ></div>
                  </div>
                  <span class="text-xs font-medium text-gray-600 dark:text-gray-400">
                    {{ task.progressPercentage || 0 }}%
                  </span>
                </div>
              </td>

              <!-- Priority -->
              <td class="px-4 py-3 text-sm">
                <span
                  class="inline-flex items-center gap-1 rounded-full px-2.5 py-1 text-[11px] font-medium"
                  :class="priorityClass(task.priority)"
                >
                  <span class="h-1.5 w-1.5 rounded-full" :class="priorityDotClass(task.priority)"></span>
                  {{ priorityLabel(task.priority) }}
                </span>
              </td>

              <!-- Assignee -->
              <td class="px-4 py-3 text-sm">
                <div v-if="task.assigneeName" class="flex items-center gap-2">
                  <div class="flex h-7 w-7 items-center justify-center rounded-full bg-brand-100 text-xs font-medium text-brand-600 dark:bg-brand-900/30 dark:text-brand-300">
                    {{ task.assigneeName.charAt(0).toUpperCase() }}
                  </div>
                  <div>
                    <div class="text-sm font-medium text-gray-700 dark:text-gray-300">{{ task.assigneeName }}</div>
                    <div class="text-xs text-gray-500 dark:text-gray-400">{{ task.projectName || 'Không có dự án' }}</div>
                  </div>
                </div>
                <span v-else class="text-xs text-gray-400 dark:text-gray-500">Chưa phân công</span>
              </td>

              <!-- Time -->
              <td class="px-4 py-3 text-sm">
                <div class="space-y-1">
                  <div v-if="task.dueDate" class="flex items-center gap-1 text-xs" :class="isOverdue(task.dueDate) ? 'text-rose-600 dark:text-rose-400' : 'text-gray-600 dark:text-gray-400'">
                    <svg class="h-3.5 w-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                    </svg>
                    {{ formatDate(task.dueDate) }}
                  </div>
                  <div v-if="task.estimatedHours" class="flex items-center gap-1 text-xs text-gray-500 dark:text-gray-400">
                    <svg class="h-3.5 w-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                    </svg>
                    {{ task.estimatedHours }}h ước tính
                  </div>
                  <div v-if="task.actualHours" class="flex items-center gap-1 text-xs text-emerald-600 dark:text-emerald-400">
                    <svg class="h-3.5 w-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
                    </svg>
                    {{ task.actualHours }}h thực tế
                  </div>
                </div>
              </td>

              <!-- Actions -->
              <td class="px-4 py-3 text-right text-sm">
                <div class="flex items-center justify-end gap-1">
                  <button
                    v-if="task.status !== 3"
                    class="rounded p-1.5 text-emerald-500 hover:bg-emerald-50 hover:text-emerald-600 dark:hover:bg-emerald-900/20"
                    title="Đánh dấu hoàn thành"
                    @click="complete(task)"
                  >
                    <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                    </svg>
                  </button>
                  <button
                    class="rounded p-1.5 text-brand-500 hover:bg-brand-50 hover:text-brand-600 dark:hover:bg-brand-900/20"
                    title="Chỉnh sửa"
                    @click="edit(task)"
                  >
                    <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                    </svg>
                  </button>
                  <button
                    class="rounded p-1.5 text-rose-500 hover:bg-rose-50 hover:text-rose-600 dark:hover:bg-rose-900/20"
                    title="Xóa"
                    @click="remove(task)"
                  >
                    <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                    </svg>
                  </button>
                </div>
              </td>
            </tr>

            <!-- Empty State -->
            <tr v-if="!isLoading && filteredTasks.length === 0">
              <td colspan="6" class="px-4 py-12 text-center">
                <div class="flex flex-col items-center">
                  <svg class="mb-4 h-12 w-12 text-gray-300 dark:text-gray-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4" />
                  </svg>
                  <p class="text-sm text-gray-500 dark:text-gray-400">Không có công việc nào phù hợp với bộ lọc.</p>
                  <button
                    class="mt-3 text-sm font-medium text-brand-500 hover:text-brand-600"
                    @click="openCreate"
                  >
                    + Tạo công việc mới
                  </button>
                </div>
              </td>
            </tr>

            <!-- Loading State -->
            <tr v-if="isLoading">
              <td colspan="6" class="px-4 py-12 text-center">
                <div class="flex flex-col items-center">
                  <div class="mb-3 h-8 w-8 animate-spin rounded-full border-4 border-brand-500 border-t-transparent"></div>
                  <p class="text-sm text-gray-500 dark:text-gray-400">Đang tải danh sách công việc...</p>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <!-- Pagination Info -->
      <div class="mt-4 flex items-center justify-between text-xs text-gray-500 dark:text-gray-400">
        <div>
          Hiển thị {{ filteredTasks.length }} / {{ tasks.length }} công việc
        </div>
        <div class="flex items-center gap-4">
          <span class="flex items-center gap-1">
            <span class="h-2 w-2 rounded-full bg-purple-500"></span> Recurring
          </span>
          <span class="flex items-center gap-1">
            <span class="h-2 w-2 rounded-full bg-indigo-500"></span> Subtask
          </span>
        </div>
      </div>
    </ComponentCard>

    <!-- Feature Summary -->
    <div class="mt-6 grid grid-cols-1 gap-4 md:grid-cols-3">
      <div class="rounded-xl border border-gray-200 bg-white p-4 dark:border-gray-800 dark:bg-gray-900">
        <h4 class="mb-2 flex items-center gap-2 text-sm font-semibold text-gray-700 dark:text-gray-300">
          <svg class="h-5 w-5 text-brand-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4" />
          </svg>
          Checklist & Subtasks
        </h4>
        <p class="text-xs text-gray-500 dark:text-gray-400">
          Mỗi task có thể chứa checklist items và subtasks. Click vào task để quản lý chi tiết.
        </p>
      </div>
      <div class="rounded-xl border border-gray-200 bg-white p-4 dark:border-gray-800 dark:bg-gray-900">
        <h4 class="mb-2 flex items-center gap-2 text-sm font-semibold text-gray-700 dark:text-gray-300">
          <svg class="h-5 w-5 text-purple-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15.172 7l-6.586 6.586a2 2 0 102.828 2.828l6.414-6.586a4 4 0 00-5.656-5.656l-6.415 6.585a6 6 0 108.486 8.486L20.5 13" />
          </svg>
          Tệp đính kèm
        </h4>
        <p class="text-xs text-gray-500 dark:text-gray-400">
          Upload và quản lý file đính kèm cho mỗi công việc trong trang chi tiết.
        </p>
      </div>
      <div class="rounded-xl border border-gray-200 bg-white p-4 dark:border-gray-800 dark:bg-gray-900">
        <h4 class="mb-2 flex items-center gap-2 text-sm font-semibold text-gray-700 dark:text-gray-300">
          <svg class="h-5 w-5 text-emerald-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
          </svg>
          Lịch sử thay đổi
        </h4>
        <p class="text-xs text-gray-500 dark:text-gray-400">
          Theo dõi mọi thay đổi: ai sửa, sửa gì, khi nào trong task_history.
        </p>
      </div>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, onActivated, ref } from 'vue'
import { useRouter } from 'vue-router'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import { completeTask, deleteTask, getTasks, taskService, type TodoTask } from '@/services/taskService'
import { authService } from '@/services/authService'

interface Category {
  categoryId: number
  categoryName: string
}

const router = useRouter()
const tasks = ref<TodoTask[]>([])
const isLoading = ref(false)
const search = ref('')
const statusFilter = ref<string>('')
const priorityFilter = ref<string>('')
const categoryFilter = ref<string>('')

const categories = ref<Category[]>([
  { categoryId: 1, categoryName: 'Phát triển' },
  { categoryId: 2, categoryName: 'Thiết kế' },
  { categoryId: 3, categoryName: 'Testing' },
  { categoryId: 4, categoryName: 'Nghiên cứu' },
  { categoryId: 5, categoryName: 'Họp/Meeting' },
  { categoryId: 6, categoryName: 'Tài liệu' },
])

const stats = computed(() => ({
  total: tasks.value.length,
  new: tasks.value.filter(t => t.status === 0).length,
  inProgress: tasks.value.filter(t => t.status === 1).length,
  completed: tasks.value.filter(t => t.status === 3).length,
  recurring: tasks.value.filter(t => t.isRecurring).length,
  highPriority: tasks.value.filter(t => t.priority >= 3).length,
}))

const loadTasks = async () => {
  isLoading.value = true
  try {
    const current = authService.getCurrentUser()
    
    if (!current) {
      console.warn('No current user, setting empty tasks')
      tasks.value = []
      return
    }
    
    // Chỉ load tasks của user hiện tại (assignedTo hoặc createdBy)
    console.log('Loading tasks for user:', current.userId)
    const userTasks = await getTasks(current.userId)
    console.log('User tasks loaded:', userTasks.length, 'tasks')
    tasks.value = userTasks || []
  } catch (error) {
    console.error('Error loading tasks:', error)
    console.error('Error details:', error instanceof Error ? error.message : error)
    tasks.value = []
  } finally {
    isLoading.value = false
    console.log('Final tasks count:', tasks.value.length)
  }
}

const filteredTasks = computed(() => {
  console.log('Filtering tasks. Total tasks:', tasks.value.length)
  console.log('Filters - search:', search.value, 'status:', statusFilter.value, 'priority:', priorityFilter.value, 'category:', categoryFilter.value)
  
  const keyword = search.value.toLowerCase().trim()
  const filtered = tasks.value.filter((t) => {
    const matchSearch =
      !keyword ||
      t.title.toLowerCase().includes(keyword) ||
      (t.projectName || '').toLowerCase().includes(keyword) ||
      (t.assigneeName || '').toLowerCase().includes(keyword) ||
      (t.tags || '').toLowerCase().includes(keyword)

    const matchStatus = !statusFilter.value || String(t.status) === statusFilter.value
    const matchPriority = !priorityFilter.value || String(t.priority) === priorityFilter.value
    const matchCategory = !categoryFilter.value || String(t.categoryId) === categoryFilter.value

    const matches = matchSearch && matchStatus && matchPriority && matchCategory
    
    if (!matches && tasks.value.length > 0) {
      console.log('Task filtered out:', t.taskId, t.title, {
        matchSearch,
        matchStatus,
        matchPriority,
        matchCategory,
        status: t.status,
        priority: t.priority,
        categoryId: t.categoryId
      })
    }

    return matches
  })
  
  console.log('Filtered tasks count:', filtered.length)
  return filtered
})

const parseTags = (tags?: string) => {
  if (!tags) return []
  return tags.split(',').map(t => t.trim()).filter(t => t)
}

const statusLabel = (status: number) => {
  const labels: Record<number, string> = {
    0: 'Mới',
    1: 'Đang làm',
    2: 'Đang review',
    3: 'Hoàn thành',
    4: 'Tạm hoãn',
    5: 'Hủy',
  }
  return labels[status] || 'Không xác định'
}

const statusClass = (status: number) => {
  const classes: Record<number, string> = {
    0: 'bg-blue-50 text-blue-600 dark:bg-blue-900/30 dark:text-blue-300',
    1: 'bg-amber-50 text-amber-600 dark:bg-amber-900/30 dark:text-amber-300',
    2: 'bg-indigo-50 text-indigo-600 dark:bg-indigo-900/30 dark:text-indigo-300',
    3: 'bg-emerald-50 text-emerald-600 dark:bg-emerald-900/30 dark:text-emerald-300',
    4: 'bg-gray-100 text-gray-600 dark:bg-gray-800 dark:text-gray-300',
    5: 'bg-rose-50 text-rose-600 dark:bg-rose-900/30 dark:text-rose-300',
  }
  return classes[status] || ''
}

const priorityLabel = (priority: number) => {
  const labels: Record<number, string> = {
    1: 'Thấp',
    2: 'Trung bình',
    3: 'Cao',
    4: 'Khẩn cấp',
  }
  return labels[priority] || 'Thấp'
}

const priorityClass = (priority: number) => {
  const classes: Record<number, string> = {
    1: 'bg-sky-50 text-sky-600 dark:bg-sky-900/30 dark:text-sky-300',
    2: 'bg-amber-50 text-amber-600 dark:bg-amber-900/30 dark:text-amber-300',
    3: 'bg-rose-50 text-rose-600 dark:bg-rose-900/30 dark:text-rose-300',
    4: 'bg-red-100 text-red-700 dark:bg-red-900/40 dark:text-red-300',
  }
  return classes[priority] || classes[1]
}

const priorityDotClass = (priority: number) => {
  const classes: Record<number, string> = {
    1: 'bg-sky-500',
    2: 'bg-amber-500',
    3: 'bg-rose-500',
    4: 'bg-red-600',
  }
  return classes[priority] || classes[1]
}

const progressColor = (progress: number) => {
  if (progress >= 100) return 'bg-emerald-500'
  if (progress >= 70) return 'bg-blue-500'
  if (progress >= 30) return 'bg-amber-500'
  return 'bg-gray-400'
}

const formatDate = (dateStr?: string) => {
  if (!dateStr) return ''
  return new Date(dateStr).toLocaleDateString('vi-VN')
}

const isOverdue = (dateStr?: string) => {
  if (!dateStr) return false
  return new Date(dateStr) < new Date()
}

const openCreate = () => {
  router.push('/tasks/0')
}

const edit = (task: TodoTask) => {
  router.push(`/tasks/${task.taskId}`)
}

const complete = async (task: TodoTask) => {
  const current = authService.getCurrentUser()
  if (!current) return
  await completeTask(task.taskId, current.userId)
  await loadTasks()
}

const remove = async (task: TodoTask) => {
  if (!window.confirm('Bạn có chắc muốn xóa công việc này?')) return
  await deleteTask(task.taskId)
  await loadTasks()
}

onMounted(() => {
  loadTasks()
})

onActivated(() => {
  // Reload tasks when navigating back to this page
  loadTasks()
})
</script>
