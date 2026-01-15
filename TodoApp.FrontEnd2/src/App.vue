<template>
  <Navbar v-if="isAuthenticated" />
  <RouterView />
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import Navbar from './components/layout/Navbar.vue'
import { authService } from './services/authService'

const route = useRoute()

const isAuthenticated = computed(() => {
  return authService.isAuthenticated() && !['/signin', '/signup'].includes(route.path)
})
</script>
