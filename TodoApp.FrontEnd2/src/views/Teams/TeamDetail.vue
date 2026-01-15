<template>
  <DashboardLayout>
    <div v-if="loading" class="flex items-center justify-center min-h-screen">
      <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-purple-600"></div>
    </div>

    <div v-else-if="!team" class="p-6 text-center">
      <p class="text-gray-500 dark:text-gray-400">Không tìm thấy nhóm</p>
    </div>

    <div v-else class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex flex-col lg:flex-row lg:items-center lg:justify-between gap-4">
        <div class="flex-1">
          <div class="flex items-center gap-3 mb-2">
            <div class="w-12 h-12 bg-gradient-to-br from-purple-500 to-pink-500 rounded-xl flex items-center justify-center">
              <svg class="w-7 h-7 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z" />
              </svg>
            </div>
            <div>
              <h1 class="text-3xl font-bold text-gray-900 dark:text-white">{{ team.teamName }}</h1>
              <p v-if="team.description" class="text-gray-600 dark:text-gray-400 mt-1">{{ team.description }}</p>
            </div>
          </div>
        </div>
        <div class="flex items-center space-x-3">
          <button
            v-if="isLeader"
            @click="showEditModal = true"
            class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700"
          >
            <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
            </svg>
            Chỉnh sửa
          </button>
        </div>
      </div>

      <!-- Statistics -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-3">
        <div class="bg-gradient-to-br from-purple-500 to-pink-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Thành viên</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ members.length }}</p>
        </div>
        <div class="bg-gradient-to-br from-blue-500 to-cyan-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Leader</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4M7.835 4.697a3.42 3.42 0 001.946-.806 3.42 3.42 0 014.438 0 3.42 3.42 0 001.946.806 3.42 3.42 0 013.138 3.138 3.42 3.42 0 00.806 1.946 3.42 3.42 0 010 4.438 3.42 3.42 0 00-.806 1.946 3.42 3.42 0 01-3.138 3.138 3.42 3.42 0 00-1.946.806 3.42 3.42 0 01-4.438 0 3.42 3.42 0 00-1.946-.806 3.42 3.42 0 01-3.138-3.138 3.42 3.42 0 00-.806-1.946 3.42 3.42 0 010-4.438 3.42 3.42 0 00.806-1.946 3.42 3.42 0 013.138-3.138z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ leaders.length }}</p>
        </div>
        <div class="bg-gradient-to-br from-green-500 to-emerald-500 rounded-xl shadow-lg p-6 text-white">
          <div class="flex items-center justify-between mb-2">
            <span class="text-sm font-medium opacity-90">Members</span>
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
            </svg>
          </div>
          <p class="text-3xl font-bold">{{ regularMembers.length }}</p>
        </div>
      </div>

      <!-- Members Management -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
        <div class="flex items-center justify-between mb-6">
          <h2 class="text-xl font-semibold text-gray-900 dark:text-white">Thành viên nhóm</h2>
          <button
            v-if="isLeader"
            @click="showAddMemberModal = true"
            class="inline-flex items-center px-4 py-2 text-sm font-medium text-white bg-purple-600 rounded-lg hover:bg-purple-700"
          >
            <svg class="w-5 h-5 mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
            </svg>
            Thêm thành viên
          </button>
        </div>

        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          <div
            v-for="member in members"
            :key="member.teamMemberId"
            class="flex items-center justify-between p-4 bg-gray-50 dark:bg-gray-700 rounded-lg hover:bg-gray-100 dark:hover:bg-gray-600 transition-colors"
          >
            <div class="flex items-center flex-1">
              <img
                :src="`https://ui-avatars.com/api/?name=${encodeURIComponent(member.fullName || member.userName || 'User')}&background=6366f1&color=fff`"
                :alt="member.fullName || member.userName"
                class="w-10 h-10 rounded-full mr-3"
              />
              <div class="flex-1">
                <p class="text-sm font-medium text-gray-900 dark:text-white">{{ member.fullName || member.userName }}</p>
                <div class="flex items-center gap-2 mt-1">
                  <span
                    :class="{
                      'bg-purple-100 text-purple-800 dark:bg-purple-900 dark:text-purple-200': member.role === 'Leader',
                      'bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200': member.role === 'Member',
                    }"
                    class="px-2 py-0.5 text-xs font-medium rounded-full"
                  >
                    {{ member.role === 'Leader' ? 'Leader' : 'Member' }}
                  </span>
                  <span v-if="member.joinedAt" class="text-xs text-gray-500 dark:text-gray-400">
                    {{ formatDate(member.joinedAt) }}
                  </span>
                </div>
              </div>
            </div>
            <div v-if="isLeader" class="flex items-center space-x-2">
              <button
                v-if="member.role !== 'Leader'"
                @click="promoteToLeader(member)"
                class="p-1.5 text-purple-600 hover:bg-purple-50 dark:hover:bg-purple-900/20 rounded-lg"
                title="Thăng cấp lên Leader"
              >
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 3v4M3 5h4M6 17v4m-2-2h4m5-16l2.286 6.857L21 12l-5.714 2.143L13 21l-2.286-6.857L5 12l5.714-2.143L13 3z" />
                </svg>
              </button>
              <button
                v-if="member.userId !== currentUserId"
                @click="removeMember(member.teamMemberId)"
                class="p-1.5 text-red-600 hover:bg-red-50 dark:hover:bg-red-900/20 rounded-lg"
                title="Xóa thành viên"
              >
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                </svg>
              </button>
            </div>
          </div>
        </div>
      </div>

      <!-- Modals sẽ được thêm sau -->
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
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

const route = useRoute()
const loading = ref(false)
const team = ref<Team | null>(null)
const members = ref<TeamMember[]>([])
const showEditModal = ref(false)
const showAddMemberModal = ref(false)
const currentUserId = getCurrentUserId()

const isLeader = computed(() => {
  return team.value?.leaderId === currentUserId
})

const leaders = computed(() => {
  return members.value.filter((m) => m.role === 'Leader')
})

const regularMembers = computed(() => {
  return members.value.filter((m) => m.role === 'Member')
})

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })
}

const loadTeam = async () => {
  loading.value = true
  try {
    const teamId = parseInt(route.params.id as string)
    // TODO: Implement API call
    // const response = await teamService.getTeamById(teamId)
    // team.value = response.data
    // members.value = response.data?.members || []
  } catch (error) {
    console.error('Error loading team:', error)
  } finally {
    loading.value = false
  }
}

const promoteToLeader = async (member: TeamMember) => {
  if (confirm(`Bạn có chắc chắn muốn thăng cấp ${member.fullName || member.userName} lên Leader?`)) {
    try {
      const teamId = parseInt(route.params.id as string)
      // TODO: Implement API call
      // await teamService.updateMemberRole(teamId, member.teamMemberId, 'Leader')
      await loadTeam()
    } catch (error) {
      console.error('Error promoting member:', error)
    }
  }
}

const removeMember = async (memberId: number) => {
  if (confirm('Bạn có chắc chắn muốn xóa thành viên này?')) {
    try {
      const teamId = parseInt(route.params.id as string)
      // TODO: Implement API call
      // await teamService.removeMember(teamId, memberId)
      await loadTeam()
    } catch (error) {
      console.error('Error removing member:', error)
    }
  }
}

onMounted(() => {
  loadTeam()
})
</script>
