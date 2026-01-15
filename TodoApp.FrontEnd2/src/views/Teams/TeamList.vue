<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Nhóm làm việc</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Quản lý các nhóm làm việc và phân quyền</p>
        </div>
        <button
          @click="showCreateModal = true"
          class="inline-flex items-center px-4 py-2 text-sm font-medium text-white bg-gradient-to-r from-purple-600 to-pink-600 rounded-lg hover:from-purple-700 hover:to-pink-700 focus:ring-4 focus:ring-purple-300 dark:focus:ring-purple-800 shadow-lg hover:shadow-xl transition-all duration-200"
        >
          <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
          </svg>
          Tạo nhóm mới
        </button>
      </div>

      <!-- Statistics -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-3">
        <div class="bg-gradient-to-br from-purple-500 to-pink-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Tổng nhóm</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ teams.length }}</p>
        </div>
        <div class="bg-gradient-to-br from-blue-500 to-cyan-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Tổng thành viên</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ totalMembers }}</p>
        </div>
        <div class="bg-gradient-to-br from-green-500 to-emerald-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Nhóm của tôi</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ myTeams.length }}</p>
        </div>
      </div>

      <!-- Teams Grid -->
      <div v-if="loading" class="flex items-center justify-center py-12">
        <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-purple-600"></div>
      </div>

      <div v-else-if="teams.length === 0" class="text-center py-12 bg-white dark:bg-gray-800 rounded-xl shadow-lg">
        <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
        </svg>
        <h3 class="mt-2 text-sm font-medium text-gray-900 dark:text-white">Chưa có nhóm nào</h3>
        <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Tạo nhóm đầu tiên để bắt đầu làm việc cùng nhau</p>
      </div>

      <div v-else class="grid grid-cols-1 gap-6 md:grid-cols-2 lg:grid-cols-3">
        <div
          v-for="team in teams"
          :key="team.teamId"
          @click="viewTeam(team.teamId)"
          class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6 cursor-pointer hover:shadow-xl transition-all duration-200 border border-gray-200 dark:border-gray-700 hover:border-purple-300 dark:hover:border-purple-600"
        >
          <!-- Team Header -->
          <div class="flex items-start justify-between mb-4">
            <div class="flex-1">
              <div class="flex items-center gap-2 mb-2">
                <div class="w-10 h-10 bg-gradient-to-br from-purple-500 to-pink-500 rounded-lg flex items-center justify-center">
                  <svg class="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
                  </svg>
                </div>
                <h3 class="text-lg font-semibold text-gray-900 dark:text-white">{{ team.teamName }}</h3>
              </div>
              <p v-if="team.description" class="text-sm text-gray-600 dark:text-gray-400 line-clamp-2">{{ team.description }}</p>
            </div>
            <span
              v-if="isTeamLeader(team)"
              class="px-2 py-1 text-xs font-medium text-purple-800 bg-purple-100 rounded-full dark:bg-purple-900 dark:text-purple-200"
            >
              Leader
            </span>
          </div>

          <!-- Members -->
          <div class="flex items-center justify-between pt-4 border-t border-gray-200 dark:border-gray-700">
            <div class="flex items-center">
              <div class="flex -space-x-2">
                <img
                  v-for="member in getTeamMembers(team).slice(0, 3)"
                  :key="member.userId"
                  :src="`https://ui-avatars.com/api/?name=${encodeURIComponent(member.fullName || member.userName || 'User')}&background=6366f1&color=fff`"
                  :alt="member.fullName || member.userName"
                  class="w-8 h-8 border-2 border-white dark:border-gray-800 rounded-full"
                />
                <div
                  v-if="getTeamMembers(team).length > 3"
                  class="flex items-center justify-center w-8 h-8 text-xs font-medium text-white bg-gray-400 border-2 border-white dark:border-gray-800 rounded-full"
                >
                  +{{ getTeamMembers(team).length - 3 }}
                </div>
              </div>
              <span class="ml-2 text-sm text-gray-500 dark:text-gray-400">
                {{ getTeamMembers(team).length }} thành viên
              </span>
            </div>
            <div class="flex items-center space-x-2">
              <button
                @click.stop="editTeam(team)"
                class="p-1.5 text-gray-500 hover:text-purple-600 hover:bg-purple-50 dark:hover:bg-purple-900/20 rounded-lg transition-colors"
              >
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                </svg>
              </button>
            </div>
          </div>
        </div>
      </div>

      <!-- Create Team Modal -->
      <div
        v-if="showCreateModal"
        class="fixed inset-0 z-50 overflow-y-auto"
        @click.self="showCreateModal = false"
      >
        <div class="flex items-center justify-center min-h-screen px-4 pt-4 pb-20 text-center sm:block sm:p-0">
          <div class="fixed inset-0 transition-opacity bg-gray-500 bg-opacity-75" @click="showCreateModal = false"></div>
          <div class="inline-block align-bottom bg-white dark:bg-gray-800 rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-lg sm:w-full">
            <div class="px-6 py-4 border-b border-gray-200 dark:border-gray-700 bg-gradient-to-r from-purple-600 to-pink-600">
              <h3 class="text-lg font-semibold text-white">Tạo nhóm mới</h3>
            </div>
            <form @submit.prevent="handleCreateTeam" class="px-6 py-4 space-y-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Tên nhóm *</label>
                <input
                  v-model="newTeam.teamName"
                  type="text"
                  required
                  class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-purple-500 focus:border-purple-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                />
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-1">Mô tả</label>
                <textarea
                  v-model="newTeam.description"
                  rows="3"
                  class="w-full px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-purple-500 focus:border-purple-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                ></textarea>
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
                  class="px-4 py-2 text-sm font-medium text-white bg-purple-600 rounded-lg hover:bg-purple-700 focus:ring-4 focus:ring-purple-300 dark:focus:ring-purple-800 disabled:opacity-50"
                >
                  {{ creating ? 'Đang tạo...' : 'Tạo nhóm' }}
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
import { getCurrentUserId } from '@/utils/auth'

interface TeamMember {
  teamMemberId: number
  teamId: number
  userId: number
  userName?: string
  fullName?: string
  role: string
  joinedAt?: string
}

interface Team {
  teamId: number
  teamName: string
  description?: string
  projectId?: number
  createdAt?: string
  leaderId?: number
  members?: TeamMember[]
}

const router = useRouter()
const loading = ref(false)
const creating = ref(false)
const teams = ref<Team[]>([])
const showCreateModal = ref(false)
const newTeam = ref({
  teamName: '',
  description: '',
})
const currentUserId = getCurrentUserId()

const totalMembers = computed(() => {
  return teams.value.reduce((sum, team) => sum + (getTeamMembers(team).length || 0), 0)
})

const myTeams = computed(() => {
  return teams.value.filter((team) => isTeamLeader(team) || isTeamMember(team))
})

const getTeamMembers = (team: Team): TeamMember[] => {
  return team.members || []
}

const isTeamLeader = (team: Team): boolean => {
  return team.leaderId === currentUserId
}

const isTeamMember = (team: Team): boolean => {
  return getTeamMembers(team).some((m) => m.userId === currentUserId)
}

const loadTeams = async () => {
  loading.value = true
  try {
    // TODO: Implement API call
    // const response = await teamService.getAllTeams()
    // teams.value = response.data || []
  } catch (error) {
    console.error('Error loading teams:', error)
  } finally {
    loading.value = false
  }
}

const handleCreateTeam = async () => {
  creating.value = true
  try {
    // TODO: Implement API call
    // await teamService.createTeam(newTeam.value)
    showCreateModal.value = false
    newTeam.value = { teamName: '', description: '' }
    await loadTeams()
  } catch (error) {
    console.error('Error creating team:', error)
    alert('Có lỗi xảy ra khi tạo nhóm')
  } finally {
    creating.value = false
  }
}

const viewTeam = (teamId: number) => {
  router.push(`/teams/${teamId}`)
}

const editTeam = (team: Team) => {
  // TODO: Implement edit functionality
  console.log('Edit team:', team)
}

onMounted(() => {
  loadTeams()
})
</script>
