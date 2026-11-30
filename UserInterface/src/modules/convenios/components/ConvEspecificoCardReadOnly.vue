<template>
  <div class="card shadow-sm h-100">
    <div class="card-body position-relative">
      <router-link
        class="btn btn-sm btn-outline-primary rounded-circle card-navigation"
        :to="{ name: 'VistaConvenioEspecifico', params: { id: convenio.id } }"
        :aria-label="`Ver convenio específico: ${convenio.titulo || convenio.numeroconvenio || ''}`"
        title="Ver convenio específico"
      >
        <i class="bi bi-box-arrow-up-right" aria-hidden="true"></i>
      </router-link>
      <h6 class="card-title text-primary mb-3 pe-5">{{ convenio.titulo || 'Sin título' }}</h6>

      <div class="card-text">
        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-hash me-2 text-muted"></i>
          <small><strong>Número:</strong> {{ convenio.numeroconvenio || ' -' }}</small>
        </div>

        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-building me-2 text-muted"></i>
          <small class="text-truncate" :title="convenio.nombreEmpresa || ''">
            <strong>Empresa:</strong> {{ convenio.nombreEmpresa || ' -' }}
          </small>
        </div>

        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-calendar-event me-2 text-muted"></i>
          <small>
            <strong>Vigencia:</strong>
            ({{ convenio.fechaInicioActividades || '-' }}) - ({{ convenio.fechaFin || '-' }})
          </small>
        </div>

        <div class="d-flex align-items-center mb-2">
          <i class="bi bi-calendar-event me-2 text-muted"></i>
          <small v-if="convenio.fechaFirmaConvenio">
            <strong>Fecha de firma:</strong> {{ convenio.fechaFirmaConvenio }}
          </small>
        </div>

        <div class="mt-3 pt-2 border-top d-flex flex-wrap gap-2">
          <span class="badge bg-info text-dark border">
            {{ EstadoConvenioTexto[convenio.estado] || 'Desconocido' }}
          </span>
          <span v-if="convenio.esActa" class="badge bg-secondary text-white border">Acta</span>
          <span v-if="convenio.refrendado" class="badge bg-success text-white border"
            >Refrendado</span
          >
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { EstadoConvenioTexto } from '@/Types/Enums/Enums'
import type { ConvenioEspecificoDto } from '@/Types/ViewModels/ViewModels'

defineProps<{
  convenio: ConvenioEspecificoDto
}>()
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
