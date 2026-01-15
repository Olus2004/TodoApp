<template>
  <DashboardLayout>
    <div class="p-6 space-y-6">
      <!-- Header -->
      <div class="flex items-center justify-between">
        <div>
          <h1 class="text-3xl font-bold text-gray-900 dark:text-white">Hồ sơ cá nhân</h1>
          <p class="mt-1 text-sm text-gray-500 dark:text-gray-400">Quản lý thông tin và cài đặt tài khoản của bạn</p>
        </div>
        <div class="flex items-center space-x-3">
          <router-link
            to="/users/login-history"
            class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700 transition-colors"
          >
            <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            Lịch sử đăng nhập
          </router-link>
          <router-link
            to="/users/activity"
            class="px-4 py-2 text-sm font-medium text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50 dark:bg-gray-800 dark:text-gray-300 dark:border-gray-600 dark:hover:bg-gray-700 transition-colors"
          >
            <svg class="w-5 h-5 inline mr-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z" />
            </svg>
            Thống kê hoạt động
          </router-link>
        </div>
      </div>

      <div v-if="loading" class="flex items-center justify-center py-12">
        <div class="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>

      <div v-else class="grid grid-cols-1 gap-6 lg:grid-cols-3">
        <!-- Profile Card -->
        <div class="lg:col-span-1">
          <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg p-6">
            <!-- Avatar -->
            <div class="flex flex-col items-center mb-6">
              <div class="relative mb-4">
                <img
                  v-if="user?.avatarUrl"
                  :src="user.avatarUrl"
                  :alt="user.fullName"
                  class="w-32 h-32 rounded-full object-cover border-4 border-blue-500"
                />
                <div
                  v-else
                  class="w-32 h-32 rounded-full bg-gradient-to-br from-blue-500 to-purple-600 flex items-center justify-center text-white text-4xl font-bold border-4 border-blue-500"
                >
                  {{ user?.fullName?.charAt(0)?.toUpperCase() || 'U' }}
                </div>
                <label
                  for="avatar-upload"
                  class="absolute bottom-0 right-0 p-2 bg-blue-600 rounded-full text-white cursor-pointer hover:bg-blue-700 transition-colors"
                >
                  <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z" />
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 13a3 3 0 11-6 0 3 3 0 016 0z" />
                  </svg>
                  <input
                    id="avatar-upload"
                    type="file"
                    accept="image/*"
                    class="hidden"
                    @change="handleAvatarUpload"
                  />
                </label>
              </div>
              <h2 class="text-2xl font-bold text-gray-900 dark:text-white">{{ user?.fullName }}</h2>
              <p class="text-sm text-gray-500 dark:text-gray-400">{{ user?.email }}</p>
              <div class="mt-2">
                <span
                  :class="{
                    'bg-green-100 text-green-800 dark:bg-green-900 dark:text-green-200': user?.status === 1,
                    'bg-red-100 text-red-800 dark:bg-red-900 dark:text-red-200': user?.status === 0,
                    'bg-yellow-100 text-yellow-800 dark:bg-yellow-900 dark:text-yellow-200': user?.status === 2,
                  }"
                  class="px-3 py-1 rounded-full text-xs font-medium"
                >
                  {{ getStatusLabel(user?.status) }}
                </span>
              </div>
            </div>

            <!-- Quick Info -->
            <div class="space-y-3 border-t border-gray-200 dark:border-gray-700 pt-4">
              <div v-if="user?.department" class="flex items-center text-sm">
                <svg class="w-5 h-5 mr-3 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 21V5a2 2 0 00-2-2H7a2 2 0 00-2 2v16m14 0h2m-2 0h-5m-9 0H3m2 0h5M9 7h1m-1 4h1m4-4h1m-1 4h1m-5 10v-5a1 1 0 011-1h2a1 1 0 011 1v5m-4 0h4" />
                </svg>
                <span class="text-gray-600 dark:text-gray-400">{{ user.department }}</span>
              </div>
              <div v-if="user?.position" class="flex items-center text-sm">
                <svg class="w-5 h-5 mr-3 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 13.255A23.931 23.931 0 0112 15c-3.183 0-6.22-.62-9-1.745M16 6V4a2 2 0 00-2-2h-4a2 2 0 00-2 2v2m4 6h.01M5 20h14a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
                </svg>
                <span class="text-gray-600 dark:text-gray-400">{{ user.position }}</span>
              </div>
              <div v-if="user?.phone" class="flex items-center text-sm">
                <svg class="w-5 h-5 mr-3 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 5a2 2 0 012-2h3.28a1 1 0 01.948.684l1.498 4.493a1 1 0 01-.502 1.21l-2.257 1.13a11.042 11.042 0 005.516 5.516l1.13-2.257a1 1 0 011.21-.502l4.493 1.498a1 1 0 01.684.949V19a2 2 0 01-2 2h-1C9.716 21 3 14.284 3 6V5z" />
                </svg>
                <span class="text-gray-600 dark:text-gray-400">{{ user.phone }}</span>
              </div>
              <div v-if="user?.lastLogin" class="flex items-center text-sm">
                <svg class="w-5 h-5 mr-3 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                <span class="text-gray-600 dark:text-gray-400">Đăng nhập lần cuối: {{ formatDate(user.lastLogin) }}</span>
              </div>
            </div>
          </div>
        </div>

        <!-- Main Content -->
        <div class="lg:col-span-2 space-y-6">
          <!-- Tabs -->
          <div class="bg-white dark:bg-gray-800 rounded-xl shadow-lg">
            <div class="border-b border-gray-200 dark:border-gray-700">
              <nav class="flex -mb-px">
                <button
                  v-for="tab in tabs"
                  :key="tab.id"
                  @click="activeTab = tab.id"
                  :class="{
                    'border-blue-500 text-blue-600 dark:text-blue-400': activeTab === tab.id,
                    'border-transparent text-gray-500 hover:text-gray-700 hover:border-gray-300 dark:text-gray-400 dark:hover:text-gray-300': activeTab !== tab.id,
                  }"
                  class="px-6 py-4 text-sm font-medium border-b-2 transition-colors"
                >
                  {{ tab.label }}
                </button>
              </nav>
            </div>

            <div class="p-6">
              <!-- Personal Information Tab -->
              <div v-if="activeTab === 'personal'" class="space-y-6">
                <form @submit.prevent="handleUpdateProfile" class="space-y-6">
                  <div class="grid grid-cols-1 gap-6 md:grid-cols-2">
                    <div>
                      <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Họ và tên *</label>
                      <input
                        v-model="profileForm.fullName"
                        type="text"
                        required
                        class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                      />
                    </div>
                    <div>
                      <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Email</label>
                      <input
                        :value="user?.email || ''"
                        type="email"
                        disabled
                        class="w-full px-4 py-2 border border-gray-300 rounded-lg bg-gray-100 dark:bg-gray-700 dark:border-gray-600 dark:text-gray-400 cursor-not-allowed"
                      />
                    </div>
                    <div>
                      <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Số điện thoại</label>
                      <input
                        v-model="profileForm.phone"
                        type="tel"
                        class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                      />
                    </div>
                    <div>
                      <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Ngày sinh</label>
                      <input
                        v-model="profileForm.dateOfBirth"
                        type="date"
                        class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                      />
                    </div>
                    <div>
                      <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Phòng ban</label>
                      <input
                        v-model="profileForm.department"
                        type="text"
                        class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                      />
                    </div>
                    <div>
                      <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Chức vụ</label>
                      <input
                        v-model="profileForm.position"
                        type="text"
                        class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                      />
                    </div>
                    <div>
                      <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Ngôn ngữ</label>
                      <select
                        v-model="profileForm.language"
                        class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                      >
                        <option value="vi">Tiếng Việt</option>
                        <option value="en">English</option>
                        <option value="zh">中文</option>
                        <option value="ja">日本語</option>
                      </select>
                    </div>
                    <div>
                      <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Múi giờ</label>
                      <select
                        v-model="profileForm.timezone"
                        class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                      >
                        <option value="Asia/Ho_Chi_Minh">(GMT+7) Asia/Ho_Chi_Minh</option>
                        <option value="UTC">(GMT+0) UTC</option>
                        <option value="America/New_York">(GMT-5) America/New_York</option>
                        <option value="Europe/London">(GMT+0) Europe/London</option>
                        <option value="Asia/Tokyo">(GMT+9) Asia/Tokyo</option>
                      </select>
                    </div>
                  </div>
                  <div>
                    <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Giới thiệu</label>
                    <textarea
                      v-model="profileForm.bio"
                      rows="4"
                      class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                      placeholder="Giới thiệu về bản thân..."
                    ></textarea>
                  </div>
                  <div class="flex justify-end">
                    <button
                      type="submit"
                      :disabled="updating"
                      class="px-6 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 disabled:opacity-50 transition-colors"
                    >
                      {{ updating ? 'Đang lưu...' : 'Lưu thay đổi' }}
                    </button>
                  </div>
                </form>
              </div>

              <!-- Skills Tab -->
              <div v-if="activeTab === 'skills'" class="space-y-6">
                <div>
                  <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Kỹ năng</label>
                  <div class="flex flex-wrap gap-2 mb-4">
                    <span
                      v-for="(skill, index) in profileForm.skills"
                      :key="index"
                      class="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-blue-100 text-blue-800 dark:bg-blue-900 dark:text-blue-200"
                    >
                      {{ skill }}
                      <button
                        @click="removeSkill(index)"
                        class="ml-2 text-blue-600 hover:text-blue-800 dark:text-blue-400 dark:hover:text-blue-200"
                      >
                        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
                        </svg>
                      </button>
                    </span>
                  </div>
                  <div class="flex gap-2">
                    <input
                      v-model="newSkill"
                      type="text"
                      @keyup.enter="addSkill"
                      placeholder="Nhập kỹ năng và nhấn Enter"
                      class="flex-1 px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                    />
                    <button
                      @click="addSkill"
                      class="px-4 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 transition-colors"
                    >
                      Thêm
                    </button>
                  </div>
                  <div class="flex justify-end mt-4">
                    <button
                      @click="handleUpdateSkills"
                      :disabled="updating"
                      class="px-6 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 disabled:opacity-50 transition-colors"
                    >
                      {{ updating ? 'Đang lưu...' : 'Lưu kỹ năng' }}
                    </button>
                  </div>
                </div>
              </div>

              <!-- Security Tab -->
              <div v-if="activeTab === 'security'" class="space-y-6">
                <form @submit.prevent="handleChangePassword" class="space-y-6">
                  <div>
                    <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Mật khẩu hiện tại *</label>
                    <input
                      v-model="passwordForm.currentPassword"
                      type="password"
                      required
                      class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                    />
                  </div>
                  <div>
                    <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Mật khẩu mới *</label>
                    <input
                      v-model="passwordForm.newPassword"
                      type="password"
                      required
                      minlength="6"
                      class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                    />
                  </div>
                  <div>
                    <label class="block text-sm font-medium text-gray-700 dark:text-gray-300 mb-2">Xác nhận mật khẩu mới *</label>
                    <input
                      v-model="passwordForm.confirmPassword"
                      type="password"
                      required
                      class="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 dark:bg-gray-700 dark:border-gray-600 dark:text-white"
                    />
                    <p v-if="passwordForm.newPassword && passwordForm.confirmPassword && passwordForm.newPassword !== passwordForm.confirmPassword" class="mt-1 text-sm text-red-600">
                      Mật khẩu không khớp
                    </p>
                  </div>
                  <div class="flex justify-end">
                    <button
                      type="submit"
                      :disabled="changingPassword || passwordForm.newPassword !== passwordForm.confirmPassword"
                      class="px-6 py-2 text-sm font-medium text-white bg-blue-600 rounded-lg hover:bg-blue-700 focus:ring-4 focus:ring-blue-300 dark:focus:ring-blue-800 disabled:opacity-50 transition-colors"
                    >
                      {{ changingPassword ? 'Đang đổi...' : 'Đổi mật khẩu' }}
                    </button>
                  </div>
                </form>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'
import { userService, type User, type UpdateUserRequest, type ChangePasswordRequest } from '@/services/userService'

const loading = ref(false)
const updating = ref(false)
const changingPassword = ref(false)
const user = ref<User | null>(null)
const activeTab = ref('personal')
const newSkill = ref('')

const tabs = [
  { id: 'personal', label: 'Thông tin cá nhân' },
  { id: 'skills', label: 'Kỹ năng' },
  { id: 'security', label: 'Bảo mật' },
]

const profileForm = ref<UpdateUserRequest & { dateOfBirth?: string; language?: string; timezone?: string; skills?: string[] }>({
  fullName: '',
  phone: '',
  department: '',
  position: '',
  bio: '',
  dateOfBirth: '',
  language: 'vi',
  timezone: 'Asia/Ho_Chi_Minh',
  skills: [],
})

const passwordForm = ref<ChangePasswordRequest>({
  currentPassword: '',
  newPassword: '',
  confirmPassword: '',
})

const getStatusLabel = (status?: number) => {
  const labels: Record<number, string> = {
    0: 'Không hoạt động',
    1: 'Hoạt động',
    2: 'Tạm khóa',
  }
  return labels[status || 0] || 'Không xác định'
}

const formatDate = (dateString?: string) => {
  if (!dateString) return 'Chưa có'
  const date = new Date(dateString)
  return date.toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })
}

const loadUserProfile = async () => {
  loading.value = true
  try {
    const response = await userService.getCurrentUserProfile()
    if (response.data) {
      user.value = response.data
      profileForm.value = {
        fullName: response.data.fullName || '',
        phone: response.data.phone || '',
        department: response.data.department || '',
        position: response.data.position || '',
        bio: response.data.bio || '',
        skills: [],
      }
    }
  } catch (error) {
    console.error('Error loading user profile:', error)
  } finally {
    loading.value = false
  }
}

const handleUpdateProfile = async () => {
  updating.value = true
  try {
    if (user.value) {
      const updateData: UpdateUserRequest = {
        fullName: profileForm.value.fullName,
        phone: profileForm.value.phone,
        department: profileForm.value.department,
        position: profileForm.value.position,
        bio: profileForm.value.bio,
      }
      const response = await userService.updateCurrentUserProfile(updateData)
      if (response.data) {
        user.value = response.data
        alert('Cập nhật hồ sơ thành công!')
      }
    }
  } catch (error) {
    console.error('Error updating profile:', error)
    alert('Có lỗi xảy ra khi cập nhật hồ sơ')
  } finally {
    updating.value = false
  }
}

const handleAvatarUpload = async (event: Event) => {
  const target = event.target as HTMLInputElement
  const file = target.files?.[0]
  if (!file) return

  try {
    const response = await userService.uploadAvatar(file)
    if (response.data && user.value) {
      user.value.avatarUrl = response.data.avatarUrl || response.data.avatar_url
      alert('Cập nhật ảnh đại diện thành công!')
    } else if (response.error) {
      alert('Lỗi: ' + response.error)
    }
  } catch (error) {
    console.error('Error uploading avatar:', error)
    alert('Có lỗi xảy ra khi tải ảnh lên')
  }
}

const addSkill = () => {
  if (newSkill.value.trim() && !profileForm.value.skills?.includes(newSkill.value.trim())) {
    if (!profileForm.value.skills) {
      profileForm.value.skills = []
    }
    profileForm.value.skills.push(newSkill.value.trim())
    newSkill.value = ''
  }
}

const removeSkill = (index: number) => {
  if (profileForm.value.skills) {
    profileForm.value.skills.splice(index, 1)
  }
}

const handleUpdateSkills = async () => {
  updating.value = true
  try {
    // TODO: Implement API call to update skills
    alert('Cập nhật kỹ năng thành công!')
  } catch (error) {
    console.error('Error updating skills:', error)
    alert('Có lỗi xảy ra khi cập nhật kỹ năng')
  } finally {
    updating.value = false
  }
}

const handleChangePassword = async () => {
  if (passwordForm.value.newPassword !== passwordForm.value.confirmPassword) {
    alert('Mật khẩu mới và xác nhận mật khẩu không khớp')
    return
  }

  changingPassword.value = true
  try {
    await userService.changePassword(passwordForm.value)
    alert('Đổi mật khẩu thành công!')
    passwordForm.value = {
      currentPassword: '',
      newPassword: '',
      confirmPassword: '',
    }
  } catch (error) {
    console.error('Error changing password:', error)
    alert('Có lỗi xảy ra khi đổi mật khẩu. Vui lòng kiểm tra mật khẩu hiện tại.')
  } finally {
    changingPassword.value = false
  }
}

onMounted(() => {
  loadUserProfile()
})
</script>
