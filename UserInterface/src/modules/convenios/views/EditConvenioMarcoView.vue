<template>
  <div class="container mt-4 position-relative">
    <FullScreenLoadingOverlay v-if="isSubmitting" />
    <div class="d-flex justify-content-between align-items-center mb-4">
      <!-- Botón visible solo cuando se crea un convenio -->
      <button
        @click="IrAConvenio()"
        class="btn btn-outline-success d-flex align-items-center gap-2"
        title="Ver convenio"
      >
        <i class="bi bi-arrow-right-circle"></i>
        Ir al convenio
      </button>
    </div>

    <!-- Mensaje de error -->
    <div v-if="errorMensaje" class="alert alert-danger" role="alert">
      {{ errorMensaje }}
    </div>

    <form @submit.prevent="submitForm" class="row g-3">
      <!-- SECCIÓN: Datos del Convenio -->
      <div class="p-4 bg-light border rounded mb-4">
        <h4 class="text-primary mb-3">Editar Información de Convenio Marco</h4>

        <div class="row g-3">
          <div class="col-md-6">
            <label class="form-label">Número de Convenio</label>
            <input
              v-model="ConvenioMarcoRequest.updateConvenioMarcoDto.numeroConvenio"
              type="text"
              class="form-control"
            />
          </div>

          <div class="col-md-6">
            <label class="form-label">Título</label>
            <input
              v-model="ConvenioMarcoRequest.updateConvenioMarcoDto.titulo"
              type="text"
              class="form-control"
            />
          </div>
        </div>

        <div class="row g-3 mt-2">
          <div class="col-md-6">
            <label class="form-label">Fecha de Firma</label>
            <input
              v-model="ConvenioMarcoRequest.updateConvenioMarcoDto.fechaFirmaConvenio"
              type="date"
              class="form-control"
              :max="ConvenioMarcoRequest.updateConvenioMarcoDto.fechaFin || undefined"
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
              v-model="ConvenioMarcoRequest.updateConvenioMarcoDto.fechaFin"
              type="date"
              class="form-control"
              :min="ConvenioMarcoRequest.updateConvenioMarcoDto.fechaFirmaConvenio || undefined"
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
            v-model="ConvenioMarcoRequest.updateConvenioMarcoDto.comentarioOpcional"
            class="form-control"
            rows="2"
          ></textarea>
        </div>

        <div class="row g-3 mt-3">
          <div class="col-md-4">
            <label class="form-label">Estado</label>
            <select
              v-model.number="ConvenioMarcoRequest.updateConvenioMarcoDto.estado"
              class="form-select"
              required
            >
              <option value="" disabled>Seleccionar...</option>
              <option :value="0">Borrador</option>
              <option :value="1">Vigente</option>
              <option :value="2">Finalizado</option>
            </select>
          </div>

          <div class="col-md-4">
            <label class="form-label">Número de Resolución</label>
            <input
              v-model="ConvenioMarcoRequest.updateConvenioMarcoDto.numeroResolucion"
              type="text"
              class="form-control"
            />
          </div>

          <div class="col-md-4">
            <label class="form-label">Refrendado</label>
            <select
              v-model="ConvenioMarcoRequest.updateConvenioMarcoDto.refrendado"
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

      <!-- SECCIÓN: Vincular Convenios Específicos -->
      <div class="p-4 bg-light border rounded mb-4">
        <h4 class="text-primary mb-3">Vincular Convenios Específicos</h4>
        <VincularConvEspecifico
          v-model="conveniosEspecificosParaVincular"
          :excluded-ids="infoConvenioMarcoCompleta?.conveniosEspecificos?.map((convenio) => convenio.id) ?? []"
        />
      </div>

      <hr class="my-4" />

      <!-- SECCIÓN: Empresa Asociada -->
      <div class="p-4 bg-light border rounded mb-4">
        <h4 class="text-primary mb-3">Vincular Empresa</h4>
        <p class="form-text">
          El convenio debe conservar una empresa asociada. Si cambia la actual, seleccione una
          empresa de reemplazo antes de guardar.
        </p>

        <div v-if="infoConvenioMarcoCompleta && infoConvenioMarcoCompleta.empresa">
          <EmpresaCard
            :empresa="infoConvenioMarcoCompleta.empresa"
            :allow-edit="true"
            @desvincular-empresa="desvincularEmpresa"
            @actualizar-empresa="handleActualizarEmpresa"
          />
        </div>

        <div v-else class="col-12">
          <div class="col-12 mb-3">
            <div class="form-check form-switch">
              <input
                class="form-check-input"
                type="checkbox"
                id="switchNuevaEmpresa"
                v-model="cargarNuevaEmpresa"
              />
              <label class="form-check-label" for="switchNuevaEmpresa">
                Cargar nueva empresa
              </label>
            </div>
          </div>

          <!-- Empresa existente -->
          <div v-if="!cargarNuevaEmpresa" class="col-md-6">
            <label class="form-label" for="empresa-select-editar-marco">
              Seleccionar Empresa <span class="text-danger">*</span>
            </label>
            <SearchableSelect
              id="empresa-select-editar-marco"
              v-model="selectedEmpresaId"
              :load-options="loadEmpresaSelectOptions"
              placeholder="Buscar o seleccionar empresa..."
              search-label="Buscar empresa"
              empty-message="Todavía no hay empresas disponibles."
              :page-size="8"
            />
          </div>

          <!-- Nueva empresa -->
          <div v-else class="col-12 border rounded p-3 bg-white">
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
                <label class="form-label" for="empresa-cuit-editar-marco">
                  CUIT <span class="text-danger">*</span>
                </label>
                <input
                  id="empresa-cuit-editar-marco"
                  v-model="empresaForm.cuit"
                  type="text"
                  class="form-control"
                  placeholder="00-00000000-0"
                  required
                  maxlength="13"
                  inputmode="numeric"
                  :class="{ 'is-invalid': cuitError }"
                  :aria-invalid="Boolean(cuitError)"
                  :aria-describedby="cuitError ? 'empresa-cuit-editar-marco-error' : undefined"
                />
                <div
                  v-if="cuitError"
                  id="empresa-cuit-editar-marco-error"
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
                <label class="form-label" for="empresa-telefono-editar-marco">Teléfono</label>
                <input
                  id="empresa-telefono-editar-marco"
                  v-model="empresaForm.telefono"
                  type="text"
                  class="form-control"
                  placeholder="3564000000"
                  inputmode="numeric"
                  :class="{ 'is-invalid': telefonoError }"
                  :aria-invalid="Boolean(telefonoError)"
                  :aria-describedby="
                    telefonoError ? 'empresa-telefono-editar-marco-error' : undefined
                  "
                />
                <div
                  v-if="telefonoError"
                  id="empresa-telefono-editar-marco-error"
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
        </div>
        <div v-if="empresaError" class="text-danger mt-2" role="alert">
          El convenio debe conservar una empresa asociada. Seleccione una empresa para reemplazarla.
        </div>
      </div>

      <hr class="my-4" />

      <!-- SECCIÓN: Convenios Específicos Asociados -->
      <div class="p-4 bg-light border rounded mb-4">
        <h4 class="text-primary mb-3">Convenios Específicos Asociados</h4>

        <ConveniosEspecificosTable
          :convenios="infoConvenioMarcoCompleta?.conveniosEspecificos"
          @ir-a-convenio="IrAConvenioEspecifico"
          @desvincular="mostrarModalDesvinculacion"
        />
      </div>

      <div class="col-12 mt-4 text-end">
        <button type="submit" class="btn btn-primary">Actualizar Convenio</button>
      </div>
    </form>

    <!-- Modal de confirmación -->
    <ConfirmacionModal
      :show="modalDesvinculacion.mostrar"
      titulo="Desvincular Convenio Específico"
      :mensaje="modalDesvinculacion.mensaje"
      textoConfirmar="Sí, desvincular"
      textoCancelar="Cancelar"
      tipo="danger"
      @confirmar="confirmarDesvinculacion"
      @cancelar="cancelarDesvinculacion"
    />

    <div v-if="IsLoading" class="loader-overlay d-flex justify-content-center align-items-center">
      <div class="spinner-border text-primary" role="status" style="width: 3rem; height: 3rem">
        <span class="visually-hidden">Cargando...</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import ConfirmacionModal from '@/modules/shared/components/ConfirmacionModal.vue'
import FullScreenLoadingOverlay from '@/modules/shared/components/FullScreenLoadingOverlay.vue'
import ConveniosEspecificosTable from '@/modules/convenios/components/ConveniosEspecificosTable.vue'
import VincularConvEspecifico from '@/modules/convenios/components/VincularConvEspecifico.vue'
import EmpresaCard from '@/modules/empresas/components/EmpresaCard.vue'
import SearchableSelect from '@/modules/shared/components/SearchableSelect.vue'
import { useUpdateConvMarcoComposable } from '@/modules/convenios/composables/UpdateConvMarcoComposable'
import { useAppToast } from '@/Services/toastService'
import { computed, ref } from 'vue'
import { getMarcoDateErrors } from '@/modules/convenios/composables/dateValidation'
import { loadEmpresaSelectOptions } from '@/modules/empresas/composables/empresaSelectOptions'
import {
  getCuitValidationError,
  getEmpresaTelefonoValidationError,
} from '@/modules/empresas/composables/empresaFieldValidation'
import { waitForMinimumSubmitFeedback } from '@/modules/convenios/composables/submitFeedback'
import type { ConvenioEspecificoVinculado } from '@/Types/ConvenioMarco/CreateConvenioMarco'

const toast = useAppToast()
const empresaError = ref(false)
const isSubmitting = ref(false)
const conveniosEspecificosParaVincular = ref<ConvenioEspecificoVinculado[]>([])
const {
  infoConvenioMarcoCompleta,
  ConvenioMarcoRequest,
  IsLoading,
  errorMensaje,
  cargarNuevaEmpresa,
  empresaForm,
  selectedEmpresaId,
  DesvincularConvenioEspecificos,
  submitForm: submitFormLogic,
  IrAConvenio,
  IrAConvenioEspecifico,
  getInfoConvenio,
} = useUpdateConvMarcoComposable()

const dateErrors = computed(() =>
  getMarcoDateErrors(
    ConvenioMarcoRequest.value.updateConvenioMarcoDto.fechaFirmaConvenio,
    ConvenioMarcoRequest.value.updateConvenioMarcoDto.fechaFin,
  ),
)

const cuitError = computed(() => getCuitValidationError(empresaForm.value.cuit))
const telefonoError = computed(() =>
  getEmpresaTelefonoValidationError(empresaForm.value.telefono),
)

const handleActualizarEmpresa = async () => {
  if (ConvenioMarcoRequest.value.updateConvenioMarcoDto.id) {
    await getInfoConvenio(ConvenioMarcoRequest.value.updateConvenioMarcoDto.id)
  }
}

// Estado del modal de desvinculación
const modalDesvinculacion = ref({
  mostrar: false,
  convenioId: null as number | null,
  tipo: '' as 'convenio' | 'empresa' | '',
  mensaje: '',
})

const mostrarModalDesvinculacion = (id: number, tituloConvenio: string) => {
  modalDesvinculacion.value = {
    mostrar: true,
    convenioId: id,
    tipo: 'convenio',
    mensaje: `¿Estás seguro de que querés desvincular el convenio "${tituloConvenio}"?`,
  }
}

const mostrarModalDesvinculacionEmpresa = (nombreEmpresa: string) => {
  modalDesvinculacion.value = {
    mostrar: true,
    convenioId: null,
    tipo: 'empresa',
    mensaje: `¿Estás seguro de que querés desvincular la empresa "${nombreEmpresa}"?`,
  }
}

const confirmarDesvinculacion = () => {
  if (
    modalDesvinculacion.value.tipo === 'convenio' &&
    modalDesvinculacion.value.convenioId !== null
  ) {
    DesvincularConvenioEspecificos(modalDesvinculacion.value.convenioId)
  } else if (modalDesvinculacion.value.tipo === 'empresa') {
    ejecutarDesvinculacionEmpresa()
  }
  cancelarDesvinculacion()
}

const cancelarDesvinculacion = () => {
  modalDesvinculacion.value = {
    mostrar: false,
    convenioId: null,
    tipo: '',
    mensaje: '',
  }
}

const submitForm = async () => {
  if (isSubmitting.value) return

  if (cargarNuevaEmpresa.value && !empresaForm.value.cuit?.trim()) {
    toast.error('El CUIT de la nueva empresa es obligatorio.')
    return
  }

  if (cargarNuevaEmpresa.value && (cuitError.value || telefonoError.value)) {
    toast.error(cuitError.value || telefonoError.value || 'Revise los datos de la empresa')
    return
  }

  const empresa = ConvenioMarcoRequest.value.insertEmpresaDto
  const tieneEmpresaAsociada =
    (!ConvenioMarcoRequest.value.empresaDesvinculada &&
      Boolean(infoConvenioMarcoCompleta.value?.empresa)) ||
    Boolean(empresa && (empresa.id || empresa.nombre?.trim()))

  if (!tieneEmpresaAsociada) {
    empresaError.value = true
    toast.error('El convenio marco debe tener una empresa asociada')
    return
  }
  empresaError.value = false

  if (Object.values(dateErrors.value).some(Boolean)) {
    toast.error('Revise las fechas del convenio marco antes de guardar')
    return
  }

  const submitStartedAt = Date.now()
  ConvenioMarcoRequest.value.idsConveniosEspecificosParaVincular =
    conveniosEspecificosParaVincular.value.map((convenio) => convenio.id)
  isSubmitting.value = true
  try {
    const result = await submitFormLogic()
    if (result) {
      toast.success('Convenio editado con éxito')
      conveniosEspecificosParaVincular.value = []
      await waitForMinimumSubmitFeedback(submitStartedAt)
      await IrAConvenio()
    } else if (errorMensaje.value) {
      toast.error(errorMensaje.value)
    } else {
      toast.error('No se pudo editar el convenio')
    }
  } finally {
    isSubmitting.value = false
  }
}

const desvincularEmpresa = () => {
  const nombreEmpresa = infoConvenioMarcoCompleta.value?.empresa?.nombre_Empresa || 'esta empresa'
  mostrarModalDesvinculacionEmpresa(nombreEmpresa)
}

const ejecutarDesvinculacionEmpresa = () => {
  if (infoConvenioMarcoCompleta.value) {
    infoConvenioMarcoCompleta.value.empresa = undefined
    ConvenioMarcoRequest.value.empresaDesvinculada = true
  }
}
</script>
