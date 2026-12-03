<template>
  <div class="d-flex flex-column">
    <label for="numeroConvenioEspecifico" class="form-label">
      Número del convenio específico que desea vincular
    </label>
    <div class="input-group">
      <input
        id="numeroConvenioEspecifico"
        v-model="numeroConvenio"
        type="text"
        class="form-control"
        placeholder="Ej: CE-2025-001"
        :aria-describedby="
          error ? 'numeroConvenioEspecificoError' : 'numeroConvenioEspecificoHelp'
        "
        :aria-invalid="Boolean(error)"
        :disabled="isSearching"
        @keydown.enter.prevent="agregarConvenio"
      />
      <button
        type="button"
        class="btn btn-outline-primary"
        :disabled="isSearching"
        @click="agregarConvenio"
      >
        <span
          v-if="isSearching"
          class="spinner-border spinner-border-sm me-1"
          role="status"
          aria-hidden="true"
        ></span>
        {{ isSearching ? 'Buscando...' : 'Agregar' }}
      </button>
    </div>
    <div
      v-if="error"
      id="numeroConvenioEspecificoError"
      class="invalid-feedback d-block"
      role="alert"
    >
      {{ error }}
    </div>
    <div v-else id="numeroConvenioEspecificoHelp" class="form-text text-muted">
      Ingrese un número por vez para acumular los convenios que desea vincular.
    </div>

    <ul
      v-if="props.modelValue.length"
      class="list-group mt-3"
      aria-label="Convenios específicos para vincular"
    >
      <li
        v-for="(convenio, index) in props.modelValue"
        :key="convenio.id"
        class="list-group-item d-flex justify-content-between align-items-center gap-3"
      >
        <span class="d-flex flex-column">
          <span class="fw-semibold">{{ convenio.titulo }}</span>
          <small class="text-muted">N.º {{ convenio.numeroConvenio }}</small>
        </span>
        <button
          type="button"
          class="btn btn-sm btn-outline-danger"
          :aria-label="`Quitar convenio ${convenio.titulo}`"
          @click="quitarConvenio(index)"
        >
          Quitar
        </button>
      </li>
    </ul>
    <div v-if="!props.modelValue.length" class="form-text mt-2">
      No hay convenios específicos agregados.
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import ConvenioService from '@/modules/convenios/services/ConvenioService'
import type { ConvenioEspecificoVinculado } from '@/Types/ConvenioMarco/CreateConvenioMarco'

const props = withDefaults(defineProps<{
  modelValue: ConvenioEspecificoVinculado[]
  excludedIds?: number[]
}>(), {
  excludedIds: () => [],
})
const emit = defineEmits<{
  (event: 'update:modelValue', value: ConvenioEspecificoVinculado[]): void
}>()

const numeroConvenio = ref('')
const error = ref('')
const isSearching = ref(false)

const agregarConvenio = async () => {
  const numero = numeroConvenio.value.trim()
  if (!numero) {
    error.value = 'Ingrese el número del convenio específico.'
    return
  }

  const yaAgregado = props.modelValue.some((convenio) =>
    convenio.numeroConvenio.toLowerCase() === numero.toLowerCase(),
  )
  if (yaAgregado) {
    error.value = 'Ese convenio específico ya está en la lista.'
    return
  }

  isSearching.value = true
  error.value = ''
  try {
    const idResult = await ConvenioService.GetIdConvEspByNumeroConv(numero)
    if (!idResult.isSuccess) {
      error.value = idResult.error.message || 'No se encontró ese convenio específico.'
      return
    }

    const convenioResult = await ConvenioService.GetConvenioEspecificoCompleto(idResult.value)
    if (!convenioResult.isSuccess) {
      error.value = convenioResult.error.message || 'No se pudo recuperar el convenio específico.'
      return
    }

    const convenio = convenioResult.value
    const convenioVinculado: ConvenioEspecificoVinculado = {
      id: convenio.id,
      numeroConvenio: convenio.numeroconvenio || numero,
      titulo: convenio.titulo?.trim() || 'Convenio sin título',
    }
    if (props.excludedIds.includes(convenioVinculado.id)) {
      error.value = 'Ese convenio específico ya está vinculado a este convenio marco.'
      return
    }
    if (props.modelValue.some((item) => item.id === convenioVinculado.id)) {
      error.value = 'Ese convenio específico ya está en la lista.'
      return
    }

    emit('update:modelValue', [...props.modelValue, convenioVinculado])
    numeroConvenio.value = ''
  } finally {
    isSearching.value = false
  }
}

const quitarConvenio = (index: number) => {
  emit('update:modelValue', props.modelValue.filter((_, currentIndex) => currentIndex !== index))
  error.value = ''
}
</script>
