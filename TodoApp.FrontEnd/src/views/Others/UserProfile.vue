<template>
  <AdminLayout>
    <PageBreadcrumb title="Hồ sơ người dùng" subtitle="Quản lý thông tin cá nhân và cài đặt tài khoản" />

    <div
      class="rounded-2xl border border-gray-200 bg-white p-5 dark:border-gray-800 dark:bg-white/[0.03] lg:p-6"
    >
      <h3 class="mb-5 text-lg font-semibold text-gray-800 dark:text-white/90 lg:mb-7">Hồ sơ</h3>
      <ProfileCard />
      <PersonalInfoCard />
      <AddressCard />
      <ChangePasswordCard />
    </div>
  </AdminLayout>
</template>

<script setup lang="ts">
import AdminLayout from '../../components/layout/AdminLayout.vue'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ProfileCard from '../../components/profile/ProfileCard.vue'
import PersonalInfoCard from '../../components/profile/PersonalInfoCard.vue'
import AddressCard from '../../components/profile/AddressCard.vue'
import ChangePasswordCard from '../../components/profile/ChangePasswordCard.vue'
</script>
