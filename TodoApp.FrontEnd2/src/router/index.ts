import { createRouter, createWebHistory } from 'vue-router'
import { getCurrentUserId } from '@/utils/auth'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  scrollBehavior(to, from, savedPosition) {
    return savedPosition || { left: 0, top: 0 }
  },
  routes: [
    {
      path: '/',
      name: 'Dashboard',
      component: () => import('../views/Dashboard.vue'),
      meta: { title: 'Dashboard', requiresAuth: true },
    },
    {
      path: '/signin',
      name: 'Signin',
      component: () => import('../views/Auth/Signin.vue'),
      meta: { title: 'Đăng nhập' },
    },
    {
      path: '/signup',
      name: 'Signup',
      component: () => import('../views/Auth/Signup.vue'),
      meta: { title: 'Đăng ký' },
    },
    // Tasks
    {
      path: '/tasks',
      name: 'TaskList',
      component: () => import('../views/Tasks/TaskList.vue'),
      meta: { title: 'Danh sách công việc', requiresAuth: true },
    },
    {
      path: '/tasks/:id',
      name: 'TaskDetail',
      component: () => import('../views/Tasks/TaskDetail.vue'),
      meta: { title: 'Chi tiết công việc', requiresAuth: true },
    },
    // Projects
    {
      path: '/projects',
      name: 'ProjectList',
      component: () => import('../views/Projects/ProjectList.vue'),
      meta: { title: 'Dự án', requiresAuth: true },
    },
    {
      path: '/projects/:id',
      name: 'ProjectDetail',
      component: () => import('../views/Projects/ProjectDetail.vue'),
      meta: { title: 'Chi tiết dự án', requiresAuth: true },
    },
    // Users
    {
      path: '/profile',
      name: 'UserProfile',
      component: () => import('../views/Users/UserProfile.vue'),
      meta: { title: 'Hồ sơ', requiresAuth: true },
    },
    {
      path: '/users/login-history',
      name: 'LoginHistory',
      component: () => import('../views/Users/LoginHistory.vue'),
      meta: { title: 'Lịch sử đăng nhập', requiresAuth: true },
    },
    {
      path: '/users/activity',
      name: 'ActivityStatistics',
      component: () => import('../views/Users/ActivityStatistics.vue'),
      meta: { title: 'Thống kê hoạt động', requiresAuth: true },
    },
    // Admin
    {
      path: '/admin/users',
      name: 'AdminUsers',
      component: () => import('../views/Admin/AdminUsers.vue'),
      meta: { title: 'Quản lý người dùng', requiresAuth: true, requiresAdmin: true },
    },
    {
      path: '/admin/roles',
      name: 'AdminRoles',
      component: () => import('../views/Admin/RoleManagement.vue'),
      meta: { title: 'Phân quyền', requiresAuth: true, requiresAdmin: true },
    },
    {
      path: '/admin/audit-logs',
      name: 'AdminAuditLogs',
      component: () => import('../views/Admin/AuditLogs.vue'),
      meta: { title: 'Nhật ký kiểm toán', requiresAuth: true, requiresAdmin: true },
    },
    {
      path: '/admin/system-configs',
      name: 'AdminSystemConfigs',
      component: () => import('../views/Admin/SystemConfigs.vue'),
      meta: { title: 'Cấu hình hệ thống', requiresAuth: true, requiresAdmin: true },
    },
    // Reports
    {
      path: '/reports',
      name: 'Reports',
      component: () => import('../views/Reports/ReportDashboard.vue'),
      meta: { title: 'Báo cáo', requiresAuth: true },
    },
    // Notifications
    {
      path: '/notifications',
      name: 'Notifications',
      component: () => import('../views/Communication/Notifications.vue'),
      meta: { title: 'Thông báo', requiresAuth: true },
    },
    {
      path: '/messages',
      name: 'DirectMessages',
      component: () => import('../views/Communication/DirectMessages.vue'),
      meta: { title: 'Tin nhắn', requiresAuth: true },
    },
    // Calendar
    {
      path: '/calendar',
      name: 'Calendar',
      component: () => import('../views/Calendar/Calendar.vue'),
      meta: { title: 'Lịch', requiresAuth: true },
    },
    {
      path: '/calendar/work-schedules',
      name: 'WorkSchedules',
      component: () => import('../views/Calendar/WorkSchedules.vue'),
      meta: { title: 'Lịch làm việc', requiresAuth: true },
    },
    {
      path: '/calendar/holidays',
      name: 'Holidays',
      component: () => import('../views/Calendar/Holidays.vue'),
      meta: { title: 'Ngày nghỉ lễ', requiresAuth: true },
    },
    // Time Tracking
    {
      path: '/time-tracking',
      name: 'TimeTracking',
      component: () => import('../views/TimeTracking/TimeTracking.vue'),
      meta: { title: 'Theo dõi thời gian', requiresAuth: true },
    },
    // Teams
    {
      path: '/teams',
      name: 'Teams',
      component: () => import('../views/Teams/TeamList.vue'),
      meta: { title: 'Nhóm làm việc', requiresAuth: true },
    },
    {
      path: '/teams/:id',
      name: 'TeamDetail',
      component: () => import('../views/Teams/TeamDetail.vue'),
      meta: { title: 'Chi tiết nhóm', requiresAuth: true },
    },
    // Milestones
    {
      path: '/milestones',
      name: 'Milestones',
      component: () => import('../views/Milestones/MilestoneList.vue'),
      meta: { title: 'Cột mốc dự án', requiresAuth: true },
    },
    // Reminders
    {
      path: '/reminders',
      name: 'Reminders',
      component: () => import('../views/Reminders/ReminderList.vue'),
      meta: { title: 'Nhắc nhở', requiresAuth: true },
    },
    // Performance Reviews
    {
      path: '/performance',
      name: 'PerformanceReviews',
      component: () => import('../views/Performance/PerformanceReviews.vue'),
      meta: { title: 'Đánh giá hiệu suất', requiresAuth: true },
    },
    {
      path: '/performance/peer-feedback',
      name: 'PeerFeedback',
      component: () => import('../views/Performance/PeerFeedback.vue'),
      meta: { title: 'Phản hồi đồng nghiệp', requiresAuth: true },
    },
    // Resources
    {
      path: '/resources',
      name: 'Resources',
      component: () => import('../views/Resources/ResourceList.vue'),
      meta: { title: 'Tài nguyên', requiresAuth: true },
    },
    {
      path: '/resources/bookings',
      name: 'ResourceBookings',
      component: () => import('../views/Resources/ResourceBookings.vue'),
      meta: { title: 'Đặt lịch tài nguyên', requiresAuth: true },
    },
    // Support
    {
      path: '/support',
      name: 'Support',
      component: () => import('../views/Support/SupportTickets.vue'),
      meta: { title: 'Hỗ trợ kỹ thuật', requiresAuth: true },
    },
    {
      path: '/support/tickets/:id',
      name: 'SupportTicketDetail',
      component: () => import('../views/Support/TicketDetail.vue'),
      meta: { title: 'Chi tiết yêu cầu hỗ trợ', requiresAuth: true },
    },
    {
      path: '/support/documentation',
      name: 'Documentation',
      component: () => import('../views/Support/Documentation.vue'),
      meta: { title: 'Tài liệu hướng dẫn', requiresAuth: true },
    },
    {
      path: '/support/faqs',
      name: 'FAQs',
      component: () => import('../views/Support/FAQs.vue'),
      meta: { title: 'Câu hỏi thường gặp', requiresAuth: true },
    },
    // Premium
    {
      path: '/premium',
      name: 'Premium',
      component: () => import('../views/Premium/PremiumPlans.vue'),
      meta: { title: 'Gói Premium', requiresAuth: true },
    },
    {
      path: '/premium/subscription',
      name: 'Subscription',
      component: () => import('../views/Premium/SubscriptionManagement.vue'),
      meta: { title: 'Quản lý đăng ký', requiresAuth: true },
    },
    // Error
    {
      path: '/error-404',
      name: '404 Error',
      component: () => import('../views/Errors/FourZeroFour.vue'),
      meta: { title: '404 Error' },
    },
    {
      path: '/:pathMatch(.*)*',
      redirect: '/error-404',
    },
  ],
})

router.beforeEach(async (to, from, next) => {
  const baseTitle = 'TodoApp - Productivity & Task Management'
  document.title = to.meta?.title ? `${to.meta.title} | ${baseTitle}` : baseTitle

  const publicRoutes = ['/signin', '/signup', '/error-404']
  const isPublicRoute = publicRoutes.includes(to.path)
  const isAuthenticated = !!localStorage.getItem('accessToken')

  if (!isPublicRoute && !isAuthenticated) {
    next('/signin')
    return
  }

  if (isPublicRoute && isAuthenticated && (to.path === '/signin' || to.path === '/signup')) {
    next('/')
    return
  }

  if (to.meta?.requiresAdmin && isAuthenticated) {
    try {
      const { isAdmin } = await import('@/utils/auth')
      const userIsAdmin = await isAdmin()
      
      if (!userIsAdmin) {
        alert('Bạn không có quyền truy cập trang này. Chỉ Admin mới có thể truy cập.')
        next('/')
        return
      }
    } catch (error) {
      console.error('Error checking admin permission:', error)
      next('/')
      return
    }
  }

  next()
})

export default router
