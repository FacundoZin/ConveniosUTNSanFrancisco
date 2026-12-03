<template>
  <div v-if="show" class="modal-backdrop fade show"></div>
  <div
    class="modal fade"
    :class="{ show: show }"
    :style="{ display: show ? 'block' : 'none' }"
    tabindex="-1"
    aria-labelledby="createEmpresaModalLabel"
    :aria-hidden="!show"
    role="dialog"
  >
    <div class="modal-dialog modal-dialog-centered modal-lg">
      <div class="modal-content rounded-4 shadow border-0">
        <div class="modal-header border-bottom-0 pb-0 px-4 pt-4">
          <h5 class="modal-title fw-bold text-primary" id="createEmpresaModalLabel">
            <i class="bi bi-building-plus me-2"></i>Registrar Nueva Empresa
          </h5>
          <button
            type="button"
            class="btn-close"
            @click="cerrarFormulario"
            aria-label="Cerrar"
          ></button>
        </div>
        <div class="modal-body p-4">
          <p class="text-muted mb-4">Complete los datos de la empresa para registrarla en el sistema.</p>
          <form @submit.prevent="submitForm" class="row g-3">
            <div class="col-md-6">
              <label class="form-label fw-semibold">Nombre de la Empresa *</label>
              <input 
                v-model="form.nombre" 
                type="text" 
                class="form-control shadow-sm border-2" 
                placeholder="Ej: Tech Solutions S.A."
                required 
              />
            </div>

            <div class="col-md-6">
              <label class="form-label fw-semibold">Razón Social</label>
              <input 
                v-model="form.razonSocial" 
                type="text" 
                class="form-control shadow-sm border-2" 
                placeholder="Nombre legal completo"
              />
            </div>

            <div class="col-md-6">
              <label class="form-label fw-semibold" for="create-empresa-cuit">
                CUIT <span class="text-danger">*</span>
              </label>
              <input 
                id="create-empresa-cuit"
                v-model="form.cuit" 
                type="text" 
                class="form-control shadow-sm border-2" 
                placeholder="00-00000000-0"
                required
                maxlength="13"
                inputmode="numeric"
                :class="{ 'is-invalid': cuitError }"
                :aria-invalid="Boolean(cuitError)"
                :aria-describedby="cuitError ? 'create-empresa-cuit-error' : undefined"
              />
              <div v-if="cuitError" id="create-empresa-cuit-error" class="invalid-feedback">
                {{ cuitError }}
              </div>
            </div>

            <div class="col-md-6">
              <label class="form-label fw-semibold" for="create-empresa-telefono">
                Teléfono de Contacto
              </label>
              <input 
                id="create-empresa-telefono"
                v-model="form.telefono" 
                type="text" 
                class="form-control shadow-sm border-2" 
                placeholder="3564000000"
                inputmode="numeric"
                :class="{ 'is-invalid': telefonoError }"
                :aria-invalid="Boolean(telefonoError)"
                :aria-describedby="telefonoError ? 'create-empresa-telefono-error' : undefined"
              />
              <div
                v-if="telefonoError"
                id="create-empresa-telefono-error"
                class="invalid-feedback"
              >
                {{ telefonoError }}
              </div>
            </div>

            <div class="col-md-6">
              <label class="form-label fw-semibold">Email de Contacto</label>
              <input 
                v-model="form.email" 
                type="email" 
                class="form-control shadow-sm border-2" 
                placeholder="contacto@empresa.com"
              />
            </div>

            <div class="col-md-6">
              <label class="form-label fw-semibold">Dirección</label>
              <input 
                v-model="form.direccion" 
                type="text" 
                class="form-control shadow-sm border-2" 
                placeholder="Calle, Número, Ciudad"
              />
            </div>

            <div class="col-12 mt-4 d-flex justify-content-end gap-2">
              <button
                type="button"
                class="btn btn-outline-secondary rounded-pill px-4"
                @click="cerrarFormulario"
              >
                Cancelar
              </button>
              <button
                type="submit"
                class="btn btn-primary rounded-pill px-4 d-flex align-items-center gap-2"
                :disabled="isSubmitting"
              >
                <span
                  v-if="isSubmitting"
                  class="spinner-border spinner-border-sm"
                  role="status"
                  aria-hidden="true"
                ></span>
                <i v-else class="bi bi-check-lg"></i>
                <span>Registrar Empresa</span>
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import EmpresaService from '@/modules/empresas/services/EmpresaService';
import type { InsertEmpresaDto } from '@/Types/Empresa/InsertEmpresa'
import {
  getCuitValidationError,
  getEmpresaTelefonoValidationError,
} from '@/modules/empresas/composables/empresaFieldValidation'
import { computed, ref, watch } from 'vue'
import { useAppToast } from '@/Services/toastService'
import { POSITION } from 'vue-toastification'

const props = defineProps<{
  show: boolean
}>()

const emit = defineEmits<{
  (e: 'close'): void
  (e: 'success'): void
}>()

const toast = useAppToast()
const isSubmitting = ref(false)

const form = ref<InsertEmpresaDto>({
  id: null,
  nombre: '',
  razonSocial: '',
  cuit: '',
  direccion: '',
  telefono: '',
  email: '',
})

const cuitError = computed(() => getCuitValidationError(form.value.cuit))
const telefonoError = computed(() => getEmpresaTelefonoValidationError(form.value.telefono))

const submitForm = async () => {
  if (!form.value.nombre) {
    toast.error('El nombre es obligatorio', { position: POSITION.BOTTOM_CENTER })
    return
  }

  if (!form.value.cuit?.trim()) {
    toast.error('El CUIT de la empresa es obligatorio.', { position: POSITION.BOTTOM_CENTER })
    return
  }

  if (cuitError.value || telefonoError.value) {
    toast.error(cuitError.value || telefonoError.value || 'Revise los datos de la empresa', {
      position: POSITION.BOTTOM_CENTER,
    })
    return
  }

  isSubmitting.value = true
  try {
    const response = await EmpresaService.CrearEmpresa(form.value)
    if (response.isSuccess) {
      toast.success('Empresa registrada con éxito')
      resetForm()
      emit('success')
      emit('close')
    } else {
      toast.error(response.error?.message || 'Error al registrar la empresa', {
        position: POSITION.BOTTOM_CENTER,
      })
    }
  } catch {
    toast.error('Ocurrió un error inesperado al conectar con el servidor', { position: POSITION.BOTTOM_CENTER })
  } finally {
    isSubmitting.value = false
  }
}

const resetForm = () => {
  form.value = {
    id: null,
    nombre: '',
    razonSocial: '',
    cuit: '',
    direccion: '',
    telefono: '',
    email: '',
  }
}

const cerrarFormulario = () => {
  resetForm()
  emit('close')
}

watch(
  () => props.show,
  (show, anterior) => {
    if (!show && anterior) resetForm()
  },
)
</script>

<style scoped>
.modal-backdrop {
  background-color: rgba(0, 0, 0, 0.5);
  backdrop-filter: blur(4px);
}

.form-control:focus {
  border-color: var(--bs-primary);
  box-shadow: 0 0 0 0.25rem rgba(13, 110, 253, 0.15);
}

.transition-all {
  transition: all 0.3s ease;
}
</style>
