<template>
  <div class="container mt-4" v-if="Convenio?.id">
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

    <!-- Info del Convenio Marco -->
    <h5>Información del convenio</h5>

    <div class="card shadow-sm mb-4">
      <div class="card-body position-relative">
        <h6 class="card-title text-primary mb-3 pe-4">
          {{ Convenio.titulo || 'Sin título' }}
        </h6>

        <div class="card-text">
          <div class="d-flex align-items-center mb-2">
            <i class="bi bi-calendar-check me-2 text-muted"></i>
            <small><strong>Fecha firma:</strong> {{ Convenio.fechaFirmaConvenio || '-' }}</small>
          </div>

          <div class="d-flex align-items-center mb-2">
            <i class="bi bi-calendar-x me-2 text-muted"></i>
            <small><strong>Fecha fin:</strong> {{ Convenio.fechaFin || ' -' }}</small>
          </div>

          <div class="d-flex align-items-start mb-2">
            <i class="bi bi-chat-left-text me-2 text-muted"></i>
            <small class="text-break">
              <strong>Comentario:</strong> {{ Convenio.comentarioOpcional || ' -' }}
            </small>
          </div>

          <div class="d-flex align-items-center mb-2">
            <i class="bi bi-hash me-2 text-muted"></i>
            <small
              ><strong>Número de resolución:</strong> {{ Convenio.numeroResolucion || ' -' }}</small
            >
          </div>

          <div class="d-flex align-items-center mb-2">
            <i class="bi bi-hash me-2 text-muted"></i>
            <small
              ><strong>Número de convenio:</strong> {{ Convenio.numeroconvenio || ' -' }}</small
            >
          </div>

          <div class="mt-3 pt-2 border-top d-flex flex-wrap gap-2">
            <span class="badge bg-info text-dark border">
              {{ EstadoConvenioTexto[Convenio.estado] }}
            </span>

            <span v-if="Convenio.refrendado" class="badge bg-success text-white border">
              Refrendado
            </span>
          </div>
        </div>
      </div>
    </div>

    <hr class="my-4" />

    <!-- Empresa Asociada -->
    <h5>Informacion de la empresa asociada</h5>
    <EmpresaCardReadOnly v-if="Convenio.empresa" :empresa="Convenio.empresa" />
    <div v-else class="col-12">
      <div class="card shadow-sm p-3 text-center" style="background-color: #f8f9fa">
        <div class="card-body">
          <p class="text-muted mb-0">Aún no hay una empresa asociada a este convenio marco.</p>
        </div>
      </div>
    </div>

    <hr class="my-4" />

    <h5>Áreas involucradas</h5>
    <AreasCardList
      v-if="Convenio.areasInvolucradas && Convenio.areasInvolucradas.length > 0"
      :areas="Convenio.areasInvolucradas"
    />
    <div v-else class="text-muted">Aún no hay áreas involucradas en este convenio marco.</div>

    <hr class="my-4" />

    <!-- Convenios Especficos -->
    <h5>Convenios Especficos</h5>
    <div class="row">
      <template v-if="Convenio.conveniosEspecificos && Convenio.conveniosEspecificos.length > 0">
        <div class="col-md-4 mb-3" v-for="ce in Convenio.conveniosEspecificos" :key="ce.id">
          <ConvEspecificoCardReadOnly :convenio="ce" />
        </div>
      </template>
      <div v-else class="col-12">
        <div class="card shadow-sm p-3 text-center" style="background-color: #f8f9fa">
          <div class="card-body">
            <h6 class="card-title mb-2">Sin convenios específicos</h6>
            <p class="text-muted mb-0">
              Aún no hay convenios específicos vinculados a este convenio marco.
            </p>
          </div>
        </div>
      </div>
    </div>

    <hr class="my-4" />

    <FileUploader
      :archivos="Convenio?.archivosAdjuntos"
      @archivo-cargado="CargarDocumento"
      class="mb-3"
      @archivo-eliminado="BorrarDocumento"
      @archivo-descargado="DescargarDocumento"
    />

    <div v-if="errorMessage" class="alert alert-danger alert-dismissible fade show" role="alert">
      <strong>Error:</strong> {{ errorMessage }}
      <button
        type="button"
        class="btn-close"
        data-bs-dismiss="alert"
        aria-label="Close"
        @click="errorMessage = ''"
      ></button>
    </div>

    <hr class="my-4" />

    <!-- Botones finales -->
    <div class="mt-5 d-flex gap-3 justify-content-center">
      <button
        v-if="Convenio.estado === EstadoConvenio.Finalizado"
        type="button"
        class="btn btn-success"
        @click="showReactivationModal = true"
      >
        <i class="bi bi-arrow-counterclockwise me-1" aria-hidden="true"></i>
        Actualizar fechas y reactivar
      </button>
      <button class="btn btn-primary" @click="editConvenio">Editar Convenio</button>
      <button class="btn btn-primary" @click="CargarEspecifico">Cargar Convenio Específico</button>
      <button class="btn btn-danger" @click="showDeleteModal = true">Eliminar Convenio</button>
    </div>

    <ReactivarConvenioModal
      :show="showReactivationModal"
      tipo="marco"
      :fecha-firma-convenio="Convenio.fechaFirmaConvenio"
      :fecha-fin="Convenio.fechaFin"
      :is-submitting="isReactivating"
      @confirmar="reactivarConvenio"
      @cancelar="showReactivationModal = false"
    />

    <ConfirmacionModal
      :show="showDeleteModal"
      titulo="Eliminar Convenio Marco"
      :mensaje="`¿Estás seguro de que querés eliminar el convenio &quot;${Convenio?.titulo}&quot;? Esta acción no se puede deshacer.`"
      textoConfirmar="Sí, eliminar"
      textoCancelar="Cancelar"
      tipo="danger"
      @confirmar="confirmarDelete"
      @cancelar="showDeleteModal = false"
    />

    <div
      v-if="showCreateSpecificModal"
      class="modal-backdrop-custom"
      role="presentation"
      @click.self="showCreateSpecificModal = false"
      @keydown.esc="showCreateSpecificModal = false"
    >
      <section
        class="modal-dialog modal-dialog-centered modal-lg create-specific-modal"
        role="dialog"
        aria-modal="true"
        aria-labelledby="createSpecificModalTitle"
      >
        <div class="modal-content border-0 shadow-lg rounded-4">
          <div class="modal-header px-4 py-3 border-bottom">
            <div>
              <h2 id="createSpecificModalTitle" class="modal-title fs-5 fw-semibold">
                <i class="bi bi-file-earmark-plus text-primary me-2" aria-hidden="true"></i>
                Nuevo convenio específico
              </h2>
              <div class="mt-1">
                <span class="text-muted small">
                  El convenio específico se vinculará automáticamente a:
                </span>
                <div class="fw-semibold text-body text-break">
                  {{ Convenio.titulo || 'Sin título' }}
                </div>
              </div>
            </div>
            <button
              type="button"
              class="btn-close"
              aria-label="Cerrar"
              @click="showCreateSpecificModal = false"
            ></button>
          </div>
          <div class="modal-body">
            <CargaConvEspecificoView
              embedded
              :empresa-id-inicial="Convenio.empresa?.id ?? null"
              :empresa-inicial-nombre="Convenio.empresa?.nombre_Empresa ?? null"
              @created="onConvenioEspecificoCreado"
              @close="showCreateSpecificModal = false"
            />
          </div>
        </div>
      </section>
    </div>
  </div>

  <!--  mensaje mientras carga -->
  <div v-else class="loader-overlay d-flex justify-content-center align-items-center">
    <div class="spinner-border text-primary" role="status" style="width: 3rem; height: 3rem">
      <span class="visually-hidden">Cargando...</span>
    </div>
  </div>
</template>

<script setup lang="ts">
import ConfirmacionModal from '@/modules/shared/components/ConfirmacionModal.vue'
import ConvEspecificoCardReadOnly from '@/modules/convenios/components/ConvEspecificoCardReadOnly.vue'
import AreasCardList from '@/modules/involucrados/components/AreasCardList.vue'
import EmpresaCardReadOnly from '@/modules/empresas/components/EmpresaCardReadOnly.vue'
import FileUploader from '@/modules/convenios/components/FileUploader.vue'
import CargaConvEspecificoView from '@/modules/convenios/views/CargaConvEspecificoView.vue'
import ReactivarConvenioModal from '@/modules/convenios/components/ReactivarConvenioModal.vue'
import router from '@/router'
import ConvenioService from '@/modules/convenios/services/ConvenioService'
import DocumentService from '@/modules/shared/services/DocumentService'
import { EstadoConvenio, EstadoConvenioTexto } from '@/Types/Enums/Enums'
import type {
  ReactivarConvenioEspecificoFechas,
  ReactivarConvenioMarcoFechas,
} from '@/Types/Convenios/ReactivarConvenioFechas'
import { isAxiosError } from 'axios'
import { onMounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { useAppToast } from '@/Services/toastService'
import { POSITION } from 'vue-toastification'
import { useConvenioStore } from '../stores/convenioStore'
import { storeToRefs } from 'pinia'

const isLoading = ref(false)
const showDeleteModal = ref(false)
const showCreateSpecificModal = ref(false)
const showReactivationModal = ref(false)
const isReactivating = ref(false)
const errorMessage = ref<string>('')
const toast = useAppToast()
const route = useRoute()

const getId = () => {
  const idparam = route.params.id
  if (Array.isArray(idparam)) return parseInt(idparam[0])
  return parseInt(idparam as string)
}

const store = useConvenioStore()
const { currentConvenioMarco: Convenio } = storeToRefs(store)

const fetchConvenio = async () => {
  const id = getId()
  if (Number.isNaN(id)) return

  // Fix asimetría Marco→Específico: siempre refetch desde servidor.
  // El cache de Pinia causaba que el Marco no mostrara el nuevo Específico vinculado.
  // Se mantiene lastMarcoId solo como referencia, pero no como bloqueo de fetch.
  isLoading.value = true
  try {
    const response = await ConvenioService.GetConvenioMarcoCompleto(id)
    isLoading.value = false
    if (response.isSuccess) {
      store.setConvenioMarco(response.value)
    }
  } catch (error) {
    isLoading.value = false
    errorMessage.value = 'error al acceder a los datos del convenio marco'
    if (isAxiosError(error) && error.response) {
      console.log(error.response.data, error.response.status)
    } else {
      console.log(error)
    }
  }
}

const reactivarConvenio = async (
  fechas: ReactivarConvenioMarcoFechas | ReactivarConvenioEspecificoFechas,
) => {
  if (!Convenio.value || !('fechaFin' in fechas)) return

  isReactivating.value = true
  const result = await ConvenioService.ReactivarConvenioMarco(Convenio.value.id, fechas)
  isReactivating.value = false

  if (!result.isSuccess) {
    toast.error(result.error.message)
    return
  }

  showReactivationModal.value = false
  toast.success('Se actualizaron las fechas y el estado del convenio marco.')
  await fetchConvenio()
}

onMounted(async () => {
  await fetchConvenio()
})

watch(
  () => route.params.id,
  async () => {
    await fetchConvenio()
  },
)

const editConvenio = () => {
  if (Convenio.value) {
    router.push({
      name: 'EditConvenioMarco',
      params: { id: Convenio.value.id },
    })
  }
}

const CargarEspecifico = () => {
  if (Convenio.value) {
    showCreateSpecificModal.value = true
  }
}

const onConvenioEspecificoCreado = async () => {
  showCreateSpecificModal.value = false
  await fetchConvenio()
}

const DeleteConvenio = async () => {
  isLoading.value = true
  try {
    if (Convenio.value) {
      const response = await ConvenioService.DeleteConvenioMarco(Convenio.value.id)
      if (response.isSuccess) {
        isLoading.value = false
        toast.success(`"${Convenio.value.titulo}" eliminado con éxito`)
        const deletedId = Convenio.value.id
        store.removeFromListado(deletedId)
        store.invalidateMarcoCache()
        router.push({ name: 'ListaConvenios' })
      }
    }
  } catch (error) {
    isLoading.value = false
    toast.error(`Error al eliminar el convenio`, { position: POSITION.BOTTOM_CENTER })
    if (isAxiosError(error) && error.response) {
      console.log(`Error: ${error.response.data.message}, ${error.response.data}`)
    } else {
      console.log(`Lo sentimos, algo ha salido mal. ${error}`)
    }
  }
}

const confirmarDelete = async () => {
  showDeleteModal.value = false
  await DeleteConvenio()
}

// Funciones de desvinculaci�n eliminadas (c�digo muerto)

const CargarDocumento = async ({ file, nombre }: { file: File; nombre: string }) => {
  errorMessage.value = ''
  isLoading.value = true

  try {
    const ArchivoCargado = await DocumentService.CargarArchivoToMarco(
      nombre,
      file,
      Convenio.value!.id,
    )

    isLoading.value = false

    if (ArchivoCargado) {
      toast.success('documento cargado con exito')

      const convenio = Convenio.value!
      convenio.archivosAdjuntos ??= []
      convenio.archivosAdjuntos = [...convenio.archivosAdjuntos, ArchivoCargado]
    } else {
      errorMessage.value = 'Error al cargar el docuemnto'
    }
  } catch {
    isLoading.value = false
    errorMessage.value = 'Error al cargar el docuemnto'
  }
}

const BorrarDocumento = async (id: number) => {
  errorMessage.value = ''
  isLoading.value = true
  try {
    const exito = await DocumentService.EliminarArchivo(id)
    isLoading.value = false
    if (exito) {
      toast.success('documento eliminado correctamente')
      const convenio = Convenio.value

      if (convenio && convenio.archivosAdjuntos) {
        convenio.archivosAdjuntos = convenio.archivosAdjuntos.filter(
          (archivo) => archivo.idArchivo !== id,
        )
      }
    } else {
      errorMessage.value = 'ocurrio un error al eliminar el documento'
    }
  } catch (error) {
    isLoading.value = false
    console.error('Error al eliminar documento:', error)
    errorMessage.value = 'ocurrio un error al eliminar el documento'
  }
}

const DescargarDocumento = async (id: number, nombre: string) => {
  errorMessage.value = ''
  isLoading.value = true
  try {
    await DocumentService.DescargarArchivo(id, nombre)
    isLoading.value = false
  } catch (error) {
    isLoading.value = false
    console.error('Error al descargar el archivo:', error)
    errorMessage.value = 'ocurrio un error al descargar el documento'
  }
}
</script>

<style scoped>
.modal-backdrop-custom {
  position: fixed;
  inset: 0;
  z-index: 1050;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 1rem;
  overflow-y: auto;
  background: rgba(20, 30, 45, 0.52);
  backdrop-filter: blur(3px);
}

.create-specific-modal {
  width: 100%;
  max-width: 920px;
  max-height: calc(100vh - 2rem);
  margin: auto;
}

.create-specific-modal .modal-content {
  max-height: calc(100vh - 2rem);
  background-color: var(--bs-body-bg, #fff);
  display: flex;
  flex-direction: column;
}

.create-specific-modal .modal-body {
  display: flex;
  flex: 1 1 auto;
  min-height: 0;
  overflow: hidden;
  padding: 0;
}
</style>
