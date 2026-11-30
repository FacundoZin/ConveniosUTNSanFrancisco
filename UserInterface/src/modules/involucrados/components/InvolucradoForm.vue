<template>
  <form @submit.prevent="agregar" class="p-3 border rounded bg-white">
    <div class="row g-3">
      <div class="col-md-6">
        <label class="form-label">Nombre</label>
        <input v-model="form.nombre" type="text" class="form-control" required />
      </div>

      <div class="col-md-6">
        <label class="form-label">Apellido</label>
        <input v-model="form.apellido" type="text" class="form-control" required />
      </div>

      <div class="col-md-6">
        <label class="form-label">Email</label>
        <input v-model="form.email" type="email" class="form-control" />
      </div>

      <div class="col-md-6">
        <label class="form-label">Teléfono</label>
        <div class="input-group">
          <span class="input-group-text text-muted" aria-hidden="true">
            <i class="bi bi-telephone"></i>
          </span>
          <input
            v-model="form.telefono"
            type="text"
            class="form-control"
            :class="{ 'is-invalid': telefonoTieneCaracteresInvalidos }"
            inputmode="numeric"
            autocomplete="tel"
            placeholder="Solo números"
            aria-describedby="telefono-ayuda"
            required
          />
        </div>
        <div
          v-if="telefonoTieneCaracteresInvalidos"
          id="telefono-ayuda"
          class="invalid-feedback d-block"
        >
          ¡Ups! El teléfono solo puede tener números.
        </div>
        <div v-else id="telefono-ayuda" class="form-text">
          Ingresá el número sin espacios ni guiones.
        </div>
      </div>

      <div class="col-md-6">
        <label class="form-label">Legajo</label>
        <input
          v-model="legajoInput"
          type="text"
          class="form-control"
          :class="{ 'is-invalid': legajoTieneCaracteresInvalidos }"
          inputmode="numeric"
          placeholder="Opcional"
          aria-describedby="legajo-ayuda"
        />
        <div
          v-if="legajoTieneCaracteresInvalidos"
          id="legajo-ayuda"
          class="invalid-feedback d-block"
        >
          ¡Ups! El legajo solo puede tener números.
        </div>
        <div v-else id="legajo-ayuda" class="form-text">Si tenés legajo, ingresalo solo con números.</div>
      </div>

      <div class="col-md-6">
        <label class="form-label">Rol</label>
        <select v-model.number="form.rolInvolucrado" class="form-select" required>
          <option value="" disabled selected>Seleccione un rol...</option>
          <option :value="0">Docente</option>
          <option :value="1">Alumno</option>
          <option :value="2">Secretario</option>
          <option :value="3">Externo</option>
        </select>
      </div>

      <div class="col-md-6">
        <label class="form-label">Área</label>
        <div class="dropdown w-100">
          <button
            class="btn btn-light border w-100 d-flex align-items-center justify-content-between gap-2 area-selector-trigger"
            type="button"
            data-bs-toggle="dropdown"
            aria-expanded="false"
            :aria-label="areaSeleccionada ? `Área seleccionada: ${areaSeleccionada.nombre}` : 'Seleccionar área'"
            :aria-describedby="!form.idCarrera ? 'area-ayuda' : undefined"
          >
            <span v-if="areaSeleccionada" class="area-chip">
              <i class="bi bi-diagram-3 me-1" aria-hidden="true"></i>
              {{ areaSeleccionada.nombre }}
            </span>
            <span v-else id="area-ayuda" class="text-muted">Seleccionar un área...</span>
            <i class="bi bi-chevron-down small text-secondary" aria-hidden="true"></i>
          </button>
          <ul class="dropdown-menu w-100">
            <li v-for="area in areas" :key="area.id">
              <button
                class="dropdown-item d-flex align-items-center justify-content-between"
                :class="{ active: form.idCarrera === area.id }"
                type="button"
                @click="form.idCarrera = area.id ?? 0"
              >
                {{ area.nombre }}
                <i
                  v-if="form.idCarrera === area.id"
                  class="bi bi-check2"
                  aria-hidden="true"
                ></i>
              </button>
            </li>
          </ul>
        </div>
      </div>

      <div class="col-12 text-end mt-4">
        <button type="submit" class="btn btn-outline-primary" :disabled="isValidating">
          <span
            v-if="isValidating"
            class="spinner-border spinner-border-sm me-2"
            role="status"
          ></span>
          <i v-else class="bi bi-plus-circle me-2"></i>
          {{ isValidating ? 'Validando...' : 'Agregar Involucrado' }}
        </button>
      </div>
    </div>
  </form>
</template>

<script setup lang="ts">
import InvolucradoService from '@/modules/involucrados/services/InvolucradoService'
import type { InsertInvolucradosDto } from '@/Types/Involucrados/InsertInvolucrados'
import { areasList } from '@/Types/AreasInvolucradas/AreasInvolucradas'
import { computed, ref } from 'vue'
import { useAppToast } from '@/Services/toastService'

const props = defineProps<{
  involucradosExistentes?: InsertInvolucradosDto[]
}>()

const emit = defineEmits<{ (evento: 'agregar', inv: InsertInvolucradosDto): void }>()
const toast = useAppToast()

const areas = areasList
const isValidating = ref(false)
const legajoInput = ref('')
const telefonoTieneCaracteresInvalidos = computed(
  () => form.value.telefono !== '' && !/^\d+$/.test(form.value.telefono),
)
const legajoTieneCaracteresInvalidos = computed(
  () => legajoInput.value !== '' && !/^\d+$/.test(legajoInput.value),
)
const areaSeleccionada = computed(() =>
  areas.find((area) => area.id === form.value.idCarrera),
)

const form = ref<InsertInvolucradosDto>({
  nombre: '',
  apellido: '',
  email: null,
  telefono: '',
  legajo: null,
  idCarrera: 0,
  rolInvolucrado: 0,
})

const normalize = (s: string | null | undefined) => (s ?? '').toLowerCase().trim()

const agregar = async () => {
  if (!form.value.telefono || !form.value.telefono.trim()) {
    toast.error('El teléfono es obligatorio')
    return
  }

  if (!/^\d+$/.test(form.value.telefono)) {
    toast.error('¡Ups! El teléfono solo puede tener números.')
    return
  }

  if (legajoTieneCaracteresInvalidos.value) {
    toast.error('¡Ups! El legajo solo puede tener números.')
    return
  }

  // Check in-memory duplicates via prop
  const existentes = props.involucradosExistentes ?? []
  const dupInMemory = existentes.some(
    (ex) =>
      normalize(ex.nombre) === normalize(form.value.nombre) &&
      normalize(ex.apellido) === normalize(form.value.apellido) &&
      normalize(ex.telefono) === normalize(form.value.telefono),
  )
  if (dupInMemory) {
    toast.error('Ya existe un involucrado con el mismo nombre, apellido y teléfono en el formulario')
    return
  }

  // Validar contra BD con Nombre+Apellido+Telefono
  isValidating.value = true

  const validationResult = await InvolucradoService.ValidateInvolucrado({
    nombre: form.value.nombre || '',
    apellido: form.value.apellido || '',
    telefono: form.value.telefono || '',
  })

  isValidating.value = false

  if (!validationResult.isSuccess) {
    toast.error('Error al validar involucrado')
    return
  }

  if (validationResult.value.existe) {
    toast.error(validationResult.value.message, {
      timeout: 4000,
    })
    return
  }

  // Si no existe, proceder a agregar
  const InsertInvolucradosDto: InsertInvolucradosDto = {
    nombre: form.value.nombre,
    apellido: form.value.apellido,
    email: form.value.email ? form.value.email : null,
    telefono: form.value.telefono ? form.value.telefono.trim() : '',
    legajo: legajoInput.value ? Number(legajoInput.value) : null,
    idCarrera: form.value.idCarrera,
    rolInvolucrado: form.value.rolInvolucrado,
  }

  emit('agregar', InsertInvolucradosDto)

  // Reset form
  form.value = {
    nombre: '',
    apellido: '',
    email: null,
    telefono: '',
    legajo: null,
    idCarrera: 0,
    rolInvolucrado: 0,
  }
  legajoInput.value = ''
}
</script>

<style scoped>
/* Chrome, Safari, Edge, Opera */
input::-webkit-outer-spin-button,
input::-webkit-inner-spin-button {
  -webkit-appearance: none;
  appearance: none;
  margin: 0;
}

/* Firefox */
input[type='number'] {
  -moz-appearance: textfield;
  appearance: textfield;
}

.area-selector-trigger {
  min-height: 2.375rem;
}

.area-chip {
  overflow: hidden;
  padding: 0 0.55rem;
  border-radius: 999px;
  background-color: var(--bs-primary-bg-subtle);
  color: var(--bs-primary-text-emphasis);
  font-size: 0.875rem;
  font-weight: 600;
  line-height: 1.5rem;
  text-overflow: ellipsis;
  white-space: nowrap;
}
</style>
