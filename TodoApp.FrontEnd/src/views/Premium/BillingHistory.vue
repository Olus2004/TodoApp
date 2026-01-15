<template>
  <AdminLayout>
    <PageBreadcrumb title="Billing & Invoices" subtitle="Thanh toán & hóa đơn" />

    <ComponentCard title="Lịch sử thanh toán" subtitle="payment_history, invoices, discount_codes, discount_usage">
      <p class="mb-3 text-sm text-gray-600 dark:text-gray-300">
        Hiển thị các giao dịch thanh toán, hóa đơn, mã giảm giá đã sử dụng và trạng thái gia hạn tự động.
      </p>
      <div class="rounded-lg border border-dashed border-gray-200 p-4 text-xs text-gray-500 dark:border-gray-800 dark:text-gray-400">
        Dữ liệu đến từ các bảng <strong>payment_history</strong>, <strong>invoices</strong>,
        <strong>discount_codes</strong>, <strong>discount_usage</strong>; frontend chủ yếu phục vụ tra cứu và tải hóa
        đơn.
      </div>
    </ComponentCard>
  </AdminLayout>
</template>

<script setup lang="ts">
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
</script>


