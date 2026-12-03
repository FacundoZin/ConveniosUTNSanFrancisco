<template>
  <div
    class="position-relative"
    :class="{ 'container mt-4': !props.embedded, 'wizard-root': props.embedded }"
  >
    <FullScreenLoadingOverlay v-if="isSubmitting && !props.embedded" />

    <div v-if="!props.embedded" class="d-flex justify-content-between align-items-center mb-4">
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

    <div v-if="props.embedded" class="wizard-progress mb-4">
      <div class="d-flex justify-content-between gap-2 mb-3">
        <div
          v-for="(paso, index) in pasos"
          :key="paso"
          class="wizard-step-label d-flex align-items-center gap-2"
          :class="{ 'is-active': currentStep === index, 'is-complete': currentStep > index }"
        >
          <span class="wizard-step-number">{{ currentStep > index ? '✓' : index + 1 }}</span>
          <span class="small fw-semibold">{{ paso }}</span>
        </div>
      </div>
      <div
        class="progress"
        role="progressbar"
        :aria-valuenow="currentStep + 1"
        aria-valuemin="1"
        :aria-valuemax="pasos.length"
        :aria-label="`Paso ${currentStep + 1} de ${pasos.length}: ${pasos[currentStep]}`"
      >
        <div
          class="progress-bar"
          :style="{ width: `${((currentStep + 1) / pasos.length) * 100}%` }"
        ></div>
      </div>
    </div>

    <div v-if="errorMensaje" class="alert alert-danger" role="alert">
      {{ errorMensaje }}
    </div>

    <form
      ref="formRef"
      @submit.prevent="guardarConvenio"
      class="row g-3"
      :class="{ 'wizard-form': props.embedded }"
    >
      <div
        ref="stepViewportRef"
        class="col-12"
        :class="{ 'wizard-step-scroll': props.embedded }"
        :style="stepHeight === null ? undefined : { height: `${stepHeight}px` }"
      >
        <Transition
          name="wizard-step"
          mode="out-in"
          @enter="animateStepHeight"
          @after-enter="resetStepHeight"
        >
          <div :key="props.embedded ? currentStep : 'full'" class="wizard-step-content">
            <!-- SECCIÓN: Datos del Convenio -->
            <div
              v-if="!props.embedded || currentStep === 0"
              class="p-4 bg-light border rounded mb-4"
            >
              <h4 v-if="!props.embedded" class="text-primary mb-3">
                Cargar Información de Convenio Específico
              </h4>

              <div class="row g-3">
                <div class="col-md-6">
                  <label class="form-label">Número de Convenio</label>
                  <input
                    v-model="ConvenioEspecificoRequest.insertConvenioDto.numeroConvenio"
                    type="text"
                    class="form-control"
                  />
                </div>

                <div class="col-md-6">
                  <label class="form-label" for="tituloConvenioEspecifico">
                    Título <span class="text-danger">*</span>
                  </label>
                  <input
                    id="tituloConvenioEspecifico"
                    v-model="ConvenioEspecificoRequest.insertConvenioDto.titulo"
                    type="text"
                    class="form-control"
                    :class="{ 'is-invalid': getFieldError('titulo') }"
                    :aria-invalid="Boolean(getFieldError('titulo'))"
                    :aria-describedby="getFieldError('titulo') ? 'titulo-error' : undefined"
                    data-validation-field="titulo"
                  />
                  <div v-if="getFieldError('titulo')" id="titulo-error" class="invalid-feedback">
                    {{ getFieldError('titulo') }}
                  </div>
                </div>

                <div class="col-md-6">
                  <label class="form-label">Fecha de Firma</label>
                  <input
                    v-model="ConvenioEspecificoRequest.insertConvenioDto.fechaFirmaConvenio"
                    type="date"
                    class="form-control"
                    :max="ConvenioEspecificoRequest.insertConvenioDto.fechaFinConvenio || undefined"
                    :class="{ 'is-invalid': dateErrors.fechaFirma }"
                    :aria-invalid="Boolean(dateErrors.fechaFirma)"
                    :aria-describedby="dateErrors.fechaFirma ? 'fecha-firma-error' : undefined"
                    data-validation-field="fechaFirma"
                  />
                  <div v-if="dateErrors.fechaFirma" id="fecha-firma-error" class="invalid-feedback">
                    {{ dateErrors.fechaFirma }}
                  </div>
                </div>

                <div class="col-md-6">
                  <label class="form-label">Fecha de Inicio de Actividades</label>
                  <input
                    v-model="ConvenioEspecificoRequest.insertConvenioDto.fechaInicioActividades"
                    type="date"
                    class="form-control"
                    :min="ConvenioEspecificoRequest.insertConvenioDto.fechaFirmaConvenio || undefined"
                    :max="ConvenioEspecificoRequest.insertConvenioDto.fechaFinConvenio || undefined"
                    :class="{ 'is-invalid': dateErrors.fechaInicioActividades }"
                    :aria-invalid="Boolean(dateErrors.fechaInicioActividades)"
                    :aria-describedby="
                      dateErrors.fechaInicioActividades ? 'fecha-inicio-error' : undefined
                    "
                    data-validation-field="fechaInicioActividades"
                  />
                  <div
                    v-if="dateErrors.fechaInicioActividades"
                    id="fecha-inicio-error"
                    class="invalid-feedback"
                  >
                    {{ dateErrors.fechaInicioActividades }}
                  </div>
                </div>

                <div class="col-md-6">
                  <label class="form-label">Fecha de Fin</label>
                  <input
                    v-model="ConvenioEspecificoRequest.insertConvenioDto.fechaFinConvenio"
                    type="date"
                    class="form-control"
                    :min="fechaFinMinima || undefined"
                    :class="{ 'is-invalid': dateErrors.fechaFin }"
                    :aria-invalid="Boolean(dateErrors.fechaFin)"
                    :aria-describedby="dateErrors.fechaFin ? 'fecha-fin-error' : undefined"
                    data-validation-field="fechaFin"
                  />
                  <div v-if="dateErrors.fechaFin" id="fecha-fin-error" class="invalid-feedback">
                    {{ dateErrors.fechaFin }}
                  </div>
                </div>

                <div class="col-md-6">
                  <label class="form-label">Carreras</label>

                  <div class="dropdown w-100">
                    <button
                      class="btn btn-light border w-100 d-flex align-items-center justify-content-between gap-2 career-selector-trigger"
                      type="button"
                      data-bs-toggle="dropdown"
                      :title="selectedCareerNames.join(', ') || 'Seleccionar carreras'"
                      :aria-label="
                        selectedCareerNames.length
                          ? `Carreras seleccionadas: ${selectedCareerNames.join(', ')}`
                          : 'Seleccionar carreras'
                      "
                    >
                      <span class="career-selector-value">
                        <template v-if="selectedCareerNames.length">
                          <span
                            v-for="career in selectedCareerNames.slice(0, 2)"
                            :key="career"
                            class="career-chip"
                            :title="career"
                          >
                            {{ career }}
                          </span>
                          <span v-if="selectedCareerNames.length > 2" class="career-chip-count">
                            +{{ selectedCareerNames.length - 2 }}
                          </span>
                        </template>
                        <span v-else class="text-muted">Seleccionar carreras...</span>
                      </span>
                      <i
                        class="bi bi-chevron-down small text-secondary flex-shrink-0"
                        aria-hidden="true"
                      ></i>
                    </button>

                    <ul class="dropdown-menu w-100" data-bs-auto-close="outside">
                      <li v-for="carrera in Carreras" :key="carrera.id" @click.stop>
                        <label class="dropdown-item d-flex align-items-center gap-2">
                          <input
                            type="checkbox"
                            :value="carrera.id"
                            v-model="ConvenioEspecificoRequest.idCarreras"
                          />
                          {{ carrera.nombre }}
                        </label>
                      </li>
                    </ul>
                  </div>
                </div>

                <div class="col-12">
                  <label class="form-label">Comentario Opcional</label>
                  <textarea
                    v-model="ConvenioEspecificoRequest.insertConvenioDto.comentarioOpcional"
                    class="form-control"
                    rows="2"
                  ></textarea>
                </div>

                <div class="col-md-3">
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

                <div class="col-md-3">
                  <label class="form-label">Número de Resolución</label>
                  <input
                    v-model="ConvenioEspecificoRequest.insertConvenioDto.numeroResolucion"
                    type="text"
                    class="form-control"
                  />
                </div>

                <div class="col-md-3">
                  <label class="form-label">Refrendado</label>
                  <select
                    v-model="ConvenioEspecificoRequest.insertConvenioDto.refrendado"
                    class="form-select"
                    required
                  >
                    <option :value="true">Sí</option>
                    <option :value="false">No</option>
                  </select>
                </div>

                <div class="col-md-3">
                  <label class="form-label">Es acta</label>
                  <select
                    v-model="ConvenioEspecificoRequest.insertConvenioDto.esActa"
                    class="form-select"
                    required
                  >
                    <option :value="true">Sí</option>
                    <option :value="false">No</option>
                  </select>
                </div>
              </div>
            </div>

            <hr v-if="!props.embedded" class="my-4" />

            <!-- SECCIÓN: Empresa -->
            <div
              v-if="!props.embedded || currentStep === 1"
              class="p-4 bg-light border rounded mb-4"
            >
              <h4 class="text-primary mb-3">Vincular Convenio con Empresa</h4>

              <div class="col-12 mb-3">
                <div class="form-check form-switch">
                  <input
                    class="form-check-input"
                    type="checkbox"
                    id="switchNuevaEmpresa"
                    v-model="cargarNuevaEmpresa"
                  />
                  <label class="form-check-label" for="switchNuevaEmpresa"
                    >Cargar nueva empresa</label
                  >
                </div>
              </div>

              <div v-if="!cargarNuevaEmpresa" class="col-md-6">
                <label class="form-label" for="empresa-select-carga-especifico">
                  Seleccionar Empresa <span class="text-danger">*</span>
                </label>
                <SearchableSelect
                  id="empresa-select-carga-especifico"
                  v-model="empresaForm.id"
                  :load-options="loadEmpresaSelectOptions"
                  :selected-option="empresaInicialOption"
                  placeholder="Buscar o seleccionar empresa..."
                  search-label="Buscar empresa"
                  empty-message="Todavía no hay empresas disponibles."
                  :page-size="8"
                  :is-invalid="Boolean(getFieldError('empresa'))"
                  :aria-invalid="Boolean(getFieldError('empresa'))"
                  :aria-describedby="getFieldError('empresa') ? 'empresa-error' : undefined"
                />
                <div
                  v-if="getFieldError('empresa')"
                  id="empresa-error"
                  class="invalid-feedback d-block mt-1"
                >
                  {{ getFieldError('empresa') }}
                </div>
              </div>

              <div v-else class="border rounded p-3 bg-white">
                <h5 class="mb-3">Nueva Empresa</h5>

                <div class="row g-3">
                  <div class="col-md-6">
                  <label class="form-label" for="nuevaEmpresaNombre">
                    Nombre <span class="text-danger">*</span>
                  </label>
                  <input
                    id="nuevaEmpresaNombre"
                      v-model="empresaForm.nombre"
                      type="text"
                      class="form-control"
                      :class="{ 'is-invalid': getFieldError('empresa') }"
                      :aria-invalid="Boolean(getFieldError('empresa'))"
                      :aria-describedby="getFieldError('empresa') ? 'empresa-error' : undefined"
                      data-validation-field="empresa"
                    />
                    <div
                      v-if="getFieldError('empresa')"
                      id="empresa-error"
                      class="invalid-feedback"
                    >
                      {{ getFieldError('empresa') }}
                    </div>
                  </div>

                  <div class="col-md-6">
                    <label class="form-label">Razón Social</label>
                    <input v-model="empresaForm.razonSocial" type="text" class="form-control" />
                  </div>

                  <div class="col-md-6">
                    <label class="form-label" for="empresa-cuit-carga-especifico">
                      CUIT <span class="text-danger">*</span>
                    </label>
                    <input
                      id="empresa-cuit-carga-especifico"
                      v-model="empresaForm.cuit"
                      type="text"
                      class="form-control"
                      placeholder="00-00000000-0"
                      required
                      maxlength="13"
                      inputmode="numeric"
                      :class="{ 'is-invalid': getFieldError('cuit') }"
                      :aria-invalid="Boolean(getFieldError('cuit'))"
                      :aria-describedby="
                        getFieldError('cuit') ? 'empresa-cuit-carga-especifico-error' : undefined
                      "
                    />
                    <div
                      v-if="getFieldError('cuit')"
                      id="empresa-cuit-carga-especifico-error"
                      class="invalid-feedback"
                    >
                      {{ getFieldError('cuit') }}
                    </div>
                  </div>

                  <div class="col-md-6">
                    <label class="form-label">Dirección</label>
                    <input v-model="empresaForm.direccion" type="text" class="form-control" />
                  </div>

                  <div class="col-md-6">
                    <label class="form-label" for="empresa-telefono-carga-especifico">
                      Teléfono
                    </label>
                    <input
                      id="empresa-telefono-carga-especifico"
                      v-model="empresaForm.telefono"
                      type="text"
                      class="form-control"
                      placeholder="3564000000"
                      inputmode="numeric"
                      :class="{ 'is-invalid': getFieldError('telefono') }"
                      :aria-invalid="Boolean(getFieldError('telefono'))"
                      :aria-describedby="
                        getFieldError('telefono')
                          ? 'empresa-telefono-carga-especifico-error'
                          : undefined
                      "
                    />
                    <div
                      v-if="getFieldError('telefono')"
                      id="empresa-telefono-carga-especifico-error"
                      class="invalid-feedback"
                    >
                      {{ getFieldError('telefono') }}
                    </div>
                  </div>

                  <div class="col-md-6">
                    <label class="form-label">Email</label>
                    <input v-model="empresaForm.email" type="email" class="form-control" />
                  </div>
                </div>
              </div>
            </div>

            <hr v-if="!props.embedded" class="my-4" />

            <!-- SECCIÓN: Convenio Marco -->
            <div v-if="!props.embedded" class="p-4 bg-light border rounded mb-4">
              <h4 class="text-primary mb-3">Vincular Convenio Marco</h4>
              <VincularConvMarco v-model="ConvenioEspecificoRequest.idConvenioMarco" />
            </div>

            <hr v-if="!props.embedded" class="my-4" />

            <!-- SECCIÓN: Involucrados -->
            <div
              v-if="!props.embedded || currentStep === 2"
              class="p-4 bg-light border rounded mb-4"
            >
              <h4 class="text-primary mb-3">Cargar Involucrados</h4>
              <p class="form-text">
                Este paso es opcional. Podés agregar involucrados ahora o continuar sin agregarlos.
              </p>

              <InvolucradoForm
                :involucrados-existentes="involucradosForm"
                @agregar="agregarInvolucrado"
              />

              <div class="mt-4 d-flex flex-wrap gap-3">
                <InvolucradosCard
                  v-for="(inv, idx) in involucradosForm"
                  :key="idx"
                  :involucrado="inv"
                  @eliminar="eliminarInvolucrado(idx)"
                />
              </div>
            </div>

            <hr v-if="!props.embedded" class="my-4" />

            <!-- SECCIÓN: Seleccionar Involucrados Existentes -->
            <div
              v-if="!props.embedded || currentStep === 2"
              class="p-4 bg-light border rounded mb-4"
            >
              <h4 class="text-primary mb-3">Vincular Involucrados Existentes</h4>
              <InvolucradosExistentesSelector
                v-model="ConvenioEspecificoRequest.idsInvolucradosExistentes"
                @agregar-area="agregarArea"
              />
            </div>
          </div>
        </Transition>
      </div>

      <div
        v-if="props.embedded"
        class="col-12 d-flex flex-wrap justify-content-between gap-2 wizard-footer"
      >
        <button type="button" class="btn btn-link text-secondary" @click="emit('close')">
          Cancelar
        </button>
        <div class="d-flex gap-2 ms-auto">
          <button
            type="button"
            class="btn btn-outline-secondary rounded-pill px-4"
            :disabled="currentStep === 0"
            @click="cambiarPaso(currentStep - 1)"
          >
            <i class="bi bi-arrow-left me-1" aria-hidden="true"></i>
            Anterior
          </button>
          <button
            :type="currentStep === pasos.length - 1 ? 'submit' : 'button'"
            class="btn wizard-primary-action rounded-pill px-4"
            :class="currentStep === pasos.length - 1 ? 'btn-success' : 'btn-primary'"
            :disabled="IsLoading || isSubmitting"
            @click="currentStep < pasos.length - 1 ? avanzarPaso() : undefined"
          >
            <span
              v-if="isSubmitting"
              class="spinner-border spinner-border-sm me-2"
              role="status"
              aria-hidden="true"
            ></span>
            {{
              isSubmitting
                ? 'Guardando...'
                : currentStep === pasos.length - 1
                  ? 'Crear convenio'
                  : 'Siguiente'
            }}
            <i
              v-if="currentStep < pasos.length - 1"
              class="bi bi-arrow-right ms-1"
              aria-hidden="true"
            ></i>
          </button>
        </div>
      </div>

      <!-- Botón para el formulario independiente -->
      <div v-else class="col-12 text-end">
        <button type="submit" class="btn btn-primary" :disabled="IsLoading || isSubmitting">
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

    <div
      v-if="IsLoading && !isSubmitting"
      class="loader-overlay d-flex justify-content-center align-items-center"
    >
      <div class="spinner-border text-primary" role="status" style="width: 3rem; height: 3rem">
        <span class="visually-hidden">Cargando...</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import InvolucradoForm from '@/modules/involucrados/components/InvolucradoForm.vue'
import InvolucradosCard from '@/modules/involucrados/components/InvolucradosCard.vue'
import InvolucradosExistentesSelector from '@/modules/involucrados/components/InvolucradosExistentesSelector.vue'
import VincularConvMarco from '@/modules/convenios/components/VincularConvMarco.vue'
import FullScreenLoadingOverlay from '@/modules/shared/components/FullScreenLoadingOverlay.vue'
import SearchableSelect from '@/modules/shared/components/SearchableSelect.vue'
import { loadEmpresaSelectOptions } from '@/modules/empresas/composables/empresaSelectOptions'
import { useCreateConvEspComposable } from '@/modules/convenios/composables/CreateConvEspComposable'
import { useEstadoConvenioAutomatico } from '@/modules/convenios/composables/estadoConvenioAutomatico'
import type { InsertInvolucradosDto } from '@/Types/Involucrados/InsertInvolucrados'
import { computed, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAppToast } from '@/Services/toastService'
import { useConvenioStore } from '@/modules/convenios/stores/convenioStore'
import type { ConvenioCreated } from '@/Types/ViewModels/ViewModels'
import { getEspecificoDateErrors } from '@/modules/convenios/composables/dateValidation'
import {
  getCuitValidationError,
  getEmpresaTelefonoValidationError,
} from '@/modules/empresas/composables/empresaFieldValidation'
import { waitForMinimumSubmitFeedback } from '@/modules/convenios/composables/submitFeedback'

const props = withDefaults(
  defineProps<{
    embedded?: boolean
    empresaIdInicial?: number | null
    empresaInicialNombre?: string | null
  }>(),
  {
    embedded: false,
    empresaIdInicial: null,
    empresaInicialNombre: null,
  },
)

const emit = defineEmits<{
  created: [convenio: ConvenioCreated]
  close: []
}>()

const pasos = ['Datos y áreas', 'Empresa', 'Personas']
const currentStep = ref(0)
const isSubmitting = ref(false)
const formRef = ref<HTMLFormElement | null>(null)
const stepViewportRef = ref<HTMLElement | null>(null)
const stepHeight = ref<number | null>(null)
const validationAttemptedStep = ref<number | null>(null)

type WizardField =
  | 'titulo'
  | 'fechaFirma'
  | 'fechaInicioActividades'
  | 'fechaFin'
  | 'empresa'
  | 'cuit'
  | 'telefono'

type WizardFieldError = {
  field: WizardField
  message: string
}

const getStepErrors = (step: number): WizardFieldError[] => {
  if (step === 0) {
    const errors: WizardFieldError[] = []
    if (!ConvenioEspecificoRequest.value.insertConvenioDto.titulo?.trim()) {
      errors.push({ field: 'titulo', message: 'Ingresá un título para el convenio.' })
    }

    for (const [field, message] of Object.entries(dateErrors.value)) {
      if (message) {
        errors.push({
          field: field as Exclude<WizardField, 'titulo' | 'empresa'>,
          message,
        })
      }
    }
    return errors
  }

  if (step === 1) {
    if (!cargarNuevaEmpresa.value) {
      return Number(empresaForm.value.id) > 0
        ? []
        : [
            {
              field: 'empresa',
              message: 'Elegí una empresa existente o ingresá el nombre de una nueva.',
            },
          ]
    }

    const errors: WizardFieldError[] = []
    if (!empresaForm.value.nombre?.trim()) {
      errors.push({
        field: 'empresa',
        message: 'Ingresá el nombre de la nueva empresa.',
      })
    }

    if (!empresaForm.value.cuit?.trim()) {
      errors.push({ field: 'cuit', message: 'El CUIT de la nueva empresa es obligatorio.' })
    } else {
      const cuitError = getCuitValidationError(empresaForm.value.cuit)
      if (cuitError) errors.push({ field: 'cuit', message: cuitError })
    }

    const telefonoError = getEmpresaTelefonoValidationError(empresaForm.value.telefono)
    if (telefonoError) errors.push({ field: 'telefono', message: telefonoError })

    return errors
  }

  return []
}

const stepErrors = computed(() =>
  validationAttemptedStep.value === null ? [] : getStepErrors(validationAttemptedStep.value),
)

const getFieldError = (field: WizardField) =>
  stepErrors.value.find((error) => error.field === field)?.message

const validateStep = (step: number): boolean => {
  const errors = getStepErrors(step)
  if (errors.length === 0) {
    validationAttemptedStep.value = null
    return true
  }

  validationAttemptedStep.value = step
  return false
}

const avanzarPaso = () => {
  cambiarPaso(currentStep.value + 1)
}

const cambiarPaso = (nextStep: number) => {
  const targetStep = Math.max(0, Math.min(nextStep, pasos.length - 1))
  if (targetStep > currentStep.value && !validateStep(currentStep.value)) return

  validationAttemptedStep.value = null
  if (stepViewportRef.value) {
    stepHeight.value = stepViewportRef.value.clientHeight
  }
  currentStep.value = targetStep
}

const animateStepHeight = (element: Element) => {
  const maxHeight = Math.max(0, Math.min(window.innerHeight * 0.45, window.innerHeight - 352, 448))
  stepHeight.value = Math.min((element as HTMLElement).scrollHeight, maxHeight)
}

const resetStepHeight = () => {
  stepHeight.value = null
}

const router = useRouter()
const convenioStore = useConvenioStore()

const {
  IsLoading,
  ConvenioEspecificoRequest,
  errorMensaje,
  Carreras,
  cargarNuevaEmpresa,
  ConvenioCreado,
  empresaForm,
  involucradosForm,
  submitForm: submitFormLogic,
  resetForm,
} = useCreateConvEspComposable(props.empresaIdInicial)

const toast = useAppToast()

const fechaFirma = computed(
  () => ConvenioEspecificoRequest.value.insertConvenioDto.fechaFirmaConvenio || '',
)
const fechaInicioActividades = computed(
  () => ConvenioEspecificoRequest.value.insertConvenioDto.fechaInicioActividades || '',
)
const fechaFin = computed(
  () => ConvenioEspecificoRequest.value.insertConvenioDto.fechaFinConvenio || '',
)
const estadoConvenio = computed({
  get: () => ConvenioEspecificoRequest.value.insertConvenioDto.estado,
  set: (estado) => {
    ConvenioEspecificoRequest.value.insertConvenioDto.estado = estado
  },
})
const {
  esAutomatico: esEstadoAutomatico,
  marcarEstadoManual,
  usarEstadoAutomatico,
} = useEstadoConvenioAutomatico(fechaFirma, fechaFin, estadoConvenio)
const fechaFinMinima = computed(() =>
  fechaFirma.value > fechaInicioActividades.value ? fechaFirma.value : fechaInicioActividades.value,
)
const dateErrors = computed(() =>
  getEspecificoDateErrors(fechaFirma.value, fechaInicioActividades.value, fechaFin.value),
)

const selectedCareerNames = computed(() => {
  const selectedIds = ConvenioEspecificoRequest.value.idCarreras ?? []

  return Carreras.filter((career) => career.id != null && selectedIds.includes(career.id))
    .map((career) => career.nombre)
    .filter((name): name is string => Boolean(name))
})

const empresaInicialOption = computed(() =>
  props.empresaIdInicial != null && props.empresaInicialNombre
    ? { id: props.empresaIdInicial, label: props.empresaInicialNombre }
    : null,
)

const agregarInvolucrado = (nuevo: InsertInvolucradosDto) => {
  const dup = involucradosForm.value.some(
    (inv) =>
      (inv.nombre ?? '').toLowerCase().trim() === (nuevo.nombre ?? '').toLowerCase().trim() &&
      (inv.apellido ?? '').toLowerCase().trim() === (nuevo.apellido ?? '').toLowerCase().trim() &&
      (inv.telefono ?? '').trim() === (nuevo.telefono ?? '').trim(),
  )
  if (dup) {
    toast.error('Involucrado duplicado: ya existe con el mismo nombre, apellido y teléfono')
    return
  }
  involucradosForm.value.push(nuevo)
}

const agregarArea = (idCarrera: number) => {
  const ids = ConvenioEspecificoRequest.value.idCarreras ?? []
  if (!ids.includes(idCarrera)) {
    ConvenioEspecificoRequest.value.idCarreras = [...ids, idCarrera]
  }
}

const eliminarInvolucrado = (index: number) => {
  involucradosForm.value.splice(index, 1)
}

const guardarConvenio = async () => {
  if (props.embedded && currentStep.value < pasos.length - 1) {
    avanzarPaso()
    return
  }

  if (!props.embedded) {
    if (!validateStep(0)) return
    if (!validateStep(1)) return
  }

  if (isSubmitting.value) return

  const submitStartedAt = Date.now()
  isSubmitting.value = true
  try {
    const result = await submitFormLogic()

    if (result) {
      ConvenioCreado.value = result
      convenioStore.invalidateMarcoCache()
      resetForm()
      usarEstadoAutomatico()
      toast.success('Convenio cargado con éxito')
      if (props.embedded) {
        emit('created', result)
      } else {
        await waitForMinimumSubmitFeedback(submitStartedAt)
        await irAlConvenio()
      }
    } else if (errorMensaje.value) {
      toast.error(errorMensaje.value)
    }
  } finally {
    isSubmitting.value = false
  }
}

const irAlConvenio = async () => {
  if (ConvenioCreado.value) {
    await router.push({
      name: 'VistaConvenioEspecifico',
      params: { id: ConvenioCreado.value.id },
    })
  }
}
</script>

<style scoped>
.career-selector-trigger {
  min-height: 2.75rem;
}

.career-selector-value {
  display: flex;
  min-width: 0;
  flex: 1;
  align-items: center;
  gap: 0.375rem;
  overflow: hidden;
}

.career-chip,
.career-chip-count {
  flex: 0 1 auto;
  overflow: hidden;
  border-radius: 999px;
  font-size: 0.75rem;
  font-weight: 600;
  line-height: 1.25rem;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.career-chip {
  max-width: 44%;
  padding: 0 0.55rem;
  background-color: var(--bs-primary-bg-subtle);
  color: var(--bs-primary-text-emphasis);
}

.career-chip-count {
  padding: 0 0.4rem;
  background-color: var(--bs-secondary-bg);
  color: var(--bs-secondary-color);
}

.wizard-root {
  display: flex;
  flex: 1 1 auto;
  min-height: 0;
  flex-direction: column;
  overflow: hidden;
  padding: 1.25rem 1.5rem;
}

.wizard-form {
  display: flex;
  flex: 1 1 auto;
  min-height: 0;
  flex-direction: column;
  margin: 0;
}

.wizard-step-scroll {
  flex: 1 1 auto;
  min-height: 0;
  max-height: min(45vh, calc(100vh - 22rem), 28rem);
  overflow-x: hidden;
  overflow-y: auto;
  transition: height 260ms cubic-bezier(0.22, 1, 0.36, 1);
}

.wizard-step-content {
  width: 100%;
}

.wizard-footer {
  flex: 0 0 auto;
  padding-top: 1rem;
  border-top: 1px solid var(--bs-border-color);
}

.wizard-primary-action {
  min-width: 9.5rem;
}

.wizard-step-label {
  color: var(--bs-secondary-color);
  opacity: 0.7;
  transition:
    color 180ms ease,
    opacity 180ms ease;
}

.wizard-step-label.is-active,
.wizard-step-label.is-complete {
  color: var(--bs-primary);
  opacity: 1;
}

.wizard-step-number {
  display: inline-grid;
  width: 1.75rem;
  height: 1.75rem;
  flex: 0 0 auto;
  place-items: center;
  border: 1px solid currentColor;
  border-radius: 50%;
  font-size: 0.8rem;
}

.wizard-progress .progress {
  height: 0.3rem;
}

.wizard-progress .progress-bar {
  transition: width 240ms ease;
}

.wizard-step-enter-active,
.wizard-step-leave-active {
  transition:
    opacity 240ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 240ms cubic-bezier(0.22, 1, 0.36, 1);
}

.wizard-step-enter-from {
  opacity: 0;
  transform: translateX(8px);
}

.wizard-step-leave-to {
  opacity: 0;
  transform: translateX(-8px);
}

@media (prefers-reduced-motion: reduce) {
  .wizard-step-label,
  .wizard-progress .progress-bar,
  .wizard-step-scroll,
  .wizard-step-enter-active,
  .wizard-step-leave-active {
    transition: none;
  }
}
</style>
