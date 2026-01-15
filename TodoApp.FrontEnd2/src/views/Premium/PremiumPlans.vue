<template>
  <DashboardLayout>
    <div class="p-4">
      <div class="mb-6 text-center">
        <h1 class="mb-2 text-3xl font-bold text-gray-900 dark:text-white">Nâng cấp lên Premium</h1>
        <p class="text-gray-600 dark:text-gray-400">Chọn gói phù hợp với nhu cầu của bạn</p>
      </div>

      <div class="grid grid-cols-1 gap-6 md:grid-cols-3">
        <div
          v-for="plan in plans"
          :key="plan.planId"
          class="p-8 bg-white rounded-lg shadow dark:bg-gray-800"
          :class="{ 'ring-2 ring-blue-500': plan.isPopular }"
        >
          <div v-if="plan.isPopular" class="mb-4">
            <span class="px-3 py-1 text-sm font-medium text-blue-800 bg-blue-100 rounded-full dark:bg-blue-900 dark:text-blue-200">
              Phổ biến
            </span>
          </div>
          <h3 class="mb-2 text-2xl font-bold text-gray-900 dark:text-white">{{ plan.planName }}</h3>
          <div class="mb-4">
            <span class="text-3xl font-bold text-gray-900 dark:text-white">{{ formatPrice(plan.price) }}</span>
            <span class="text-gray-500 dark:text-gray-400">/{{ plan.billingCycle }}</span>
          </div>
          <p class="mb-6 text-gray-600 dark:text-gray-400">{{ plan.description }}</p>
          <ul class="mb-6 space-y-3">
            <li
              v-for="feature in plan.features"
              :key="feature"
              class="flex items-center text-sm text-gray-700 dark:text-gray-300"
            >
              <svg class="w-5 h-5 mr-2 text-green-500" fill="currentColor" viewBox="0 0 20 20">
                <path fill-rule="evenodd" d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z" clip-rule="evenodd"></path>
              </svg>
              {{ feature }}
            </li>
          </ul>
          <button
            @click="subscribe(plan.planId)"
            class="w-full px-4 py-2 font-medium text-white rounded-lg"
            :class="plan.isPopular ? 'bg-blue-600 hover:bg-blue-700' : 'bg-gray-600 hover:bg-gray-700'"
          >
            {{ currentPlan?.planId === plan.planId ? 'Gói hiện tại' : 'Chọn gói' }}
          </button>
        </div>
      </div>

      <!-- Current Subscription -->
      <div v-if="currentPlan" class="p-6 mt-6 bg-white rounded-lg shadow dark:bg-gray-800">
        <h2 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Gói hiện tại</h2>
        <div class="flex items-center justify-between">
          <div>
            <p class="font-medium text-gray-900 dark:text-white">{{ currentPlan.planName }}</p>
            <p class="text-sm text-gray-500 dark:text-gray-400">
              Hết hạn: {{ formatDate(currentPlan.expiresAt) }}
            </p>
          </div>
          <router-link
            to="/premium/subscription"
            class="px-4 py-2 text-sm font-medium text-blue-600 bg-blue-50 rounded-lg hover:bg-blue-100"
          >
            Quản lý đăng ký
          </router-link>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'

interface Plan {
  planId: number
  planName: string
  description: string
  price: number
  billingCycle: string
  features: string[]
  isPopular: boolean
}

interface Subscription {
  planId: number
  planName: string
  expiresAt: string
}

const plans = ref<Plan[]>([])
const currentPlan = ref<Subscription | null>(null)

const formatPrice = (amount: number) => {
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount)
}

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('vi-VN')
}

const loadPlans = async () => {
  // TODO: Implement API call
}

const loadCurrentSubscription = async () => {
  // TODO: Implement API call
}

const subscribe = async (planId: number) => {
  // TODO: Implement subscription
}

onMounted(() => {
  loadPlans()
  loadCurrentSubscription()
})
</script>


