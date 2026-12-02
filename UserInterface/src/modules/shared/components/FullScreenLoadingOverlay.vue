<template>
  <div class="save-overlay" role="status" aria-live="polite" aria-busy="true">
    <div class="save-overlay__content">
      <span class="spinner-border text-primary save-overlay__spinner" aria-hidden="true"></span>
      <span class="save-overlay__message">{{ message }}</span>
    </div>
  </div>
</template>

<script setup lang="ts">
withDefaults(
  defineProps<{
    message?: string
  }>(),
  {
    message: 'Guardando convenio...',
  },
)
</script>

<style scoped>
.save-overlay {
  position: fixed;
  z-index: 2000;
  inset: 0;
  display: grid;
  place-items: center;
  padding: 1.5rem;
  background: rgb(255 255 255 / 88%);
  backdrop-filter: blur(2px);
}

.save-overlay__content {
  display: grid;
  justify-items: center;
  gap: 1rem;
  min-width: min(18rem, 100%);
  padding: 2rem 2.5rem;
  border: 1px solid rgb(13 110 253 / 12%);
  border-radius: 1rem;
  background: #fff;
  box-shadow: 0 1rem 3rem rgb(33 37 41 / 18%);
}

.save-overlay__spinner {
  width: 3.5rem;
  height: 3.5rem;
  border-width: 0.35em;
}

.save-overlay__message {
  color: #212529;
  font-size: 1.05rem;
  font-weight: 600;
  text-align: center;
}
</style>
