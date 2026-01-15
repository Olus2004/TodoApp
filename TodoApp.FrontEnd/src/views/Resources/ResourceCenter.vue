<template>
  <AdminLayout>
    <PageBreadcrumb title="Help Center" subtitle="Hỗ trợ" />

    <!-- Toast Notifications -->
    <div class="fixed top-20 right-4 z-50 space-y-2">
      <transition-group name="toast">
        <div
          v-for="toast in toasts"
          :key="toast.id"
          :class="[
            'min-w-[300px] rounded-lg border p-4 shadow-lg',
            toastClasses[toast.type].container,
          ]"
        >
          <div class="flex items-start gap-3">
            <component :is="toastIcons[toast.type]" :class="toastClasses[toast.type].icon" />
            <div class="flex-1">
              <p class="text-sm font-medium" :class="toastClasses[toast.type].text">
                {{ toast.message }}
              </p>
            </div>
            <button
              type="button"
              class="text-gray-400 hover:text-gray-600 dark:hover:text-gray-300"
              @click="removeToast(toast.id)"
            >
              <svg class="h-4 w-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
        </div>
      </transition-group>
    </div>

    <!-- Documentation & FAQ Section -->
    <div class="space-y-6">
      <ComponentCard title="Tài liệu hướng dẫn & FAQ" subtitle="Documentation, FAQ">
        <!-- Search -->
        <div class="mb-4">
          <input
            v-model="searchQuery"
            type="text"
            placeholder="Tìm kiếm tài liệu, FAQ..."
            class="h-10 w-full rounded-lg border border-gray-300 bg-transparent px-3 text-sm text-gray-800 placeholder:text-gray-400 focus:border-brand-300 focus:outline-hidden focus:ring-2 focus:ring-brand-500/20 dark:border-gray-700 dark:bg-gray-900 dark:text-white/90"
          />
        </div>

        <!-- Category Tabs -->
        <div class="mb-4 flex gap-2 border-b border-gray-200 dark:border-gray-700">
          <button
            v-for="category in categories"
            :key="category.id"
            @click="selectedCategory = category.id"
            :class="[
              'px-4 py-2 text-sm font-medium transition-colors',
              selectedCategory === category.id
                ? 'border-b-2 border-brand-500 text-brand-600 dark:text-brand-400'
                : 'text-gray-500 hover:text-gray-700 dark:text-gray-400 dark:hover:text-gray-300',
            ]"
          >
            {{ category.name }}
          </button>
        </div>

        <!-- Documentation List -->
        <div class="space-y-3 max-h-[600px] overflow-y-auto">
          <div
            v-for="doc in filteredDocs"
            :key="doc.id"
            class="rounded-lg border border-gray-200 p-4 transition hover:bg-gray-50 dark:border-gray-700 dark:hover:bg-gray-800"
          >
            <div class="flex items-start justify-between">
              <div class="flex-1">
                <h3 class="mb-1 text-sm font-medium text-gray-900 dark:text-white">
                  {{ doc.title }}
                </h3>
                <p class="text-xs text-gray-500 dark:text-gray-400">
                  {{ doc.description }}
                </p>
                <div class="mt-2 flex items-center gap-2">
                  <span
                    class="rounded px-2 py-0.5 text-xs"
                    :class="getCategoryClass(doc.category)"
                  >
                    {{ getCategoryName(doc.category) }}
                  </span>
                  <span class="text-xs text-gray-400">
                    {{ formatDate(doc.updatedAt) }}
                  </span>
                </div>
              </div>
              <button
                type="button"
                class="ml-2 rounded-lg bg-brand-500 px-3 py-1.5 text-xs font-medium text-white hover:bg-brand-600"
                @click="viewDocument(doc)"
              >
                Xem
              </button>
            </div>
          </div>

          <div v-if="filteredDocs.length === 0" class="py-8 text-center text-sm text-gray-500 dark:text-gray-400">
            Không tìm thấy tài liệu nào
          </div>
        </div>
      </ComponentCard>
    </div>

    <!-- View Document Modal -->
    <div
      v-if="selectedDocument"
      class="fixed inset-0 z-50 flex items-center justify-center bg-black/50"
      @click="selectedDocument = null"
    >
      <div class="w-full max-w-3xl max-h-[90vh] overflow-y-auto rounded-lg bg-white p-6 dark:bg-gray-800" @click.stop>
        <div class="mb-4 flex items-center justify-between">
          <h3 class="text-lg font-semibold text-gray-900 dark:text-white">
            {{ selectedDocument.title }}
          </h3>
          <button
            type="button"
            class="text-gray-400 hover:text-gray-600 dark:hover:text-gray-300"
            @click="selectedDocument = null"
          >
            <svg class="h-6 w-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
            </svg>
          </button>
        </div>
        <div class="prose prose-sm dark:prose-invert max-w-none">
          <div class="text-sm text-gray-600 dark:text-gray-300 whitespace-pre-line">
            {{ selectedDocument.content }}
          </div>
        </div>
      </div>
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
import { SuccessIcon, ErrorIcon, WarningIcon, InfoCircleIcon } from '@/icons'

interface Toast {
  id: number
  type: 'success' | 'error' | 'warning' | 'info'
  message: string
}

interface Document {
  id: number
  title: string
  description: string
  category: string
  content: string
  updatedAt: string
}

const searchQuery = ref('')
const selectedCategory = ref('all')
const selectedDocument = ref<Document | null>(null)
const toasts = ref<Toast[]>([])

const toastClasses = {
  success: {
    container: 'border-green-500 bg-green-50 dark:border-green-500/30 dark:bg-green-500/15',
    icon: 'text-green-500',
    text: 'text-green-800 dark:text-green-300',
  },
  error: {
    container: 'border-red-500 bg-red-50 dark:border-red-500/30 dark:bg-red-500/15',
    icon: 'text-red-500',
    text: 'text-red-800 dark:text-red-300',
  },
  warning: {
    container: 'border-amber-500 bg-amber-50 dark:border-amber-500/30 dark:bg-amber-500/15',
    icon: 'text-amber-500',
    text: 'text-amber-800 dark:text-amber-300',
  },
  info: {
    container: 'border-blue-500 bg-blue-50 dark:border-blue-500/30 dark:bg-blue-500/15',
    icon: 'text-blue-500',
    text: 'text-blue-800 dark:text-blue-300',
  },
}

const toastIcons = {
  success: SuccessIcon,
  error: ErrorIcon,
  warning: WarningIcon,
  info: InfoCircleIcon,
}

const showToast = (type: Toast['type'], message: string) => {
  const id = Date.now()
  toasts.value.push({ id, type, message })
  setTimeout(() => {
    removeToast(id)
  }, 5000)
}

const removeToast = (id: number) => {
  const index = toasts.value.findIndex(t => t.id === id)
  if (index > -1) {
    toasts.value.splice(index, 1)
  }
}

const categories = [
  { id: 'all', name: 'Tất cả' },
  { id: 'getting-started', name: 'Bắt đầu' },
  { id: 'features', name: 'Tính năng' },
  { id: 'troubleshooting', name: 'Xử lý sự cố' },
  { id: 'api', name: 'API' },
  { id: 'faq', name: 'FAQ' },
]

const documents = ref<Document[]>([
  {
    id: 1,
    title: 'Hướng dẫn bắt đầu sử dụng TodoApp',
    description: 'Tìm hiểu cách tạo tài khoản, tạo task đầu tiên và quản lý dự án của bạn.',
    category: 'getting-started',
    content: `# Hướng dẫn bắt đầu sử dụng TodoApp

## 1. Tạo tài khoản

Để bắt đầu sử dụng TodoApp, bạn cần tạo một tài khoản mới:

1. Truy cập trang đăng ký tại /signup
2. Điền thông tin đầy đủ:
   - Tên người dùng (username)
   - Email
   - Mật khẩu (tối thiểu 8 ký tự)
   - Họ và tên
3. Nhấn nút "Đăng ký" để hoàn tất

Sau khi đăng ký thành công, bạn sẽ được chuyển đến trang đăng nhập.

## 2. Đăng nhập

1. Truy cập trang đăng nhập tại /signin
2. Nhập username và mật khẩu
3. Nhấn nút "Đăng nhập"

Nếu thông tin đúng, bạn sẽ được chuyển đến Dashboard chính.

## 3. Tạo Task đầu tiên

### Cách 1: Từ Dashboard
1. Nhấn nút "Tạo Task mới" trên Dashboard
2. Điền thông tin task:
   - Tiêu đề (bắt buộc)
   - Mô tả
   - Dự án (nếu có)
   - Người được giao
   - Mức độ ưu tiên
   - Ngày bắt đầu và hạn hoàn thành
3. Nhấn "Lưu" để tạo task

### Cách 2: Từ trang Tasks
1. Truy cập /tasks
2. Nhấn nút "+ Tạo Task mới"
3. Điền thông tin tương tự như trên

## 4. Quản lý Projects

1. Truy cập /projects
2. Nhấn "Tạo Project mới"
3. Điền thông tin:
   - Tên dự án
   - Mô tả
   - Ngày bắt đầu và kết thúc
   - Thành viên dự án
4. Nhấn "Lưu"

## 5. Các tính năng cơ bản

- **Dashboard**: Xem tổng quan về tasks, projects và thống kê
- **Tasks**: Quản lý tất cả các công việc
- **Projects**: Quản lý các dự án
- **Calendar**: Xem lịch và nhắc nhở
- **Reports**: Xem báo cáo và thống kê

## 6. Lưu ý

- Luôn đảm bảo mật khẩu của bạn an toàn
- Thường xuyên cập nhật thông tin cá nhân
- Sử dụng tags để phân loại tasks dễ dàng hơn`,
    updatedAt: new Date(Date.now() - 2 * 24 * 60 * 60 * 1000).toISOString(),
  },
  {
    id: 2,
    title: 'Quản lý Tasks và Projects',
    description: 'Hướng dẫn chi tiết về cách tạo, chỉnh sửa và quản lý tasks và projects.',
    category: 'features',
    content: `# Quản lý Tasks và Projects

## Quản lý Tasks

### Tạo Task

1. **Từ Dashboard**: Nhấn nút "Tạo Task mới"
2. **Từ trang Tasks**: Nhấn "+ Tạo Task mới"
3. Điền đầy đủ thông tin:
   - **Tiêu đề**: Tên công việc (bắt buộc)
   - **Mô tả**: Mô tả chi tiết công việc
   - **Danh mục**: Phân loại task (Phát triển, Thiết kế, Testing, v.v.)
   - **Dự án**: Gán task vào project (nếu có)
   - **Người được giao**: Phân công người thực hiện
   - **Ưu tiên**: Thấp, Trung bình, Cao, Khẩn cấp
   - **Trạng thái**: Mới, Đang làm, Đang review, Hoàn thành, Tạm hoãn, Hủy
   - **Tiến độ**: Kéo thanh slider để đặt % hoàn thành
   - **Ngày bắt đầu** và **Hạn hoàn thành**
   - **Ước tính giờ** và **Thực tế giờ**
   - **Tags**: Phân loại bằng tags (ví dụ: bug, feature, urgent)
   - **Task cha**: Tạo subtask bằng cách chọn task cha

### Chỉnh sửa Task

1. Truy cập trang chi tiết task bằng cách click vào task
2. Sửa các thông tin cần thiết
3. Nhấn "Lưu công việc" để cập nhật

### Tính năng nâng cao

- **Checklist**: Thêm các mục checklist để theo dõi tiến độ
- **Tệp đính kèm**: Upload file liên quan đến task
- **Ghi nhận thời gian**: Bắt đầu/dừng timer để theo dõi thời gian làm việc
- **Bình luận**: Thảo luận về task với team
- **Lịch sử thay đổi**: Xem lịch sử các thay đổi của task

## Quản lý Projects

### Tạo Project

1. Truy cập /projects
2. Nhấn "Tạo Project mới"
3. Điền thông tin:
   - **Tên dự án**
   - **Mô tả**
   - **Ngày bắt đầu** và **Ngày kết thúc**
   - **Thành viên**: Thêm các thành viên vào project
   - **Trạng thái**: Active, On Hold, Completed, Cancelled

### Quản lý Project

- **Xem chi tiết**: Click vào project để xem thông tin chi tiết
- **Chỉnh sửa**: Click "Chỉnh sửa" để cập nhật thông tin
- **Quản lý tasks**: Xem tất cả tasks thuộc project
- **Thống kê**: Xem tiến độ và thống kê của project

## Tips

- Sử dụng tags để tìm kiếm và lọc tasks dễ dàng
- Đặt ưu tiên phù hợp để quản lý công việc hiệu quả
- Thường xuyên cập nhật tiến độ để team nắm được tình hình
- Sử dụng subtasks để chia nhỏ công việc phức tạp`,
    updatedAt: new Date(Date.now() - 5 * 24 * 60 * 60 * 1000).toISOString(),
  },
  {
    id: 3,
    title: 'FAQ - Câu hỏi thường gặp',
    description: 'Danh sách các câu hỏi thường gặp và câu trả lời về TodoApp.',
    category: 'faq',
    content: `# FAQ - Câu hỏi thường gặp

## Câu hỏi chung

### Q: Làm thế nào để đặt lại mật khẩu?
A: Trên trang đăng nhập, nhấn "Quên mật khẩu?" và làm theo hướng dẫn. Bạn sẽ nhận được email chứa link đặt lại mật khẩu.

### Q: Tôi có thể tạo bao nhiêu tasks?
A: Không có giới hạn số lượng tasks bạn có thể tạo. Bạn có thể tạo bao nhiêu tasks tùy ý.

### Q: Làm thế nào để xóa một task?
A: Trên trang chi tiết task, nhấn nút "Xóa" (biểu tượng thùng rác). Bạn sẽ được xác nhận trước khi xóa.

## Về Tasks

### Q: Sự khác biệt giữa Task và Subtask là gì?
A: Task là công việc chính, còn Subtask là các công việc con thuộc về task đó. Subtask giúp bạn chia nhỏ công việc phức tạp thành các bước nhỏ hơn.

### Q: Làm thế nào để thay đổi trạng thái của task?
A: Trên trang chi tiết task, chọn trạng thái mới từ dropdown "Trạng thái" và nhấn "Lưu công việc".

### Q: Tôi có thể gán một task cho nhiều người không?
A: Hiện tại, mỗi task chỉ có thể gán cho một người. Nếu cần nhiều người làm, bạn có thể tạo nhiều tasks hoặc sử dụng subtasks.

## Về Projects

### Q: Làm thế nào để thêm thành viên vào project?
A: Trên trang chi tiết project, nhấn "Quản lý thành viên" và chọn các thành viên bạn muốn thêm.

### Q: Tôi có thể xóa project không?
A: Có, nhưng chỉ khi bạn là người tạo project hoặc có quyền admin. Lưu ý: Xóa project sẽ không xóa các tasks, nhưng các tasks sẽ không còn thuộc project nào.

## Về Reports

### Q: Làm thế nào để tạo báo cáo?
A: Truy cập /reports, nhấn "+ Tạo báo cáo mới", chọn loại báo cáo và khoảng thời gian, sau đó nhấn "Tạo".

### Q: Tôi có thể xuất báo cáo ra file không?
A: Có, trên mỗi báo cáo có nút "Xuất" để tải về file JSON hoặc CSV.

## Về Time Tracking

### Q: Làm thế nào để bắt đầu ghi nhận thời gian?
A: Trên trang chi tiết task, tìm phần "Ghi nhận thời gian làm việc" và nhấn nút "▶ Bắt đầu".

### Q: Tôi có thể chỉnh sửa thời gian đã ghi nhận không?
A: Hiện tại, bạn chỉ có thể xem lịch sử ghi nhận. Tính năng chỉnh sửa sẽ được thêm trong phiên bản sau.

## Về Notifications

### Q: Làm thế nào để tắt thông báo?
A: Truy cập /notification-settings để cấu hình các loại thông báo bạn muốn nhận.

### Q: Tôi có thể nhận thông báo qua email không?
A: Tính năng này đang được phát triển và sẽ có trong phiên bản sau.

## Vấn đề kỹ thuật

### Q: Ứng dụng chạy chậm, phải làm sao?
A: Hãy thử:
- Xóa cache trình duyệt
- Đảm bảo kết nối internet ổn định
- Liên hệ support nếu vấn đề vẫn tiếp tục

### Q: Tôi gặp lỗi khi đăng nhập, phải làm sao?
A: Kiểm tra:
- Username và mật khẩu đã đúng chưa
- Kết nối internet
- Nếu vẫn lỗi, liên hệ support với mã lỗi (nếu có)`,
    updatedAt: new Date(Date.now() - 7 * 24 * 60 * 60 * 1000).toISOString(),
  },
  {
    id: 4,
    title: 'Xử lý lỗi đăng nhập',
    description: 'Hướng dẫn khắc phục các vấn đề liên quan đến đăng nhập và xác thực.',
    category: 'troubleshooting',
    content: `# Xử lý lỗi đăng nhập

## Các lỗi thường gặp

### 1. Lỗi "Tên đăng nhập hoặc mật khẩu không đúng"

**Nguyên nhân:**
- Nhập sai username hoặc password
- Tài khoản chưa được kích hoạt
- Tài khoản bị khóa

**Giải pháp:**
1. Kiểm tra lại username và password (chú ý chữ hoa/thường)
2. Thử đăng nhập lại sau vài phút
3. Nếu quên mật khẩu, sử dụng tính năng "Quên mật khẩu"
4. Liên hệ admin nếu vấn đề vẫn tiếp tục

### 2. Lỗi "Tài khoản đã bị khóa"

**Nguyên nhân:**
- Đăng nhập sai nhiều lần
- Vi phạm điều khoản sử dụng
- Yêu cầu từ admin

**Giải pháp:**
1. Liên hệ admin để mở khóa tài khoản
2. Cung cấp thông tin: username, email đăng ký
3. Chờ phản hồi từ admin (thường trong 24 giờ)

### 3. Lỗi "Phiên đăng nhập đã hết hạn"

**Nguyên nhân:**
- Token đăng nhập hết hạn (thường sau 24 giờ)
- Đăng nhập từ thiết bị khác

**Giải pháp:**
1. Đăng nhập lại với username và password
2. Nếu thường xuyên gặp lỗi này, kiểm tra cài đặt cookie của trình duyệt

### 4. Lỗi "Không thể kết nối đến server"

**Nguyên nhân:**
- Mất kết nối internet
- Server đang bảo trì
- Firewall chặn kết nối

**Giải pháp:**
1. Kiểm tra kết nối internet
2. Thử lại sau vài phút
3. Kiểm tra firewall/antivirus có chặn không
4. Thử trình duyệt khác hoặc chế độ ẩn danh

### 5. Lỗi "Tài khoản chưa được xác thực email"

**Nguyên nhân:**
- Chưa click link xác thực trong email
- Email xác thực đã hết hạn

**Giải pháp:**
1. Kiểm tra hộp thư (cả spam) để tìm email xác thực
2. Click vào link xác thực trong email
3. Nếu không tìm thấy, yêu cầu gửi lại email xác thực

## Các bước khắc phục chung

### Bước 1: Xóa cache và cookies
1. Mở Developer Tools (F12)
2. Vào tab Application/Storage
3. Xóa Local Storage và Session Storage
4. Xóa cookies của trang web
5. Refresh trang (Ctrl+F5)

### Bước 2: Kiểm tra console
1. Mở Developer Tools (F12)
2. Vào tab Console
3. Xem có lỗi JavaScript nào không
4. Chụp màn hình lỗi và gửi cho support

### Bước 3: Thử trình duyệt khác
- Chrome
- Firefox
- Edge
- Safari

### Bước 4: Kiểm tra mạng
- Ping đến server
- Kiểm tra DNS
- Thử mạng khác (4G, WiFi khác)`,
    updatedAt: new Date(Date.now() - 10 * 24 * 60 * 60 * 1000).toISOString(),
  },
  {
    id: 5,
    title: 'API Documentation',
    description: 'Tài liệu đầy đủ về REST API của TodoApp cho các nhà phát triển.',
    category: 'api',
    content: `# API Documentation

## Base URL

\`\`\`
https://api.todoapp.com/v1
\`\`\`

## Authentication

Tất cả các API requests (trừ đăng ký/đăng nhập) đều yêu cầu authentication token.

### Headers

\`\`\`
Authorization: Bearer {access_token}
Content-Type: application/json
\`\`\`

## Endpoints

### Authentication

#### POST /auth/login
Đăng nhập và nhận access token.

**Request:**
\`\`\`json
{
  "username": "user123",
  "password": "password123"
}
\`\`\`

**Response:**
\`\`\`json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "refresh_token_here",
  "user": {
    "userId": 1,
    "username": "user123",
    "email": "user@example.com",
    "fullName": "Nguyễn Văn A"
  }
}
\`\`\`

#### POST /auth/register
Đăng ký tài khoản mới.

**Request:**
\`\`\`json
{
  "username": "newuser",
  "email": "newuser@example.com",
  "password": "password123",
  "fullName": "Nguyễn Văn B"
}
\`\`\`

### Tasks

#### GET /tasks
Lấy danh sách tasks.

**Query Parameters:**
- \`userId\` (optional): Filter theo user
- \`projectId\` (optional): Filter theo project
- \`status\` (optional): Filter theo trạng thái
- \`page\` (optional): Số trang
- \`pageSize\` (optional): Số items mỗi trang

**Response:**
\`\`\`json
{
  "data": [
    {
      "taskId": 1,
      "title": "Task example",
      "description": "Description here",
      "status": 1,
      "priority": 2,
      "createdAt": "2024-01-01T00:00:00Z"
    }
  ],
  "total": 100,
  "page": 1,
  "pageSize": 20
}
\`\`\`

#### GET /tasks/:id
Lấy chi tiết một task.

#### POST /tasks
Tạo task mới.

**Request:**
\`\`\`json
{
  "title": "New Task",
  "description": "Task description",
  "projectId": 1,
  "assignedTo": 2,
  "priority": 2,
  "status": 0,
  "dueDate": "2024-12-31T00:00:00Z"
}
\`\`\`

#### PUT /tasks/:id
Cập nhật task.

#### DELETE /tasks/:id
Xóa task.

### Projects

#### GET /projects
Lấy danh sách projects.

#### GET /projects/:id
Lấy chi tiết project.

#### POST /projects
Tạo project mới.

#### PUT /projects/:id
Cập nhật project.

#### DELETE /projects/:id
Xóa project.

### Time Tracking

#### GET /tasks/:taskId/time-tracking
Lấy danh sách time tracking của một task.

#### POST /time-tracking
Tạo time tracking mới.

**Request:**
\`\`\`json
{
  "taskId": 1,
  "startTime": "2024-01-01T09:00:00Z",
  "description": "Working on feature X"
}
\`\`\`

#### PUT /time-tracking/:id
Cập nhật time tracking (thường để set endTime).

### Reports

#### GET /reports
Lấy danh sách reports.

#### POST /reports
Tạo report mới.

## Error Responses

Tất cả lỗi đều trả về format:

\`\`\`json
{
  "error": "Error message",
  "code": "ERROR_CODE",
  "details": {}
}
\`\`\`

### Status Codes

- \`200\`: Success
- \`201\`: Created
- \`400\`: Bad Request
- \`401\`: Unauthorized
- \`403\`: Forbidden
- \`404\`: Not Found
- \`500\`: Internal Server Error

## Rate Limiting

API có rate limiting:
- 100 requests/phút cho mỗi user
- 1000 requests/phút cho mỗi IP

Khi vượt quá, response sẽ có status \`429 Too Many Requests\`.

## SDK và Libraries

### JavaScript/TypeScript
\`\`\`bash
npm install @todoapp/sdk
\`\`\`

### Python
\`\`\`bash
pip install todoapp-sdk
\`\`\`

## Support

Nếu cần hỗ trợ về API, vui lòng email: api-support@todoapp.com`,
    updatedAt: new Date(Date.now() - 14 * 24 * 60 * 60 * 1000).toISOString(),
  },
])

const filteredDocs = computed(() => {
  let result = documents.value

  // Filter by category
  if (selectedCategory.value !== 'all') {
    result = result.filter(doc => doc.category === selectedCategory.value)
  }

  // Filter by search query
  if (searchQuery.value.trim()) {
    const query = searchQuery.value.toLowerCase()
    result = result.filter(
      doc =>
        doc.title.toLowerCase().includes(query) ||
        doc.description.toLowerCase().includes(query)
    )
  }

  return result
})

const getCategoryName = (category: string) => {
  const cat = categories.find(c => c.id === category)
  return cat ? cat.name : category
}

const getCategoryClass = (category: string) => {
  const classes: Record<string, string> = {
    'getting-started': 'bg-blue-100 text-blue-700 dark:bg-blue-900/30 dark:text-blue-300',
    features: 'bg-green-100 text-green-700 dark:bg-green-900/30 dark:text-green-300',
    troubleshooting: 'bg-amber-100 text-amber-700 dark:bg-amber-900/30 dark:text-amber-300',
    api: 'bg-purple-100 text-purple-700 dark:bg-purple-900/30 dark:text-purple-300',
    faq: 'bg-indigo-100 text-indigo-700 dark:bg-indigo-900/30 dark:text-indigo-300',
  }
  return classes[category] || 'bg-gray-100 text-gray-700 dark:bg-gray-800 dark:text-gray-300'
}

const formatDate = (dateStr: string) => {
  return new Date(dateStr).toLocaleDateString('vi-VN', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  })
}

const viewDocument = (doc: Document) => {
  selectedDocument.value = doc
}

onMounted(async () => {
  // TODO: Load documents from API
  // await loadDocuments()
})
</script>

<style scoped>
.toast-enter-active,
.toast-leave-active {
  transition: all 0.3s ease;
}

.toast-enter-from {
  opacity: 0;
  transform: translateX(100%);
}

.toast-leave-to {
  opacity: 0;
  transform: translateX(100%);
}
</style>
