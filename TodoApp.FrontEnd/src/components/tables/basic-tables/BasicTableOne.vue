<template>
  <div
    class="overflow-hidden rounded-xl border border-gray-200 bg-white dark:border-gray-800 dark:bg-white/[0.03]"
  >
    <div class="max-w-full overflow-x-auto custom-scrollbar">
      <table class="min-w-full">
        <thead>
          <tr class="border-b border-gray-200 dark:border-gray-700">
            <th class="px-5 py-3 text-left w-3/11 sm:px-6">
              <p class="font-medium text-gray-500 text-theme-xs dark:text-gray-400">Project Name</p>
            </th>
            <th class="px-5 py-3 text-left w-2/11 sm:px-6">
              <p class="font-medium text-gray-500 text-theme-xs dark:text-gray-400">Description</p>
            </th>
            <th class="px-5 py-3 text-left w-2/11 sm:px-6">
              <p class="font-medium text-gray-500 text-theme-xs dark:text-gray-400">Start Date</p>
            </th>
            <th class="px-5 py-3 text-left w-2/11 sm:px-6">
              <p class="font-medium text-gray-500 text-theme-xs dark:text-gray-400">End Date</p>
            </th>
            <th class="px-5 py-3 text-left w-2/11 sm:px-6">
              <p class="font-medium text-gray-500 text-theme-xs dark:text-gray-400">Status</p>
            </th>
          </tr>
        </thead>
        <tbody class="divide-y divide-gray-200 dark:divide-gray-700">
          <tr v-if="loading" class="border-t border-gray-100 dark:border-gray-800">
            <td colspan="5" class="px-5 py-8 text-center text-gray-500 dark:text-gray-400 sm:px-6">
              Loading projects...
            </td>
          </tr>
          <tr v-else-if="projects.length === 0" class="border-t border-gray-100 dark:border-gray-800">
            <td colspan="5" class="px-5 py-8 text-center text-gray-500 dark:text-gray-400 sm:px-6">
              No projects found
            </td>
          </tr>
          <tr
            v-else
            v-for="project in projects"
            :key="project.projectId"
            class="border-t border-gray-100 dark:border-gray-800"
          >
            <td class="px-5 py-4 sm:px-6">
              <span class="block font-medium text-gray-800 text-theme-sm dark:text-white/90">
                {{ project.projectName || project.name }}
              </span>
            </td>
            <td class="px-5 py-4 sm:px-6">
              <p class="text-gray-500 text-theme-sm dark:text-gray-400">
                {{ project.description?.substring(0, 50) }}{{ project.description?.length > 50 ? '...' : '' }}
              </p>
            </td>
            <td class="px-5 py-4 sm:px-6">
              <p class="text-gray-500 text-theme-sm dark:text-gray-400">
                {{ formatDate(project.startDate) }}
              </p>
            </td>
            <td class="px-5 py-4 sm:px-6">
              <p class="text-gray-500 text-theme-sm dark:text-gray-400">
                {{ formatDate(project.endDate) }}
              </p>
            </td>
            <td class="px-5 py-4 sm:px-6">
              <span
                :class="['rounded-full px-2 py-0.5 text-theme-xs font-medium', getStatusInfo(project.status).class]"
              >
                {{ getStatusInfo(project.status).text }}
              </span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { getProjects } from '@/services/projectService'

const loading = ref(true)
const projects = ref([])

const getStatusInfo = (status) => {
  const statusMap = {
    0: { text: 'Planning', class: 'bg-warning-50 text-warning-700 dark:bg-warning-500/15 dark:text-warning-400' },
    1: { text: 'Active', class: 'bg-success-50 text-success-700 dark:bg-success-500/15 dark:text-success-500' },
    2: { text: 'On Hold', class: 'bg-error-50 text-error-700 dark:bg-error-500/15 dark:text-error-500' },
    3: { text: 'Completed', class: 'bg-gray-50 text-gray-700 dark:bg-gray-500/15 dark:text-gray-400' },
  }
  return statusMap[status] || statusMap[0]
}

const formatDate = (dateString) => {
  if (!dateString) return '-'
  return new Date(dateString).toLocaleDateString()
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
      projects.value = await getProjects(user.userId)
    }
  } catch (error) {
    console.error('Failed to load projects:', error)
    projects.value = []
  } finally {
    loading.value = false
  }
})
</script>
