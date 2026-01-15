<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Ngày nghỉ lễ</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Quản lý và theo dõi các ngày nghỉ lễ trong năm</p>
        </div>
        <div class="flex items-center space-x-3">
          <select
            v-model="selectedYear"
            @change="loadHolidays"
            class="px-4 py-2 border border-gray-300 rounded-lg bg-white text-gray-900 text-sm focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-800 dark:border-gray-600 dark:text-white"
          >
            <option v-for="year in years" :key="year" :value="year">{{ year }}</option>
          </select>
          <button
            @click="showHolidayModal = true"
            class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 transition-colors"
          >
            <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6v6m0 0v6m0-6h6m-6 0H6" />
            </svg>
            Thêm ngày lễ
          </button>
        </div>
      </div>

      <!-- Statistics -->
      <div class="grid grid-cols-1 gap-6 sm:grid-cols-3">
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Tổng số ngày lễ</p>
              <p class="mt-2 text-3xl font-bold text-gray-900 dark:text-white">{{ holidays.length }}</p>
            </div>
            <div class="p-3 bg-blue-100 dark:bg-blue-900 rounded-lg">
              <svg class="w-6 h-6 text-blue-600 dark:text-blue-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
              </svg>
            </div>
          </div>
        </div>
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Ngày lễ quốc gia</p>
              <p class="mt-2 text-3xl font-bold text-gray-900 dark:text-white">{{ nationalHolidays }}</p>
            </div>
            <div class="p-3 bg-green-100 dark:bg-green-900 rounded-lg">
              <svg class="w-6 h-6 text-green-600 dark:text-green-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3.055 11H5a2 2 0 012 2v1a2 2 0 002 2 2 2 0 012 2v2.945M8 3.935V5.5A2.5 2.5 0 0010.5 8h.5a2 2 0 012 2 2 2 0 104 0 2 2 0 012-2h1.064M15 20.488V18a2 2 0 012-2h3.064M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </div>
          </div>
        </div>
        <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
          <div class="flex items-center justify-between">
            <div>
              <p class="text-sm font-medium text-gray-600 dark:text-gray-400">Ngày lễ công ty</p>
              <p class="mt-2 text-3xl font-bold text-gray-900 dark:text-white">{{ companyHolidays }}</p>
            </div>
            <div class="p-3 bg-purple-100 dark:bg-purple-900 rounded-lg">
              <svg class="w-6 h-6 text-purple-600 dark:text-purple-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4" />
              </svg>
            </div>
          </div>
        </div>
      </div>

      <!-- Holidays List -->
      <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg overflow-hidden">
        <div v-if="loading" class="flex items-center justify-center py-12">
          <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
        </div>

        <div v-else-if="holidays.length === 0" class="text-center py-12">
          <svg class="mx-auto h-12 w-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
          </svg>
          <h3 class="mt-2 text-sm font-medium text-gray-900 dark:text-white">Không có ngày lễ</h3>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Thêm ngày lễ để bắt đầu</p>
        </div>

        <div v-else class="overflow-x-auto">
          <table class="min-w-full divide-y divide-gray-200 dark:divide-gray-700">
            <thead class="bg-gray-50 dark:bg-gray-700">
              <tr>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Ngày</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Tên ngày lễ</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Loại</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Mô tả</th>
                <th class="px-6 py-3 text-left text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Lặp lại</th>
                <th class="px-6 py-3 text-right text-xs font-medium text-gray-500 dark:text-gray-300 uppercase tracking-wider">Thao tác</th>
              </tr>
            </thead>
            <tbody class="bg-white dark:bg-gray-800 divide-y divide-gray-200 dark:divide-gray-700">
              <tr v-for="holiday in sortedHolidays" :key="holiday.holidayId" class="hover:bg-gray-50 dark:hover:bg-gray-700 transition-colors">
                <td class="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900 dark:text-white">
                  {{ formatDate(holiday.date) }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-sm text-gray-900 dark:text-white">
                  {{ holiday.name }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span
                    :class="{
                      'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200': holiday.type === 'national',
                      'bg-purple-100 text-purple-800 dark:bg-purple-900 dark:text-purple-200': holiday.type === 'company',
                    }"
                    class="px-2 py-1 text-xs font-medium rounded-full"
                  >
                    {{ holiday.type === 'national' ? 'Quốc gia' : 'Công ty' }}
                  </span>
                </td>
                <td class="px-6 py-4 text-sm text-gray-500 dark:text-gray-400">
                  {{ holiday.description || '-' }}
                </td>
                <td class="px-6 py-4 whitespace-nowrap">
                  <span
                    v-if="holiday.isRecurring"
                    class="px-2 py-1 text-xs font-medium bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200 rounded-full"
                  >
                    Hàng năm
                  </span>
                  <span v-else class="text-sm text-gray-400">Một lần</span>
                </td>
                <td class="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                  <button
                    @click="editHoliday(holiday)"
                    class="text-blue-600 hover:text-blue-900 dark:text-blue-400 dark:hover:text-blue-300 mr-4"
                  >
                    Sửa
                  </button>
                  <button
                    @click="deleteHoliday(holiday.holidayId)"
                    class="text-red-600 hover:text-red-900 dark:text-red-400 dark:hover:text-red-300"
                  >
                    Xóa
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Holiday Modal -->
      <div
        v-if="showHolidayModal"
        class="fixed inset-0 z-50 overflow-y-auto"
        @click.self="showHolidayModal = false"
      >
        <div class="flex items-center justify-center min-h-screen px-4 pt-4 pb-20 text-center sm:block sm:p-0">
          <div class="fixed inset-0 transition-opacity bg-gray-500 bg-opacity-75" @click="showHolidayModal = false"></div>
          <div class="inline-block align-bottom bg-white dark:bg-gray-800 rounded-lg text-left overflow-hidden shadow-xl transform transition-all sm:my-8 sm:align-middle sm:max-w-lg sm:w-full">
            <div class="px-6 py-4 border-b border-gray-200 dark:border-gray-700">
              <h3 class="text-lg font-semibold text-gray-900 dark:text-white">
                {{ editingHoliday ? 'Chỉnh sửa ngày lễ' : 'Thêm ngày lễ mới' }}
              </h3>
            </div>
            <form @submit.prevent="handleSaveHoliday" class="px-6 py-4 space-y-4">
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Tên ngày lễ *</label>
                <input
                  v-model="holidayForm.name"
                  type="text"
                  required
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                />
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Ngày *</label>
                <input
                  v-model="holidayForm.date"
                  type="date"
                  required
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                />
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Loại *</label>
                <select
                  v-model="holidayForm.type"
                  required
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                >
                  <option value="national">Quốc gia</option>
                  <option value="company">Công ty</option>
                </select>
              </div>
              <div>
                <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Mô tả</label>
                <textarea
                  v-model="holidayForm.description"
                  rows="3"
                  class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                ></textarea>
              </div>
              <div>
                <label class="flex items-center">
                  <input
                    v-model="holidayForm.isRecurring"
                    type="checkbox"
                    class="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                  />
                  <span class="ml-2 text-sm text-gray-700 dark:text-gray-300">Lặp lại hàng năm</span>
                </label>
              </div>
              <div class="flex justify-end space-x-3 pt-4">
                <button
                  type="button"
                  @click="showHolidayModal = false"
                  class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-700 dark:text-gray-300 dark:border-gray-600"
                >
                  Hủy
                </button>
                <button
                  type="submit"
                  :disabled="saving"
                  class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 disabled:opacity-50"
                >
                  {{ saving ? 'Đang lưu...' : 'Lưu ngày lễ' }}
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
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { apiService } from '@/services/api'

interface Holiday {
  holidayId: number
  name: string
  date: string
  type: 'national' | 'company'
  description?: string
  isRecurring: boolean
  year?: number
}

const loading = ref(false)
const saving = ref(false)
const showHolidayModal = ref(false)
const editingHoliday = ref(false)
const holidays = ref<Holiday[]>([])
const selectedYear = ref(new Date().getFullYear())

const years = computed(() => {
  const currentYear = new Date().getFullYear()
  return Array.from({ length: 5 }, (_, i) => currentYear - 2 + i)
})

const sortedHolidays = computed(() => {
  return [...holidays.value].sort((a, b) => new Date(a.date).getTime() - new Date(b.date).getTime())
})

const nationalHolidays = computed(() => {
  return holidays.value.filter((h) => h.type === 'national').length
})

const companyHolidays = computed(() => {
  return holidays.value.filter((h) => h.type === 'company').length
})

const holidayForm = ref<Partial<Holiday>>({
  name: '',
  date: '',
  type: 'national',
  description: '',
  isRecurring: true,
})

const formatDate = (dateString: string) => {
  const date = new Date(dateString)
  return date.toLocaleDateString('vi-VN', {
    weekday: 'long',
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  })
}

const loadHolidays = async () => {
  loading.value = true
  try {
    const response = await apiService.get<Holiday[]>(`/holidays?year=${selectedYear.value}`)
    if (response.data) {
      holidays.value = response.data
    }
  } catch (error) {
    console.error('Error loading holidays:', error)
    // Mock data for development
    holidays.value = [
      {
        holidayId: 1,
        name: 'Tết Dương lịch',
        date: `${selectedYear.value}-01-01`,
        type: 'national',
        description: 'Ngày đầu năm mới',
        isRecurring: true,
      },
      {
        holidayId: 2,
        name: 'Giỗ Tổ Hùng Vương',
        date: `${selectedYear.value}-04-10`,
        type: 'national',
        description: 'Ngày giỗ tổ Hùng Vương',
        isRecurring: true,
      },
      {
        holidayId: 3,
        name: 'Ngày Quốc khánh',
        date: `${selectedYear.value}-09-02`,
        type: 'national',
        description: 'Ngày Quốc khánh Việt Nam',
        isRecurring: true,
      },
    ]
  } finally {
    loading.value = false
  }
}

const handleSaveHoliday = async () => {
  saving.value = true
  try {
    if (editingHoliday.value && holidayForm.value.holidayId) {
      await apiService.put(`/holidays/${holidayForm.value.holidayId}`, holidayForm.value)
    } else {
      await apiService.post('/holidays', { ...holidayForm.value, year: selectedYear.value })
    }
    showHolidayModal.value = false
    editingHoliday.value = false
    holidayForm.value = {
      name: '',
      date: '',
      type: 'national',
      description: '',
      isRecurring: true,
    }
    await loadHolidays()
  } catch (error) {
    console.error('Error saving holiday:', error)
    alert('Có lỗi xảy ra khi lưu ngày lễ')
  } finally {
    saving.value = false
  }
}

const editHoliday = (holiday: Holiday) => {
  editingHoliday.value = true
  holidayForm.value = {
    holidayId: holiday.holidayId,
    name: holiday.name,
    date: holiday.date.split('T')[0],
    type: holiday.type,
    description: holiday.description,
    isRecurring: holiday.isRecurring,
  }
  showHolidayModal.value = true
}

const deleteHoliday = async (holidayId: number) => {
  if (!confirm('Bạn có chắc chắn muốn xóa ngày lễ này?')) return

  try {
    await apiService.delete(`/holidays/${holidayId}`)
    await loadHolidays()
  } catch (error) {
    console.error('Error deleting holiday:', error)
    alert('Có lỗi xảy ra khi xóa ngày lễ')
  }
}

onMounted(() => {
  loadHolidays()
})
</script>


