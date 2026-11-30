<template>
  <div class="card shadow-sm h-100" style="width: 18rem">
    <div class="card-body position-relative">
      <router-link
        class="btn btn-sm btn-outline-primary rounded-circle card-navigation"
        :to="{
          name: 'InvolucradoConvenios',
          params: { id: involucrado.id },
          query: { returnTo: route.fullPath },
        }"
        :aria-label="`Ver convenios de ${involucrado.nombre} ${involucrado.apellido}`"
        title="Ver convenios de esta persona"
      >
        <i class="bi bi-box-arrow-up-right" aria-hidden="true"></i>
      </router-link>
      <h5 class="card-title text-primary mb-3 pe-5">
        {{ involucrado.nombre }} {{ involucrado.apellido }}
      </h5>

      <div class="card-text">
        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-envelope me-2 text-muted"></i>
          <small class="text-truncate" :title="involucrado.email || ''">{{
            involucrado.email || 'Sin email'
          }}</small>
        </div>

        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-telephone me-2 text-muted"></i>
          <small>{{ involucrado.telefono || 'Sin teléfono' }}</small>
        </div>

        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-person-badge me-2 text-muted"></i>
          <small>Legajo: {{ involucrado.legajo || 'N/A' }}</small>
        </div>

        <div class="mt-3 pt-2 border-top">
          <span class="badge bg-light text-dark border me-2">
            {{ involucrado.rolInvolucrado }}
          </span>
          <span v-if="involucrado.area" class="badge bg-info text-dark">
            {{ involucrado.area }}
          </span>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { InvolucradosDto } from '@/Types/ViewModels/ViewModels'
import { useRoute } from 'vue-router'

defineProps<{ involucrado: InvolucradosDto }>()

const route = useRoute()
</script>

<style scoped>
.card-navigation {
  position: absolute;
  top: 0.75rem;
  right: 0.75rem;
  width: 2rem;
  height: 2rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}
</style>
