<template>
  <AdminLayout>
    <div class="p-4 bg-white block sm:flex items-center justify-between border-b border-gray-200 lg:mt-1.5 dark:bg-gray-800 dark:border-gray-700">
      <div class="w-full mb-1">
        <div class="mb-4">
          <nav class="flex mb-5" aria-label="Breadcrumb">
            <ol class="inline-flex items-center space-x-1 text-sm font-medium md:space-x-2">
              <li class="inline-flex items-center">
                <router-link to="/" class="inline-flex items-center text-gray-700 hover:text-primary-600 dark:text-gray-300 dark:hover:text-white">
                  <svg class="w-5 h-5 mr-2.5" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
                    <path d="M10.707 2.293a1 1 0 00-1.414 0l-7 7a1 1 0 001.414 1.414L4 10.414V17a1 1 0 001 1h2a1 1 0 001-1v-2a1 1 0 011-1h2a1 1 0 011 1v2a1 1 0 001 1h2a1 1 0 001-1v-6.586l.293.293a1 1 0 001.414-1.414l-7-7z"></path>
                  </svg>
                  Home
                </router-link>
              </li>
              <li>
                <div class="flex items-center">
                  <svg class="w-6 h-6 text-gray-400" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
                    <path fill-rule="evenodd" d="M7.293 14.707a1 1 0 010-1.414L10.586 10 7.293 6.707a1 1 0 011.414-1.414l4 4a1 1 0 010 1.414l-4 4a1 1 0 01-1.414 0z" clip-rule="evenodd"></path>
                  </svg>
                  <span class="ml-1 text-gray-400 md:ml-2 dark:text-gray-500" aria-current="page">Admin Dashboard</span>
                </div>
              </li>
            </ol>
          </nav>
          <h1 class="text-xl font-semibold text-gray-900 sm:text-2xl dark:text-white">Admin Dashboard</h1>
          <!-- Debug Info -->
          <div class="mt-2 p-2 bg-yellow-50 border border-yellow-200 rounded text-xs text-gray-700 dark:bg-yellow-900/20 dark:border-yellow-800 dark:text-yellow-300">
            <div>Debug: isLoading = {{ isLoading }}</div>
            <div>Stats: Users={{ stats.totalUsers }}, Active={{ stats.activeTasks }}, Projects={{ stats.totalProjects }}, Completed={{ stats.completedTasks }}</div>
          </div>
        </div>
      </div>
    </div>

    <!-- Stats Cards -->
    <div class="grid grid-cols-1 gap-4 mt-4 sm:grid-cols-2 lg:grid-cols-4">
      <div class="p-4 bg-white border border-gray-200 rounded-lg shadow dark:bg-gray-800 dark:border-gray-700">
        <div class="flex items-center">
          <div class="p-3 mr-4 text-blue-500 bg-blue-100 rounded-full dark:text-blue-100 dark:bg-blue-500">
            <svg class="w-6 h-6" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
              <path d="M9 6a3 3 0 11-6 0 3 3 0 016 0zM17 6a3 3 0 11-6 0 3 3 0 016 0zM12.93 17c.046-.327.07-.66.07-1a6.97 6.97 0 00-1.5-4.33A5 5 0 0119 16v1h-6.07zM6 11a5 5 0 015 5v1H1v-1a5 5 0 015-5z"></path>
            </svg>
          </div>
          <div>
            <p class="mb-1 text-sm font-medium text-gray-500 dark:text-gray-400">Total Users</p>
            <p v-if="isLoading" class="text-2xl font-semibold text-gray-900 dark:text-white">...</p>
            <p v-else class="text-2xl font-semibold text-gray-900 dark:text-white">{{ stats.totalUsers || 0 }}</p>
          </div>
        </div>
      </div>

      <div class="p-4 bg-white border border-gray-200 rounded-lg shadow dark:bg-gray-800 dark:border-gray-700">
        <div class="flex items-center">
          <div class="p-3 mr-4 text-green-500 bg-green-100 rounded-full dark:text-green-100 dark:bg-green-500">
            <svg class="w-6 h-6" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
              <path fill-rule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clip-rule="evenodd"></path>
            </svg>
          </div>
          <div>
            <p class="mb-1 text-sm font-medium text-gray-500 dark:text-gray-400">Active Tasks</p>
            <p v-if="isLoading" class="text-2xl font-semibold text-gray-900 dark:text-white">...</p>
            <p v-else class="text-2xl font-semibold text-gray-900 dark:text-white">{{ stats.activeTasks || 0 }}</p>
          </div>
        </div>
      </div>

      <div class="p-4 bg-white border border-gray-200 rounded-lg shadow dark:bg-gray-800 dark:border-gray-700">
        <div class="flex items-center">
          <div class="p-3 mr-4 text-yellow-500 bg-yellow-100 rounded-full dark:text-yellow-100 dark:bg-yellow-500">
            <svg class="w-6 h-6" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
              <path d="M9 2a1 1 0 000 2h2a1 1 0 100-2H9z"></path>
              <path fill-rule="evenodd" d="M4 5a2 2 0 012-2 3 3 0 003 3h2a3 3 0 003-3 2 2 0 012 2v11a2 2 0 01-2 2H6a2 2 0 01-2-2V5zm3 4a1 1 0 000 2h.01a1 1 0 100-2H7zm3 0a1 1 0 000 2h3a1 1 0 100-2h-3zm-3 4a1 1 0 100 2h.01a1 1 0 100-2H7zm3 0a1 1 0 100 2h3a1 1 0 100-2h-3z" clip-rule="evenodd"></path>
            </svg>
          </div>
          <div>
            <p class="mb-1 text-sm font-medium text-gray-500 dark:text-gray-400">Total Projects</p>
            <p v-if="isLoading" class="text-2xl font-semibold text-gray-900 dark:text-white">...</p>
            <p v-else class="text-2xl font-semibold text-gray-900 dark:text-white">{{ stats.totalProjects || 0 }}</p>
          </div>
        </div>
      </div>

      <div class="p-4 bg-white border border-gray-200 rounded-lg shadow dark:bg-gray-800 dark:border-gray-700">
        <div class="flex items-center">
          <div class="p-3 mr-4 text-purple-500 bg-purple-100 rounded-full dark:text-purple-100 dark:bg-purple-500">
            <svg class="w-6 h-6" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
              <path fill-rule="evenodd" d="M3 3a1 1 0 000 2v8a2 2 0 002 2h2.586l-1.293 1.293a1 1 0 101.414 1.414L10 15.414l2.293 2.293a1 1 0 001.414-1.414L12.414 15H15a2 2 0 002-2V5a1 1 0 100-2H3zm11.707 4.707a1 1 0 00-1.414-1.414L10 9.586 8.707 8.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clip-rule="evenodd"></path>
            </svg>
          </div>
          <div>
            <p class="mb-1 text-sm font-medium text-gray-500 dark:text-gray-400">Completed Tasks</p>
            <p v-if="isLoading" class="text-2xl font-semibold text-gray-900 dark:text-white">...</p>
            <p v-else class="text-2xl font-semibold text-gray-900 dark:text-white">{{ stats.completedTasks || 0 }}</p>
          </div>
        </div>
      </div>
    </div>

    <!-- Quick Actions -->
    <div class="mt-6">
      <h2 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Quick Actions</h2>
      <div class="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
        <router-link
          to="/admin/users"
          class="p-6 bg-white border border-gray-200 rounded-lg shadow hover:bg-gray-50 dark:bg-gray-800 dark:border-gray-700 dark:hover:bg-gray-700"
        >
          <div class="flex items-center">
            <svg class="w-8 h-8 text-blue-500" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
              <path d="M9 6a3 3 0 11-6 0 3 3 0 016 0zM17 6a3 3 0 11-6 0 3 3 0 016 0zM12.93 17c.046-.327.07-.66.07-1a6.97 6.97 0 00-1.5-4.33A5 5 0 0119 16v1h-6.07zM6 11a5 5 0 015 5v1H1v-1a5 5 0 015-5z"></path>
            </svg>
            <div class="ml-4">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Manage Users</h3>
              <p class="text-sm text-gray-500 dark:text-gray-400">View and manage all users</p>
            </div>
          </div>
        </router-link>

        <router-link
          to="/admin/roles"
          class="p-6 bg-white border border-gray-200 rounded-lg shadow hover:bg-gray-50 dark:bg-gray-800 dark:border-gray-700 dark:hover:bg-gray-700"
        >
          <div class="flex items-center">
            <svg class="w-8 h-8 text-green-500" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
              <path fill-rule="evenodd" d="M6 2a1 1 0 00-1 1v1H4a2 2 0 00-2 2v10a2 2 0 002 2h12a2 2 0 002-2V6a2 2 0 00-2-2h-1V3a1 1 0 10-2 0v1H7V3a1 1 0 00-1-1zm0 5a1 1 0 000 2h8a1 1 0 100-2H6z" clip-rule="evenodd"></path>
            </svg>
            <div class="ml-4">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Roles & Permissions</h3>
              <p class="text-sm text-gray-500 dark:text-gray-400">Manage user roles and permissions</p>
            </div>
          </div>
        </router-link>

        <router-link
          to="/admin/audit-logs"
          class="p-6 bg-white border border-gray-200 rounded-lg shadow hover:bg-gray-50 dark:bg-gray-800 dark:border-gray-700 dark:hover:bg-gray-700"
        >
          <div class="flex items-center">
            <svg class="w-8 h-8 text-yellow-500" fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg">
              <path fill-rule="evenodd" d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7-4a1 1 0 11-2 0 1 1 0 012 0zM9 9a1 1 0 000 2v3a1 1 0 001 1h1a1 1 0 100-2v-3a1 1 0 00-1-1H9z" clip-rule="evenodd"></path>
            </svg>
            <div class="ml-4">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">Audit Logs</h3>
              <p class="text-sm text-gray-500 dark:text-gray-400">View system activity logs</p>
            </div>
          </div>
        </router-link>
      </div>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
console.log('AdminDashboard: Script setup started')

import { ref, onMounted } from 'vue'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import { getAllUsers } from '@/services/userService'
import { taskService } from '@/services/taskService'
import { projectService } from '@/services/projectService'

console.log('AdminDashboard: Imports loaded')

const stats = ref({
  totalUsers: 0,
  activeTasks: 0,
  totalProjects: 0,
  completedTasks: 0,
})

const isLoading = ref(true)

console.log('AdminDashboard: Variables initialized', { stats: stats.value, isLoading: isLoading.value })

console.log('AdminDashboard: onMounted hook registered')

onMounted(async () => {
  console.log('AdminDashboard: onMounted called!')
  isLoading.value = true
  console.log('AdminDashboard: Loading stats...')
  
  try {
    // Load users
    console.log('AdminDashboard: Loading users...')
    const usersResponse = await getAllUsers()
    console.log('AdminDashboard: Users response:', usersResponse)
    stats.value.totalUsers = usersResponse?.length || 0
    console.log('AdminDashboard: Total users:', stats.value.totalUsers)

    // Load tasks
    console.log('AdminDashboard: Loading tasks...')
    const tasksResponse = await taskService.getAllTasks()
    console.log('AdminDashboard: Tasks response:', tasksResponse)
    if (tasksResponse.data && Array.isArray(tasksResponse.data)) {
      const tasks = tasksResponse.data
      stats.value.activeTasks = tasks.filter(t => t.status !== 3 && t.status !== 5).length
      stats.value.completedTasks = tasks.filter(t => t.status === 3).length
      console.log('AdminDashboard: Active tasks:', stats.value.activeTasks)
      console.log('AdminDashboard: Completed tasks:', stats.value.completedTasks)
    } else {
      console.warn('AdminDashboard: Tasks data is not an array:', tasksResponse)
    }

    // Load projects
    console.log('AdminDashboard: Loading projects...')
    const projectsResponse = await projectService.getAllProjects()
    console.log('AdminDashboard: Projects response:', projectsResponse)
    if (projectsResponse.data && Array.isArray(projectsResponse.data)) {
      stats.value.totalProjects = projectsResponse.data.length
      console.log('AdminDashboard: Total projects:', stats.value.totalProjects)
    } else {
      console.warn('AdminDashboard: Projects data is not an array:', projectsResponse)
    }

    console.log('AdminDashboard: Final stats:', stats.value)
  } catch (error) {
    console.error('AdminDashboard: Error loading stats:', error)
    console.error('AdminDashboard: Error details:', error instanceof Error ? error.message : error)
  } finally {
    isLoading.value = false
    console.log('AdminDashboard: Loading completed. Stats:', stats.value)
  }
})
</script>

