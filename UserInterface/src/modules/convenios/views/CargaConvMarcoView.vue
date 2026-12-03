<template>
  <div class="container mt-4 position-relative">
    <FullScreenLoadingOverlay v-if="isSubmitting" />

    <!-- Back Button -->
    <div class="mb-4">
      <button
        class="btn btn-link text-decoration-none p-0 d-flex align-items-center gap-2 text-primary fw-semibold transition-all hover-translate-x"
        @click="router.back()"
      >
        <i class="bi bi-arrow-left-circle-fill fs-4"></i>
        <span>Volver</span>
      </button>
    </div>

    <div class="d-flex justify-content-between align-items-center mb-4">
      <!-- Botón visible solo cuando se crea un convenio -->
      <button
        v-if="ConvenioCreado"
        @click="irAlConvenio"
        class="btn btn-outline-success d-flex align-items-center gap-2"
        title="Ver convenio creado"
      >
        <i class="bi bi-arrow-right-circle"></i>
        Ver Convenio
      </button>
    </div>

    <!-- Mensaje de error -->
    <div v-if="errorMensaje" class="alert alert-danger" role="alert">
      {{ errorMensaje }}
    </div>

    <form @submit.prevent="submitForm" class="row g-3">
      <div class="p-4 bg-light border rounded mb-4">
        <h3 class="text-primary">Cargar Convenio Marco</h3>
        <!-- DATOS DEL CONVENIO -->

        <div class="row g-3 mt-2">
          <div class="col-md-6">
            <label class="form-label">Número de Convenio</label>
            <input
              v-model="ConvenioMarcoRequest.insertConvenioDto.numeroConvenio"
              type="text"
              class="form-control"
            />
          </div>

          <div class="col-md-6">
            <label class="form-label">Título</label>
            <input
              v-model="ConvenioMarcoRequest.insertConvenioDto.titulo"
              type="text"
              class="form-control"
            />
          </div>
        </div>
        <div class="row g-3 mt-2">
          <div class="col-md-6">
            <label class="form-label">Fecha de Firma</label>
            <input
              v-model="ConvenioMarcoRequest.insertConvenioDto.fechaFirmaConvenio"
              type="date"
              class="form-control"
              :max="ConvenioMarcoRequest.insertConvenioDto.fechaFin || undefined"
              :class="{ 'is-invalid': dateErrors.fechaFirma }"
              aria-describedby="fecha-firma-error"
            />
            <div v-if="dateErrors.fechaFirma" id="fecha-firma-error" class="invalid-feedback">
              {{ dateErrors.fechaFirma }}
            </div>
          </div>

          <div class="col-md-6">
            <label class="form-label">Fecha de Fin</label>
            <input
              v-model="ConvenioMarcoRequest.insertConvenioDto.fechaFin"
              type="date"
              class="form-control"
              :min="ConvenioMarcoRequest.insertConvenioDto.fechaFirmaConvenio || undefined"
              :class="{ 'is-invalid': dateErrors.fechaFin }"
              aria-describedby="fecha-fin-error"
            />
            <div v-if="dateErrors.fechaFin" id="fecha-fin-error" class="invalid-feedback">
              {{ dateErrors.fechaFin }}
            </div>
          </div>
        </div>

        <div class="col-12 mt-4">
          <label class="form-label">Comentario Opcional</label>
          <textarea
            v-model="ConvenioMarcoRequest.insertConvenioDto.comentarioOpcional"
            class="form-control"
            rows="2"
          ></textarea>
        </div>

        <div class="row g-3 mt-3">
          <div class="col-md-4">
            <label class="form-label">Estado</label>
            <select
              v-model.number="estadoConvenio"
              class="form-select"
              required
              @change="marcarEstadoManual"
            >
              <option value="" disabled>Seleccionar...</option>
              <option :value="0">Borrador</option>
              <option :value="1">Vigente</option>
              <option :value="2">Finalizado</option>
            </select>
            <div class="form-text d-flex flex-wrap align-items-center gap-1">
              <span role="status" aria-live="polite">
                {{
                  esEstadoAutomatico
                    ? 'Sugerido automáticamente según las fechas.'
                    : 'Estado seleccionado manualmente.'
                }}
              </span>
              <button
                v-if="!esEstadoAutomatico"
                type="button"
                class="btn btn-link btn-sm p-0"
                @click="usarEstadoAutomatico"
              >
                Volver a sugerencia
              </button>
            </div>
          </div>

          <div class="col-md-4">
            <label class="form-label">Número de Resolución</label>
            <input
              v-model="ConvenioMarcoRequest.insertConvenioDto.numeroResolucion"
              type="text"
              class="form-control"
            />
          </div>

          <div class="col-md-4">
            <label class="form-label">Refrendado</label>
            <select
              v-model="ConvenioMarcoRequest.insertConvenioDto.refrendado"
              class="form-select"
              required
            >
              <option :value="true">Sí</option>
              <option :value="false">No</option>
            </select>
          </div>
        </div>
      </div>

      <hr class="my-4" />

      <div class="p-4 bg-light border rounded mb-4">
        <h3 class="text-primary">Vinvular Convenio Especifico</h3>
        <VincularConvEspecifico
          v-model="conveniosEspecificosVinculados"
        />
      </div>

      <hr class="my-4" />

      <div class="p-4 bg-light border rounded mb-4">
        <h3 class="text-primary">Vincular Empresa</h3>
        <!-- EMPRESA EXISTENTE O NUEVA -->
        <div class="col-12 mb-3">
          <div class="form-check form-switch">
            <input
              class="form-check-input"
              type="checkbox"
              id="switchNuevaEmpresa"
              v-model="cargarNuevaEmpresa"
            />
            <label class="form-check-label" for="switchNuevaEmpresa"> Cargar nueva empresa </label>
          </div>
        </div>

        <!-- Empresa existente -->
        <div v-if="!cargarNuevaEmpresa" class="col-md-6">
          <label class="form-label" for="empresa-select-carga-marco">
            Seleccionar Empresa <span class="text-danger">*</span>
          </label>
          <SearchableSelect
            id="empresa-select-carga-marco"
            v-model="selectedEmpresaId"
            :load-options="loadEmpresaSelectOptions"
            placeholder="Buscar o seleccionar empresa..."
            search-label="Buscar empresa"
            empty-message="Todavía no hay empresas disponibles."
            :page-size="8"
          />
        </div>

        <!-- Nueva empresa -->
        <div v-else-if="empresaForm" class="col-12 border rounded p-3 bg-light">
          <h5 class="mb-3">Nueva Empresa</h5>

          <div class="row g-3">
            <div class="col-md-6">
              <label class="form-label">Nombre</label>
              <input v-model="empresaForm.nombre" type="text" class="form-control" required />
            </div>

            <div class="col-md-6">
              <label class="form-label">Razón Social</label>
              <input v-model="empresaForm.razonSocial" type="text" class="form-control" />
            </div>

            <div class="col-md-6">
              <label class="form-label" for="empresa-cuit-carga-marco">
                CUIT <span class="text-danger">*</span>
              </label>
              <input
                id="empresa-cuit-carga-marco"
                v-model="empresaForm.cuit"
                type="text"
                class="form-control"
                placeholder="00-00000000-0"
                required
                maxlength="13"
                inputmode="numeric"
                :class="{ 'is-invalid': cuitError }"
                :aria-invalid="Boolean(cuitError)"
                :aria-describedby="cuitError ? 'empresa-cuit-carga-marco-error' : undefined"
              />
              <div
                v-if="cuitError"
                id="empresa-cuit-carga-marco-error"
                class="invalid-feedback"
              >
                {{ cuitError }}
              </div>
            </div>

            <div class="col-md-6">
              <label class="form-label">Dirección</label>
              <input v-model="empresaForm.direccion" type="text" class="form-control" />
            </div>

            <div class="col-md-6">
              <label class="form-label" for="empresa-telefono-carga-marco">Teléfono</label>
              <input
                id="empresa-telefono-carga-marco"
                v-model="empresaForm.telefono"
                type="text"
                class="form-control"
                placeholder="3564000000"
                inputmode="numeric"
                :class="{ 'is-invalid': telefonoError }"
                :aria-invalid="Boolean(telefonoError)"
                :aria-describedby="
                  telefonoError ? 'empresa-telefono-carga-marco-error' : undefined
                "
              />
              <div
                v-if="telefonoError"
                id="empresa-telefono-carga-marco-error"
                class="invalid-feedback"
              >
                {{ telefonoError }}
              </div>
            </div>

            <div class="col-md-6">
              <label class="form-label">Email</label>
              <input v-model="empresaForm.email" type="email" class="form-control" />
            </div>
          </div>
        </div>
        <div v-if="empresaError" class="text-danger mt-2" role="alert">
          Debe seleccionar una empresa o ingresar los datos de una nueva empresa.
        </div>
      </div>

      <div class="col-12 mt-4 text-end">
        <button type="submit" class="btn btn-primary" :disabled="isSubmitting">
          <span
            v-if="isSubmitting"
            class="spinner-border spinner-border-sm me-2"
            role="status"
            aria-hidden="true"
          ></span>
          {{ isSubmitting ? 'Guardando...' : 'Cargar Convenio' }}
        </button>
      </div>
    </form>
  </div>
</template>

<script setup lang="ts">
import VincularConvEspecifico from '@/modules/convenios/components/VincularConvEspecifico.vue'
import FullScreenLoadingOverlay from '@/modules/shared/components/FullScreenLoadingOverlay.vue'
import SearchableSelect from '@/modules/shared/components/SearchableSelect.vue'
import { useCreateConvMarcoComposable } from '@/modules/convenios/composables/CreateConvMarcoComposable'
import { useEstadoConvenioAutomatico } from '@/modules/convenios/composables/estadoConvenioAutomatico'
import { loadEmpresaSelectOptions } from '@/modules/empresas/composables/empresaSelectOptions'
import { computed, ref, toRefs } from 'vue'
import { useRouter } from 'vue-router'
import { useAppToast } from '@/Services/toastService'
import { getMarcoDateErrors } from '@/modules/convenios/composables/dateValidation'
import {
  getCuitValidationError,
  getEmpresaTelefonoValidationError,
} from '@/modules/empresas/composables/empresaFieldValidation'
import type { ConvenioEspecificoVinculado } from '@/Types/ConvenioMarco/CreateConvenioMarco'
import { waitForMinimumSubmitFeedback } from '@/modules/convenios/composables/submitFeedback'

const router = useRouter()
const toast = useAppToast()
const isSubmitting = ref(false)
const conveniosEspecificosVinculados = ref<ConvenioEspecificoVinculado[]>([])
const convMarcoState = useCreateConvMarcoComposable()
const empresaError = ref(false)
const dateErrors = computed(() =>
  getMarcoDateErrors(
    convMarcoState.ConvenioMarcoRequest.value.insertConvenioDto.fechaFirmaConvenio,
    convMarcoState.ConvenioMarcoRequest.value.insertConvenioDto.fechaFin,
  ),
)

const {
  ConvenioMarcoRequest,
  errorMensaje,
  cargarNuevaEmpresa,
  ConvenioCreado,
  empresaForm,
  selectedEmpresaId
} = toRefs(convMarcoState)

const { submitForm: submitFormLogic, resetForm } = convMarcoState
const fechaFirmaEstado = computed(
  () => ConvenioMarcoRequest.value.insertConvenioDto.fechaFirmaConvenio,
)
const fechaFinEstado = computed(() => ConvenioMarcoRequest.value.insertConvenioDto.fechaFin)
const estadoConvenio = computed({
  get: () => ConvenioMarcoRequest.value.insertConvenioDto.estado,
  set: (estado) => {
    ConvenioMarcoRequest.value.insertConvenioDto.estado = estado
  },
})
const {
  esAutomatico: esEstadoAutomatico,
  marcarEstadoManual,
  usarEstadoAutomatico,
} = useEstadoConvenioAutomatico(fechaFirmaEstado, fechaFinEstado, estadoConvenio)

const cuitError = computed(() => getCuitValidationError(empresaForm.value.cuit))
const telefonoError = computed(() =>
  getEmpresaTelefonoValidationError(empresaForm.value.telefono),
)

const submitForm = async () => {
  if (cargarNuevaEmpresa.value && !empresaForm.value.cuit?.trim()) {
    toast.error('El CUIT de la nueva empresa es obligatorio.')
    return
  }

  if (cargarNuevaEmpresa.value && (cuitError.value || telefonoError.value)) {
    toast.error(cuitError.value || telefonoError.value || 'Revise los datos de la empresa')
    return
  }

  const empresa = ConvenioMarcoRequest.value.insertEmpresaDto
  if (!empresa || (!empresa.id && !empresa.nombre?.trim())) {
    empresaError.value = true
    toast.error('Debe asociar una empresa al convenio marco')
    return
  }
  empresaError.value = false

  if (Object.values(dateErrors.value).some(Boolean)) {
    toast.error('Revise las fechas del convenio marco antes de guardar')
    return
  }

  if (isSubmitting.value) return

  ConvenioMarcoRequest.value.numerosConvEspecificosParaVincular =
    conveniosEspecificosVinculados.value.map((convenio) => convenio.numeroConvenio)

  console.log('Objeto a enviar al backend:', JSON.stringify(ConvenioMarcoRequest.value, null, 2))
  const submitStartedAt = Date.now()
  isSubmitting.value = true
  try {
    const result = await submitFormLogic()

    if (result) {
      ConvenioCreado.value = result
      resetForm()
      usarEstadoAutomatico()
      conveniosEspecificosVinculados.value = []
      toast.success('Convenio cargado con éxito')
      await waitForMinimumSubmitFeedback(submitStartedAt)
      await irAlConvenio()
    } else if (errorMensaje.value) {
      toast.error(errorMensaje.value)
    }
  } finally {
    isSubmitting.value = false
  }
}

const irAlConvenio = async () => {
  if (ConvenioCreado.value) {
    await router.push({ name: 'VistaConvenioMarco', params: { id: ConvenioCreado.value.id } })
  }
}
</script>
