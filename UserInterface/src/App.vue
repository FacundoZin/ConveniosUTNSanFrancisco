<script setup lang="ts">
import Header from '@/modules/shared/components/Header.vue';
import SimpleHeader from '@/modules/shared/components/SimpleHeader.vue';
import { computed } from 'vue';
import { useRoute } from 'vue-router';

const route = useRoute();

const isSimpleHeaderRoute = computed(() => {
  return route.path === '/login' || route.path === '/admin';
});
</script>

<template>
  <SimpleHeader v-if="isSimpleHeaderRoute" />
  <Header v-else />
  <router-view v-slot="{ Component, route }">
    <Transition name="page">
      <component :is="Component" :key="route.fullPath" />
    </Transition>
  </router-view>
</template>

<style>
.page-enter-active {
  transition:
    opacity 280ms ease,
    transform 280ms ease;
}

.page-enter-from {
  opacity: 0;
  transform: translateY(6px);
}

@media (prefers-reduced-motion: reduce) {
  .page-enter-active {
    transition: none;
  }
}
</style>
