<template>
  <DashboardLayout>
    <div class="p-4">
      <h1 class="mb-6 text-2xl font-bold text-gray-900 dark:text-white">Câu hỏi thường gặp</h1>
      <div class="space-y-4">
        <div
          v-for="faq in faqs"
          :key="faq.faqId"
          class="p-6 bg-white rounded-lg shadow dark:bg-gray-800"
        >
          <h3 class="mb-2 text-lg font-semibold text-gray-900 dark:text-white">{{ faq.question }}</h3>
          <p class="text-gray-600 dark:text-gray-400">{{ faq.answer }}</p>
        </div>
      </div>
    </div>
  </DashboardLayout>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import DashboardLayout from '@/components/layout/DashboardLayout.vue'

interface FAQ {
  faqId: number
  question: string
  answer: string
  category: string
}

const faqs = ref<FAQ[]>([])

const loadFAQs = async () => {
  // TODO: Implement API call
}

onMounted(() => {
  loadFAQs()
})
</script>


