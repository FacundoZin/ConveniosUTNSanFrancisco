<template>
  <div class="card shadow-sm h-100">
    <div class="card-body position-relative">
      <router-link
        class="btn btn-sm btn-outline-primary rounded-circle card-navigation"
        :to="{
          name: 'EmpresaConvenios',
          params: { id: empresa.id },
          query: { returnTo: route.fullPath },
        }"
        :aria-label="`Ver convenios de la empresa ${empresa.nombre_Empresa}`"
        title="Ver convenios de la empresa"
      >
        <i class="bi bi-box-arrow-up-right" aria-hidden="true"></i>
      </router-link>
      <h6 class="card-title text-primary mb-3 pe-5">{{ empresa.nombre_Empresa }}</h6>

      <div class="card-text">
        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-building me-2 text-muted"></i>
          <small><strong>Razón Social:</strong> {{ empresa.razonSocial || ' -' }}</small>
        </div>

        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-hash me-2 text-muted"></i>
          <small><strong>CUIT:</strong> {{ empresa.cuit || ' -' }}</small>
        </div>

        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-geo-alt me-2 text-muted"></i>
          <small class="text-truncate" :title="empresa.direccion_Empresa || ''">
            <strong>Dirección:</strong> {{ empresa.direccion_Empresa || ' -' }}
          </small>
        </div>

        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-telephone me-2 text-muted"></i>
          <small><strong>Teléfono:</strong> {{ empresa.telefono_Empresa || ' -' }}</small>
        </div>

        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-envelope me-2 text-muted"></i>
          <small class="text-truncate" :title="empresa.email_Empresa || ''">
            <strong>Email:</strong> {{ empresa.email_Empresa || ' -' }}
          </small>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { EmpresaDto } from '@/Types/ViewModels/ViewModels'
import { useRoute } from 'vue-router'

defineProps<{
  empresa: EmpresaDto
}>()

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
