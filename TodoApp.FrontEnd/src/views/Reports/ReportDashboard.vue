<template>
  <AdminLayout>
    <PageBreadcrumb title="Reports & Analytics" subtitle="Theo dõi tiến độ & báo cáo" />

    <div class="mb-4 flex items-center justify-between">
      <div>
        <h2 class="text-xl font-bold text-gray-900 dark:text-white">Báo cáo & Thống kê</h2>
        <p class="text-sm text-gray-500 dark:text-gray-400">
          Theo dõi tiến độ dự án, thời gian làm việc và năng suất
        </p>
      </div>
      <button
        type="button"
        class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
        @click="showCreateModal = true"
      >
        + Tạo báo cáo mới
      </button>
    </div>

    <!-- Filters -->
    <ComponentCard title="Bộ lọc" class="mb-6">
      <div class="grid grid-cols-1 gap-4 md:grid-cols-4">
        <div>
          <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Loại báo cáo</label>
          <select
            v-model="filters.reportType"
            class="h-9 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
          >
            <option value="">Tất cả</option>
            <option value="project">Theo dự án</option>
            <option value="user">Theo người dùng</option>
            <option value="time">Thời gian làm việc</option>
            <option value="productivity">Năng suất</option>
          </select>
        </div>
        <div>
          <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Từ ngày</label>
          <input
            v-model="filters.startDate"
            type="date"
            class="h-9 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
          />
        </div>
        <div>
          <label class="mb-1 block text-xs font-medium text-gray-600 dark:text-gray-300">Đến ngày</label>
          <input
            v-model="filters.endDate"
            type="date"
            class="h-9 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
          />
        </div>
        <div class="flex items-end">
          <button
            type="button"
            class="h-9 w-full rounded-lg bg-brand-500 px-4 text-sm font-medium text-white hover:bg-brand-600"
            @click="loadReports"
          >
            Lọc
          </button>
        </div>
      </div>
    </ComponentCard>

    <!-- Statistics Cards -->
    <div class="mb-6 grid grid-cols-1 gap-4 md:grid-cols-4">
      <ComponentCard>
        <div class="flex items-center justify-between">
          <div>
            <p class="text-xs text-gray-500 dark:text-gray-400">Tổng báo cáo</p>
            <p class="text-2xl font-bold text-gray-900 dark:text-white">{{ reports.length }}</p>
          </div>
          <div class="flex h-12 w-12 items-center justify-center rounded-full bg-blue-100 dark:bg-blue-900/30">
            <span class="text-2xl">📊</span>
          </div>
        </div>
      </ComponentCard>
      <ComponentCard>
        <div class="flex items-center justify-between">
          <div>
            <p class="text-xs text-gray-500 dark:text-gray-400">Tổng giờ làm việc</p>
            <p class="text-2xl font-bold text-gray-900 dark:text-white">{{ totalHours }}h</p>
          </div>
          <div class="flex h-12 w-12 items-center justify-center rounded-full bg-green-100 dark:bg-green-900/30">
            <span class="text-2xl">⏱️</span>
          </div>
        </div>
      </ComponentCard>
      <ComponentCard>
        <div class="flex items-center justify-between">
          <div>
            <p class="text-xs text-gray-500 dark:text-gray-400">Tasks hoàn thành</p>
            <p class="text-2xl font-bold text-gray-900 dark:text-white">{{ completedTasks }}</p>
          </div>
          <div class="flex h-12 w-12 items-center justify-center rounded-full bg-purple-100 dark:bg-purple-900/30">
            <span class="text-2xl">✅</span>
          </div>
        </div>
      </ComponentCard>
      <ComponentCard>
        <div class="flex items-center justify-between">
          <div>
            <p class="text-xs text-gray-500 dark:text-gray-400">Hiệu suất TB</p>
            <p class="text-2xl font-bold text-gray-900 dark:text-white">{{ averageProductivity }}%</p>
          </div>
          <div class="flex h-12 w-12 items-center justify-center rounded-full bg-amber-100 dark:bg-amber-900/30">
            <span class="text-2xl">📈</span>
          </div>
        </div>
      </ComponentCard>
    </div>

    <!-- Reports List -->
    <ComponentCard title="Danh sách báo cáo">
      <div class="space-y-3">
        <div
          v-for="report in filteredReports"
          :key="report.reportId"
          class="flex items-center justify-between rounded-lg border p-4 transition hover:bg-gray-50 dark:border-gray-700 dark:hover:bg-gray-800"
        >
          <div class="flex-1">
            <div class="mb-1 flex items-center gap-2">
              <h3 class="text-sm font-medium text-gray-900 dark:text-white">{{ report.reportName }}</h3>
              <span class="rounded px-2 py-0.5 text-xs"
                :class="getReportTypeClass(report.reportType)">
                {{ getReportTypeLabel(report.reportType) }}
              </span>
            </div>
            <div class="text-xs text-gray-500 dark:text-gray-400">
              <span v-if="report.projectName">Dự án: {{ report.projectName }} • </span>
              Tạo bởi: {{ report.creatorName || 'Unknown' }} • 
              {{ formatDate(report.generatedAt) }}
            </div>
            <div v-if="report.startDate && report.endDate" class="mt-1 text-xs text-gray-500 dark:text-gray-400">
              Khoảng thời gian: {{ formatDate(report.startDate) }} - {{ formatDate(report.endDate) }}
            </div>
          </div>
          <div class="flex gap-2">
            <button
              type="button"
              class="rounded-lg border border-gray-300 px-3 py-1.5 text-xs font-medium text-gray-700 hover:bg-gray-50 dark:border-gray-700 dark:text-gray-300 dark:hover:bg-gray-800"
              @click="exportReport(report)"
            >
              Xuất
            </button>
            <button
              type="button"
              class="rounded-lg bg-brand-500 px-3 py-1.5 text-xs font-medium text-white hover:bg-brand-600"
              @click="viewReport(report)"
            >
              Xem
            </button>
            <button
              type="button"
              class="rounded-lg text-rose-500 hover:text-rose-600"
              @click="deleteReport(report.reportId)"
            >
              <svg class="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
              </svg>
            </button>
          </div>
        </div>

        <div v-if="filteredReports.length === 0" class="py-12 text-center text-sm text-gray-500 dark:text-gray-400">
          Không có báo cáo nào
        </div>
      </div>
    </ComponentCard>

    <!-- Create Report Modal -->
    <div
      v-if="showCreateModal"
      class="fixed inset-0 z-50 flex items-center justify-center bg-black/50"
      @click="showCreateModal = false"
    >
      <div class="w-full max-w-md rounded-lg bg-white p-6 dark:bg-gray-800" @click.stop>
        <h3 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Tạo báo cáo mới</h3>
        <form @submit.prevent="createReport">
          <div class="space-y-4">
            <div>
              <label class="mb-1 block text-sm font-medium text-gray-600 dark:text-gray-300">Tên báo cáo</label>
              <input
                v-model="newReport.reportName"
                type="text"
                required
                class="h-9 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              />
            </div>
            <div>
              <label class="mb-1 block text-sm font-medium text-gray-600 dark:text-gray-300">Loại báo cáo</label>
              <select
                v-model="newReport.reportType"
                required
                class="h-9 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              >
                <option value="project">Theo dự án</option>
                <option value="user">Theo người dùng</option>
                <option value="time">Thời gian làm việc</option>
                <option value="productivity">Năng suất</option>
              </select>
            </div>
            <div>
              <label class="mb-1 block text-sm font-medium text-gray-600 dark:text-gray-300">Từ ngày</label>
              <input
                v-model="newReport.startDate"
                type="date"
                class="h-9 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              />
            </div>
            <div>
              <label class="mb-1 block text-sm font-medium text-gray-600 dark:text-gray-300">Đến ngày</label>
              <input
                v-model="newReport.endDate"
                type="date"
                class="h-9 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
              />
            </div>
          </div>
          <div class="mt-6 flex justify-end gap-2">
            <button
              type="button"
              class="rounded-lg border border-gray-300 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 dark:border-gray-700 dark:text-gray-300 dark:hover:bg-gray-800"
              @click="showCreateModal = false"
            >
              Hủy
            </button>
            <button
              type="submit"
              class="rounded-lg bg-brand-500 px-4 py-2 text-sm font-medium text-white hover:bg-brand-600"
            >
              Tạo
            </button>
          </div>
        </form>
      </div>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import { getReports, createReport, deleteReport, type Report, type CreateReportRequest } from '@/services/reportService'
import { authService } from '@/services/authService'

const currentUser = authService.getCurrentUser()
const reports = ref<Report[]>([])
const showCreateModal = ref(false)

const filters = reactive({
  reportType: '',
  startDate: '',
  endDate: '',
})

const newReport = reactive<CreateReportRequest>({
  reportName: '',
  reportType: 'project',
  startDate: '',
  endDate: '',
})

const filteredReports = computed(() => {
  let result = reports.value
  if (filters.reportType) {
    result = result.filter(r => r.reportType === filters.reportType)
  }
  if (filters.startDate) {
    result = result.filter(r => !r.startDate || r.startDate >= filters.startDate)
  }
  if (filters.endDate) {
    result = result.filter(r => !r.endDate || r.endDate <= filters.endDate)
  }
  return result
})

const totalHours = computed(() => {
  // Demo data - tính từ time tracking
  return 156
})

const completedTasks = computed(() => {
  // Demo data
  return 42
})

const averageProductivity = computed(() => {
  // Demo data
  return 87
})

const formatDate = (dateStr?: string) => {
  if (!dateStr) return ''
  return new Date(dateStr).toLocaleDateString('vi-VN')
}

const getReportTypeLabel = (type: string) => {
  const labels: Record<string, string> = {
    project: 'Dự án',
    user: 'Người dùng',
    time: 'Thời gian',
    productivity: 'Năng suất',
  }
  return labels[type] || type
}

const getReportTypeClass = (type: string) => {
  const classes: Record<string, string> = {
    project: 'bg-blue-100 text-blue-700 dark:bg-blue-900/30 dark:text-blue-300',
    user: 'bg-green-100 text-green-700 dark:bg-green-900/30 dark:text-green-300',
    time: 'bg-purple-100 text-purple-700 dark:bg-purple-900/30 dark:text-purple-300',
    productivity: 'bg-amber-100 text-amber-700 dark:bg-amber-900/30 dark:text-amber-300',
  }
  return classes[type] || 'bg-gray-100 text-gray-700'
}

const loadReports = async () => {
  if (!currentUser) return
  try {
    reports.value = await getReports(currentUser.userId)
    
    // Demo data - fallback
    if (reports.value.length === 0) {
      reports.value = [
        {
          reportId: 1,
          reportName: 'Báo cáo dự án Q1 2024',
          reportType: 'project',
          projectId: 1,
          projectName: 'Dự án A',
          createdBy: currentUser.userId,
          creatorName: currentUser.fullName || currentUser.username,
          startDate: '2024-01-01',
          endDate: '2024-03-31',
          generatedAt: new Date(Date.now() - 7 * 24 * 60 * 60 * 1000).toISOString(),
        },
        {
          reportId: 2,
          reportName: 'Thống kê thời gian làm việc tháng 3',
          reportType: 'time',
          createdBy: currentUser.userId,
          creatorName: currentUser.fullName || currentUser.username,
          startDate: '2024-03-01',
          endDate: '2024-03-31',
          generatedAt: new Date(Date.now() - 3 * 24 * 60 * 60 * 1000).toISOString(),
        },
        {
          reportId: 3,
          reportName: 'Báo cáo năng suất nhóm',
          reportType: 'productivity',
          createdBy: currentUser.userId,
          creatorName: currentUser.fullName || currentUser.username,
          generatedAt: new Date(Date.now() - 1 * 24 * 60 * 60 * 1000).toISOString(),
        },
      ]
    }
  } catch (error) {
    console.error('Error loading reports:', error)
  }
}

const createReportHandler = async () => {
  if (!currentUser) return
  try {
    const report = await createReport(newReport, currentUser.userId)
    if (report) {
      showCreateModal.value = false
      Object.assign(newReport, {
        reportName: '',
        reportType: 'project',
        startDate: '',
        endDate: '',
      })
      await loadReports()
    }
  } catch (error) {
    console.error('Error creating report:', error)
    alert('Không thể tạo báo cáo. Vui lòng thử lại.')
  }
}

const createReport = createReportHandler

const deleteReportHandler = async (reportId: number) => {
  if (!window.confirm('Bạn có chắc muốn xóa báo cáo này?')) return
  try {
    await deleteReport(reportId)
    await loadReports()
  } catch (error) {
    console.error('Error deleting report:', error)
    alert('Không thể xóa báo cáo. Vui lòng thử lại.')
  }
}

const deleteReport = deleteReportHandler

const viewReport = (report: Report) => {
  // Navigate to report detail or show modal
  console.log('View report:', report)
  alert(`Xem báo cáo: ${report.reportName}`)
}

const exportReport = (report: Report) => {
  // Export to CSV/PDF
  const data = JSON.stringify(report, null, 2)
  const blob = new Blob([data], { type: 'application/json' })
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = `${report.reportName.replace(/\s+/g, '_')}.json`
  a.click()
  URL.revokeObjectURL(url)
}

onMounted(async () => {
  await loadReports()
})
</script>
