<template>
  <AdminLayout>
    <PageBreadcrumb title="Subscription Plans" subtitle="Gói Premium (Nâng cao)" />

    <ComponentCard title="Các gói dịch vụ" subtitle="subscription_plans, premium_features, usage_quotas">
      <p class="mb-3 text-sm text-gray-600 dark:text-gray-300">
        Quản lý các gói Free, Basic, Pro, Enterprise cùng các giới hạn sử dụng và tính năng cao cấp (AI gợi ý, báo cáo
        tùy chỉnh, API tích hợp...).
      </p>
      <div class="rounded-lg border border-dashed border-gray-200 p-4 text-xs text-gray-500 dark:border-gray-800 dark:text-gray-400">
        Backend chịu trách nhiệm lưu cấu hình gói trong các bảng <strong>subscription_plans</strong>,
        <strong>premium_features</strong>, <strong>usage_quotas</strong> và tính toán hạn mức; frontend hiển thị
        thông tin và cho phép người dùng chọn/nâng cấp gói.
      </div>
    </ComponentCard>
  </AdminLayout>
</template>

<script setup lang="ts">
import AdminLayout from '@/components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ComponentCard from '@/components/common/ComponentCard.vue'
</script>


