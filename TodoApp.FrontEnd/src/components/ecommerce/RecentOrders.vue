<template>
  <div
    class="overflow-hidden rounded-2xl border border-gray-200 bg-white px-4 pb-3 pt-4 dark:border-gray-800 dark:bg-white/[0.03] sm:px-6"
  >
    <div class="flex flex-col gap-2 mb-4 sm:flex-row sm:items-center sm:justify-between">
      <div>
        <h3 class="text-lg font-semibold text-gray-800 dark:text-white/90">Recent Tasks</h3>
      </div>
    </div>

    <div class="max-w-full overflow-x-auto custom-scrollbar">
      <table class="min-w-full">
        <thead>
          <tr class="border-t border-gray-100 dark:border-gray-800">
            <th class="py-3 text-left">
              <p class="font-medium text-gray-500 text-theme-xs dark:text-gray-400">Task</p>
            </th>
            <th class="py-3 text-left">
              <p class="font-medium text-gray-500 text-theme-xs dark:text-gray-400">Priority</p>
            </th>
            <th class="py-3 text-left">
              <p class="font-medium text-gray-500 text-theme-xs dark:text-gray-400">Due Date</p>
            </th>
            <th class="py-3 text-left">
              <p class="font-medium text-gray-500 text-theme-xs dark:text-gray-400">Status</p>
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="loading" class="border-t border-gray-100 dark:border-gray-800">
            <td colspan="4" class="py-8 text-center text-gray-500 dark:text-gray-400">
              Loading tasks...
            </td>
          </tr>
          <tr v-else-if="tasks.length === 0" class="border-t border-gray-100 dark:border-gray-800">
            <td colspan="4" class="py-8 text-center text-gray-500 dark:text-gray-400">
              No tasks found
            </td>
          </tr>
          <tr
            v-else
            v-for="task in tasks"
            :key="task.taskId"
            class="border-t border-gray-100 dark:border-gray-800"
          >
            <td class="py-3">
              <div>
                <p class="font-medium text-gray-800 text-theme-sm dark:text-white/90">
                  {{ task.title }}
                </p>
                <span v-if="task.description" class="text-gray-500 text-theme-xs dark:text-gray-400">
                  {{ task.description?.substring(0, 50) }}{{ task.description?.length > 50 ? '...' : '' }}
                </span>
              </div>
            </td>
            <td class="py-3 whitespace-nowrap">
              <p class="text-gray-500 text-theme-sm dark:text-gray-400">
                {{ getPriorityText(task.priority) }}
              </p>
            </td>
            <td class="py-3 whitespace-nowrap">
              <p class="text-gray-500 text-theme-sm dark:text-gray-400">
                {{ task.dueDate ? new Date(task.dueDate).toLocaleDateString() : '-' }}
              </p>
            </td>
            <td class="py-3 whitespace-nowrap">
              <span
                :class="['rounded-full px-2 py-0.5 text-theme-xs font-medium', getStatusInfo(task.status).class]"
              >
                {{ getStatusInfo(task.status).text }}
              </span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { getTasks } from '@/services/taskService'

const loading = ref(true)
const allTasks = ref([])

const tasks = computed(() => {
  return allTasks.value
    .sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt))
    .slice(0, 5)
})

const getStatusInfo = (status) => {
  const statusMap = {
    0: { text: 'Pending', class: 'bg-warning-50 text-warning-600 dark:bg-warning-500/15 dark:text-orange-400' },
    1: { text: 'In Progress', class: 'bg-brand-50 text-brand-600 dark:bg-brand-500/15 dark:text-brand-500' },
    2: { text: 'Completed', class: 'bg-success-50 text-success-600 dark:bg-success-500/15 dark:text-success-500' },
  }
  return statusMap[status] || statusMap[0]
}

const getPriorityText = (priority) => {
  const priorityMap = { 0: 'Low', 1: 'Medium', 2: 'High', 3: 'Critical' }
  return priorityMap[priority] || 'Low'
}

onMounted(async () => {
  try {
    const userStr = localStorage.getItem('user')
    if (!userStr) {
      loading.value = false
      return
    }
    const user = JSON.parse(userStr)
    if (user && user.userId) {
      allTasks.value = await getTasks(user.userId)
    }
  } catch (error) {
    console.error('Failed to load tasks:', error)
    allTasks.value = []
  } finally {
    loading.value = false
  }
})
</script>
