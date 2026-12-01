<template>
  <dialog
    ref="dialog"
    class="document-preview-dialog"
    :aria-label="`Vista previa de ${documento.nombreArchivo}`"
    :aria-busy="isLoading"
    @click="closeOnBackdrop"
    @cancel.prevent="emit('cerrar')"
  >
    <button
      ref="closeButton"
      type="button"
      class="document-preview-close btn btn-dark"
      aria-label="Cerrar vista previa"
      @click="emit('cerrar')"
    >
      <i class="bi bi-x-lg" aria-hidden="true"></i>
    </button>

    <main class="document-preview-stage">
      <div v-if="errorMessage" class="document-preview-feedback" role="alert">
        <i class="bi bi-exclamation-triangle fs-2 text-warning" aria-hidden="true"></i>
        <p class="mb-0">{{ errorMessage }}</p>
        <small class="text-white-50">Probá descargarlo desde la tarjeta.</small>
      </div>

      <div v-else-if="isLoading" class="document-preview-feedback" role="status" aria-live="polite">
        <span class="spinner-border text-light" aria-hidden="true"></span>
        <span>Cargando documento…</span>
      </div>

      <img
        v-else-if="previewKind === 'image'"
        class="document-preview-image"
        :src="previewUrl"
        :alt="documento.nombreArchivo"
        @error="showImageError"
      />

      <div v-else-if="previewKind === 'pdf'" class="document-preview-pdf">
        <iframe
          class="document-preview-frame"
          :src="previewUrl"
          :title="`Vista previa de ${documento.nombreArchivo}`"
        >
          <p class="p-3">Este navegador no puede mostrar el PDF.</p>
        </iframe>
      </div>

      <div v-else class="document-preview-feedback" role="status">
        <span>No hay una vista previa disponible para este formato.</span>
      </div>
    </main>
  </dialog>
</template>

<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref, watch } from 'vue'

import DocumentService from '@/modules/shared/services/DocumentService'
import type { ViewArchivoDto } from '@/Types/ViewModels/ViewModels'

const props = defineProps<{
  documento: ViewArchivoDto
}>()

const emit = defineEmits<{
  cerrar: []
}>()

const dialog = ref<HTMLDialogElement | null>(null)
const closeButton = ref<HTMLButtonElement | null>(null)
const previewKind = ref<'pdf' | 'image' | null>(null)
const previewUrl = ref('')
const isLoading = ref(true)
const errorMessage = ref('')

let loadGeneration = 0

watch(
  () => props.documento.idArchivo,
  (idArchivo) => {
    const generation = ++loadGeneration
    void loadPreview(idArchivo, generation)
  },
  { immediate: true },
)

onMounted(() => {
  dialog.value?.showModal()
  closeButton.value?.focus()
})

onBeforeUnmount(() => {
  if (dialog.value?.open) dialog.value.close()
  loadGeneration += 1
  void releasePreviewResources()
})

async function loadPreview(idArchivo: number, generation: number) {
  isLoading.value = true
  errorMessage.value = ''
  releasePreviewResources()

  if (generation !== loadGeneration) return

  try {
    const file = await DocumentService.ObtenerArchivoParaVistaPrevia(idArchivo)
    if (generation !== loadGeneration) return

    if (file.type === 'application/pdf') {
      previewKind.value = 'pdf'
    } else if (file.type === 'image/png' || file.type === 'image/jpeg') {
      previewKind.value = 'image'
    } else {
      throw new Error('Este formato no admite vista previa.')
    }

    previewUrl.value = URL.createObjectURL(file)
  } catch {
    if (generation === loadGeneration) {
      errorMessage.value = 'No se pudo mostrar el documento. Probá descargarlo para abrirlo.'
    }
  } finally {
    if (generation === loadGeneration) isLoading.value = false
  }
}

function releasePreviewResources() {
  if (previewUrl.value) URL.revokeObjectURL(previewUrl.value)
  previewUrl.value = ''
  previewKind.value = null
}

function showImageError() {
  errorMessage.value = 'No se pudo mostrar la imagen. Probá descargar el archivo para abrirlo.'
}

function closeOnBackdrop(event: MouseEvent) {
  if (event.target === dialog.value) emit('cerrar')
}
</script>

<style scoped>
.document-preview-dialog::backdrop {
  background: rgb(19 28 38 / 72%);
  backdrop-filter: blur(3px);
}

.document-preview-dialog {
  position: fixed;
  inset: 0;
  display: flex;
  width: min(1400px, 96vw);
  height: min(960px, 94vh);
  min-height: 20rem;
  max-width: none;
  max-height: none;
  margin: auto;
  padding: 0;
  flex-direction: column;
  overflow: hidden;
  border: 1px solid rgb(255 255 255 / 24%);
  border-radius: 0.5rem;
  background: #252c34;
  box-shadow: 0 1.5rem 4rem rgb(0 0 0 / 32%);
}

.document-preview-dialog:not([open]) {
  display: none;
}

.document-preview-close {
  position: absolute;
  z-index: 2;
  top: 0.75rem;
  right: 0.75rem;
  display: grid;
  width: 2.5rem;
  height: 2.5rem;
  place-items: center;
  border: 1px solid rgb(255 255 255 / 30%);
}

.document-preview-stage {
  display: flex;
  width: 100%;
  min-height: 0;
  flex: 1;
  overflow: hidden;
  background: #252c34;
  align-items: center;
  justify-content: center;
}

.document-preview-feedback {
  display: grid;
  justify-items: center;
  gap: 0.8rem;
  color: #fff;
  text-align: center;
}

.document-preview-image {
  max-width: 100%;
  max-height: 100%;
  width: 100%;
  height: 100%;
  background: #fff;
  object-fit: contain;
}

.document-preview-pdf {
  display: flex;
  width: 100%;
  height: 100%;
  min-height: 0;
}

.document-preview-frame {
  width: 100%;
  height: 100%;
  min-height: 0;
  flex: 1;
  border: 0;
  background: #fff;
}

@media (max-width: 576px) {
  .document-preview-dialog {
    width: 98vw;
    height: 96vh;
  }
}
</style>
