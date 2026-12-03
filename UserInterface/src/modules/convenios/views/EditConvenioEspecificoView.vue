<template>
  <div class="container mt-4 position-relative">
    <FullScreenLoadingOverlay v-if="isSubmitting" />
    <div class="d-flex justify-content-between align-items-center mb-4">
      <!-- Botón visible cuando se actualiza el convenio -->
      <button @click="irAlConvenio" class="btn btn-outline-success d-flex align-items-center gap-2"
        title="Ver convenio">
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
        <h4 class="text-primary mb-3">Editar Información de Convenio Específico</h4>

        <div class="row g-3">
          <div class="col-md-6">
            <label class="form-label">Número de Convenio</label>
            <input v-model="UpdateConvEspRequest.updateConvenioDto.numeroConvenio" type="text" class="form-control" />
          </div>

          <div class="col-md-6">
            <label class="form-label">Título</label>
            <input v-model="UpdateConvEspRequest.updateConvenioDto.titulo" type="text" class="form-control" />
          </div>
        </div>

        <div class="row g-3 mt-2">
          <div class="col-md-6">
            <label class="form-label">Fecha de Firma</label>
            <input
              v-model="UpdateConvEspRequest.updateConvenioDto.fechaFirmaConvenio"
              type="date"
              class="form-control"
              :max="UpdateConvEspRequest.updateConvenioDto.fechaFinConvenio || undefined"
              :class="{ 'is-invalid': dateErrors.fechaFirma }"
              aria-describedby="fecha-firma-error"
            />
            <div v-if="dateErrors.fechaFirma" id="fecha-firma-error" class="invalid-feedback">
              {{ dateErrors.fechaFirma }}
            </div>
          </div>

          <div class="col-md-6">
            <label class="form-label">Fecha de Inicio de Actividades</label>
            <input
              v-model="UpdateConvEspRequest.updateConvenioDto.fechaInicioActividades"
              type="date"
              class="form-control"
              :min="UpdateConvEspRequest.updateConvenioDto.fechaFirmaConvenio || undefined"
              :max="UpdateConvEspRequest.updateConvenioDto.fechaFinConvenio || undefined"
              :class="{ 'is-invalid': dateErrors.fechaInicioActividades }"
              aria-describedby="fecha-inicio-error"
            />
            <div
              v-if="dateErrors.fechaInicioActividades"
              id="fecha-inicio-error"
              class="invalid-feedback"
            >
              {{ dateErrors.fechaInicioActividades }}
            </div>
          </div>
        </div>

        <div class="row g-3 mt-2">
          <div class="col-md-6">
            <label class="form-label">Fecha de Fin</label>
            <input
              v-model="UpdateConvEspRequest.updateConvenioDto.fechaFinConvenio"
              type="date"
              class="form-control"
              :min="fechaFinMinima || undefined"
              :class="{ 'is-invalid': dateErrors.fechaFin }"
              aria-describedby="fecha-fin-error"
            />
            <div v-if="dateErrors.fechaFin" id="fecha-fin-error" class="invalid-feedback">
              {{ dateErrors.fechaFin }}
            </div>
          </div>

          <div class="col-md-6">
            <label class="form-label">Carreras</label>
            <div class="dropdown w-100">
              <button class="btn btn-light border w-100 text-start" type="button" data-bs-toggle="dropdown">
                Seleccionar...
              </button>

              <ul class="dropdown-menu w-100" data-bs-auto-close="outside">
                <li v-for="carrera in Carreras" :key="carrera.id" @click.stop>
                  <label class="dropdown-item d-flex align-items-center gap-2">
                    <input type="checkbox" :value="carrera.id" v-model="UpdateConvEspRequest.idCarreras" />
                    {{ carrera.nombre }}
                  </label>
                </li>
              </ul>
            </div>
          </div>
        </div>

        <div class="col-12 mt-4">
          <label class="form-label">Comentario Opcional</label>
          <textarea v-model="UpdateConvEspRequest.updateConvenioDto.comentarioOpcional" class="form-control"
            rows="2"></textarea>
        </div>

        <div class="row g-3 mt-3">
          <div class="col-md-3">
            <label class="form-label">Estado</label>
            <select v-model.number="UpdateConvEspRequest.updateConvenioDto.estado" class="form-select" required>
              <option value="" disabled>Seleccionar...</option>
              <option :value="0">Borrador</option>
              <option :value="1">Vigente</option>
              <option :value="2">Finalizado</option>
            </select>
          </div>

          <div class="col-md-3">
            <label class="form-label">Número de Resolución</label>
            <input v-model="UpdateConvEspRequest.updateConvenioDto.numeroResolucion" type="text" class="form-control" />
          </div>

          <div class="col-md-3">
            <label class="form-label">Refrendado</label>
            <select v-model="UpdateConvEspRequest.updateConvenioDto.refrendado" class="form-select" required>
              <option :value="true">Sí</option>
              <option :value="false">No</option>
            </select>
          </div>

          <div class="col-md-3">
            <label class="form-label">Es acta</label>
            <select v-model="UpdateConvEspRequest.updateConvenioDto.esActa" class="form-select" required>
              <option :value="true">Sí</option>
              <option :value="false">No</option>
            </select>
          </div>
        </div>
      </div>

      <hr class="my-4" />

      <!-- SECCIÓN: Vincular Convenio Marco -->
      <div class="p-4 bg-light border rounded mb-4">
        <h4 class="text-primary mb-3">Convenio Marco Asociado</h4>

        <div
          v-if="
            InfoConvenioEspecificoCompleta?.convenioMarco &&
            !UpdateConvEspRequest.desvincularConvenioMarco
          "
        >
          <ConvMarcoCard :convenio="InfoConvenioEspecificoCompleta.convenioMarco"
            @desvincular-marco="mostrarModalDesvinculacion('marco', null, '')" />
        </div>

        <div v-else>
          <VincularConvMarco v-model="UpdateConvEspRequest.idMarcoVinculado" />
        </div>
      </div>

      <hr class="my-4" />

      <!-- SECCIÓN: Empresa Asociada -->
      <div class="p-4 bg-light border rounded mb-4">
        <h4 class="text-primary mb-3">Vincular Empresa</h4>
        <p class="form-text">
          El convenio debe conservar una empresa asociada. Si cambia la actual, seleccione una
          empresa de reemplazo antes de guardar.
        </p>

        <div v-if="InfoConvenioEspecificoCompleta && InfoConvenioEspecificoCompleta.empresa">
          <EmpresaCard :empresa="InfoConvenioEspecificoCompleta.empresa" :allow-edit="true"
            @desvincular-empresa="desvincularEmpresa" @actualizar-empresa="handleActualizarEmpresa" />
        </div>

        <div v-else class="col-12">
          <div class="col-12 mb-3">
            <div class="form-check form-switch">
              <input class="form-check-input" type="checkbox" id="switchNuevaEmpresa" v-model="cargarNuevaEmpresa" />
              <label class="form-check-label" for="switchNuevaEmpresa">
                Cargar nueva empresa
              </label>
            </div>
          </div>

          <!-- Empresa existente -->
          <div v-if="!cargarNuevaEmpresa" class="col-md-6">
            <label class="form-label" for="empresa-select-editar-especifico">
              Seleccionar Empresa <span class="text-danger">*</span>
            </label>
            <SearchableSelect
              id="empresa-select-editar-especifico"
              v-model="empresaForm.id"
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
                <label class="form-label" for="empresa-cuit-editar-especifico">
                  CUIT <span class="text-danger">*</span>
                </label>
                <input
                  id="empresa-cuit-editar-especifico"
                  v-model="empresaForm.cuit"
                  type="text"
                  class="form-control"
                  placeholder="00-00000000-0"
                  required
                  maxlength="13"
                  inputmode="numeric"
                  :class="{ 'is-invalid': cuitError }"
                  :aria-invalid="Boolean(cuitError)"
                  :aria-describedby="
                    cuitError ? 'empresa-cuit-editar-especifico-error' : undefined
                  "
                />
                <div
                  v-if="cuitError"
                  id="empresa-cuit-editar-especifico-error"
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
                <label class="form-label" for="empresa-telefono-editar-especifico">Teléfono</label>
                <input
                  id="empresa-telefono-editar-especifico"
                  v-model="empresaForm.telefono"
                  type="text"
                  class="form-control"
                  placeholder="3564000000"
                  inputmode="numeric"
                  :class="{ 'is-invalid': telefonoError }"
                  :aria-invalid="Boolean(telefonoError)"
                  :aria-describedby="
                    telefonoError ? 'empresa-telefono-editar-especifico-error' : undefined
                  "
                />
                <div
                  v-if="telefonoError"
                  id="empresa-telefono-editar-especifico-error"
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
          El convenio debe conservar una empresa asociada. Seleccione una empresa o mantenga el marco vinculado.
        </div>
      </div>

      <hr class="my-4" />

      <!-- SECCIÓN: Involucrados -->
      <div class="p-4 bg-light border rounded mb-4">
        <h4 class="text-primary mb-3">Agregar Involucrados</h4>

        <InvolucradoForm :involucrados-existentes="involucradosForm" @agregar="agregarInvolucrado" />

        <div class="d-flex flex-wrap gap-3 mt-3">
          <InvolucradosCard v-for="(inv, idx) in UpdateConvEspRequest.insertInvolucradosDtos" :key="idx"
            :involucrado="inv" @eliminar="
              mostrarModalDesvinculacion('involucrado-nuevo', idx, `${inv.nombre} ${inv.apellido}`)
              " />
        </div>
      </div>

      <hr class="my-4" />

      <!-- SECCIÓN: Involucrados Existentes -->
      <div class="p-4 bg-light border rounded mb-4" v-if="
        InfoConvenioEspecificoCompleta?.involucrados &&
        InfoConvenioEspecificoCompleta.involucrados.length > 0
      ">
        <h4 class="text-primary mb-3">Involucrados Existentes</h4>

        <div class="d-flex flex-wrap gap-3 mt-3">
          <InvolucradosExistingCard v-for="(inv, idx) in InfoConvenioEspecificoCompleta?.involucrados" :key="idx"
            :involucrado="inv" @eliminar="
              mostrarModalDesvinculacion(
                'involucrado-existente',
                inv.id,
                `${inv.nombre} ${inv.apellido}`,
              )
              " />
        </div>
      </div>

      <hr class="my-4" />

      <!-- SECCIÓN: Vincular Involucrados Existentes Adicionales -->
      <div class="p-4 bg-light border rounded mb-4">
        <h4 class="text-primary mb-3">Vincular Involucrados Existentes Adicionales</h4>
        <p class="text-muted">
          Selecciona involucrados existentes para vincularlos a este convenio
        </p>
        <InvolucradosExistentesSelector v-if="UpdateConvEspRequest.updateConvenioDto.id"
          v-model="UpdateConvEspRequest.idsInvolucradosExistentes"
          :id-convenio-excluded="UpdateConvEspRequest.updateConvenioDto.id"
          @agregar-area="agregarArea" />
      </div>

      <div class="col-12 mt-4 text-end">
        <button type="submit" class="btn btn-primary">Actualizar Convenio</button>
      </div>
    </form>

    <!-- Modal de confirmación -->
    <ConfirmacionModal :show="modalDesvinculacion.mostrar" :titulo="modalDesvinculacion.titulo"
      :mensaje="modalDesvinculacion.mensaje" textoConfirmar="Sí, continuar" textoCancelar="Cancelar" tipo="danger"
      @confirmar="confirmarDesvinculacion" @cancelar="cancelarDesvinculacion" />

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
import ConvMarcoCard from '@/modules/convenios/components/ConvMarcoCard.vue'
import EmpresaCard from '@/modules/empresas/components/EmpresaCard.vue'
import InvolucradoForm from '@/modules/involucrados/components/InvolucradoForm.vue'
import InvolucradosCard from '@/modules/involucrados/components/InvolucradosCard.vue'
import InvolucradosExistentesSelector from '@/modules/involucrados/components/InvolucradosExistentesSelector.vue'
import InvolucradosExistingCard from '@/modules/involucrados/components/InvolucradosExistingCard.vue'
import VincularConvMarco from '@/modules/convenios/components/VincularConvMarco.vue'
import SearchableSelect from '@/modules/shared/components/SearchableSelect.vue'
import { loadEmpresaSelectOptions } from '@/modules/empresas/composables/empresaSelectOptions'
import { UseUpdateConvEspComposable } from '@/modules/convenios/composables/UpdateConvEspComposable'
import type { InsertInvolucradosDto } from '@/Types/Involucrados/InsertInvolucrados'
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAppToast } from '@/Services/toastService'
import { getEspecificoDateErrors } from '@/modules/convenios/composables/dateValidation'
import {
  getCuitValidationError,
  getEmpresaTelefonoValidationError,
} from '@/modules/empresas/composables/empresaFieldValidation'
import { waitForMinimumSubmitFeedback } from '@/modules/convenios/composables/submitFeedback'

const router = useRouter()
const route = useRoute()
const toast = useAppToast()
const empresaError = ref(false)
const isSubmitting = ref(false)

const {
  IsLoading,
  InfoConvenioEspecificoCompleta,
  UpdateConvEspRequest,
  errorMensaje,
  Carreras,
  cargarNuevaEmpresa,
  ConvenioCreado,
  empresaForm,
  involucradosForm,
  submitForm: submitFormLogic,
  GetInfoConvenioEspecifico,
} = UseUpdateConvEspComposable()

const fechaFirma = computed(
  () => UpdateConvEspRequest.value.updateConvenioDto.fechaFirmaConvenio || '',
)
const fechaInicioActividades = computed(
  () => UpdateConvEspRequest.value.updateConvenioDto.fechaInicioActividades || '',
)
const fechaFin = computed(
  () => UpdateConvEspRequest.value.updateConvenioDto.fechaFinConvenio || '',
)
const fechaFinMinima = computed(() =>
  fechaFirma.value > fechaInicioActividades.value ? fechaFirma.value : fechaInicioActividades.value,
)
const dateErrors = computed(() =>
  getEspecificoDateErrors(fechaFirma.value, fechaInicioActividades.value, fechaFin.value),
)

const cuitError = computed(() => getCuitValidationError(empresaForm.value.cuit))
const telefonoError = computed(() =>
  getEmpresaTelefonoValidationError(empresaForm.value.telefono),
)

const handleActualizarEmpresa = async () => {
  if (UpdateConvEspRequest.value.updateConvenioDto.id) {
    await GetInfoConvenioEspecifico(UpdateConvEspRequest.value.updateConvenioDto.id)
  }
}

// Estado del modal de desvinculación
const modalDesvinculacion = ref({
  mostrar: false,
  tipo: '' as 'empresa' | 'marco' | 'involucrado-nuevo' | 'involucrado-existente' | '',
  id: null as number | null,
  titulo: '',
  mensaje: '',
})

const mostrarModalDesvinculacion = (
  tipo: 'empresa' | 'marco' | 'involucrado-nuevo' | 'involucrado-existente',
  id: number | null,
  nombre: string,
) => {
  let titulo = ''
  let mensaje = ''

  switch (tipo) {
    case 'empresa':
      titulo = 'Desvincular Empresa'
      mensaje = `¿Estás seguro de que querés desvincular la empresa "${nombre}"?`
      break
    case 'marco':
      titulo = 'Desvincular Convenio Marco'
      mensaje = '¿Estás seguro de que querés desvincular el convenio marco asociado?'
      break
    case 'involucrado-nuevo':
      titulo = 'Eliminar Involucrado'
      mensaje = `¿Estás seguro de que querés eliminar a ${nombre}?`
      break
    case 'involucrado-existente':
      titulo = 'Eliminar Involucrado'
      mensaje = `¿Estás seguro de que querés eliminar a ${nombre}?`
      break
  }

  modalDesvinculacion.value = {
    mostrar: true,
    tipo,
    id,
    titulo,
    mensaje,
  }
}

const confirmarDesvinculacion = () => {
  const { tipo, id } = modalDesvinculacion.value

  if (tipo === 'empresa') {
    ejecutarDesvinculacionEmpresa(id)
  } else if (tipo === 'marco') {
    ejecutarDesvinculacionMarco()
  } else if (tipo === 'involucrado-nuevo' && id !== null) {
    eliminarInvolucrado(id)
  } else if (tipo === 'involucrado-existente' && id !== null) {
    eliminarInvolucradoExistente(id)
  }

  cancelarDesvinculacion()
}

const cancelarDesvinculacion = () => {
  modalDesvinculacion.value = {
    mostrar: false,
    tipo: '',
    id: null,
    titulo: '',
    mensaje: '',
  }
}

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
  involucradosForm.value = [...involucradosForm.value, nuevo]
}

const agregarArea = (idCarrera: number) => {
  const ids = UpdateConvEspRequest.value.idCarreras ?? []
  if (!ids.includes(idCarrera)) {
    UpdateConvEspRequest.value.idCarreras = [...ids, idCarrera]
  }
}

const eliminarInvolucrado = (index: number) => {
  involucradosForm.value.splice(index, 1)
}

const eliminarInvolucradoExistente = (Id: number) => {
  ; (UpdateConvEspRequest.value.idsInvolucraodsEliminados ??= []).push(Id)

  // Remover visualmente de la lista
  if (InfoConvenioEspecificoCompleta.value?.involucrados) {
    InfoConvenioEspecificoCompleta.value.involucrados =
      InfoConvenioEspecificoCompleta.value.involucrados.filter((inv) => inv.id !== Id)
  }
}

const desvincularEmpresa = (id: number) => {
  const nombreEmpresa =
    InfoConvenioEspecificoCompleta.value?.empresa?.nombre_Empresa || 'esta empresa'
  mostrarModalDesvinculacion('empresa', id, nombreEmpresa)
}

const ejecutarDesvinculacionEmpresa = (id: number | null) => {
  if (InfoConvenioEspecificoCompleta.value) {
    if (empresaForm.value.id === id) {
      empresaForm.value = {
        id: null,
        nombre: '',
        razonSocial: '',
        cuit: '',
        direccion: '',
        telefono: '',
        email: '',
      }
    }

    InfoConvenioEspecificoCompleta.value.empresa = undefined
    UpdateConvEspRequest.value.desvincularEmpresa = true
  }
}

const ejecutarDesvinculacionMarco = () => {
  if (InfoConvenioEspecificoCompleta.value && InfoConvenioEspecificoCompleta.value.convenioMarco) {
    UpdateConvEspRequest.value.desvincularConvenioMarco = true
    UpdateConvEspRequest.value.idMarcoVinculado = null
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

  const empresaNuevaSeleccionada =
    (cargarNuevaEmpresa.value && Boolean(empresaForm.value.nombre?.trim())) ||
    (!cargarNuevaEmpresa.value && Number(empresaForm.value.id) > 0)
  const marcoActualId = Number(
    InfoConvenioEspecificoCompleta.value?.convenioMarcoId ??
      InfoConvenioEspecificoCompleta.value?.convenioMarco?.id,
  )
  const marcoSeleccionadoId = Number(UpdateConvEspRequest.value.idMarcoVinculado)
  const marcoAportaEmpresa =
    !UpdateConvEspRequest.value.desvincularConvenioMarco &&
    marcoSeleccionadoId > 0 &&
    (!UpdateConvEspRequest.value.desvincularEmpresa || marcoSeleccionadoId !== marcoActualId)
  const conservaEmpresaActual =
    !UpdateConvEspRequest.value.desvincularEmpresa &&
    Boolean(InfoConvenioEspecificoCompleta.value?.empresa)

  if (!conservaEmpresaActual && !empresaNuevaSeleccionada && !marcoAportaEmpresa) {
    empresaError.value = true
    toast.error('El convenio específico debe tener una empresa asociada')
    return
  }
  empresaError.value = false

  if (Object.values(dateErrors.value).some(Boolean)) {
    toast.error('Revise las fechas del convenio específico antes de guardar')
    return
  }

  const submitStartedAt = Date.now()
  isSubmitting.value = true
  try {
    const result = await submitFormLogic()
    if (result) {
      toast.success('Convenio editado con éxito')
      await waitForMinimumSubmitFeedback(submitStartedAt)
      await irAlConvenio()
    } else if (errorMensaje.value) {
      toast.error(errorMensaje.value)
    } else {
      toast.error('No se pudo editar el convenio')
    }
  } finally {
    isSubmitting.value = false
  }
}

const irAlConvenio = async () => {
  const id = ConvenioCreado.value?.id || Number(route.params.id)
  if (id) {
    await router.push({ name: 'VistaConvenioEspecifico', params: { id } })
  }
}
</script>
