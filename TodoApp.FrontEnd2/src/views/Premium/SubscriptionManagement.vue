<template>
  <DashboardLayout>
    <div class="p-4">
      <h1 class="mb-6 text-2xl font-bold text-gray-900 dark:text-white">Quản lý đăng ký</h1>
      
      <!-- Current Subscription -->
      <div v-if="subscription" class="p-6 mb-6 bg-white rounded-lg shadow dark:bg-gray-800">
        <h2 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Gói hiện tại</h2>
        <div class="grid grid-cols-1 gap-4 md:grid-cols-3">
          <div>
            <p class="text-sm text-gray-500 dark:text-gray-400">Gói</p>
            <p class="text-lg font-semibold text-gray-900 dark:text-white">{{ subscription.planName }}</p>
          </div>
          <div>
            <p class="text-sm text-gray-500 dark:text-gray-400">Ngày bắt đầu</p>
            <p class="text-lg font-semibold text-gray-900 dark:text-white">{{ formatDate(subscription.startDate) }}</p>
          </div>
          <div>
            <p class="text-sm text-gray-500 dark:text-gray-400">Ngày hết hạn</p>
            <p class="text-lg font-semibold text-gray-900 dark:text-white">{{ formatDate(subscription.expiresAt) }}</p>
          </div>
        </div>
        <div class="flex gap-2 mt-4">
          <button
            @click="cancelSubscription"
            class="px-4 py-2 text-sm font-medium text-red-600 bg-red-50 rounded-lg hover:bg-red-100"
          >
            Hủy đăng ký
          </button>
        </div>
      </div>

      <!-- Payment History -->
      <div class="p-6 bg-white rounded-lg shadow dark:bg-gray-800">
        <h2 class="mb-4 text-lg font-semibold text-gray-900 dark:text-white">Lịch sử thanh toán</h2>
        <div class="overflow-x-auto">
          <table class="w-full text-sm text-left text-gray-500 dark:text-gray-400">
            <thead class="text-xs text-gray-700 uppercase bg-gray-50 dark:bg-gray-700 dark:text-gray-400">
              <tr>
                <th class="px-6 py-3">Ngày</th>
                <th class="px-6 py-3">Gói</th>
                <th class="px-6 py-3">Số tiền</th>
                <th class="px-6 py-3">Trạng thái</th>
                <th class="px-6 py-3">Hóa đơn</th>
              </tr>
            </thead>
            <tbody>
              <tr
                v-for="payment in payments"
                :key="payment.paymentId"
                class="bg-white border-b dark:bg-gray-800 dark:border-gray-700"
              >
                <td class="px-6 py-4">{{ formatDate(payment.paymentDate) }}</td>
                <td class="px-6 py-4">{{ payment.planName }}</td>
                <td class="px-6 py-4">{{ formatPrice(payment.amount) }}</td>
                <td class="px-6 py-4">
                  <span
                    class="px-2 py-1 text-xs font-medium rounded"
                    :class="{
                      'text-green-800 bg-green-100 dark:bg-green-900 dark:text-green-200': payment.status === 'completed',
                      'text-yellow-800 bg-yellow-100 dark:bg-yellow-900 dark:text-yellow-200': payment.status === 'pending',
                    }"
                  >
                    {{ payment.status === 'completed' ? 'Hoàn thành' : 'Chờ xử lý' }}
                  </span>
                </td>
                <td class="px-6 py-4">
                  <button
                    @click="downloadInvoice(payment.invoiceId)"
                    class="text-blue-600 hover:text-blue-800"
                  >
                    Tải xuống
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'

interface Subscription {
  subscriptionId: number
  planId: number
  planName: string
  startDate: string
  expiresAt: string
  status: string
}

interface Payment {
  paymentId: number
  planName: string
  amount: number
  paymentDate: string
  status: 'completed' | 'pending'
  invoiceId: number
}

const subscription = ref<Subscription | null>(null)
const payments = ref<Payment[]>([])

const formatDate = (dateString: string) => {
  return new Date(dateString).toLocaleDateString('vi-VN')
}

const formatPrice = (amount: number) => {
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(amount)
}

const loadSubscription = async () => {
  // TODO: Implement API call
}

const loadPayments = async () => {
  // TODO: Implement API call
}

const cancelSubscription = async () => {
  // TODO: Implement API call
}

const downloadInvoice = (invoiceId: number) => {
  // TODO: Implement download
}

onMounted(() => {
  loadSubscription()
  loadPayments()
})
</script>


