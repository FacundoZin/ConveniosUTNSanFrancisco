<template>
  <div class="d-flex flex-column">
    <label for="convenio-marco-select" class="form-label fw-semibold">
      Seleccione el convenio marco a vincular
    </label>
    <SearchableSelect
      id="convenio-marco-select"
      v-model="selectedId"
      :load-options="loadConveniosMarcos"
      :selected-option="selectedOption"
      placeholder="Buscar o seleccionar convenio marco..."
      search-placeholder="Buscar por título o número..."
      search-label="Buscar convenio marco por título o número"
      empty-message="Todavía no hay convenios marco disponibles."
      :page-size="8"
      :disabled="isResolvingSelected"
    />

  </div>
</template>

<script setup lang="ts">
import ConvenioService from '@/modules/convenios/services/ConvenioService'
import SearchableSelect from '@/modules/shared/components/SearchableSelect.vue'
import type { SelectOption } from '@/modules/shared/components/SearchableSelect.vue'
import type { ComboBoxConvenioMarcoDto } from '@/Types/ConvenioMarco/ComboBoxConvenioMarcoDto'
import { onMounted, ref, watch } from 'vue'

const props = defineProps<{
  modelValue: number | null
}>()

const emit = defineEmits<{
  (event: 'update:modelValue', value: number | null): void
}>()

const selectedOption = ref<SelectOption | null>(null)
const isResolvingSelected = ref(false)
const selectedId = ref<number | null>(props.modelValue)
let resolutionSequence = 0

const toSelectOption = (convenio: ComboBoxConvenioMarcoDto): SelectOption => ({
  id: convenio.id,
  label: convenio.titulo,
  description: convenio.numeroConvenio || undefined,
})

const loadConveniosMarcos = async (searchTerm: string, page: number, pageSize: number) => {
  const result = await ConvenioService.GetConveniosMarcosPaginado(page, pageSize, searchTerm)
  if (!result.exit) {
    throw new Error(result.errormessage || 'Error al cargar convenios marco')
  }

  return {
    options: result.data.map(toSelectOption),
    totalItems: result.totalItems,
    totalPages: result.totalPages,
    currentPage: result.currentPage,
  }
}

const resolveSelectedOption = async (id: number) => {
  const sequence = ++resolutionSequence
  isResolvingSelected.value = true

  try {
    const result = await ConvenioService.GetOpcionConvenioMarco(id)
    if (sequence === resolutionSequence && result.isSuccess && result.value) {
      selectedOption.value = toSelectOption(result.value)
    }
  } catch {
    if (sequence === resolutionSequence) {
      selectedOption.value = null
    }
  } finally {
    if (sequence === resolutionSequence) {
      isResolvingSelected.value = false
    }
  }
}

watch(selectedId, (newVal) => {
  if (newVal !== props.modelValue) {
    emit('update:modelValue', newVal)
  }
})

watch(
  () => props.modelValue,
  async (newVal) => {
    if (newVal === selectedId.value) return

    selectedId.value = newVal
    selectedOption.value = null
    resolutionSequence += 1
    isResolvingSelected.value = false

    if (newVal != null) await resolveSelectedOption(newVal)
  },
)

onMounted(() => {
  if (selectedId.value != null) {
    void resolveSelectedOption(selectedId.value)
  }
})
</script>
