<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Danh sách công việc</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Quản lý và theo dõi công việc</p>
        </div>
        <button
          @click="showCreateModal = true"
          class="inline-flex items-center px-4 py-2 text-sm font-medium text-white bg-gradient-to-r from-blue-600 to-blue-700 rounded-lg hover:from-blue-700 hover:to-blue-800 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 shadow-lg hover:shadow-xl transition-all duration-200"
        >
          <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
          </svg>
          Tạo công việc mới
        </button>
      </div>

      <!-- Filters and Search -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-4">
        <div class="flex flex-col lg:flex-row gap-4">
          <!-- Search -->
          <div class="flex-1">
            <div class="relative">
              <div class="absolute inset-y-0 left-0 flex items-center pl-3 pointer-events-none">
                <svg class="w-5 h-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
                </svg>
              </div>
              <input
                v-model="searchQuery"
                type="text"
                placeholder="Tìm kiếm công việc..."
                class="block w-full pl-10 pr-3 py-2 border border-gray-300 rounded-lg bg-gray-50 text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:placeholder-gray-400 dark:text-white"
              />
            </div>
          </div>

          <!-- Status Filter -->
          <select
            v-model="statusFilter"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả trạng thái</option>
            <option value="0">Chưa bắt đầu</option>
            <option value="1">Đang làm</option>
            <option value="2">Hoàn thành</option>
          </select>

          <!-- Priority Filter -->
          <select
            v-model="priorityFilter"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
          >
            <option value="">Tất cả mức độ</option>
            <option value="1">Thấp</option>
            <option value="2">Trung bình</option>
            <option value="3">Cao</option>
            <option value="4">Khẩn cấp</option>
          </select>
        </div>
      </div>

      <!-- Tasks Grid -->
      <div v-if="loading" class="flex items-center justify-center py-12">
        <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>

      <div v-else-if="filteredTasks.length === 0" class="text-center py-12">
        <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2" />
        </svg>
        <h3 class="mt-2 text-sm font-medium text-gray-900 dark:text-white">Không có công việc</h3>
        <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Bắt đầu bằng cách tạo công việc mới</p>
      </div>

      <div v-else class="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
        <div
          v-for="task in filteredTasks"
          :key="task.taskId"
          @click="viewTask(task.taskId)"
          class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6 cursor-pointer hover:shadow-xl transition-all duration-200 border border-gray-200 dark:border-gray-700 hover:border-blue-300 dark:hover:border-blue-600"
        >
          <!-- Task Header -->
          <div class="flex items-start justify-between mb-4">
            <div class="flex-1">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white mb-1 line-clamp-2">{{ task.title }}</h3>
              <p v-if="task.description" class="text-sm text-gray-500 dark:text-gray-400 line-clamp-2">{{ task.description }}</p>
            </div>
            <div class="ml-2">
              <span
                :class="{
                  'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200': task.priority === 4,
                  'bg-orange-100 text-orange-800 dark:bg-orange-900 dark:text-orange-200': task.priority === 3,
                  'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': task.priority === 2,
                  'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200': task.priority === 1,
                }"
                class="px-2 py-1 text-xs font-medium rounded-full"
              >
                {{ getPriorityLabel(task.priority) }}
              </span>
            </div>
          </div>

          <!-- Status Badge -->
          <div class="mb-4">
            <span
              :class="{
                'bg-gray-100 text-gray-800 dark:bg-gray-700 dark:text-gray-300': task.status === 0,
                'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': task.status === 1,
                'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200': task.status === 2,
              }"
              class="inline-flex items-center px-3 py-1 rounded-full text-xs font-medium"
            >
              <span
                :class="{
                  'bg-gray-400': task.status === 0,
                  'bg-yellow-400': task.status === 1,
                  'bg-green-400': task.status === 2,
                }"
                class="w-2 h-2 rounded-full mr-2"
              ></span>
              {{ getStatusLabel(task.status) }}
            </span>
          </div>

          <!-- Progress Bar -->
          <div v-if="task.status === 1" class="mb-4">
            <div class="flex items-center justify-between mb-1">
              <span class="text-xs font-medium text-gray-700 dark:text-gray-300">Tiến độ</span>
              <span class="text-xs font-semibold text-gray-900 dark:text-white">{{ task.progressPercentage || 0 }}%</span>
            </div>
            <div class="w-full bg-gray-200 rounded-full h-2 dark:bg-gray-700">
              <div
                class="bg-gradient-to-r from-blue-500 to-blue-600 h-2 rounded-full transition-all duration-300"
                :style="{ width: (task.progressPercentage || 0) + '%' }"
              ></div>
            </div>
          </div>

          <!-- Task Info -->
          <div class="space-y-2 text-sm text-gray-600 dark:text-gray-400">
            <div v-if="task.projectName" class="flex items-center">
              <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" />
              </svg>
              {{ task.projectName }}
            </div>
            <div v-if="task.dueDate" class="flex items-center">
              <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
              </svg>
              {{ formatDate(task.dueDate) }}
            </div>
            <div v-if="task.assigneeName" class="flex items-center">
              <svg class="w-4 h-4 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
              </svg>
              {{ task.assigneeName }}
            </div>
          </div>

          <!-- Actions -->
          <div class="mt-4 pt-4 border-t border-gray-200 dark:border-gray-700 flex items-center justify-end space-x-2">
            <button
              v-if="task.status !== 2"
              @click.stop="completeTask(task.taskId)"
              class="px-3 py-1.5 text-xs font-medium text-green-700 bg-green-50 rounded-lg hover:bg-green-100 dark:bg-green-900 dark:text-green-200 dark:hover:bg-green-800 transition-colors"
            >
              Hoàn thành
            </button>
            <button
              @click.stop="editTask(task)"
              class="px-3 py-1.5 text-xs font-medium text-blue-700 bg-blue-50 rounded-lg hover:bg-blue-100 dark:bg-blue-900 dark:text-blue-200 dark:hover:bg-blue-800 transition-colors"
            >
              Chỉnh sửa
            </button>
            <button
              @click.stop="deleteTask(task.taskId)"
              class="px-3 py-1.5 text-xs font-medium text-red-700 bg-red-50 rounded-lg hover:bg-red-100 dark:bg-red-900 dark:text-red-200 dark:hover:bg-red-800 transition-colors"
            >
              Xóa
            </button>
          </div>
        </div>
      </div>

      <!-- Create Task Modal -->
      <div
        v-if="showCreateModal"
        class="fixed inset-0 z-50 overflow-y-auto"
        @click.self="showCreateModal = false"
      >
        <div class="flex items-center justify-center min-h-screen px-4 pt-4 pb-20 text-center sm:block sm:p-0">
          <div class="fixed inset-0 transition-opacity bg-gray-500 bg-opacity-75" @click="showCreateModal = false"></div>
          <div class="inline-block align-bottom bg-white dark:bg-gray-800 rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-lg sm:w-full">
            <div class="px-6 py-4 border-b border-gray-200 dark:border-gray-700">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Tạo công việc mới</h3>
            </div>
            <form @submit.prevent="handleCreateTask" class="px-6 py-4 space-y-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Tiêu đề *</label>
                <input
                  v-model="newTask.title"
                  type="text"
                  required
                  class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                />
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Mô tả</label>
                <textarea
                  v-model="newTask.description"
                  rows="3"
                  class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                ></textarea>
              </div>
              <div class="grid grid-cols-2 gap-4">
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Mức độ ưu tiên</label>
                  <select
                    v-model="newTask.priority"
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  >
                    <option :value="1">Thấp</option>
                    <option :value="2">Trung bình</option>
                    <option :value="3">Cao</option>
                    <option :value="4">Khẩn cấp</option>
                  </select>
                </div>
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Hạn chót</label>
                  <input
                    v-model="newTask.dueDate"
                    type="date"
                    class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                  />
                </div>
              </div>
              <div class="flex justify-end space-x-3 pt-4">
                <button
                  type="button"
                  @click="showCreateModal = false"
                  class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-700 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-600"
                >
                  Hủy
                </button>
                <button
                  type="submit"
                  :disabled="creating"
                  class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 disabled:opacity-50"
                >
                  {{ creating ? 'Đang tạo...' : 'Tạo công việc' }}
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
import { useRouter } from 'vue-router'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { taskService, type TodoTask, type CreateTaskRequest } from '@/services/taskService'
import { getCurrentUserId, isAdmin } from '@/utils/auth'

const router = useRouter()
const loading = ref(false)
const creating = ref(false)
const tasks = ref<TodoTask[]>([])
const searchQuery = ref('')
const statusFilter = ref('')
const priorityFilter = ref('')
const showCreateModal = ref(false)
const newTask = ref<CreateTaskRequest>({
  title: '',
  description: '',
  priority: 2,
  dueDate: '',
})

const filteredTasks = computed(() => {
  let result = tasks.value

  if (searchQuery.value) {
    const query = searchQuery.value.toLowerCase()
    result = result.filter(
      (task) =>
        task.title.toLowerCase().includes(query) ||
        task.description?.toLowerCase().includes(query)
    )
  }

  if (statusFilter.value !== '') {
    result = result.filter((task) => task.status === parseInt(statusFilter.value))
  }

  if (priorityFilter.value !== '') {
    result = result.filter((task) => task.priority === parseInt(priorityFilter.value))
  }

  return result
})

const getStatusLabel = (status: number) => {
  const labels: Record<number, string> = {
    0: 'Chưa bắt đầu',
    1: 'Đang làm',
    2: 'Hoàn thành',
  }
  return labels[status] || 'Không xác định'
}

const getPriorityLabel = (priority: number) => {
  const labels: Record<number, string> = {
    1: 'Thấp',
    2: 'Trung bình',
    3: 'Cao',
    4: 'Khẩn cấp',
  }
  return labels[priority] || 'Không xác định'
}

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })
}

const loadTasks = async () => {
  loading.value = true
  try {
    const userId = getCurrentUserId()
    if (!userId) return

    // Kiểm tra xem user có phải admin không
    const userIsAdmin = await isAdmin()
    
    // Nếu là admin, lấy tất cả tasks của tất cả users
    // Nếu không phải admin, chỉ lấy tasks của user hiện tại
    const response = userIsAdmin 
      ? await taskService.getAllTasks()
      : await taskService.getTasksByUserId(userId)
    
    tasks.value = response.data || []
  } catch (error) {
    console.error('Error loading tasks:', error)
  } finally {
    loading.value = false
  }
}

const handleCreateTask = async () => {
  creating.value = true
  try {
    const userId = getCurrentUserId()
    if (userId) {
      await taskService.createTask(newTask.value, userId)
      showCreateModal.value = false
      newTask.value = { title: '', description: '', priority: 2, dueDate: '' }
      await loadTasks()
    }
  } catch (error) {
    console.error('Error creating task:', error)
    alert('Có lỗi xảy ra khi tạo công việc')
  } finally {
    creating.value = false
  }
}

const viewTask = (taskId: number) => {
  router.push(`/tasks/${taskId}`)
}

const editTask = (task: TodoTask) => {
  // TODO: Implement edit functionality
  console.log('Edit task:', task)
}

const completeTask = async (taskId: number) => {
  try {
    const userId = getCurrentUserId()
    if (userId) {
      await taskService.completeTask(taskId, userId)
      await loadTasks()
    }
  } catch (error) {
    console.error('Error completing task:', error)
  }
}

const deleteTask = async (taskId: number) => {
  if (confirm('Bạn có chắc chắn muốn xóa công việc này?')) {
    try {
      await taskService.deleteTask(taskId)
      await loadTasks()
    } catch (error) {
      console.error('Error deleting task:', error)
    }
  }
}

onMounted(() => {
  loadTasks()
})
</script>
