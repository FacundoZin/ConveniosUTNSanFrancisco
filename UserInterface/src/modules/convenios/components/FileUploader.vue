<template>
  <div class="archivo-uploader">
    <!-- Botón principal -->
    <div class="text-center mb-3">
      <button class="btn btn-primary" @click="mostrarModal = true">
        <i class="bi bi-cloud-upload me-2"></i>Subir archivo
      </button>
    </div>

    <!-- *** Manejo de lista *** -->
    <template v-if="archivos && archivos.length">
      <div class="archivos-container p-3 rounded-4 shadow-sm bg-light border">
        <div class="row g-4">
          <div
            v-for="archivo in archivos"
            :key="archivo.idArchivo"
            class="col-lg-3 col-md-4 col-sm-6"
          >
            <div
              class="archivo-card card h-100 shadow-sm position-relative"
              @mouseenter="hoveredArchivo = archivo.idArchivo"
              @mouseleave="hoveredArchivo = null"
            >
              <div
                class="card-body d-flex flex-column justify-content-center align-items-center text-center"
              >
                <i
                  class="bi fs-1"
                  :class="getDocumentPresentation(archivo.nombreArchivo).iconClass"
                  aria-hidden="true"
                ></i>

                <h6 class="mt-3 text-truncate w-100" :title="archivo.nombreArchivo">
                  {{ archivo.nombreArchivo }}
                </h6>

                <span
                  class="badge rounded-pill mt-1"
                  :class="getDocumentPresentation(archivo.nombreArchivo).badgeClass"
                >
                  {{ getDocumentPresentation(archivo.nombreArchivo).typeLabel }}
                </span>
                <small
                  v-if="getDocumentPresentation(archivo.nombreArchivo).statusLabel"
                  class="mt-2 text-muted"
                >
                  {{ getDocumentPresentation(archivo.nombreArchivo).statusLabel }}
                </small>
                <button
                  v-if="getDocumentPresentation(archivo.nombreArchivo).previewable"
                  type="button"
                  class="btn btn-sm btn-outline-primary mt-3"
                  :aria-label="`Previsualizar ${archivo.nombreArchivo}`"
                  @click="archivoParaPrevisualizar = archivo"
                >
                  <i class="bi bi-eye me-1" aria-hidden="true"></i>
                  Vista previa
                </button>
              </div>

              <!-- Botón descargar -->
              <button
                v-if="hoveredArchivo === archivo.idArchivo"
                class="btn btn-sm btn-success position-absolute bottom-0 start-0 m-2 rounded-circle"
                @click="emitirDescarga(archivo.idArchivo, archivo.nombreArchivo)"
                title="Descargar archivo"
              >
                <i class="bi bi-download"></i>
              </button>

              <!-- Botón eliminar -->
              <button
                v-if="hoveredArchivo === archivo.idArchivo"
                class="btn btn-sm btn-danger position-absolute top-0 end-0 m-2 rounded-circle"
                @click="emitirEliminado(archivo.idArchivo)"
                title="Eliminar archivo"
              >
                <i class="bi bi-x-lg"></i>
              </button>
            </div>
          </div>
        </div>
      </div>
    </template>

    <!-- *** Estado vacío afuera del contenedor *** -->
    <template v-else>
      <div class="card shadow-sm p-3 text-center" style="background-color: #f8f9fa">
        <div class="card-body">
          <h6 class="card-title mb-2">Sin documentos</h6>
          <p class="text-muted mb-0">Aún no hay documentos vinculados a este convenio</p>
        </div>
      </div>
    </template>

    <!-- Modal para subir archivo -->
    <div
      class="modal fade show d-block"
      v-if="mostrarModal"
      tabindex="-1"
      style="background-color: rgba(0, 0, 0, 0.5)"
    >
      <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">Subir nuevo archivo</h5>
            <button type="button" class="btn-close" @click="cerrarModal"></button>
          </div>

          <div class="modal-body">
            <!-- Input nombre -->
            <div class="mb-3">
              <label class="form-label">Nombre del documento</label>
              <input
                type="text"
                class="form-control"
                placeholder="Ej: Contrato firmado"
                v-model="nombreArchivo"
              />
            </div>

            <!-- Zona de arrastre -->
            <div
              class="dropzone border border-2 border-primary rounded p-4 text-center"
              :class="{ 'bg-light': isDragging }"
              @dragover.prevent="onDragOver"
              @dragleave.prevent="onDragLeave"
              @drop.prevent="onDrop"
            >
              <i class="bi bi-cloud-arrow-up fs-1 text-primary"></i>
              <p class="mt-2 mb-0 fw-semibold">
                Arrastrá un archivo aquí o hacé clic para seleccionar
              </p>

              <input
                type="file"
                class="d-none"
                ref="fileInput"
                accept=".pdf,.docx,.xlsx,.png,.jpg"
                @change="onFileSelect"
              />
              <button class="btn btn-outline-primary mt-3" @click="fileInput?.click()">
                Seleccionar archivo
              </button>

              <div v-if="archivoSeleccionado" class="mt-3">
                <small class="text-success fw-semibold">
                  <i class="bi bi-check-circle me-1"></i>{{ archivoSeleccionado.name }}
                </small>
              </div>
              <small v-if="errorArchivo" class="d-block mt-3 text-danger">
                {{ errorArchivo }}
              </small>
            </div>
          </div>

          <div class="modal-footer">
            <button class="btn btn-secondary" @click="cerrarModal">Cancelar</button>
            <button
              class="btn btn-primary"
              :disabled="!archivoSeleccionado || !nombreArchivo.trim()"
              @click="confirmarCarga"
            >
              Confirmar
            </button>
          </div>
        </div>
      </div>
    </div>

    <DocumentPreviewModal
      v-if="archivoParaPrevisualizar"
      :documento="archivoParaPrevisualizar"
      @cerrar="archivoParaPrevisualizar = null"
    />
  </div>
</template>

<script setup lang="ts">
import type { ViewArchivoDto } from '@/Types/ViewModels/ViewModels'
import { ref } from 'vue'
import DocumentPreviewModal from '@/modules/shared/components/DocumentPreviewModal.vue'

defineProps<{
  archivos?: ViewArchivoDto[]
}>()

const emit = defineEmits(['archivo-cargado', 'archivo-eliminado', 'archivo-descargado'])

const mostrarModal = ref(false)
const archivoParaPrevisualizar = ref<ViewArchivoDto | null>(null)
const nombreArchivo = ref('')
const archivoSeleccionado = ref<File | null>(null)
const errorArchivo = ref('')

const hoveredArchivo = ref<number | null>(null)
const isDragging = ref(false)
const fileInput = ref<HTMLInputElement | null>(null)

const MAX_FILE_SIZE = 10 * 1024 * 1024
const allowedContentTypes = new Map([
  ['pdf', 'application/pdf'],
  ['docx', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'],
  ['xlsx', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'],
  ['png', 'image/png'],
  ['jpg', 'image/jpeg'],
])

type DocumentPresentation = {
  iconClass: string
  typeLabel: string
  statusLabel?: string
  badgeClass: string
  previewable: boolean
}

const documentPresentationByExtension: Record<string, DocumentPresentation> = {
  pdf: {
    iconClass: 'bi-file-earmark-pdf text-danger',
    typeLabel: 'PDF',
    badgeClass: 'bg-danger-subtle text-danger-emphasis',
    previewable: true,
  },
  png: {
    iconClass: 'bi-file-earmark-image text-primary',
    typeLabel: 'Imagen PNG',
    badgeClass: 'bg-primary-subtle text-primary-emphasis',
    previewable: true,
  },
  jpg: {
    iconClass: 'bi-file-earmark-image text-primary',
    typeLabel: 'Imagen JPG',
    badgeClass: 'bg-primary-subtle text-primary-emphasis',
    previewable: true,
  },
  jpeg: {
    iconClass: 'bi-file-earmark-image text-primary',
    typeLabel: 'Imagen JPEG',
    badgeClass: 'bg-primary-subtle text-primary-emphasis',
    previewable: true,
  },
  docx: {
    iconClass: 'bi-file-earmark-word text-primary',
    typeLabel: 'Documento Word',
    statusLabel: 'Solo descarga',
    badgeClass: 'bg-primary-subtle text-primary-emphasis',
    previewable: false,
  },
  xlsx: {
    iconClass: 'bi-file-earmark-excel text-success',
    typeLabel: 'Planilla Excel',
    statusLabel: 'Solo descarga',
    badgeClass: 'bg-success-subtle text-success-emphasis',
    previewable: false,
  },
}

const getDocumentPresentation = (fileName: string): DocumentPresentation => {
  const extension = fileName.split('.').pop()?.toLowerCase() ?? ''

  return (
    documentPresentationByExtension[extension] ?? {
      iconClass: 'bi-file-earmark-text text-secondary',
      typeLabel: 'Archivo',
      statusLabel: 'Vista previa no disponible',
      badgeClass: 'bg-secondary-subtle text-secondary-emphasis',
      previewable: false,
    }
  )
}

const seleccionarArchivo = (file: File) => {
  const extension = file.name.split('.').pop()?.toLowerCase()
  if (!extension || allowedContentTypes.get(extension) !== file.type.toLowerCase()) {
    archivoSeleccionado.value = null
    errorArchivo.value = 'Solo se permiten archivos PDF, DOCX, XLSX, PNG y JPG'
    return
  }

  if (file.size > MAX_FILE_SIZE) {
    archivoSeleccionado.value = null
    errorArchivo.value = 'El archivo no puede superar los 10 MB'
    return
  }

  errorArchivo.value = ''
  archivoSeleccionado.value = file
}

// Drag & Drop
const onDragOver = () => (isDragging.value = true)
const onDragLeave = () => (isDragging.value = false)
const onDrop = (event: DragEvent) => {
  isDragging.value = false
  const file = event.dataTransfer?.files[0]
  if (file) seleccionarArchivo(file)
}

// Selector manual
const onFileSelect = (event: Event) => {
  const target = event.target as HTMLInputElement
  const file = target.files?.[0]
  if (file) seleccionarArchivo(file)
  if (fileInput.value) fileInput.value.value = ''
}

const emitirEliminado = (id: number) => emit('archivo-eliminado', id)

const emitirDescarga = (id: number, nombre: string) => {
  emit('archivo-descargado', id, nombre)
}

// Confirmar carga
const confirmarCarga = () => {
  if (archivoSeleccionado.value && nombreArchivo.value.trim()) {
    emit('archivo-cargado', {
      file: archivoSeleccionado.value,
      nombre: nombreArchivo.value.trim(),
    })
    cerrarModal()
  }
}

// Cerrar y limpiar modal
const cerrarModal = () => {
  mostrarModal.value = false
  nombreArchivo.value = ''
  archivoSeleccionado.value = null
  errorArchivo.value = ''
  isDragging.value = false
}
</script>

<style scoped>
.dropzone {
  cursor: pointer;
  transition: background-color 0.2s ease;
}

.dropzone.bg-light {
  background-color: rgba(13, 110, 253, 0.1) !important;
}

.archivo-card {
  transition:
    transform 0.2s ease,
    box-shadow 0.2s ease;
}

.archivo-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
}
</style>
