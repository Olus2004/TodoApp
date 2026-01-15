<template>
  <AdminLayout>
    <PageBreadcrumb :title="pageTitle" />

    <div class="grid grid-cols-1 gap-6 lg:grid-cols-3">
      <!-- Left Column: Project Info -->
      <div class="space-y-4 lg:col-span-2">
        <ComponentCard :title="pageTitle">
          <div v-if="!isNew && !canEditProject" class="mb-4 rounded-lg border border-amber-200 bg-amber-50 p-4 dark:border-amber-800 dark:bg-amber-900/20">
            <div class="flex items-center gap-3">
              <svg class="h-5 w-5 text-amber-600 dark:text-amber-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
              </svg>
              <p class="text-sm text-amber-800 dark:text-amber-200">
                Bạn không có quyền chỉnh sửa dự án này. Chỉ có Admin, Manager hoặc Project Manager mới có thể chỉnh sửa.
              </p>
            </div>
          </div>
          <form class="space-y-4" @submit.prevent="save" :class="{ 'opacity-50 pointer-events-none': !isNew && !canEditProject }">
            <div class="grid grid-cols-1 gap-4 md:grid-cols-2">
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Tên dự án
                </label>
                <input
                  v-model="form.projectName"
                  type="text"
                  required
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Mã dự án
                </label>
                <input
                  v-model="form.projectCode"
                  type="text"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
            </div>

            <div>
              <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                Mô tả
              </label>
              <textarea
                v-model="form.description"
                rows="3"
                class="w-full rounded-lg border border-gray-300 bg-transparent px-3 py-2 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              />
            </div>

            <div class="grid grid-cols-1 gap-4 md:grid-cols-3">
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Trưởng dự án
                </label>
                <select
                  v-model.number="form.managerId"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                >
                  <option v-for="u in users" :key="u.userId" :value="u.userId">
                    {{ u.fullName || u.username }}
                  </option>
                </select>
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Ngày bắt đầu
                </label>
                <input
                  v-model="form.startDate"
                  type="date"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Ngày kết thúc
                </label>
                <input
                  v-model="form.endDate"
                  type="date"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
            </div>

            <div class="grid grid-cols-1 gap-4 md:grid-cols-4">
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Ngân sách
                </label>
                <input
                  v-model.number="form.budget"
                  type="number"
                  min="0"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Độ ưu tiên
                </label>
                <select
                  v-model.number="form.priority"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                >
                  <option :value="1">Low</option>
                  <option :value="2">Medium</option>
                  <option :value="3">High</option>
                </select>
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Trạng thái
                </label>
                <select
                  v-model.number="form.status"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                >
                  <option :value="0">Chưa bắt đầu</option>
                  <option :value="1">Đang thực hiện</option>
                  <option :value="2">Hoàn thành</option>
                  <option :value="3">Tạm dừng</option>
                </select>
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Màu hiển thị
                </label>
                <input
                  v-model="form.colorCode"
                  type="color"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-1 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
            </div>

            <div class="flex justify-end gap-2 pt-2">
              <button
                type="button"
                class="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 dark:border-gray-700 dark:text-gray-300 dark:hover:bg-gray-800"
                @click="goBack"
              >
                Hủy
              </button>
              <button
                type="submit"
                class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
              >
                Lưu dự án
              </button>
            </div>
          </form>
        </ComponentCard>

        <!-- Project Members Section -->
        <ComponentCard v-if="!isNew" title="Thành viên dự án">
          <div class="mb-3 flex items-center gap-2">
            <select
              v-model.number="newMember.userId"
              class="h-9 flex-1 rounded-lg border border-gray-300 bg-transparent px-3 text-sm dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
            >
              <option :value="0" disabled>-- Chọn thành viên --</option>
              <option v-for="u in availableUsers" :key="u.userId" :value="u.userId">
                {{ u.fullName || u.username }}
              </option>
            </select>
            <select
              v-model="newMember.role"
              class="h-9 w-32 rounded-lg border border-gray-300 bg-transparent px-3 text-sm dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
            >
              <option value="Leader">Leader</option>
              <option value="Member">Member</option>
              <option value="Viewer">Viewer</option>
            </select>
            <button
              type="button"
              class="h-9 rounded-lg bg-brand-500 px-3 text-sm font-medium text-white hover:bg-brand-600"
              @click="addMember"
            >
              Thêm
            </button>
          </div>

          <div class="overflow-x-auto rounded-lg border border-gray-200 dark:border-gray-800">
            <table class="min-w-full divide-y divide-gray-200 dark:divide-gray-800">
              <thead class="bg-gray-50 dark:bg-gray-900/40">
                <tr>
                  <th class="px-3 py-2 text-left text-xs font-medium uppercase text-gray-500 dark:text-gray-400">Thành viên</th>
                  <th class="px-3 py-2 text-left text-xs font-medium uppercase text-gray-500 dark:text-gray-400">Vai trò</th>
                  <th class="px-3 py-2 text-left text-xs font-medium uppercase text-gray-500 dark:text-gray-400">Ngày tham gia</th>
                  <th class="px-3 py-2 text-center text-xs font-medium uppercase text-gray-500 dark:text-gray-400">Thao tác</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-gray-100 bg-white dark:divide-gray-800 dark:bg-gray-900/40">
                <tr v-for="m in projectMembers" :key="m.projectMemberId">
                  <td class="px-3 py-2 text-sm text-gray-700 dark:text-gray-300">
                    {{ m.fullName || m.userName }}
                  </td>
                  <td class="px-3 py-2">
                    <select
                      :value="m.role"
                      class="h-8 rounded border border-gray-300 bg-transparent px-2 text-xs dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                      @change="updateMemberRole(m.projectMemberId, ($event.target as HTMLSelectElement).value)"
                    >
                      <option value="Leader">Leader</option>
                      <option value="Member">Member</option>
                      <option value="Viewer">Viewer</option>
                    </select>
                  </td>
                  <td class="px-3 py-2 text-xs text-gray-500 dark:text-gray-400">
                    {{ m.joinedAt ? new Date(m.joinedAt).toLocaleDateString('vi-VN') : '—' }}
                  </td>
                  <td class="px-3 py-2 text-center">
                    <button
                      type="button"
                      class="text-xs text-red-500 hover:text-red-700"
                      @click="removeMember(m.projectMemberId)"
                    >
                      Xóa
                    </button>
                  </td>
                </tr>
                <tr v-if="projectMembers.length === 0">
                  <td colspan="4" class="px-3 py-4 text-center text-sm text-gray-500 dark:text-gray-400">
                    Chưa có thành viên nào
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </ComponentCard>

        <!-- Teams Section -->
        <ComponentCard v-if="!isNew" title="Nhóm làm việc">
          <div class="mb-3 flex items-center gap-2">
            <input
              v-model="newTeam.teamName"
              type="text"
              placeholder="Tên nhóm mới..."
              class="h-9 flex-1 rounded-lg border border-gray-300 bg-transparent px-3 text-sm dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
            />
            <button
              type="button"
              class="h-9 rounded-lg bg-brand-500 px-3 text-sm font-medium text-white hover:bg-brand-600"
              @click="addTeam"
            >
              Tạo nhóm
            </button>
          </div>

          <div class="space-y-3">
            <div
              v-for="team in teams"
              :key="team.teamId"
              class="rounded-lg border border-gray-200 p-3 dark:border-gray-700"
            >
              <div class="mb-2 flex items-center justify-between">
                <h4 class="font-medium text-gray-900 dark:text-white">{{ team.teamName }}</h4>
                <div class="flex gap-2">
                  <button
                    type="button"
                    class="text-xs text-brand-500 hover:text-brand-700"
                    @click="openTeamMemberModal(team)"
                  >
                    Quản lý thành viên
                  </button>
                  <button
                    type="button"
                    class="text-xs text-red-500 hover:text-red-700"
                    @click="deleteTeam(team.teamId)"
                  >
                    Xóa
                  </button>
                </div>
              </div>
              <p v-if="team.description" class="mb-2 text-xs text-gray-500 dark:text-gray-400">
                {{ team.description }}
              </p>
              <div class="flex flex-wrap gap-1">
                <span
                  v-for="tm in getTeamMembersList(team.teamId)"
                  :key="tm.teamMemberId"
                  class="inline-flex items-center rounded-full px-2 py-0.5 text-xs"
                  :class="tm.role === 'Leader' ? 'bg-amber-100 text-amber-700 dark:bg-amber-900/30 dark:text-amber-400' : 'bg-gray-100 text-gray-700 dark:bg-gray-800 dark:text-gray-300'"
                >
                  {{ tm.fullName || tm.userName }}
                  <span v-if="tm.role === 'Leader'" class="ml-1">★</span>
                </span>
                <span v-if="getTeamMembersList(team.teamId).length === 0" class="text-xs text-gray-400">
                  Chưa có thành viên
                </span>
              </div>
            </div>
            <div v-if="teams.length === 0" class="py-4 text-center text-sm text-gray-500 dark:text-gray-400">
              Chưa có nhóm làm việc nào
            </div>
          </div>
        </ComponentCard>
      </div>

      <!-- Right Column: Stats & Milestones -->
      <div class="space-y-4">
        <!-- Project Stats -->
        <ComponentCard v-if="!isNew" title="Thống kê dự án">
          <div class="space-y-4">
            <div class="text-center">
              <div class="relative mx-auto h-32 w-32">
                <svg class="h-full w-full -rotate-90" viewBox="0 0 36 36">
                  <path
                    class="text-gray-200 dark:text-gray-700"
                    stroke="currentColor"
                    stroke-width="3"
                    fill="none"
                    d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"
                  />
                  <path
                    class="text-emerald-500"
                    stroke="currentColor"
                    stroke-width="3"
                    fill="none"
                    stroke-linecap="round"
                    :stroke-dasharray="`${stats.completionRate}, 100`"
                    d="M18 2.0845 a 15.9155 15.9155 0 0 1 0 31.831 a 15.9155 15.9155 0 0 1 0 -31.831"
                  />
                </svg>
                <span class="absolute inset-0 flex items-center justify-center text-2xl font-bold text-gray-900 dark:text-white">
                  {{ stats.completionRate }}%
                </span>
              </div>
            </div>

            <div class="grid grid-cols-2 gap-3">
              <div class="rounded-lg bg-blue-50 p-3 text-center dark:bg-blue-900/20">
                <div class="text-2xl font-bold text-blue-600 dark:text-blue-400">{{ stats.totalTasks }}</div>
                <div class="text-xs text-gray-600 dark:text-gray-400">Tổng công việc</div>
              </div>
              <div class="rounded-lg bg-emerald-50 p-3 text-center dark:bg-emerald-900/20">
                <div class="text-2xl font-bold text-emerald-600 dark:text-emerald-400">{{ stats.completedTasks }}</div>
                <div class="text-xs text-gray-600 dark:text-gray-400">Hoàn thành</div>
              </div>
              <div class="rounded-lg bg-amber-50 p-3 text-center dark:bg-amber-900/20">
                <div class="text-2xl font-bold text-amber-600 dark:text-amber-400">{{ stats.inProgressTasks }}</div>
                <div class="text-xs text-gray-600 dark:text-gray-400">Đang làm</div>
              </div>
              <div class="rounded-lg bg-gray-50 p-3 text-center dark:bg-gray-800">
                <div class="text-2xl font-bold text-gray-600 dark:text-gray-400">{{ stats.pendingTasks }}</div>
                <div class="text-xs text-gray-600 dark:text-gray-400">Chờ xử lý</div>
              </div>
            </div>

            <div class="border-t border-gray-200 pt-3 dark:border-gray-700">
              <div class="flex justify-between text-sm">
                <span class="text-gray-600 dark:text-gray-400">Thành viên:</span>
                <span class="font-medium text-gray-900 dark:text-white">{{ stats.totalMembers }}</span>
              </div>
              <div class="flex justify-between text-sm">
                <span class="text-gray-600 dark:text-gray-400">Nhóm:</span>
                <span class="font-medium text-gray-900 dark:text-white">{{ stats.totalTeams }}</span>
              </div>
            </div>
          </div>
        </ComponentCard>

        <!-- Milestones -->
        <ComponentCard v-if="!isNew" title="Cột mốc (Milestones)">
          <div class="mb-4 flex flex-wrap items-center gap-3">
            <input
              v-model="newMilestone.milestoneName"
              type="text"
              placeholder="Tên cột mốc..."
              class="h-11 min-w-0 flex-1 rounded-lg border border-gray-300 bg-transparent px-4 text-base dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
            />
            <input
              v-model="newMilestone.dueDate"
              type="date"
              class="h-11 w-40 rounded-lg border border-gray-300 bg-transparent px-3 text-base dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
            />
            <button
              type="button"
              class="h-11 w-11 shrink-0 rounded-lg bg-brand-500 text-lg font-medium text-white hover:bg-brand-600 flex items-center justify-center shadow-sm"
              @click="addMilestone"
            >
              +
            </button>
          </div>

          <div class="space-y-2">
            <div
              v-for="ms in milestones"
              :key="ms.milestoneId"
              class="flex flex-col sm:flex-row items-start sm:items-center gap-2 rounded-lg border border-gray-200 p-2 dark:border-gray-700"
            >
              <button
                type="button"
                class="flex h-6 w-6 items-center justify-center rounded-full border-2 transition-all hover:scale-110"
                :class="ms.status === 2 ? 'border-emerald-500 bg-emerald-500 text-white hover:bg-emerald-600' : 'border-gray-300 dark:border-gray-600 hover:border-emerald-400'"
                @click="toggleMilestoneStatus(ms)"
                :title="ms.status === 2 ? 'Hủy đánh dấu hoàn thành' : 'Đánh dấu hoàn thành'"
              >
                <span v-if="ms.status === 2" class="text-sm font-bold">✓</span>
              </button>
              <div class="flex-1 min-w-0">
                <div class="text-sm font-medium break-words" :class="ms.status === 2 ? 'text-gray-400 line-through' : 'text-gray-900 dark:text-white'">
                  {{ ms.milestoneName }}
                </div>
                <div v-if="ms.dueDate" class="text-xs text-gray-500 dark:text-gray-400">
                  {{ new Date(ms.dueDate).toLocaleDateString('vi-VN') }}
                </div>
              </div>
              <span
                class="rounded-full px-2 py-0.5 text-xs"
                :class="{
                  'bg-gray-100 text-gray-600 dark:bg-gray-800 dark:text-gray-400': ms.status === 0,
                  'bg-blue-100 text-blue-600 dark:bg-blue-900/30 dark:text-blue-400': ms.status === 1,
                  'bg-emerald-100 text-emerald-600 dark:bg-emerald-900/30 dark:text-emerald-400': ms.status === 2,
                }"
              >
                {{ getMilestoneStatusText(ms.status) }}
              </span>
              <button
                type="button"
                class="text-xs text-red-500 hover:text-red-700"
                @click="deleteMilestone(ms.milestoneId)"
              >
                ×
              </button>
            </div>
            <div v-if="milestones.length === 0" class="py-4 text-center text-sm text-gray-500 dark:text-gray-400">
              Chưa có cột mốc nào
            </div>
          </div>
        </ComponentCard>
      </div>
    </div>

    <!-- Team Member Modal -->
    <div
      v-if="showTeamMemberModal"
      class="fixed inset-0 z-50 flex items-center justify-center bg-black/50"
      @click.self="showTeamMemberModal = false"
    >
      <div class="w-full max-w-md rounded-lg bg-white p-6 dark:bg-gray-900">
        <h3 class="mb-4 text-lg font-medium text-gray-900 dark:text-white">
          Quản lý thành viên: {{ selectedTeam?.teamName }}
        </h3>

        <div class="mb-4 flex items-center gap-2">
          <select
            v-model.number="newTeamMember.userId"
            class="h-9 flex-1 rounded-lg border border-gray-300 bg-transparent px-3 text-sm dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
          >
            <option :value="0" disabled>-- Chọn thành viên --</option>
            <option v-for="u in availableTeamUsers" :key="u.userId" :value="u.userId">
              {{ u.fullName || u.username }}
            </option>
          </select>
          <select
            v-model="newTeamMember.role"
            class="h-9 w-28 rounded-lg border border-gray-300 bg-transparent px-2 text-sm dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
          >
            <option value="Leader">Leader</option>
            <option value="Member">Member</option>
          </select>
          <button
            type="button"
            class="h-9 rounded-lg bg-brand-500 px-3 text-sm font-medium text-white hover:bg-brand-600"
            @click="addTeamMember"
          >
            Thêm
          </button>
        </div>

        <div class="max-h-64 overflow-y-auto">
          <div
            v-for="tm in selectedTeamMembers"
            :key="tm.teamMemberId"
            class="flex items-center justify-between border-b border-gray-100 py-2 dark:border-gray-800"
          >
            <div class="flex items-center gap-2">
              <span class="text-sm text-gray-700 dark:text-gray-300">{{ tm.fullName || tm.userName }}</span>
              <span
                class="rounded-full px-2 py-0.5 text-xs"
                :class="tm.role === 'Leader' ? 'bg-amber-100 text-amber-700' : 'bg-gray-100 text-gray-600'"
              >
                {{ tm.role }}
              </span>
            </div>
            <button
              type="button"
              class="text-xs text-red-500 hover:text-red-700"
              @click="removeTeamMember(tm.teamMemberId)"
            >
              Xóa
            </button>
          </div>
          <div v-if="selectedTeamMembers.length === 0" class="py-4 text-center text-sm text-gray-500">
            Chưa có thành viên
          </div>
        </div>

        <div class="mt-4 flex justify-end">
          <button
            type="button"
            class="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 dark:border-gray-700 dark:text-gray-300"
            @click="showTeamMemberModal = false"
          >
            Đóng
          </button>
        </div>
      </div>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import {
  projectService,
  createProject,
  getProjectById,
  updateProject,
  type CreateProjectRequest,
  type UpdateProjectRequest,
  type ProjectMember,
  type Team,
  type TeamMember,
  type Milestone,
  type ProjectStats,
} from '@/services/projectService'
import { getAllUsers, type User } from '@/services/userService'
import { authService } from '@/services/authService'
import { getUserRoles } from '@/services/roleService'

const route = useRoute()
const router = useRouter()
const idParam = Number(route.params.id)
const isNew = !idParam
const pageTitle = isNew ? 'Tạo dự án mới' : 'Chỉnh sửa dự án'

const userRoles = ref<number[]>([])
const canEditProject = computed(() => {
  // Chỉ cho phép role_id = 1, 2, 3
  return userRoles.value.some(roleId => [1, 2, 3].includes(roleId))
})

const users = ref<User[]>([])
const projectMembers = ref<ProjectMember[]>([])
const teams = ref<Team[]>([])
const teamMembersMap = ref<Record<number, TeamMember[]>>({})
const milestones = ref<Milestone[]>([])
const stats = ref<ProjectStats>({
  totalTasks: 0,
  completedTasks: 0,
  inProgressTasks: 0,
  pendingTasks: 0,
  totalMembers: 0,
  totalTeams: 0,
  completionRate: 0,
})

const form = reactive({
  projectName: '',
  description: '',
  projectCode: '',
  managerId: 0,
  priority: 1,
  status: 0,
  startDate: '',
  endDate: '',
  budget: 0,
  colorCode: '#4f46e5',
})

const newMember = reactive({ userId: 0, role: 'Member' })
const newTeam = reactive({ teamName: '', description: '' })
const newMilestone = reactive({ milestoneName: '', dueDate: '' })

const showTeamMemberModal = ref(false)
const selectedTeam = ref<Team | null>(null)
const newTeamMember = reactive({ userId: 0, role: 'Member' })

const availableUsers = computed(() => {
  const memberIds = projectMembers.value.map((m) => m.userId)
  return users.value.filter((u) => !memberIds.includes(u.userId))
})

const selectedTeamMembers = computed(() => {
  if (!selectedTeam.value) return []
  return teamMembersMap.value[selectedTeam.value.teamId] || []
})

const availableTeamUsers = computed(() => {
  const memberIds = selectedTeamMembers.value.map((m) => m.userId)
  return users.value.filter((u) => !memberIds.includes(u.userId))
})

const getTeamMembersList = (teamId: number) => {
  return teamMembersMap.value[teamId] || []
}

const getMilestoneStatusText = (status: number) => {
  switch (status) {
    case 0: return 'Chờ'
    case 1: return 'Đang làm'
    case 2: return 'Xong'
    default: return '—'
  }
}

const loadReference = async () => {
  users.value = await getAllUsers()
  const current = authService.getCurrentUser()
  if (current && !form.managerId) {
    form.managerId = current.userId
  }
  
  // Load user roles để kiểm tra quyền
  if (current?.userId) {
    try {
      const roles = await getUserRoles(current.userId)
      userRoles.value = roles.map(r => r.roleId)
    } catch (error) {
      console.error('Error loading user roles:', error)
      userRoles.value = []
    }
  }
}

const loadProject = async () => {
  if (isNew) return
  const existing = await getProjectById(idParam)
  if (!existing) return
  form.projectName = existing.projectName
  form.description = existing.description || ''
  form.projectCode = existing.projectCode || ''
  form.managerId = existing.managerId || form.managerId
  form.priority = existing.priority
  form.status = existing.status
  form.startDate = existing.startDate || ''
  form.endDate = existing.endDate || ''
  form.budget = existing.budget || 0
  form.colorCode = existing.colorCode || '#4f46e5'
}

const loadProjectData = async () => {
  if (isNew) return
  try {
    const [membersRes, teamsRes, milestonesRes, statsRes] = await Promise.all([
      projectService.getProjectMembers(idParam),
      projectService.getTeams(idParam),
      projectService.getMilestones(idParam),
      projectService.getProjectStats(idParam),
    ])
    projectMembers.value = membersRes.data || []
    teams.value = teamsRes.data || []
    milestones.value = milestonesRes.data || []
    if (statsRes.data) stats.value = statsRes.data

    // Load team members for each team
    for (const team of teams.value) {
      const tmRes = await projectService.getTeamMembers(team.teamId)
      teamMembersMap.value[team.teamId] = tmRes.data || []
    }
  } catch (e) {
    console.error('Error loading project data:', e)
  }
}

const save = async () => {
  const payload: CreateProjectRequest = {
    projectName: form.projectName,
    description: form.description,
    projectCode: form.projectCode,
    managerId: form.managerId,
    priority: form.priority,
    startDate: form.startDate,
    endDate: form.endDate,
    budget: form.budget,
    colorCode: form.colorCode,
  }

  if (isNew) {
    await createProject(payload)
  } else {
    const updatePayload: UpdateProjectRequest = {
      ...payload,
      status: form.status,
    }
    await updateProject(idParam, updatePayload)
  }
  router.push('/projects')
}

const goBack = () => {
  router.push('/projects')
}

// Project Members
const addMember = async () => {
  if (!newMember.userId) return
  await projectService.addProjectMember(idParam, newMember.userId, newMember.role)
  newMember.userId = 0
  newMember.role = 'Member'
  await loadProjectData()
}

const updateMemberRole = async (memberId: number, role: string) => {
  await projectService.updateProjectMemberRole(idParam, memberId, role)
  await loadProjectData()
}

const removeMember = async (memberId: number) => {
  await projectService.removeProjectMember(idParam, memberId)
  await loadProjectData()
}

// Teams
const addTeam = async () => {
  if (!newTeam.teamName.trim()) return
  await projectService.createTeam(idParam, newTeam.teamName, newTeam.description)
  newTeam.teamName = ''
  newTeam.description = ''
  await loadProjectData()
}

const deleteTeam = async (teamId: number) => {
  await projectService.deleteTeam(idParam, teamId)
  await loadProjectData()
}

const openTeamMemberModal = (team: Team) => {
  selectedTeam.value = team
  newTeamMember.userId = 0
  newTeamMember.role = 'Member'
  showTeamMemberModal.value = true
}

// Team Members
const addTeamMember = async () => {
  if (!selectedTeam.value || !newTeamMember.userId) return
  await projectService.addTeamMember(selectedTeam.value.teamId, newTeamMember.userId, newTeamMember.role)
  newTeamMember.userId = 0
  newTeamMember.role = 'Member'
  const tmRes = await projectService.getTeamMembers(selectedTeam.value.teamId)
  teamMembersMap.value[selectedTeam.value.teamId] = tmRes.data || []
}

const removeTeamMember = async (memberId: number) => {
  if (!selectedTeam.value) return
  await projectService.removeTeamMember(selectedTeam.value.teamId, memberId)
  const tmRes = await projectService.getTeamMembers(selectedTeam.value.teamId)
  teamMembersMap.value[selectedTeam.value.teamId] = tmRes.data || []
}

// Milestones
const addMilestone = async () => {
  if (!newMilestone.milestoneName.trim()) return
  await projectService.createMilestone(idParam, {
    milestoneName: newMilestone.milestoneName,
    dueDate: newMilestone.dueDate || undefined,
    status: 0,
  })
  newMilestone.milestoneName = ''
  newMilestone.dueDate = ''
  await loadProjectData()
}

const toggleMilestoneStatus = async (ms: Milestone) => {
  // Toggle giữa hoàn thành (2) và chưa hoàn thành (0)
  // Nếu đang ở trạng thái khác (1 = đang làm), chuyển về 0 trước
  const newStatus = ms.status === 2 ? 0 : 2
  // Backend yêu cầu đầy đủ thông tin milestone, không chỉ status
  await projectService.updateMilestone(idParam, ms.milestoneId, {
    milestoneName: ms.milestoneName,
    description: ms.description,
    dueDate: ms.dueDate,
    status: newStatus,
  })
  await loadProjectData()
}

const deleteMilestone = async (milestoneId: number) => {
  await projectService.deleteMilestone(idParam, milestoneId)
  await loadProjectData()
}

onMounted(async () => {
  await Promise.all([loadReference(), loadProject()])
  await loadProjectData()
})
</script>
