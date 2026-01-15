<template>
  <AdminLayout>
    <PageBreadcrumb
      title="Dashboard"
      subtitle="Tổng quan công việc hôm nay, việc sắp tới và ưu tiên cao"
    />

    <div class="grid grid-cols-1 gap-6 xl:grid-cols-3">
      <!-- Việc cần làm hôm nay -->
      <ComponentCard
        class="xl:col-span-2"
        title="Việc cần làm hôm nay"
        subtitle="Task có deadline là hôm nay"
      >
        <div class="mb-3 flex items-center justify-between gap-2 text-xs text-gray-500 dark:text-gray-400">
          <span>Ưu tiên: 🔴 Cao · 🟡 Trung bình · 🟢 Thấp</span>
          <button
            type="button"
            class="inline-flex items-center rounded-md bg-brand-500 px-3 py-1.5 text-xs font-medium text-white hover:bg-brand-600"
            @click="goCreateTask"
          >
            + Thêm task mới
          </button>
        </div>
        <div v-if="isLoading" class="py-6 text-center text-sm text-gray-500 dark:text-gray-400">
          Đang tải danh sách công việc...
        </div>
        <ul v-else class="space-y-2">
          <li
            v-for="task in todayTasks"
            :key="task.taskId"
            class="flex items-start justify-between gap-3 rounded-lg border border-gray-100 bg-white p-3 text-sm shadow-xs dark:border-gray-800 dark:bg-gray-900"
          >
            <div class="flex-1">
              <div class="flex items-center gap-2">
                <button
                  class="h-4 w-4 rounded-full border border-gray-300 text-[10px] text-gray-500 hover:bg-emerald-500 hover:text-white dark:border-gray-700"
                  :title="'Đánh dấu hoàn thành'"
                  @click="markDone(task)"
                >
                  ✓
                </button>
                <router-link
                  :to="`/tasks/${task.taskId}`"
                  class="font-medium text-gray-900 hover:text-brand-500 dark:text-white/90"
                >
                  {{ task.title }}
                </router-link>
              </div>
              <div class="mt-1 flex flex-wrap items-center gap-2 text-xs text-gray-500 dark:text-gray-400">
                <span :class="priorityChipClass(task.priority)">
                  {{ priorityLabel(task.priority) }}
                </span>
                <span class="rounded-full bg-gray-100 px-2 py-0.5 dark:bg-gray-800">
                  Trạng thái: {{ statusLabel(task.status) }}
                </span>
                <span v-if="task.projectName" class="rounded-full bg-sky-50 px-2 py-0.5 text-sky-600 dark:bg-sky-900/30 dark:text-sky-300">
                  {{ task.projectName }}
                </span>
              </div>
            </div>
            <div class="text-xs text-right text-gray-500 dark:text-gray-400">
              <div>Hôm nay</div>
              <div v-if="task.estimatedHours">
                Ước tính: {{ task.estimatedHours }}h
              </div>
            </div>
          </li>
          <li v-if="!todayTasks.length" class="py-4 text-center text-sm text-gray-500 dark:text-gray-400">
            Hôm nay chưa có công việc nào. Hãy tạo một task mới!
          </li>
        </ul>
      </ComponentCard>

      <!-- Việc sắp tới + Nhắc nhở nhanh -->
      <div class="space-y-6">
        <ComponentCard title="Việc sắp tới" subtitle="Trong 3–7 ngày tới">
          <ul class="space-y-2 text-sm">
            <li
              v-for="task in upcomingTasks"
              :key="task.taskId"
              class="flex items-center justify-between gap-2 rounded-lg border border-gray-100 bg-white px-3 py-2 dark:border-gray-800 dark:bg-gray-900"
            >
              <div class="flex-1">
                <router-link
                  :to="`/tasks/${task.taskId}`"
                  class="block truncate text-sm font-medium text-gray-900 hover:text-brand-500 dark:text-white/90"
                >
                  {{ task.title }}
                </router-link>
                <div class="text-xs text-gray-500 dark:text-gray-400">
                  Hạn: {{ formatDate(task.dueDate) }}
                </div>
              </div>
              <span class="text-xs text-gray-400">
                {{ priorityShort(task.priority) }}
              </span>
            </li>
            <li v-if="!upcomingTasks.length" class="py-2 text-center text-xs text-gray-500 dark:text-gray-400">
              Không có task nào trong 7 ngày tới.
            </li>
          </ul>
        </ComponentCard>

        <ComponentCard title="Nhắc nhở nhanh" subtitle="Quá hạn & sắp đến giờ">
          <ul class="space-y-2 text-sm">
            <li
              v-for="task in overdueTasks"
              :key="task.taskId"
              class="flex items-center justify-between gap-2 rounded-lg border border-rose-100 bg-rose-50 px-3 py-2 text-rose-700 dark:border-rose-900/50 dark:bg-rose-950/40 dark:text-rose-200"
            >
              <div class="flex-1">
                <router-link
                  :to="`/tasks/${task.taskId}`"
                  class="block truncate text-sm font-medium underline-offset-2 hover:underline"
                >
                  {{ task.title }}
                </router-link>
                <div class="text-xs">
                  Quá hạn: {{ formatDate(task.dueDate) }}
                </div>
              </div>
              <span class="text-xs font-semibold">QUÁ HẠN</span>
            </li>
            <li v-if="!overdueTasks.length" class="py-2 text-center text-xs text-gray-500 dark:text-gray-400">
              Không có task quá hạn. Tuyệt vời!
            </li>
          </ul>
        </ComponentCard>
      </div>
    </div>

    <!-- Tất cả tasks (nếu không có trong các section khác) -->
    <div v-if="tasks.length > 0 && todayTasks.length === 0 && upcomingTasks.length === 0 && overdueTasks.length === 0 && importantTasks.length === 0" class="mt-6">
      <ComponentCard title="Tất cả công việc" subtitle="Danh sách tất cả tasks của bạn">
        <ul class="space-y-2 text-sm">
          <li
            v-for="task in tasks"
            :key="task.taskId"
            class="flex items-center justify-between gap-3 rounded-lg border border-gray-100 bg-white px-3 py-2 dark:border-gray-800 dark:bg-gray-900"
          >
            <div class="flex-1">
              <router-link
                :to="`/tasks/${task.taskId}`"
                class="block truncate text-sm font-medium text-gray-900 hover:text-brand-500 dark:text-white/90"
              >
                {{ task.title }}
              </router-link>
              <div class="text-xs text-gray-500 dark:text-gray-400">
                <span>Status: {{ statusLabel(task.status) }}</span>
                <span class="ml-2">Priority: {{ priorityLabel(task.priority) }}</span>
                <span v-if="task.dueDate" class="ml-2">Due: {{ formatDate(task.dueDate) }}</span>
                <span v-else class="ml-2 text-amber-600">Không có deadline</span>
              </div>
            </div>
          </li>
        </ul>
      </ComponentCard>
    </div>

    <!-- Tiến độ tổng quan + Việc ưu tiên cao -->
    <div class="mt-6 grid grid-cols-1 gap-6 lg:grid-cols-3">
      <ComponentCard title="Tiến độ tổng quan" subtitle="Hôm nay / tuần này">
        <div class="space-y-4 text-sm">
          <div class="grid grid-cols-3 gap-3 text-center">
            <div>
              <div class="text-xs text-gray-500 dark:text-gray-400">Chưa làm</div>
              <div class="mt-1 text-lg font-semibold text-gray-900 dark:text-white">
                {{ summary.notStarted }}
              </div>
            </div>
            <div>
              <div class="text-xs text-gray-500 dark:text-gray-400">Đang làm</div>
              <div class="mt-1 text-lg font-semibold text-amber-500">
                {{ summary.inProgress }}
              </div>
            </div>
            <div>
              <div class="text-xs text-gray-500 dark:text-gray-400">Đã xong</div>
              <div class="mt-1 text-lg font-semibold text-emerald-500">
                {{ summary.done }}
              </div>
            </div>
          </div>
          <div class="space-y-2">
            <div class="flex items-center justify-between text-xs text-gray-500 dark:text-gray-400">
              <span>% hoàn thành hôm nay</span>
              <span class="font-semibold text-emerald-500">
                {{ summary.todayCompletePercent }}%
              </span>
            </div>
            <div class="h-2 w-full rounded-full bg-gray-100 dark:bg-gray-800">
              <div
                class="h-2 rounded-full bg-emerald-500"
                :style="{ width: `${summary.todayCompletePercent}%` }"
              ></div>
            </div>
          </div>
        </div>
      </ComponentCard>

      <ComponentCard class="lg:col-span-2" title="Việc quan trọng / ưu tiên cao" subtitle="Không để việc quan trọng bị chìm">
        <ul class="space-y-2 text-sm">
          <li
            v-for="task in importantTasks"
            :key="task.taskId"
            class="flex items-center justify-between gap-3 rounded-lg border border-amber-100 bg-amber-50 px-3 py-2 text-amber-800 dark:border-amber-900/50 dark:bg-amber-950/40 dark:text-amber-200"
          >
            <div class="flex-1">
              <router-link
                :to="`/tasks/${task.taskId}`"
                class="block truncate text-sm font-medium underline-offset-2 hover:underline"
              >
                {{ task.title }}
              </router-link>
              <div class="text-xs">
                Hạn: {{ task.dueDate ? formatDate(task.dueDate) : 'Chưa đặt hạn' }}
              </div>
            </div>
            <div class="text-right text-xs">
              <div>⭐ Ưu tiên cao</div>
              <button
                type="button"
                class="mt-1 rounded-md bg-white/10 px-2 py-1 text-[11px] font-semibold hover:bg-white/20"
                @click="markInProgress(task)"
              >
                Đánh dấu đang làm
              </button>
            </div>
          </li>
          <li v-if="!importantTasks.length" class="py-2 text-center text-xs text-gray-500 dark:text-gray-400">
            Chưa có task ưu tiên cao. Hãy đánh dấu những việc quan trọng nhất của bạn.
          </li>
        </ul>
      </ComponentCard>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import { authService } from '@/services/authService'
import { completeTask, getTasks, updateTask, type TodoTask } from '@/services/taskService'

const router = useRouter()
const tasks = ref<TodoTask[]>([])
const isLoading = ref(false)

const loadTasks = async () => {
  const current = authService.getCurrentUser()
  if (!current) return
  isLoading.value = true
  try {
    // Load all tasks from database
    const { taskService } = await import('@/services/taskService')
    const allTasksResponse = await taskService.getAllTasks()
    
    if (allTasksResponse.data && Array.isArray(allTasksResponse.data)) {
      // Filter tasks for current user (assigned to or created by)
      const allTasks = allTasksResponse.data
      tasks.value = allTasks.filter(
        t => t.assignedTo === current.userId || t.createdBy === current.userId
      )
    } else {
      // Fallback: load user-specific tasks
      tasks.value = await getTasks(current.userId)
    }
  } catch (error) {
    console.error('Dashboard: Error loading tasks:', error)
    // Fallback to user-specific tasks
    try {
      tasks.value = await getTasks(current.userId)
    } catch (e) {
      console.error('Dashboard: Error in fallback:', e)
      tasks.value = []
    }
  } finally {
    isLoading.value = false
  }
}

const today = computed(() => {
  const d = new Date()
  d.setHours(0, 0, 0, 0)
  return d
})

const isSameDay = (dateStr?: string | null) => {
  if (!dateStr) return false
  const d = new Date(dateStr)
  d.setHours(0, 0, 0, 0)
  return d.getTime() === today.value.getTime()
}

const isBetweenNextDays = (dateStr?: string | null, minDays = 1, maxDays = 7) => {
  if (!dateStr) return false
  const d = new Date(dateStr)
  d.setHours(0, 0, 0, 0)
  const diff = (d.getTime() - today.value.getTime()) / (1000 * 60 * 60 * 24)
  return diff >= minDays && diff <= maxDays
}

const isPast = (dateStr?: string | null) => {
  if (!dateStr) return false
  const d = new Date(dateStr)
  d.setHours(0, 0, 0, 0)
  return d.getTime() < today.value.getTime()
}

const todayTasks = computed(() => {
  // Logic "Việc hôm nay":
  // 1. Tasks có dueDate là hôm nay
  // 2. Tasks quá hạn nhưng chưa hoàn thành (để người dùng biết cần làm ngay)
  // 3. Tasks không có dueDate nhưng đang làm (có thể là việc cần làm hôm nay)
  return tasks.value.filter((t) => {
    // Task có dueDate là hôm nay
    if (isSameDay(t.dueDate)) return true
    
    // Task quá hạn nhưng chưa hoàn thành (status != 3) - cần làm ngay
    if (isPast(t.dueDate) && t.dueDate && t.status !== 3 && t.status !== 5) return true
    
    // Task không có dueDate nhưng đang làm (status = 1) - có thể là việc cần làm hôm nay
    if (!t.dueDate && t.status === 1) return true
    
    return false
  })
})

const upcomingTasks = computed(() => {
  return tasks.value
    .filter((t) => isBetweenNextDays(t.dueDate, 1, 7))
    .sort((a, b) => (a.dueDate || '').localeCompare(b.dueDate || ''))
    .slice(0, 10)
})

const overdueTasks = computed(() => {
  return tasks.value.filter((t) => isPast(t.dueDate) && t.status !== 3 && t.status !== 5)
})

const importantTasks = computed(() => {
  return tasks.value.filter((t) => t.priority >= 3).slice(0, 10)
})

const summary = computed(() => {
  const notStarted = tasks.value.filter((t) => t.status === 0).length
  const inProgress = tasks.value.filter((t) => t.status === 1).length
  const done = tasks.value.filter((t) => t.status === 3).length

  const todayTotal = todayTasks.value.length
  const todayDone = todayTasks.value.filter((t) => t.status === 3).length
  const todayCompletePercent = todayTotal ? Math.round((todayDone / todayTotal) * 100) : 0

  return {
    notStarted,
    inProgress,
    done,
    todayCompletePercent,
  }
})

const priorityLabel = (priority: number) => {
  switch (priority) {
    case 3:
      return '🔴 Ưu tiên cao'
    case 2:
      return '🟡 Ưu tiên trung bình'
    default:
      return '🟢 Ưu tiên thấp'
  }
}

const priorityShort = (priority: number) => {
  switch (priority) {
    case 3:
      return 'Cao'
    case 2:
      return 'TB'
    default:
      return 'Thấp'
  }
}

const priorityChipClass = (priority: number) => {
  switch (priority) {
    case 3:
      return 'rounded-full bg-rose-50 px-2 py-0.5 text-xs font-medium text-rose-600 dark:bg-rose-900/40 dark:text-rose-200'
    case 2:
      return 'rounded-full bg-amber-50 px-2 py-0.5 text-xs font-medium text-amber-600 dark:bg-amber-900/40 dark:text-amber-200'
    default:
      return 'rounded-full bg-emerald-50 px-2 py-0.5 text-xs font-medium text-emerald-600 dark:bg-emerald-900/40 dark:text-emerald-200'
  }
}

const statusLabel = (status: number) => {
  switch (status) {
    case 0:
      return 'Mới'
    case 1:
      return 'Đang làm'
    case 2:
      return 'Đang review'
    case 3:
      return 'Hoàn thành'
    case 4:
      return 'Tạm hoãn'
    case 5:
      return 'Hủy'
    default:
      return 'Chưa làm'
  }
}

const formatDate = (dateStr?: string | null) => {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  return d.toLocaleDateString('vi-VN', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  })
}

const goCreateTask = () => {
  router.push('/tasks/0')
}

const markDone = async (task: TodoTask) => {
  const current = authService.getCurrentUser()
  if (!current) return
  try {
    await completeTask(task.taskId, current.userId)
    await loadTasks()
  } catch (error) {
    console.error('Error marking task as done:', error)
  }
}

const markInProgress = async (task: TodoTask) => {
  try {
    await updateTask(task.taskId, { status: 1 })
    await loadTasks()
  } catch (error) {
    console.error('Error marking task as in progress:', error)
  }
}

onMounted(() => {
  loadTasks()
})
</script>

