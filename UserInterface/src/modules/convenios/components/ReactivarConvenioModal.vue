<template>
  <div v-if="show">
    <div class="modal-backdrop fade show"></div>
    <div
      class="modal fade show d-block"
      tabindex="-1"
      role="dialog"
      aria-modal="true"
      aria-labelledby="reactivarConvenioModalTitle"
      @click.self="emit('cancelar')"
    >
      <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content rounded-4 shadow border-0">
          <form @submit.prevent="confirmar">
            <div class="modal-header border-bottom-0 pb-0 px-4 pt-4">
              <h2 id="reactivarConvenioModalTitle" class="modal-title fs-5 fw-bold text-primary">
                Actualizar fechas y poner en vigencia
              </h2>
              <button
                type="button"
                class="btn-close"
                aria-label="Cerrar"
                :disabled="isSubmitting"
                @click="emit('cancelar')"
              ></button>
            </div>

            <div class="modal-body p-4">
              <p class="text-muted">
                Actualice las fechas del convenio finalizado. Las fechas deben respetar el orden
                correspondiente para este tipo de convenio.
              </p>

              <div class="mb-3">
                <label for="reactivacionFechaFirma" class="form-label">Fecha de firma</label>
                <input
                  id="reactivacionFechaFirma"
                  v-model="fechas.fechaFirmaConvenio"
                  type="date"
                  class="form-control"
                  :min="fechaFirmaMinima || undefined"
                  :max="fechas.fechaFin || undefined"
                  :class="{ 'is-invalid': errores.fechaFirma }"
                  aria-describedby="reactivacionFechaFirmaError"
                  required
                />
                <div
                  v-if="errores.fechaFirma"
                  id="reactivacionFechaFirmaError"
                  class="invalid-feedback"
                >
                  {{ errores.fechaFirma }}
                </div>
              </div>

              <div v-if="tipo === 'especifico'" class="mb-3">
                <label for="reactivacionFechaInicio" class="form-label">
                  Fecha de inicio de actividades
                </label>
                <input
                  id="reactivacionFechaInicio"
                  v-model="fechas.fechaInicioActividades"
                  type="date"
                  class="form-control"
                  :min="fechaInicioMinima || undefined"
                  :max="fechas.fechaFin || undefined"
                  :class="{ 'is-invalid': errores.fechaInicioActividades }"
                  aria-describedby="reactivacionFechaInicioError"
                  required
                />
                <div
                  v-if="errores.fechaInicioActividades"
                  id="reactivacionFechaInicioError"
                  class="invalid-feedback"
                >
                  {{ errores.fechaInicioActividades }}
                </div>
              </div>

              <div class="mb-3">
                <label for="reactivacionFechaFin" class="form-label">Fecha de fin</label>
                <input
                  id="reactivacionFechaFin"
                  v-model="fechas.fechaFin"
                  type="date"
                  class="form-control"
                  :min="fechaFinMinima || undefined"
                  :class="{ 'is-invalid': errores.fechaFin }"
                  aria-describedby="reactivacionFechaFinError"
                  required
                />
                <div
                  v-if="errores.fechaFin"
                  id="reactivacionFechaFinError"
                  class="invalid-feedback"
                >
                  {{ errores.fechaFin }}
                </div>
              </div>
            </div>

            <div class="modal-footer border-top-0 px-4 pb-4">
              <button
                type="button"
                class="btn btn-outline-secondary"
                :disabled="isSubmitting"
                @click="emit('cancelar')"
              >
                Cancelar
              </button>
              <button type="submit" class="btn btn-primary" :disabled="isSubmitting">
                <span
                  v-if="isSubmitting"
                  class="spinner-border spinner-border-sm me-2"
                  role="status"
                  aria-hidden="true"
                ></span>
                Confirmar actualización
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import {
  getEspecificoDateErrors,
  getMarcoDateErrors,
} from '@/modules/convenios/composables/dateValidation'
import type {
  ReactivarConvenioEspecificoFechas,
  ReactivarConvenioMarcoFechas,
} from '@/Types/Convenios/ReactivarConvenioFechas'
import { computed, reactive, watch } from 'vue'

const props = defineProps<{
  show: boolean
  tipo: 'marco' | 'especifico'
  fechaFirmaConvenio?: string
  fechaInicioActividades?: string
  fechaFin?: string
  isSubmitting?: boolean
}>()

const emit = defineEmits<{
  (event: 'cancelar'): void
  (
    event: 'confirmar',
    fechas: ReactivarConvenioMarcoFechas | ReactivarConvenioEspecificoFechas,
  ): void
}>()

const fechas = reactive({
  fechaFirmaConvenio: '',
  fechaInicioActividades: '',
  fechaFin: '',
})

watch(
  () => props.show,
  (show) => {
    if (!show) return

    fechas.fechaFirmaConvenio = props.fechaFirmaConvenio ?? ''
    fechas.fechaInicioActividades = props.fechaInicioActividades ?? ''
    fechas.fechaFin = props.fechaFin ?? ''
  },
)

const fechaFinMinima = computed(() =>
  maxDate(
    nextDate(today),
    fechas.fechaFirmaConvenio,
    fechas.fechaInicioActividades,
  ),
)

const formatDateInput = (date: Date) =>
  `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(
    date.getDate(),
  ).padStart(2, '0')}`
const today = formatDateInput(new Date())
const fechaFirmaMinima = computed(() =>
  props.fechaFirmaConvenio ? nextDate(props.fechaFirmaConvenio) : '',
)
const fechaInicioMinima = computed(() =>
  maxDate(
    props.fechaInicioActividades ? nextDate(props.fechaInicioActividades) : '',
    fechas.fechaFirmaConvenio,
  ),
)

const nextDate = (value: string) => {
  const date = new Date(`${value}T00:00:00`)
  date.setDate(date.getDate() + 1)
  return formatDateInput(date)
}

const maxDate = (...values: string[]) => values.filter(Boolean).sort().reverse()[0] ?? ''

const errores = computed(() => {
  if (props.tipo === 'marco') {
    const dateErrors = getMarcoDateErrors(fechas.fechaFirmaConvenio, fechas.fechaFin)
    return {
      ...dateErrors,
      fechaFirma:
        dateErrors.fechaFirma ||
        (props.fechaFirmaConvenio &&
        fechas.fechaFirmaConvenio <= props.fechaFirmaConvenio
          ? 'La nueva fecha de firma debe ser posterior a la fecha de firma anterior.'
          : ''),
      fechaFin:
        dateErrors.fechaFin ||
        (fechas.fechaFin && fechas.fechaFin <= today
          ? 'La nueva fecha de fin debe ser posterior a hoy.'
          : ''),
      fechaInicioActividades: '',
    }
  }

  const dateErrors = getEspecificoDateErrors(
    fechas.fechaFirmaConvenio,
    fechas.fechaInicioActividades,
    fechas.fechaFin,
  )
  return {
    ...dateErrors,
    fechaFirma:
      dateErrors.fechaFirma ||
      (props.fechaFirmaConvenio &&
      fechas.fechaFirmaConvenio <= props.fechaFirmaConvenio
        ? 'La nueva fecha de firma debe ser posterior a la fecha de firma anterior.'
        : ''),
    fechaInicioActividades:
      dateErrors.fechaInicioActividades ||
      (props.fechaInicioActividades &&
      fechas.fechaInicioActividades <= props.fechaInicioActividades
        ? 'La nueva fecha de inicio de actividades debe ser posterior a la fecha de inicio anterior.'
        : ''),
    fechaFin:
      dateErrors.fechaFin ||
      (fechas.fechaFin && fechas.fechaFin <= today
        ? 'La nueva fecha de fin debe ser posterior a hoy.'
        : ''),
  }
})

const confirmar = () => {
  if (Object.values(errores.value).some(Boolean)) return

  if (props.tipo === 'marco') {
    emit('confirmar', {
      fechaFirmaConvenio: fechas.fechaFirmaConvenio,
      fechaFin: fechas.fechaFin,
    })
    return
  }

  emit('confirmar', {
    fechaFirmaConvenio: fechas.fechaFirmaConvenio,
    fechaInicioActividades: fechas.fechaInicioActividades,
    fechaFinConvenio: fechas.fechaFin,
  })
}
</script>
