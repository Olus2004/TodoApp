<template>
  <AdminLayout>
    <PageBreadcrumb :title="pageTitle" subtitle="Chi tiết công việc, checklist, lịch sử thay đổi" />

    <div class="grid grid-cols-1 gap-6 lg:grid-cols-3">
      <!-- Main Form -->
      <div class="space-y-4 lg:col-span-2">
        <!-- View Mode: Chi tiết công việc -->
        <ComponentCard v-if="!isNew && !isEditMode" :title="pageTitle" subtitle="Xem thông tin chi tiết công việc">
          <div class="space-y-6">
            <!-- Header với nút chỉnh sửa -->
            <div class="flex items-center justify-between border-b border-gray-200 pb-4 dark:border-gray-700">
              <div>
                <h2 class="text-xl font-bold text-gray-900 dark:text-white">{{ form.title || 'Chưa có tiêu đề' }}</h2>
                <div class="mt-2 flex flex-wrap items-center gap-2">
                  <span
                    class="rounded-full px-3 py-1 text-xs font-medium"
                    :class="statusClass(form.status)"
                  >
                    {{ statusLabel(form.status) }}
                  </span>
                  <span
                    class="rounded-full px-3 py-1 text-xs font-medium"
                    :class="priorityClass(form.priority)"
                  >
                    {{ priorityLabel(form.priority) }}
                  </span>
                  <span v-if="form.progressPercentage > 0" class="text-xs text-gray-500 dark:text-gray-400">
                    Tiến độ: {{ form.progressPercentage }}%
                  </span>
                </div>
              </div>
              <button
                type="button"
                @click="isEditMode = true"
                class="flex items-center gap-2 rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
              >
                <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                </svg>
                Chỉnh sửa
              </button>
            </div>

            <!-- Mô tả -->
            <div>
              <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Mô tả</h3>
              <div class="rounded-lg border border-gray-200 bg-gray-50 p-4 dark:border-gray-700 dark:bg-gray-800">
                <p v-if="form.description" class="whitespace-pre-wrap text-sm text-gray-700 dark:text-gray-300">{{ form.description }}</p>
                <p v-else class="text-sm italic text-gray-400 dark:text-gray-500">Chưa có mô tả</p>
              </div>
            </div>

            <!-- Thông tin chi tiết -->
            <div class="grid grid-cols-1 gap-4 md:grid-cols-2">
              <div>
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Danh mục</h3>
                <p class="text-sm text-gray-600 dark:text-gray-400">
                  {{ getCategoryName(form.categoryId) || 'Không có danh mục' }}
                </p>
              </div>
              <div>
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Dự án</h3>
                <p class="text-sm text-gray-600 dark:text-gray-400">
                  {{ getProjectName(form.projectId) || 'Không thuộc dự án' }}
                </p>
              </div>
              <div>
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Người được giao</h3>
                <p class="text-sm text-gray-600 dark:text-gray-400">
                  {{ getAssigneeName(form.assignedTo) || 'Chưa phân công' }}
                </p>
              </div>
              <div>
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Người tạo</h3>
                <p class="text-sm text-gray-600 dark:text-gray-400">
                  {{ getCreatorName(form.createdBy) || 'N/A' }}
                </p>
              </div>
              <div>
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Ngày bắt đầu</h3>
                <p class="text-sm text-gray-600 dark:text-gray-400">
                  {{ form.startDate ? formatDate(form.startDate) : 'Chưa đặt' }}
                </p>
              </div>
              <div>
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Hạn hoàn thành</h3>
                <p class="text-sm text-gray-600 dark:text-gray-400">
                  {{ form.dueDate ? formatDate(form.dueDate) : 'Chưa đặt' }}
                </p>
              </div>
              <div>
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Ước tính</h3>
                <p class="text-sm text-gray-600 dark:text-gray-400">
                  {{ form.estimatedHours ? `${form.estimatedHours} giờ` : 'Chưa ước tính' }}
                </p>
              </div>
              <div>
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Thực tế</h3>
                <p class="text-sm text-gray-600 dark:text-gray-400">
                  {{ form.actualHours ? `${form.actualHours} giờ` : 'Chưa có' }}
                </p>
              </div>
              <div v-if="form.tags && form.tags.trim()">
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Tags</h3>
                <div class="flex flex-wrap gap-2">
                  <span
                    v-for="tag in form.tags.split(',').filter(t => t && t.trim())"
                    :key="tag"
                    class="rounded-full bg-gray-100 px-2 py-1 text-xs text-gray-600 dark:bg-gray-700 dark:text-gray-300"
                  >
                    {{ tag.trim() }}
                  </span>
                </div>
              </div>
              <div v-if="form.isRecurring">
                <h3 class="mb-2 text-sm font-semibold text-gray-700 dark:text-gray-300">Công việc lặp</h3>
                <p class="text-sm text-gray-600 dark:text-gray-400">Có</p>
              </div>
            </div>

            <!-- Progress Bar -->
            <div v-if="form.progressPercentage > 0">
              <div class="mb-2 flex items-center justify-between">
                <h3 class="text-sm font-semibold text-gray-700 dark:text-gray-300">Tiến độ</h3>
                <span class="text-sm font-medium text-gray-600 dark:text-gray-400">{{ form.progressPercentage }}%</span>
              </div>
              <div class="h-2 w-full rounded-full bg-gray-200 dark:bg-gray-700">
                <div
                  class="h-2 rounded-full bg-brand-500 transition-all"
                  :style="{ width: `${form.progressPercentage}%` }"
                ></div>
              </div>
            </div>
          </div>
        </ComponentCard>

        <!-- Edit Mode: Form chỉnh sửa -->
        <ComponentCard v-else :title="pageTitle" :subtitle="isNew ? 'Tạo công việc mới' : 'Chỉnh sửa thông tin công việc'">
          <form class="space-y-4" @submit.prevent="save">
            <div>
              <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Tiêu đề</label>
              <input
                v-model="form.title"
                type="text"
                required
                class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              />
            </div>
            <div>
              <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Mô tả</label>
              <textarea
                v-model="form.description"
                rows="5"
                placeholder="Nhập mô tả chi tiết về công việc..."
                class="w-full rounded-lg border border-gray-300 bg-transparent px-3 py-2 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              />
              <div v-if="form.description" class="mt-2 text-xs text-gray-500 dark:text-gray-400">
                {{ form.description.length }} ký tự
              </div>
            </div>

            <div class="grid grid-cols-1 gap-4 md:grid-cols-3">
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Danh mục</label>
                <select
                  v-model.number="form.categoryId"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                >
                  <option :value="undefined">Không có danh mục</option>
                  <option v-for="c in categories" :key="c.categoryId" :value="c.categoryId">
                    {{ c.categoryName }}
                  </option>
                </select>
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Dự án</label>
                <select
                  v-model.number="form.projectId"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                >
                  <option :value="undefined">Không thuộc dự án</option>
                  <option v-for="p in projects" :key="p.projectId" :value="p.projectId">
                    {{ p.projectName }}
                  </option>
                </select>
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Người được giao</label>
                <select
                  v-model.number="form.assignedTo"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                >
                  <option :value="undefined">Chưa phân công</option>
                  <option v-for="u in users" :key="u.userId" :value="u.userId">
                    {{ u.fullName || u.username }}
                  </option>
                </select>
              </div>
            </div>

            <div class="grid grid-cols-1 gap-4 md:grid-cols-4">
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Ưu tiên</label>
                <select
                  v-model.number="form.priority"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                >
                  <option :value="1">Thấp</option>
                  <option :value="2">Trung bình</option>
                  <option :value="3">Cao</option>
                  <option :value="4">Khẩn cấp</option>
                </select>
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Trạng thái</label>
                <select
                  v-model.number="form.status"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                >
                  <option :value="0">Mới</option>
                  <option :value="1">Đang làm</option>
                  <option :value="2">Đang review</option>
                  <option :value="3">Hoàn thành</option>
                  <option :value="4">Tạm hoãn</option>
                  <option :value="5">Hủy</option>
                </select>
              </div>
              <div class="md:col-span-2">
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">
                  Tiến độ: {{ form.progressPercentage }}%
                </label>
                <input
                  v-model.number="form.progressPercentage"
                  type="range"
                  min="0"
                  max="100"
                  step="5"
                  class="h-10 w-full"
                />
              </div>
            </div>

            <div class="grid grid-cols-1 gap-4 md:grid-cols-4">
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Ngày bắt đầu</label>
                <input
                  v-model="form.startDate"
                  type="date"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Hạn hoàn thành</label>
                <input
                  v-model="form.dueDate"
                  type="date"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Ước tính (giờ)</label>
                <input
                  v-model.number="form.estimatedHours"
                  type="number"
                  min="0"
                  step="0.5"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Thực tế (giờ)</label>
                <input
                  v-model.number="form.actualHours"
                  type="number"
                  min="0"
                  step="0.5"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
            </div>

            <div class="grid grid-cols-1 gap-4 md:grid-cols-2">
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Tags</label>
                <input
                  v-model="form.tags"
                  type="text"
                  placeholder="bug, feature, urgent..."
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                />
              </div>
              <div>
                <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Công việc cha (Parent Task)</label>
                <select
                  v-model.number="form.parentTaskId"
                  class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                >
                  <option :value="undefined">Không có (đây là task chính)</option>
                  <option v-for="t in parentTasks" :key="t.taskId" :value="t.taskId">
                    {{ t.title }}
                  </option>
                </select>
              </div>
            </div>

            <div class="flex items-center gap-4">
              <label class="inline-flex items-center gap-2 text-xs font-medium text-gray-600 dark:text-gray-300">
                <input
                  v-model="form.isRecurring"
                  type="checkbox"
                  class="h-4 w-4 rounded border-gray-300 text-brand-500 focus:ring-brand-500 dark:border-gray-700 dark:bg-gray-900"
                />
                Công việc lặp (recurring)
              </label>
            </div>

            <!-- Recurring Settings -->
            <div v-if="form.isRecurring" class="rounded-lg border border-purple-200 bg-purple-50 p-4 dark:border-purple-800 dark:bg-purple-900/20">
              <h4 class="mb-3 text-sm font-medium text-purple-700 dark:text-purple-300">Cài đặt lặp lại</h4>
              <div class="grid grid-cols-1 gap-4 md:grid-cols-3">
                <div>
                  <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Kiểu lặp</label>
                  <select
                    v-model.number="recurring.pattern"
                    class="h-10 w-full rounded-lg border border-gray-300 bg-white px-3 text-sm dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                  >
                    <option :value="1">Hàng ngày</option>
                    <option :value="2">Hàng tuần</option>
                    <option :value="3">Hàng tháng</option>
                    <option :value="4">Hàng năm</option>
                  </select>
                </div>
                <div>
                  <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Khoảng cách</label>
                  <input
                    v-model.number="recurring.interval"
                    type="number"
                    min="1"
                    class="h-10 w-full rounded-lg border border-gray-300 bg-white px-3 text-sm dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                  />
                </div>
                <div>
                  <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Kết thúc lặp</label>
                  <input
                    v-model="recurring.endDate"
                    type="date"
                    class="h-10 w-full rounded-lg border border-gray-300 bg-white px-3 text-sm dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                  />
                </div>
              </div>
            </div>

            <div class="flex justify-end gap-2 pt-2">
              <button
                v-if="!isNew"
                type="button"
                class="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 dark:border-gray-700 dark:text-gray-300 dark:hover:bg-gray-800 disabled:opacity-50 disabled:cursor-not-allowed"
                :disabled="isSaving"
                @click="cancelEdit"
              >
                Hủy
              </button>
              <button
                v-else
                type="button"
                class="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 dark:border-gray-700 dark:text-gray-300 dark:hover:bg-gray-800 disabled:opacity-50 disabled:cursor-not-allowed"
                :disabled="isSaving"
                @click="goBack"
              >
                Hủy
              </button>
              <button
                type="submit"
                class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600 disabled:opacity-50 disabled:cursor-not-allowed flex items-center gap-2"
                :disabled="isSaving"
              >
                <span v-if="isSaving" class="h-4 w-4 animate-spin rounded-full border-2 border-white border-t-transparent"></span>
                {{ isSaving ? 'Đang lưu...' : (isNew ? 'Tạo công việc' : 'Lưu thay đổi') }}
              </button>
            </div>
          </form>
        </ComponentCard>

        <!-- Subtasks Section -->
        <ComponentCard v-if="!isNew" title="Công việc con (Subtasks)" subtitle="Quản lý các task con">
          <div class="mb-4 flex gap-2">
            <input
              v-model="newSubtaskTitle"
              type="text"
              placeholder="Thêm công việc con..."
              class="h-10 flex-1 rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              @keyup.enter="addSubtask"
            />
            <button
              type="button"
              class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
              @click="addSubtask"
            >
              Thêm
            </button>
          </div>
          <div class="space-y-2">
            <div
              v-for="sub in subtasks"
              :key="sub.taskId"
              class="flex items-center gap-3 rounded-lg border border-gray-200 p-3 dark:border-gray-700"
            >
              <input
                type="checkbox"
                :checked="sub.status === 3"
                class="h-4 w-4 rounded border-gray-300 text-brand-500"
                @change="toggleSubtaskComplete(sub)"
              />
              <div class="flex-1">
                <span :class="{ 'line-through text-gray-400': sub.status === 3 }">{{ sub.title }}</span>
                <div class="mt-1 flex items-center gap-2">
                  <span class="text-xs text-gray-500">{{ sub.assigneeName || 'Chưa giao' }}</span>
                  <span
                    class="rounded-full px-2 py-0.5 text-[10px] font-medium"
                    :class="priorityClass(sub.priority)"
                  >
                    {{ priorityLabel(sub.priority) }}
                  </span>
                </div>
              </div>
              <button
                class="text-xs text-rose-500 hover:text-rose-600"
                @click="removeSubtask(sub)"
              >
                Xóa
              </button>
            </div>
            <p v-if="subtasks.length === 0" class="text-center text-sm text-gray-500 dark:text-gray-400">
              Chưa có công việc con nào.
            </p>
          </div>
        </ComponentCard>
      </div>

      <!-- Sidebar -->
      <div class="space-y-4">
        <!-- Checklist -->
        <ComponentCard title="Checklist">
          <div class="mb-3 flex gap-2">
            <input
              v-model="newChecklistItem"
              type="text"
              placeholder="Thêm mục checklist..."
              class="h-9 flex-1 rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              @keyup.enter="addChecklistItem"
            />
            <button
              type="button"
              class="rounded-lg bg-emerald-500 px-3 py-1.5 text-xs font-medium text-white hover:bg-emerald-600"
              @click="addChecklistItem"
            >
              +
            </button>
          </div>
          <div class="space-y-2">
            <div
              v-for="(item, idx) in checklist"
              :key="idx"
              class="flex items-center gap-2 rounded border border-gray-100 p-2 dark:border-gray-800"
            >
              <input
                type="checkbox"
                v-model="item.isCompleted"
                class="h-4 w-4 rounded border-gray-300 text-emerald-500"
              />
              <span
                class="flex-1 text-sm"
                :class="{ 'line-through text-gray-400': item.isCompleted }"
              >
                {{ item.itemTitle }}
              </span>
              <button
                class="text-xs text-rose-500 hover:text-rose-600"
                @click="removeChecklistItem(idx)"
              >
                ×
              </button>
            </div>
            <p v-if="checklist.length === 0" class="text-center text-xs text-gray-500 dark:text-gray-400">
              Chưa có mục nào.
            </p>
          </div>
          <div v-if="checklist.length > 0" class="mt-3">
            <div class="flex items-center gap-2 text-xs text-gray-500 dark:text-gray-400">
              <div class="h-1.5 flex-1 rounded-full bg-gray-100 dark:bg-gray-800">
                <div
                  class="h-1.5 rounded-full bg-emerald-500"
                  :style="{ width: `${checklistProgress}%` }"
                ></div>
              </div>
              <span>{{ checklistProgress }}%</span>
            </div>
          </div>
        </ComponentCard>

        <!-- Attachments -->
        <ComponentCard title="Tệp đính kèm" subtitle="Quản lý các tệp đính kèm của công việc">
          <div class="space-y-3">
            <div class="flex items-center gap-2">
              <label
                for="file-upload"
                class="flex cursor-pointer items-center gap-2 rounded-lg border border-brand-500 bg-brand-50 px-4 py-2 text-sm font-medium text-brand-600 hover:bg-brand-100 dark:border-brand-500 dark:bg-brand-900/20 dark:text-brand-400 dark:hover:bg-brand-900/30"
              >
                <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
                </svg>
                Thêm tệp đính kèm
              </label>
              <input id="file-upload" type="file" class="hidden" multiple @change="handleFileUpload" />
              <span v-if="isUploadingAttachments" class="flex items-center gap-1 text-xs text-gray-500 dark:text-gray-400">
                <div class="h-3 w-3 animate-spin rounded-full border-2 border-brand-500 border-t-transparent"></div>
                Đang tải lên...
              </span>
            </div>
            
            <div v-if="attachments.length > 0" class="space-y-2">
              <div
                v-for="(file, idx) in attachments"
                :key="idx"
                class="flex items-center gap-3 rounded-lg border border-gray-200 bg-white p-3 transition hover:bg-gray-50 dark:border-gray-700 dark:bg-gray-800 dark:hover:bg-gray-700"
              >
                <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-gray-100 dark:bg-gray-700">
                  <svg class="h-5 w-5 text-gray-600 dark:text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                  </svg>
                </div>
                <div class="flex-1 min-w-0">
                  <div class="truncate text-sm font-medium text-gray-900 dark:text-white">{{ file.fileName }}</div>
                  <div class="flex items-center gap-2 text-xs text-gray-500 dark:text-gray-400">
                    <span>{{ formatFileSize(file.fileSize) }}</span>
                    <span v-if="file.fileType" class="text-gray-400">•</span>
                    <span v-if="file.fileType">{{ file.fileType }}</span>
                  </div>
                </div>
                <div class="flex items-center gap-1">
                  <button
                    v-if="file.attachmentId"
                    type="button"
                    @click="downloadAttachmentFile(file)"
                    class="rounded-lg px-3 py-1.5 text-xs font-medium text-brand-600 hover:bg-brand-50 dark:text-brand-400 dark:hover:bg-brand-900/20"
                    title="Tải xuống"
                  >
                    <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4" />
                    </svg>
                  </button>
                  <button
                    type="button"
                    @click="removeAttachment(idx)"
                    class="rounded-lg px-3 py-1.5 text-xs font-medium text-rose-600 hover:bg-rose-50 dark:text-rose-400 dark:hover:bg-rose-900/20"
                    title="Xóa"
                  >
                    <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                    </svg>
                  </button>
                </div>
              </div>
            </div>
            
            <div v-else class="rounded-lg border-2 border-dashed border-gray-300 bg-gray-50 p-8 text-center dark:border-gray-700 dark:bg-gray-800/50">
              <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M7 16a4 4 0 01-.88-7.903A5 5 0 1115.9 6L16 6a5 5 0 011 9.9M15 13l-3-3m0 0l-3 3m3-3v12" />
              </svg>
              <p class="mt-2 text-sm text-gray-500 dark:text-gray-400">Chưa có tệp đính kèm</p>
              <p class="text-xs text-gray-400 dark:text-gray-500">Nhấn "Thêm tệp đính kèm" để thêm tệp</p>
            </div>
          </div>
        </ComponentCard>

        <!-- Time Tracking Section -->
        <ComponentCard v-if="!isNew" title="Ghi nhận thời gian làm việc">
          <div class="mb-4 space-y-3">
            <div class="flex items-center justify-between">
              <div>
                <p class="text-sm font-medium text-gray-900 dark:text-white">Tổng thời gian</p>
                <p class="text-2xl font-bold text-brand-600 dark:text-brand-400">{{ totalTrackedTime }} giờ</p>
              </div>
              <button
                v-if="!isTracking"
                type="button"
                class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
                @click="startTracking"
              >
                ▶ Bắt đầu
              </button>
              <button
                v-else
                type="button"
                class="rounded-lg bg-rose-500 px-4 py-2 text-sm font-medium text-white hover:bg-rose-600"
                @click="stopTracking"
              >
                ⏸ Dừng
              </button>
            </div>

            <div v-if="isTracking" class="rounded-lg border border-brand-200 bg-brand-50 p-3 dark:border-brand-800 dark:bg-brand-900/20">
              <div class="flex items-center justify-between">
                <div>
                  <p class="text-xs text-gray-600 dark:text-gray-400">Đang theo dõi</p>
                  <p class="text-lg font-semibold text-brand-600 dark:text-brand-400">{{ currentTrackingTime }}</p>
                </div>
                <div class="h-3 w-3 animate-pulse rounded-full bg-brand-500"></div>
              </div>
            </div>

            <div>
              <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Ghi chú</label>
              <textarea
                v-model="trackingDescription"
                rows="2"
                placeholder="Mô tả công việc đã làm..."
                class="w-full rounded-lg border border-gray-300 bg-transparent px-3 py-2 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              ></textarea>
            </div>
          </div>

          <div class="space-y-2">
            <div class="mb-2 flex items-center justify-between">
              <h4 class="text-sm font-medium text-gray-900 dark:text-white">Lịch sử ghi nhận</h4>
              <button
                type="button"
                class="text-xs text-brand-500 hover:text-brand-600"
                @click="loadTimeTracking"
              >
                Làm mới
              </button>
            </div>
            <div
              v-for="tracking in timeTracking"
              :key="tracking.timeTrackingId"
              class="flex items-center justify-between rounded-lg border p-3 dark:border-gray-700"
            >
              <div class="flex-1">
                <div class="text-sm font-medium text-gray-900 dark:text-white">
                  {{ formatDuration(tracking.duration || 0) }}
                </div>
                <div class="text-xs text-gray-500 dark:text-gray-400">
                  {{ formatDate(tracking.startTime) }}
                  <span v-if="tracking.endTime"> - {{ formatDate(tracking.endTime) }}</span>
                </div>
                <div v-if="tracking.description" class="mt-1 text-xs text-gray-600 dark:text-gray-300">
                  {{ tracking.description }}
                </div>
              </div>
              <button
                v-if="tracking.userId === currentUser?.userId && !tracking.endTime"
                type="button"
                class="text-xs text-rose-500 hover:text-rose-600"
                @click="stopTrackingById(tracking.timeTrackingId)"
              >
                Dừng
              </button>
            </div>
            <div v-if="timeTracking.length === 0" class="py-4 text-center text-xs text-gray-500 dark:text-gray-400">
              Chưa có ghi nhận thời gian nào
            </div>
          </div>
        </ComponentCard>

        <!-- Time Tracking Section -->
        <ComponentCard v-if="!isNew" title="Ghi nhận thời gian làm việc">
          <div class="mb-4 space-y-3">
            <div class="flex items-center justify-between">
              <div>
                <p class="text-sm font-medium text-gray-900 dark:text-white">Tổng thời gian</p>
                <p class="text-2xl font-bold text-brand-600 dark:text-brand-400">{{ totalTrackedTime }} giờ</p>
              </div>
              <button
                v-if="!isTracking"
                type="button"
                class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
                @click="startTracking"
              >
                ▶ Bắt đầu
              </button>
              <button
                v-else
                type="button"
                class="rounded-lg bg-rose-500 px-4 py-2 text-sm font-medium text-white hover:bg-rose-600"
                @click="stopTracking"
              >
                ⏸ Dừng
              </button>
            </div>

            <div v-if="isTracking" class="rounded-lg border border-brand-200 bg-brand-50 p-3 dark:border-brand-800 dark:bg-brand-900/20">
              <div class="flex items-center justify-between">
                <div>
                  <p class="text-xs text-gray-600 dark:text-gray-400">Đang theo dõi</p>
                  <p class="text-lg font-semibold text-brand-600 dark:text-brand-400">{{ currentTrackingTime }}</p>
                </div>
                <div class="h-3 w-3 animate-pulse rounded-full bg-brand-500"></div>
              </div>
            </div>

            <div>
              <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Ghi chú</label>
              <textarea
                v-model="trackingDescription"
                rows="2"
                placeholder="Mô tả công việc đã làm..."
                class="w-full rounded-lg border border-gray-300 bg-transparent px-3 py-2 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              ></textarea>
            </div>
          </div>

          <div class="space-y-2">
            <div class="mb-2 flex items-center justify-between">
              <h4 class="text-sm font-medium text-gray-900 dark:text-white">Lịch sử ghi nhận</h4>
              <button
                type="button"
                class="text-xs text-brand-500 hover:text-brand-600"
                @click="loadTimeTracking"
              >
                Làm mới
              </button>
            </div>
            <div
              v-for="tracking in timeTracking"
              :key="tracking.timeTrackingId"
              class="flex items-center justify-between rounded-lg border p-3 dark:border-gray-700"
            >
              <div class="flex-1">
                <div class="text-sm font-medium text-gray-900 dark:text-white">
                  {{ formatDuration(tracking.duration || 0) }}
                </div>
                <div class="text-xs text-gray-500 dark:text-gray-400">
                  {{ formatDate(tracking.startTime) }}
                  <span v-if="tracking.endTime"> - {{ formatDate(tracking.endTime) }}</span>
                </div>
                <div v-if="tracking.description" class="mt-1 text-xs text-gray-600 dark:text-gray-300">
                  {{ tracking.description }}
                </div>
              </div>
              <button
                v-if="tracking.userId === currentUser?.userId && !tracking.endTime"
                type="button"
                class="text-xs text-rose-500 hover:text-rose-600"
                @click="stopTrackingById(tracking.timeTrackingId)"
              >
                Dừng
              </button>
            </div>
            <div v-if="timeTracking.length === 0" class="py-4 text-center text-xs text-gray-500 dark:text-gray-400">
              Chưa có ghi nhận thời gian nào
            </div>
          </div>
        </ComponentCard>

        <!-- Comments Section -->
        <ComponentCard v-if="!isNew" title="Bình luận">
          <div class="mb-3 flex gap-2">
            <textarea
              v-model="newComment"
              rows="2"
              placeholder="Viết bình luận... (dùng @username để mention)"
              class="h-20 flex-1 rounded-lg border border-gray-300 bg-transparent px-3 py-2 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
            ></textarea>
            <button
              type="button"
              class="h-20 rounded-lg bg-brand-500 px-4 text-sm font-medium text-white hover:bg-brand-600"
              @click="addComment"
            >
              Gửi
            </button>
          </div>

          <div class="space-y-4">
            <div
              v-for="comment in topLevelComments"
              :key="comment.commentId"
              class="rounded-lg border border-gray-200 p-3 dark:border-gray-700"
            >
              <div class="mb-2 flex items-start justify-between">
                <div class="flex items-center gap-2">
                  <div class="flex h-8 w-8 items-center justify-center rounded-full bg-brand-100 text-xs font-medium text-brand-600 dark:bg-brand-900/30 dark:text-brand-300">
                    {{ (comment.fullName || comment.userName || 'U').charAt(0).toUpperCase() }}
                  </div>
                  <div>
                    <div class="text-sm font-medium text-gray-900 dark:text-white">
                      {{ comment.fullName || comment.userName || 'Unknown' }}
                    </div>
                    <div class="text-xs text-gray-500 dark:text-gray-400">
                      {{ formatDate(comment.createdAt) }}
                    </div>
                  </div>
                </div>
                <button
                  v-if="comment.userId === currentUser?.userId"
                  type="button"
                  class="text-xs text-rose-500 hover:text-rose-600"
                  @click="deleteCommentHandler(comment.commentId)"
                >
                  Xóa
                </button>
              </div>
              <div class="mb-2 text-sm text-gray-700 dark:text-gray-300" v-html="formatCommentContent(comment.content)"></div>
              
              <!-- Reply button -->
              <button
                type="button"
                class="text-xs text-brand-500 hover:text-brand-600"
                @click="toggleReply(comment.commentId)"
              >
                {{ showReplyInput === comment.commentId ? 'Hủy' : 'Trả lời' }}
              </button>

              <!-- Reply input -->
              <div v-if="showReplyInput === comment.commentId" class="mt-2 flex gap-2">
                <textarea
                  v-model="replyTexts[comment.commentId]"
                  rows="2"
                  placeholder="Viết phản hồi..."
                  class="h-16 flex-1 rounded-lg border border-gray-300 bg-transparent px-3 py-2 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
                ></textarea>
                <button
                  type="button"
                  class="h-16 rounded-lg bg-brand-500 px-3 text-sm font-medium text-white hover:bg-brand-600"
                  @click="addReply(comment.commentId)"
                >
                  Gửi
                </button>
              </div>

              <!-- Replies -->
              <div v-if="getReplies(comment.commentId).length > 0" class="mt-3 space-y-2 border-l-2 border-gray-200 pl-3 dark:border-gray-700">
                <div
                  v-for="reply in getReplies(comment.commentId)"
                  :key="reply.commentId"
                  class="rounded-lg bg-gray-50 p-2 dark:bg-gray-800"
                >
                  <div class="mb-1 flex items-center gap-2">
                    <div class="flex h-6 w-6 items-center justify-center rounded-full bg-blue-100 text-[10px] font-medium text-blue-600 dark:bg-blue-900/30 dark:text-blue-300">
                      {{ (reply.fullName || reply.userName || 'U').charAt(0).toUpperCase() }}
                    </div>
                    <span class="text-xs font-medium text-gray-900 dark:text-white">
                      {{ reply.fullName || reply.userName || 'Unknown' }}
                    </span>
                    <span class="text-xs text-gray-500 dark:text-gray-400">
                      {{ formatDate(reply.createdAt) }}
                    </span>
                    <button
                      v-if="reply.userId === currentUser?.userId"
                      type="button"
                      class="ml-auto text-xs text-rose-500 hover:text-rose-600"
                      @click="deleteCommentHandler(reply.commentId)"
                    >
                      ×
                    </button>
                  </div>
                  <div class="text-xs text-gray-700 dark:text-gray-300" v-html="formatCommentContent(reply.content)"></div>
                </div>
              </div>
            </div>

            <div v-if="comments.length === 0" class="py-4 text-center text-sm text-gray-500 dark:text-gray-400">
              Chưa có bình luận nào. Hãy là người đầu tiên bình luận!
            </div>
          </div>
        </ComponentCard>

        <!-- Task History -->
        <ComponentCard v-if="!isNew" title="Lịch sử thay đổi">
          <div class="max-h-64 space-y-3 overflow-y-auto">
            <div
              v-for="(log, idx) in history"
              :key="idx"
              class="border-l-2 border-gray-200 pl-3 dark:border-gray-700"
            >
              <div class="text-xs font-medium text-gray-700 dark:text-gray-300">
                {{ log.fieldName }}
              </div>
              <div class="mt-0.5 text-xs text-gray-500 dark:text-gray-400">
                <span class="line-through">{{ log.oldValue || '(trống)' }}</span>
                → <span class="text-emerald-600 dark:text-emerald-400">{{ log.newValue || '(trống)' }}</span>
              </div>
              <div class="mt-1 text-[10px] text-gray-400">
                {{ log.changedByName }} • {{ formatDate(log.changedAt) }}
              </div>
            </div>
            <p v-if="history.length === 0" class="text-center text-xs text-gray-500 dark:text-gray-400">
              Chưa có lịch sử thay đổi.
            </p>
          </div>
        </ComponentCard>

        <!-- Task Info -->
        <ComponentCard v-if="!isNew" title="Thông tin" subtitle="Metadata">
          <div class="space-y-2 text-xs">
            <div class="flex justify-between">
              <span class="text-gray-500 dark:text-gray-400">Người tạo:</span>
              <span class="font-medium text-gray-700 dark:text-gray-300">{{ taskInfo.creatorName || '—' }}</span>
            </div>
            <div class="flex justify-between">
              <span class="text-gray-500 dark:text-gray-400">Ngày tạo:</span>
              <span class="font-medium text-gray-700 dark:text-gray-300">{{ formatDate(taskInfo.createdAt) }}</span>
            </div>
            <div class="flex justify-between">
              <span class="text-gray-500 dark:text-gray-400">Cập nhật:</span>
              <span class="font-medium text-gray-700 dark:text-gray-300">{{ formatDate(taskInfo.updatedAt) }}</span>
            </div>
            <div v-if="taskInfo.completedAt" class="flex justify-between">
              <span class="text-gray-500 dark:text-gray-400">Hoàn thành:</span>
              <span class="font-medium text-emerald-600 dark:text-emerald-400">{{ formatDate(taskInfo.completedAt) }}</span>
            </div>
          </div>
        </ComponentCard>
      </div>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, onUnmounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import { createTask, getTaskById, updateTask, getTasks, deleteTask, type CreateTaskRequest, type UpdateTaskRequest, type TodoTask } from '@/services/taskService'
import { getProjects, type Project } from '@/services/projectService'
import { getAllUsers, type User } from '@/services/userService'
import { authService } from '@/services/authService'
import { getCommentsByTaskId, createComment, deleteComment, type Comment } from '@/services/commentService'
import { getTimeTrackingByTask, createTimeTracking, updateTimeTracking, type TimeTracking } from '@/services/reportService'
import { getAttachmentsByTaskId, uploadAttachment, deleteAttachment, downloadAttachment, type Attachment as AttachmentType } from '@/services/attachmentService'

interface Category {
  categoryId: number
  categoryName: string
}

interface ChecklistItem {
  checklistId?: number
  itemTitle: string
  isCompleted: boolean
  orderIndex: number
}

interface Attachment {
  attachmentId?: number
  fileName: string
  filePath: string
  fileSize?: number
  fileType?: string
  file?: File // File object cho file mới upload
}

interface HistoryLog {
  historyId: number
  fieldName: string
  oldValue?: string
  newValue?: string
  changedBy: number
  changedByName?: string
  changedAt: string
}

const route = useRoute()
const router = useRouter()

const idParam = Number(route.params.id)
const isNew = !idParam
const isEditMode = ref(isNew) // Mặc định: task mới = edit mode, task cũ = view mode
const pageTitle = computed(() => {
  if (isNew) return 'Tạo công việc mới'
  return isEditMode.value ? 'Chỉnh sửa công việc' : 'Chi tiết công việc'
})

const projects = ref<Project[]>([])
const users = ref<User[]>([])
const categories = ref<Category[]>([
  { categoryId: 1, categoryName: 'Phát triển' },
  { categoryId: 2, categoryName: 'Thiết kế' },
  { categoryId: 3, categoryName: 'Testing' },
  { categoryId: 4, categoryName: 'Nghiên cứu' },
  { categoryId: 5, categoryName: 'Họp/Meeting' },
  { categoryId: 6, categoryName: 'Tài liệu' },
])
const parentTasks = ref<TodoTask[]>([])
const subtasks = ref<TodoTask[]>([])

const form = reactive({
  title: '',
  description: '',
  categoryId: undefined as number | undefined,
  projectId: undefined as number | undefined,
  assignedTo: undefined as number | undefined,
  priority: 2,
  status: 0,
  progressPercentage: 0,
  startDate: '',
  dueDate: '',
  estimatedHours: 0,
  actualHours: 0,
  tags: '',
  isRecurring: false,
  parentTaskId: undefined as number | undefined,
})

const recurring = reactive({
  pattern: 1,
  interval: 1,
  endDate: '',
})

const taskInfo = reactive({
  creatorName: '',
  createdAt: '',
  updatedAt: '',
  completedAt: '',
})

// Checklist
const checklist = ref<ChecklistItem[]>([])
const newChecklistItem = ref('')

const addChecklistItem = () => {
  if (!newChecklistItem.value.trim()) return
  checklist.value.push({
    itemTitle: newChecklistItem.value.trim(),
    isCompleted: false,
    orderIndex: checklist.value.length,
  })
  newChecklistItem.value = ''
}

const removeChecklistItem = (idx: number) => {
  checklist.value.splice(idx, 1)
}

const checklistProgress = computed(() => {
  if (checklist.value.length === 0) return 0
  const completed = checklist.value.filter((c) => c.isCompleted).length
  return Math.round((completed / checklist.value.length) * 100)
})

// Attachments
const attachments = ref<Attachment[]>([])
const isUploadingAttachments = ref(false)

const handleFileUpload = (e: Event) => {
  const input = e.target as HTMLInputElement
  if (!input.files) return
  for (const file of input.files) {
    attachments.value.push({
      fileName: file.name,
      filePath: URL.createObjectURL(file),
      fileSize: file.size,
      fileType: file.type,
      file: file, // Lưu File object để upload sau
    })
  }
  // Reset input để có thể chọn lại file cùng tên
  input.value = ''
}

const removeAttachment = async (idx: number) => {
  const attachment = attachments.value[idx]
  
  // Nếu có attachmentId, xóa từ server
  if (attachment.attachmentId) {
    if (!window.confirm('Bạn có chắc muốn xóa tệp đính kèm này?')) return
    try {
      await deleteAttachment(attachment.attachmentId)
    } catch (error) {
      console.error('Error deleting attachment:', error)
      alert('Không thể xóa tệp đính kèm. Vui lòng thử lại.')
      return
    }
  }
  
  attachments.value.splice(idx, 1)
}

const downloadAttachmentFile = async (attachment: Attachment) => {
  if (!attachment.attachmentId) return
  
  try {
    const blob = await downloadAttachment(attachment.attachmentId)
    const url = window.URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = attachment.fileName
    document.body.appendChild(a)
    a.click()
    window.URL.revokeObjectURL(url)
    document.body.removeChild(a)
  } catch (error) {
    console.error('Error downloading attachment:', error)
    alert('Không thể tải tệp. Vui lòng thử lại.')
  }
}

const loadAttachments = async () => {
  if (isNew || !idParam) return
  
  try {
    const serverAttachments = await getAttachmentsByTaskId(idParam)
    // Chỉ load attachments từ server, không ghi đè file mới
    const existingIds = attachments.value.map(a => a.attachmentId).filter(Boolean)
    const newAttachments = serverAttachments
      .filter(a => !existingIds.includes(a.attachmentId))
      .map(a => ({
        attachmentId: a.attachmentId,
        fileName: a.fileName,
        filePath: `/api/attachments/${a.attachmentId}/download`, // URL để download
        fileSize: a.fileSize,
        fileType: a.fileType,
      }))
    attachments.value.push(...newAttachments)
  } catch (error) {
    console.error('Error loading attachments:', error)
  }
}

const uploadAttachments = async (taskId: number, userId: number) => {
  const filesToUpload = attachments.value.filter(a => a.file && !a.attachmentId)
  if (filesToUpload.length === 0) return
  
  isUploadingAttachments.value = true
  try {
    for (const attachment of filesToUpload) {
      if (attachment.file) {
        const uploaded = await uploadAttachment(taskId, userId, attachment.file)
        // Cập nhật attachment với thông tin từ server
        const index = attachments.value.findIndex(a => a === attachment)
        if (index !== -1) {
          attachments.value[index] = {
            attachmentId: uploaded.attachmentId,
            fileName: uploaded.fileName,
            filePath: `/api/attachments/${uploaded.attachmentId}/download`,
            fileSize: uploaded.fileSize,
            fileType: uploaded.fileType,
          }
        }
      }
    }
  } catch (error) {
    console.error('Error uploading attachments:', error)
    throw error
  } finally {
    isUploadingAttachments.value = false
  }
}

const formatFileSize = (bytes?: number) => {
  if (!bytes) return '0 B'
  const k = 1024
  const sizes = ['B', 'KB', 'MB', 'GB']
  const i = Math.floor(Math.log(bytes) / Math.log(k))
  return parseFloat((bytes / Math.pow(k, i)).toFixed(1)) + ' ' + sizes[i]
}

// History
const history = ref<HistoryLog[]>([])

// Time Tracking
const timeTracking = ref<TimeTracking[]>([])
const isTracking = ref(false)
const trackingStartTime = ref<Date | null>(null)
const trackingDescription = ref('')
const currentTrackingInterval = ref<number | null>(null)

const totalTrackedTime = computed(() => {
  const totalMinutes = timeTracking.value.reduce((sum, t) => sum + (t.duration || 0), 0)
  return (totalMinutes / 60).toFixed(1)
})

const currentTrackingTime = computed(() => {
  if (!isTracking.value || !trackingStartTime.value) return '00:00:00'
  const now = new Date()
  const diff = now.getTime() - trackingStartTime.value.getTime()
  const hours = Math.floor(diff / 3600000)
  const minutes = Math.floor((diff % 3600000) / 60000)
  const seconds = Math.floor((diff % 60000) / 1000)
  return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`
})

const formatDuration = (minutes: number) => {
  const hours = Math.floor(minutes / 60)
  const mins = minutes % 60
  if (hours > 0) {
    return `${hours}h ${mins}m`
  }
  return `${mins}m`
}

const loadTimeTracking = async () => {
  if (isNew || !idParam) return
  try {
    timeTracking.value = await getTimeTrackingByTask(idParam)
    
    // Demo data - fallback
    if (timeTracking.value.length === 0) {
      timeTracking.value = [
        {
          timeTrackingId: 1,
          taskId: idParam,
          taskTitle: form.title,
          userId: currentUser?.userId || 1,
          userName: currentUser?.username,
          fullName: currentUser?.fullName,
          startTime: new Date(Date.now() - 3 * 60 * 60 * 1000).toISOString(),
          endTime: new Date(Date.now() - 1 * 60 * 60 * 1000).toISOString(),
          duration: 120,
          description: 'Implement feature X',
          createdAt: new Date(Date.now() - 3 * 60 * 60 * 1000).toISOString(),
        },
      ]
    } else {
      // Check if there's an active tracking
      const activeTracking = timeTracking.value.find(t => !t.endTime && t.userId === currentUser?.userId)
      if (activeTracking) {
        isTracking.value = true
        trackingStartTime.value = new Date(activeTracking.startTime)
        startTrackingTimer()
      }
    }
  } catch (error) {
    console.error('Error loading time tracking:', error)
    // Demo data fallback
    timeTracking.value = [
      {
        timeTrackingId: 1,
        taskId: idParam,
        taskTitle: form.title,
        userId: currentUser?.userId || 1,
        userName: currentUser?.username,
        fullName: currentUser?.fullName,
        startTime: new Date(Date.now() - 3 * 60 * 60 * 1000).toISOString(),
        endTime: new Date(Date.now() - 1 * 60 * 60 * 1000).toISOString(),
        duration: 120,
        description: 'Implement feature X',
        createdAt: new Date(Date.now() - 3 * 60 * 60 * 1000).toISOString(),
      },
    ]
  }
}

const startTracking = async () => {
  if (!currentUser || isNew || !idParam) return
  try {
    const tracking = await createTimeTracking({
      taskId: idParam,
      startTime: new Date().toISOString(),
      description: trackingDescription.value,
    }, currentUser.userId)
    
    if (tracking) {
      isTracking.value = true
      trackingStartTime.value = new Date()
      startTrackingTimer()
      await loadTimeTracking()
    } else {
      // Demo mode - add locally
      const newTracking: TimeTracking = {
        timeTrackingId: Date.now(),
        taskId: idParam,
        taskTitle: form.title,
        userId: currentUser.userId,
        userName: currentUser.username,
        fullName: currentUser.fullName,
        startTime: new Date().toISOString(),
        endTime: undefined,
        duration: undefined,
        description: trackingDescription.value,
        createdAt: new Date().toISOString(),
      }
      timeTracking.value.unshift(newTracking)
      isTracking.value = true
      trackingStartTime.value = new Date()
      startTrackingTimer()
    }
  } catch (error) {
    console.error('Error starting tracking:', error)
    // Demo mode
    const newTracking: TimeTracking = {
      timeTrackingId: Date.now(),
      taskId: idParam,
      taskTitle: form.title,
      userId: currentUser?.userId || 1,
      userName: currentUser?.username,
      fullName: currentUser?.fullName,
      startTime: new Date().toISOString(),
      endTime: undefined,
      duration: undefined,
      description: trackingDescription.value,
      createdAt: new Date().toISOString(),
    }
    timeTracking.value.unshift(newTracking)
    isTracking.value = true
    trackingStartTime.value = new Date()
    startTrackingTimer()
  }
}

const stopTracking = async () => {
  if (!currentUser || isNew || !idParam) return
  const activeTracking = timeTracking.value.find(t => !t.endTime && t.userId === currentUser.userId)
  if (!activeTracking) return
  
  try {
    const endTime = new Date().toISOString()
    await updateTimeTracking(activeTracking.timeTrackingId, {
      endTime,
      description: trackingDescription.value || activeTracking.description,
    })
    
    isTracking.value = false
    trackingStartTime.value = null
    stopTrackingTimer()
    await loadTimeTracking()
  } catch (error) {
    console.error('Error stopping tracking:', error)
    // Demo mode - update locally
    const index = timeTracking.value.findIndex(t => t.timeTrackingId === activeTracking.timeTrackingId)
    if (index !== -1) {
      const endTime = new Date().toISOString()
      const duration = Math.floor((new Date().getTime() - new Date(activeTracking.startTime).getTime()) / 60000)
      timeTracking.value[index] = {
        ...activeTracking,
        endTime,
        duration,
      }
    }
    isTracking.value = false
    trackingStartTime.value = null
    stopTrackingTimer()
  }
}

const stopTrackingById = async (trackingId: number) => {
  const tracking = timeTracking.value.find(t => t.timeTrackingId === trackingId)
  if (!tracking) return
  
  const wasActive = isTracking.value && trackingStartTime.value
  timeTracking.value = timeTracking.value.map(t => {
    if (t.timeTrackingId === trackingId) {
      return {
        ...t,
        endTime: new Date().toISOString(),
        duration: Math.floor((new Date().getTime() - new Date(t.startTime).getTime()) / 60000),
      }
    }
    return t
  })
  
  if (wasActive && tracking.userId === currentUser?.userId) {
    isTracking.value = false
    trackingStartTime.value = null
    stopTrackingTimer()
  }
  
  try {
    await updateTimeTracking(trackingId, {
      endTime: new Date().toISOString(),
    })
  } catch (error) {
    console.error('Error updating tracking:', error)
  }
}

const startTrackingTimer = () => {
  if (currentTrackingInterval.value) return
  currentTrackingInterval.value = window.setInterval(() => {
    // Timer updates automatically via computed property
  }, 1000)
}

const stopTrackingTimer = () => {
  if (currentTrackingInterval.value) {
    clearInterval(currentTrackingInterval.value)
    currentTrackingInterval.value = null
  }
}

// Comments
const comments = ref<Comment[]>([])
const newComment = ref('')
const showReplyInput = ref<number | null>(null)
const replyTexts = ref<Record<number, string>>({})
const currentUser = authService.getCurrentUser()

const topLevelComments = computed(() => {
  return comments.value.filter(c => !c.parentCommentId)
})

const getReplies = (parentCommentId: number) => {
  return comments.value.filter(c => c.parentCommentId === parentCommentId)
}

const formatCommentContent = (content: string) => {
  // Format @mentions
  return content.replace(/@(\w+)/g, '<span class="text-brand-500 font-medium">@$1</span>')
}

const toggleReply = (commentId: number) => {
  if (showReplyInput.value === commentId) {
    showReplyInput.value = null
    delete replyTexts.value[commentId]
  } else {
    showReplyInput.value = commentId
    replyTexts.value[commentId] = ''
  }
}

const loadComments = async () => {
  if (isNew || !idParam) return
  try {
    const loaded = await getCommentsByTaskId(idParam)
    comments.value = loaded
  } catch (error) {
    console.error('Error loading comments:', error)
    // Demo data - fallback khi API chưa sẵn sàng
    if (comments.value.length === 0) {
      comments.value = [
        {
          commentId: 1,
          taskId: idParam,
          userId: currentUser?.userId || 1,
          userName: currentUser?.username || 'user1',
          fullName: currentUser?.fullName || 'Người dùng 1',
          content: 'Task này cần được ưu tiên cao. @user2 có thể review giúp không?',
          parentCommentId: undefined,
          mentions: '[2]',
          createdAt: new Date(Date.now() - 2 * 60 * 60 * 1000).toISOString(),
        },
        {
          commentId: 2,
          taskId: idParam,
          userId: 2,
          userName: 'user2',
          fullName: 'Người dùng 2',
          content: 'Đã review xong, có thể merge được rồi!',
          parentCommentId: 1,
          mentions: undefined,
          createdAt: new Date(Date.now() - 1 * 60 * 60 * 1000).toISOString(),
        },
        {
          commentId: 3,
          taskId: idParam,
          userId: 3,
          userName: 'user3',
          fullName: 'Người dùng 3',
          content: 'Cần thêm thông tin về requirements trước khi implement.',
          parentCommentId: undefined,
          mentions: undefined,
          createdAt: new Date(Date.now() - 30 * 60 * 1000).toISOString(),
        },
      ]
    }
  }
}

const extractMentions = (text: string): number[] => {
  const mentions: number[] = []
  const mentionRegex = /@(\w+)/g
  let match
  while ((match = mentionRegex.exec(text)) !== null) {
    const user = users.value.find(u => (u.username || '').toLowerCase() === match[1].toLowerCase())
    if (user) {
      mentions.push(user.userId)
    }
  }
  return mentions
}

const addComment = async () => {
  if (!newComment.value.trim() || !currentUser || isNew || !idParam) return
  
  try {
    const mentions = extractMentions(newComment.value)
    const comment = await createComment({
      taskId: idParam,
      content: newComment.value.trim(),
      mentions,
    }, currentUser.userId)
    
    if (comment) {
      newComment.value = ''
      await loadComments()
    }
  } catch (error) {
    console.error('Error adding comment:', error)
    alert('Không thể thêm bình luận. Vui lòng thử lại.')
  }
}

const addReply = async (parentCommentId: number) => {
  const replyText = replyTexts.value[parentCommentId]
  if (!replyText?.trim() || !currentUser || isNew || !idParam) return
  
  try {
    const mentions = extractMentions(replyText)
    const comment = await createComment({
      taskId: idParam,
      content: replyText.trim(),
      parentCommentId,
      mentions,
    }, currentUser.userId)
    
    if (comment) {
      toggleReply(parentCommentId)
      await loadComments()
    }
  } catch (error) {
    console.error('Error adding reply:', error)
    alert('Không thể thêm phản hồi. Vui lòng thử lại.')
  }
}

const deleteCommentHandler = async (commentId: number) => {
  if (!window.confirm('Bạn có chắc muốn xóa bình luận này?')) return
  
  try {
    await deleteComment(commentId)
    await loadComments()
  } catch (error) {
    console.error('Error deleting comment:', error)
    alert('Không thể xóa bình luận. Vui lòng thử lại.')
  }
}

// Subtasks
const newSubtaskTitle = ref('')

const addSubtask = async () => {
  if (!newSubtaskTitle.value.trim()) return
  const current = authService.getCurrentUser()
  if (!current) return
  
  const subtask = await createTask({
    title: newSubtaskTitle.value.trim(),
    parentTaskId: idParam,
    projectId: form.projectId,
  }, current.userId)
  
  if (subtask) {
    subtasks.value.push(subtask)
  }
  newSubtaskTitle.value = ''
}

const toggleSubtaskComplete = async (sub: TodoTask) => {
  const newStatus = sub.status === 3 ? 1 : 3
  await updateTask(sub.taskId, { status: newStatus, progressPercentage: newStatus === 3 ? 100 : sub.progressPercentage })
  sub.status = newStatus
}

const removeSubtask = async (sub: TodoTask) => {
  if (!window.confirm('Xóa công việc con này?')) return
  await deleteTask(sub.taskId)
  subtasks.value = subtasks.value.filter((s) => s.taskId !== sub.taskId)
}

// Helper functions for view mode
const getCategoryName = (categoryId?: number) => {
  if (!categoryId) return null
  return categories.value.find(c => c.categoryId === categoryId)?.categoryName
}

const getProjectName = (projectId?: number) => {
  if (!projectId) return null
  return projects.value.find(p => p.projectId === projectId)?.projectName
}

const getAssigneeName = (userId?: number) => {
  if (!userId) return null
  const user = users.value.find(u => u.userId === userId)
  return user?.fullName || user?.username
}

const getCreatorName = (userId?: number) => {
  if (!userId) return null
  const user = users.value.find(u => u.userId === userId)
  return user?.fullName || user?.username
}

const statusLabel = (s: number) => {
  const labels: Record<number, string> = {
    0: 'Mới',
    1: 'Đang làm',
    2: 'Đang review',
    3: 'Hoàn thành',
    4: 'Tạm hoãn',
    5: 'Hủy',
  }
  return labels[s] || 'Không xác định'
}

const statusClass = (s: number) => {
  const classes: Record<number, string> = {
    0: 'bg-gray-100 text-gray-700 dark:bg-gray-700 dark:text-gray-300',
    1: 'bg-blue-100 text-blue-700 dark:bg-blue-900/30 dark:text-blue-300',
    2: 'bg-amber-100 text-amber-700 dark:bg-amber-900/30 dark:text-amber-300',
    3: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/30 dark:text-emerald-300',
    4: 'bg-orange-100 text-orange-700 dark:bg-orange-900/30 dark:text-orange-300',
    5: 'bg-rose-100 text-rose-700 dark:bg-rose-900/30 dark:text-rose-300',
  }
  return classes[s] || 'bg-gray-100 text-gray-700'
}

const cancelEdit = () => {
  // Reload task data to reset form
  if (idParam) {
    loadTask()
  }
  isEditMode.value = false
}

const priorityLabel = (p: number) => {
  switch (p) {
    case 4: return 'Khẩn cấp'
    case 3: return 'Cao'
    case 2: return 'Trung bình'
    default: return 'Thấp'
  }
}

const priorityClass = (p: number) => {
  switch (p) {
    case 4: return 'bg-red-100 text-red-700 dark:bg-red-900/30 dark:text-red-300'
    case 3: return 'bg-rose-50 text-rose-600 dark:bg-rose-900/30 dark:text-rose-300'
    case 2: return 'bg-amber-50 text-amber-600 dark:bg-amber-900/30 dark:text-amber-300'
    default: return 'bg-sky-50 text-sky-600 dark:bg-sky-900/30 dark:text-sky-300'
  }
}

const formatDate = (dateStr?: string) => {
  if (!dateStr) return '—'
  const date = new Date(dateStr)
  return date.toLocaleDateString('vi-VN', { 
    day: '2-digit', 
    month: '2-digit', 
    year: 'numeric' 
  })
}

const loadReferenceData = async () => {
  const userId = authService.getCurrentUser()?.userId || 0
  projects.value = await getProjects(userId)
  users.value = await getAllUsers()
  
  // Load all tasks for parent selection
  const allTasks = await getTasks(userId)
  parentTasks.value = allTasks.filter((t) => t.taskId !== idParam && !t.parentTaskId)
  
  // Khi tạo công việc mới, mặc định người được giao là bản thân
  if (isNew && userId > 0 && !form.assignedTo) {
    form.assignedTo = userId
  }
}

const loadTask = async () => {
  if (isNew) return
  const existing = await getTaskById(idParam)
  if (!existing) return
  
  form.title = existing.title
  form.description = existing.description || ''
  form.categoryId = existing.categoryId
  form.projectId = existing.projectId
  form.assignedTo = existing.assignedTo
  form.priority = existing.priority
  form.status = existing.status
  form.progressPercentage = existing.progressPercentage
  form.startDate = existing.startDate?.split('T')[0] || ''
  form.dueDate = existing.dueDate?.split('T')[0] || ''
  form.estimatedHours = existing.estimatedHours || 0
  form.actualHours = existing.actualHours || 0
  form.tags = existing.tags || ''
  form.isRecurring = existing.isRecurring
  form.parentTaskId = existing.parentTaskId
  
  taskInfo.creatorName = existing.creatorName || ''
  taskInfo.createdAt = existing.createdAt
  taskInfo.updatedAt = existing.updatedAt
  taskInfo.completedAt = existing.completedAt || ''
  
  // Load subtasks
  const userId = authService.getCurrentUser()?.userId || 0
  const allTasks = await getTasks(userId)
  subtasks.value = allTasks.filter((t) => t.parentTaskId === idParam)
  
  // Load attachments
  await loadAttachments()
  
  // Demo history data
  history.value = [
    { historyId: 1, fieldName: 'status', oldValue: 'Mới', newValue: 'Đang làm', changedBy: 1, changedByName: 'Admin', changedAt: existing.updatedAt },
  ]
}

const isSaving = ref(false)

const save = async () => {
  const current = authService.getCurrentUser()
  if (!current) {
    alert('Vui lòng đăng nhập để tiếp tục')
    router.push('/signin')
    return
  }

  if (!form.title || form.title.trim() === '') {
    alert('Vui lòng nhập tiêu đề công việc')
    return
  }

  isSaving.value = true

  try {
    const payload: CreateTaskRequest = {
      title: form.title.trim(),
      description: form.description?.trim() || undefined,
      categoryId: form.categoryId || undefined,
      projectId: form.projectId || undefined,
      assignedTo: form.assignedTo ? Number(form.assignedTo) : undefined,
      priority: form.priority || 1,
      startDate: form.startDate || undefined,
      dueDate: form.dueDate || undefined,
      estimatedHours: form.estimatedHours || undefined,
      tags: form.tags?.trim() || undefined,
      isRecurring: form.isRecurring || false,
      parentTaskId: form.parentTaskId || undefined,
    }
    
    console.log('Creating task with payload:', payload)
    console.log('assignedTo value:', form.assignedTo, 'converted:', payload.assignedTo)

    if (isNew) {
      const newTask = await createTask(payload, current.userId)
      if (newTask) {
        console.log('Task created successfully:', newTask)
        // Upload attachments sau khi tạo task
        await uploadAttachments(newTask.taskId, current.userId)
        alert('Tạo công việc thành công!')
        // Navigate to tasks list - onActivated will reload data
        await router.push('/tasks')
      } else {
        alert('Không thể tạo công việc. Vui lòng thử lại.')
      }
    } else {
      const updatePayload: UpdateTaskRequest = {
        ...payload,
        assignedTo: form.assignedTo ? Number(form.assignedTo) : undefined,
        status: form.status,
        progressPercentage: form.progressPercentage,
        actualHours: form.actualHours || undefined,
      }
      
      console.log('Updating task with payload:', updatePayload)
      console.log('assignedTo value:', form.assignedTo, 'converted:', updatePayload.assignedTo)
      
      const updated = await updateTask(idParam, updatePayload)
      if (updated) {
        console.log('Task updated successfully:', updated)
        // Upload attachments mới sau khi update task
        await uploadAttachments(idParam, current.userId)
        // Reload task data và các dữ liệu liên quan
        await loadTask()
        await loadAttachments()
        // Quay lại chế độ xem sau khi lưu thành công
        isEditMode.value = false
        alert('Cập nhật công việc thành công!')
      } else {
        alert('Không thể cập nhật công việc. Vui lòng thử lại.')
      }
    }
  } catch (error: any) {
    console.error('Error saving task:', error)
    alert(`Lỗi: ${error?.message || 'Không thể lưu công việc. Vui lòng thử lại.'}`)
  } finally {
    isSaving.value = false
  }
}

const goBack = () => {
  router.push('/tasks')
}

onMounted(async () => {
  await Promise.all([loadReferenceData(), loadTask()])
  await Promise.all([loadComments(), loadTimeTracking()])
})

onUnmounted(() => {
  stopTrackingTimer()
})
</script>
