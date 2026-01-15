import { createRouter, createWebHistory } from 'vue-router'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  scrollBehavior(to, from, savedPosition) {
    return savedPosition || { left: 0, top: 0 }
  },
  routes: [
    // DASHBOARD
    {
      path: '/',
      name: 'Dashboard',
      component: () => import('../views/Ecommerce.vue'),
      meta: {
        title: 'Dashboard',
      },
      children: [
        {
          path: 'task/:id',
          name: 'DashboardTaskDetail',
          component: () => import('../views/Tasks/TaskDetail.vue'),
          meta: {
            title: 'Task Detail',
          },
        },
      ],
    },

    // USER & PROFILE MANAGEMENT
    {
      path: '/profile',
      name: 'UserProfile',
      component: () => import('../views/Others/UserProfile.vue'),
      meta: {
        title: 'User Profile',
      },
    },

    // TASK MANAGEMENT
    {
      path: '/tasks',
      name: 'TaskList',
      component: () => import('../views/Tasks/TaskList.vue'),
      meta: {
        title: 'Tasks',
      },
    },
    {
      path: '/tasks/:id',
      name: 'TaskDetail',
      component: () => import('../views/Tasks/TaskDetail.vue'),
      meta: {
        title: 'Task Detail',
      },
    },

    // PROJECTS & TEAMS
    {
      path: '/projects',
      name: 'ProjectList',
      component: () => import('../views/Projects/ProjectList.vue'),
      meta: {
        title: 'Projects',
      },
    },
    {
      path: '/projects/new',
      name: 'ProjectCreate',
      component: () => import('../views/Projects/ProjectEdit.vue'),
      meta: {
        title: 'Create Project',
      },
    },
    {
      path: '/projects/:id',
      name: 'ProjectView',
      component: () => import('../views/Projects/ProjectView.vue'),
      meta: {
        title: 'Project Detail',
      },
    },
    {
      path: '/projects/:id/edit',
      name: 'ProjectEdit',
      component: () => import('../views/Projects/ProjectEdit.vue'),
      meta: {
        title: 'Edit Project',
      },
    },

    // CALENDAR, REMINDERS, TIME MANAGEMENT
    {
      path: '/calendar',
      name: 'Calendar',
      component: () => import('../views/Others/Calendar.vue'),
      meta: {
        title: 'Calendar & Reminders',
      },
    },

    // REPORTS & ANALYTICS
    {
      path: '/reports',
      name: 'Reports',
      component: () => import('../views/Reports/ReportDashboard.vue'),
      meta: {
        title: 'Reports & Analytics',
      },
    },

    // COMMUNICATION & NOTIFICATIONS
    {
      path: '/messages',
      name: 'DirectMessages',
      component: () => import('../views/Communication/DirectMessages.vue'),
      meta: {
        title: 'Direct Messages',
      },
    },
    {
      path: '/notifications',
      name: 'Notifications',
      component: () => import('../views/Communication/Notifications.vue'),
      meta: {
        title: 'Notifications',
      },
    },
    {
      path: '/notification-settings',
      name: 'NotificationSettings',
      component: () => import('../views/Communication/NotificationSettings.vue'),
      meta: {
        title: 'Notification Settings',
      },
    },


    // RESOURCES
    {
      path: '/resources',
      name: 'Resources',
      component: () => import('../views/Resources/ResourceCenter.vue'),
      meta: {
        title: 'Help Center',
      },
    },

    // AUTH
    {
      path: '/signin',
      name: 'Signin',
      component: () => import('../views/Auth/Signin.vue'),
      meta: {
        title: 'Signin',
      },
    },
    {
      path: '/signup',
      name: 'Signup',
      component: () => import('../views/Auth/Signup.vue'),
      meta: {
        title: 'Signup',
      },
    },

    // ERROR
    {
      path: '/error-404',
      name: '404 Error',
      component: () => import('../views/Errors/FourZeroFour.vue'),
      meta: {
        title: '404 Error',
      },
    },
    {
      path: '/:pathMatch(.*)*',
      redirect: '/error-404',
    },
  ],
})

export default router

router.beforeEach(async (to, from, next) => {
  const baseTitle = 'TodoApp - Productivity & Task Management'
  document.title = to.meta?.title ? `${to.meta.title} | ${baseTitle}` : baseTitle

  // Các route public (auth, error)
  const publicRoutes = ['/signin', '/signup', '/error-404']
  const isPublicRoute = publicRoutes.includes(to.path)
  const isAuthenticated = !!localStorage.getItem('accessToken')

  // Kiểm tra authentication
  if (!isPublicRoute && !isAuthenticated) {
    next('/signin')
    return
  }

  if (isPublicRoute && isAuthenticated && (to.path === '/signin' || to.path === '/signup')) {
    next('/')
    return
  }

  next()
})
