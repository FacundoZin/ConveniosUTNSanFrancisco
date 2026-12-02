<template>
  <div class="searchable-select-container position-relative w-100" ref="containerRef">
    <div
      class="input-group searchable-select-control"
      :class="{ 'is-invalid': isInvalid || ariaInvalid }"
    >
      <span
        class="input-group-text bg-body"
        aria-hidden="true"
        @click="searchInputRef?.focus()"
      >
        <i class="bi bi-search text-secondary"></i>
      </span>
      <input
        :id="controlId"
        ref="searchInputRef"
        type="text"
        class="form-control searchable-select-input border-start-0 ps-0"
        :class="{ 'is-invalid': isInvalid || ariaInvalid }"
        :disabled="disabled"
        :value="inputValue"
        :placeholder="isOpen ? searchPlaceholder : placeholder"
        :aria-label="searchLabel"
        role="combobox"
        aria-autocomplete="list"
        aria-haspopup="listbox"
        :aria-expanded="isOpen"
        :aria-controls="listboxId"
        :aria-activedescendant="activeOptionId"
        :aria-invalid="isInvalid || ariaInvalid ? 'true' : undefined"
        :aria-describedby="ariaDescribedby"
        @focus="openDropdown"
        @click="openDropdown"
        @input="handleSearchInput"
        @keydown="handleSearchKeydown"
      />
      <button
        v-if="isOpen && searchTerm"
        type="button"
        class="btn btn-outline-secondary border-start-0"
        aria-label="Limpiar búsqueda"
        @click="clearSearch"
      >
        <i class="bi bi-x-lg" aria-hidden="true"></i>
      </button>
    </div>

    <Transition name="searchable-select-dropdown">
      <div
        v-show="isOpen"
        class="searchable-select-panel w-100 shadow-sm p-2"
        @click.stop
      >
        <div v-if="isLoading" class="searchable-select-state text-muted" role="status">
          <span class="spinner-border spinner-border-sm text-primary" aria-hidden="true"></span>
          <span>Cargando opciones...</span>
        </div>
        <div v-else-if="errorMessage" class="searchable-select-state text-danger" role="alert">
          <span>{{ errorMessage }}</span>
          <button
            v-if="loadOptions"
            type="button"
            class="btn btn-sm btn-outline-primary"
            @click="loadCurrentPage(searchTerm, currentPage)"
          >
            Reintentar
          </button>
        </div>
        <div
          v-else-if="filteredOptions.length === 0"
          class="searchable-select-empty-state"
          role="status"
        >
          <span class="searchable-select-empty-icon" aria-hidden="true">
            <i :class="searchTerm.trim() ? 'bi bi-search' : 'bi bi-inbox'"></i>
          </span>
          <div>
            <p class="searchable-select-empty-title mb-1">
              {{ searchTerm.trim() ? 'No encontramos coincidencias' : emptyMessage }}
            </p>
            <p class="searchable-select-empty-description mb-0">
              {{
                searchTerm.trim()
                  ? 'Probá con otro nombre o palabra clave.'
                  : 'Cuando haya opciones, aparecerán aquí para que puedas elegir.'
              }}
            </p>
          </div>
        </div>

        <div
          class="searchable-select-options"
          v-show="!isLoading && !errorMessage && filteredOptions.length > 0"
        >
          <TransitionGroup
            name="searchable-select-page"
            tag="ul"
            :id="listboxId"
            class="list-unstyled mb-0"
            role="listbox"
            :aria-label="placeholder"
            :aria-busy="isLoading"
          >
            <li
              v-for="(option, index) in filteredOptions"
              :key="option.id"
              :id="optionId(index)"
              class="searchable-select-option d-flex align-items-center justify-content-between gap-2 rounded px-2 py-2 small"
              :class="{
                'is-selected': option.id === modelValue,
                'is-active': index === activeOptionIndex,
              }"
              role="option"
              :aria-selected="option.id === modelValue"
              @mousemove="activeOptionIndex = index"
              @click="selectOption(option)"
            >
              <span class="d-flex flex-column text-truncate">
                <span class="text-truncate">{{ option.label }}</span>
                <small v-if="option.description" class="text-muted text-truncate">
                  {{ option.description }}
                </small>
              </span>
              <i
                v-if="option.id === modelValue"
                class="bi bi-check2 text-primary flex-shrink-0"
                aria-hidden="true"
              ></i>
            </li>
          </TransitionGroup>
        </div>

        <div v-if="loadOptions && totalItems > 0" class="searchable-select-footer border-top mt-2 pt-2">
          <span class="small text-muted" aria-live="polite">{{ resultsSummary }}</span>
          <div v-if="totalPages > 1" class="d-flex align-items-center gap-2">
            <button
              type="button"
              class="btn btn-sm btn-outline-primary"
              :disabled="isLoading || currentPage <= 1"
              aria-label="Página anterior"
              @click="changePage(currentPage - 1)"
            >
              <i class="bi bi-chevron-left" aria-hidden="true"></i>
              <span class="d-none d-sm-inline">Anterior</span>
            </button>
            <span class="small text-nowrap" aria-live="polite">
              {{ currentPage }} de {{ totalPages }}
            </span>
            <button
              type="button"
              class="btn btn-sm btn-outline-primary"
              :disabled="isLoading || currentPage >= totalPages"
              aria-label="Página siguiente"
              @click="changePage(currentPage + 1)"
            >
              <span class="d-none d-sm-inline">Siguiente</span>
              <i class="bi bi-chevron-right" aria-hidden="true"></i>
            </button>
          </div>
        </div>
      </div>
    </Transition>

    <span class="visually-hidden" role="status" aria-live="polite">{{ liveMessage }}</span>
  </div>
</template>

<script setup lang="ts">
import { computed, nextTick, onBeforeUnmount, onMounted, ref, watch } from 'vue'

export interface SelectOption {
  id: number | string
  label: string
  description?: string
}

export interface SearchableSelectPage {
  options: SelectOption[]
  totalItems: number
  totalPages: number
  currentPage: number
}

export type SearchableSelectLoader = (
  searchTerm: string,
  page: number,
  pageSize: number,
) => Promise<SearchableSelectPage>

let nextControlId = 0

const props = withDefaults(
  defineProps<{
    options?: SelectOption[]
    loadOptions?: SearchableSelectLoader
    selectedOption?: SelectOption | null
    modelValue: number | string | null
    id?: string
    placeholder?: string
    searchPlaceholder?: string
    searchLabel?: string
    emptyMessage?: string
    pageSize?: number
    debounceMs?: number
    disabled?: boolean
    isInvalid?: boolean
    ariaInvalid?: boolean
    ariaDescribedby?: string
  }>(),
  {
    options: () => [],
    selectedOption: null,
    placeholder: 'Seleccionar...',
    searchPlaceholder: 'Buscar...',
    searchLabel: 'Buscar opciones',
    emptyMessage: 'Todavía no hay opciones disponibles.',
    pageSize: 8,
    debounceMs: 250,
    disabled: false,
    isInvalid: false,
    ariaInvalid: false,
    ariaDescribedby: undefined,
  },
)

const emit = defineEmits<{
  (e: 'update:modelValue', value: number | string | null): void
}>()

const isOpen = ref(false)
const searchTerm = ref('')
const containerRef = ref<HTMLElement | null>(null)
const searchInputRef = ref<HTMLInputElement | null>(null)
const currentPage = ref(1)
const pageOptions = ref<SelectOption[]>([])
const totalItems = ref(0)
const totalPages = ref(0)
const isLoading = ref(false)
const errorMessage = ref('')
const activeOptionIndex = ref(-1)
const selectedOptionCache = ref<SelectOption | null>(null)
let requestSequence = 0

const controlId = computed(() => props.id || `searchable-select-${++nextControlId}`)
const listboxId = computed(() => `${controlId.value}-options`)

const selectedOption = computed(() => {
  const availableOptions = props.loadOptions ? pageOptions.value : props.options
  const matchingOption = availableOptions.find((option) => option.id === props.modelValue)
  if (matchingOption) return matchingOption

  if (props.selectedOption?.id === props.modelValue) return props.selectedOption
  if (selectedOptionCache.value?.id === props.modelValue) return selectedOptionCache.value
  return null
})

const inputValue = computed(() =>
  isOpen.value ? searchTerm.value : (selectedOption.value?.label ?? ''),
)

const filteredOptions = computed(() => {
  if (props.loadOptions) return pageOptions.value

  const term = searchTerm.value.trim().toLocaleLowerCase()
  if (!term) return props.options
  return props.options.filter((option) => option.label.toLocaleLowerCase().includes(term))
})

const activeOptionId = computed(() =>
  activeOptionIndex.value >= 0 && activeOptionIndex.value < filteredOptions.value.length
    ? optionId(activeOptionIndex.value)
    : undefined,
)

const resultsSummary = computed(() => {
  if (totalItems.value === 0) return '0 resultados'
  const firstResult = (currentPage.value - 1) * props.pageSize + 1
  const lastResult = Math.min(currentPage.value * props.pageSize, totalItems.value)
  return `${firstResult}–${lastResult} de ${totalItems.value} resultados`
})

const liveMessage = computed(() => {
  if (isLoading.value) return 'Cargando opciones.'
  if (errorMessage.value) return errorMessage.value
  if (props.loadOptions && totalItems.value > 0) return `${totalItems.value} resultados disponibles.`
  if (filteredOptions.value.length === 0) return 'No se encontraron opciones.'
  return ''
})

const optionId = (index: number) => `${listboxId.value}-option-${index}`

const loadCurrentPage = async (term: string, page: number) => {
  if (!props.loadOptions) return

  const sequence = ++requestSequence
  isLoading.value = true
  errorMessage.value = ''
  activeOptionIndex.value = -1

  try {
    const result = await props.loadOptions(term.trim(), page, props.pageSize)
    if (sequence !== requestSequence || !isOpen.value) return

    pageOptions.value = result.options
    totalItems.value = result.totalItems
    totalPages.value = result.totalPages
    currentPage.value = result.currentPage || page

    const selected = result.options.find((option) => option.id === props.modelValue)
    if (selected) selectedOptionCache.value = selected
  } catch {
    if (sequence === requestSequence) {
      pageOptions.value = []
      totalItems.value = 0
      totalPages.value = 0
      errorMessage.value = 'No se pudieron cargar las opciones.'
    }
  } finally {
    if (sequence === requestSequence) isLoading.value = false
  }
}

const openDropdown = () => {
  if (props.disabled || isOpen.value) return

  isOpen.value = true
  searchTerm.value = ''
  currentPage.value = 1
  void loadCurrentPage('', 1)
}

const closeDropdown = (restoreFocus = false) => {
  isOpen.value = false
  requestSequence += 1
  isLoading.value = false
  searchTerm.value = ''
  currentPage.value = 1
  activeOptionIndex.value = -1

  if (restoreFocus) nextTick(() => searchInputRef.value?.focus())
}

const selectOption = (option: SelectOption) => {
  selectedOptionCache.value = option
  emit('update:modelValue', option.id)
  closeDropdown()
}

const handleSearchInput = (event: Event) => {
  const input = event.target as HTMLInputElement
  if (!isOpen.value) {
    isOpen.value = true
    currentPage.value = 1
  }

  searchTerm.value = input.value
  if (props.loadOptions) isLoading.value = true
}

const clearSearch = () => {
  searchTerm.value = ''
  searchInputRef.value?.focus()
}

const changePage = (page: number) => {
  if (isLoading.value || page < 1 || page > totalPages.value) return
  isLoading.value = true
  currentPage.value = page
}

const handleSearchKeydown = (event: KeyboardEvent) => {
  if (
    !isOpen.value &&
    event.key.length === 1 &&
    !event.ctrlKey &&
    !event.metaKey &&
    !event.altKey
  ) {
    event.preventDefault()
    isOpen.value = true
    currentPage.value = 1
    searchTerm.value = event.key
    if (props.loadOptions) isLoading.value = true
    return
  }

  if (!isOpen.value && ['ArrowDown', 'Enter', ' '].includes(event.key)) {
    event.preventDefault()
    openDropdown()
    return
  }

  if (event.key === 'ArrowDown' && filteredOptions.value.length > 0) {
    event.preventDefault()
    activeOptionIndex.value =
      activeOptionIndex.value >= filteredOptions.value.length - 1
        ? 0
        : activeOptionIndex.value + 1
  } else if (event.key === 'ArrowUp' && filteredOptions.value.length > 0) {
    event.preventDefault()
    activeOptionIndex.value =
      activeOptionIndex.value <= 0
        ? filteredOptions.value.length - 1
        : activeOptionIndex.value - 1
  } else if (
    event.key === 'Enter' &&
    activeOptionIndex.value >= 0 &&
    filteredOptions.value[activeOptionIndex.value]
  ) {
    event.preventDefault()
    selectOption(filteredOptions.value[activeOptionIndex.value])
  } else if (event.key === 'Escape') {
    event.preventDefault()
    closeDropdown(true)
  }
}

const handleClickOutside = (event: MouseEvent) => {
  if (containerRef.value && !containerRef.value.contains(event.target as Node)) {
    closeDropdown()
  }
}

watch(searchTerm, () => {
  currentPage.value = 1
})

watch([searchTerm, currentPage], ([term, page], [previousTerm], onCleanup) => {
  if (!isOpen.value || !props.loadOptions) return

  const delay = term === previousTerm ? 0 : props.debounceMs
  const timeout = window.setTimeout(() => void loadCurrentPage(term, page), delay)
  onCleanup(() => window.clearTimeout(timeout))
})

watch(
  () => [props.modelValue, props.selectedOption] as const,
  ([value, selected]) => {
    if (value == null) {
      selectedOptionCache.value = null
      return
    }

    if (selected?.id === value) {
      selectedOptionCache.value = selected
      return
    }

    const availableOption = [...pageOptions.value, ...props.options].find(
      (option) => option.id === value,
    )
    if (availableOption) selectedOptionCache.value = availableOption
    else if (selectedOptionCache.value?.id !== value) selectedOptionCache.value = null
  },
  { immediate: true },
)

watch(filteredOptions, () => {
  activeOptionIndex.value = -1
})

watch(activeOptionIndex, async (index) => {
  if (index < 0) return

  await nextTick()
  document.getElementById(optionId(index))?.scrollIntoView({ block: 'nearest' })
})

onMounted(() => {
  document.addEventListener('click', handleClickOutside)
})

onBeforeUnmount(() => {
  requestSequence += 1
  document.removeEventListener('click', handleClickOutside)
})
</script>

<style scoped>
.searchable-select-control {
  min-height: 44px;
  border-radius: var(--bs-border-radius);
  transition: box-shadow 0.15s ease;
}

.searchable-select-control .input-group-text,
.searchable-select-input,
.searchable-select-control .btn {
  min-height: 44px;
}

.searchable-select-control .input-group-text {
  cursor: text;
  border-right: 0;
}

.searchable-select-control .btn {
  min-width: 44px;
  border-left: 0;
}

.searchable-select-input {
  background-image: none;
}

.searchable-select-control:focus-within {
  box-shadow: 0 0 0 0.25rem rgba(var(--bs-primary-rgb), 0.25);
}

.searchable-select-control:focus-within .input-group-text,
.searchable-select-control:focus-within .form-control,
.searchable-select-control:focus-within .btn {
  border-color: var(--bs-primary);
}

.searchable-select-control .searchable-select-input:focus {
  border-color: var(--bs-primary);
  box-shadow: none;
  z-index: 3;
}

.searchable-select-control.is-invalid:focus-within {
  box-shadow: 0 0 0 0.25rem rgba(var(--bs-danger-rgb), 0.25);
}

.searchable-select-control.is-invalid .input-group-text,
.searchable-select-control.is-invalid .form-control,
.searchable-select-control.is-invalid .btn {
  border-color: var(--bs-form-invalid-border-color);
}

.searchable-select-panel {
  position: absolute;
  bottom: calc(100% + 0.375rem);
  left: 0;
  z-index: 1060;
  max-height: min(340px, calc(100vh - 1rem));
  display: flex;
  flex-direction: column;
  overflow: hidden;
  background-color: var(--bs-body-bg);
  border: 1px solid var(--bs-border-color);
  border-radius: var(--bs-border-radius);
}

.searchable-select-options {
  flex: 1 1 auto;
  overflow-y: auto;
  min-height: 0;
}

.searchable-select-option {
  min-height: 44px;
  cursor: pointer;
  color: var(--bs-body-color);
}

.searchable-select-option:hover,
.searchable-select-option.is-active {
  background-color: var(--bs-tertiary-bg);
}

.searchable-select-option.is-selected {
  color: var(--bs-primary-text-emphasis);
  background-color: var(--bs-primary-bg-subtle);
}

.searchable-select-option:focus-visible {
  outline: 2px solid var(--bs-primary);
  outline-offset: -2px;
}

.searchable-select-state {
  min-height: 72px;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 0.75rem;
  text-align: center;
  font-size: 0.875rem;
}

.searchable-select-state .btn {
  min-height: 44px;
}

.searchable-select-empty-state {
  display: flex;
  align-items: center;
  gap: 0.65rem;
  padding: 0.375rem;
}

.searchable-select-empty-icon {
  width: 2rem;
  height: 2rem;
  display: grid;
  place-items: center;
  flex: 0 0 auto;
  border-radius: 50%;
  color: var(--bs-primary);
  background-color: var(--bs-primary-bg-subtle);
}

.searchable-select-empty-title {
  color: var(--bs-body-color);
  font-size: 0.8125rem;
  font-weight: 600;
}

.searchable-select-empty-description {
  color: var(--bs-secondary-color);
  font-size: 0.75rem;
  line-height: 1.35;
}

.searchable-select-footer {
  min-height: 44px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.5rem;
}

.searchable-select-footer .btn {
  min-width: 44px;
  min-height: 44px;
}

.searchable-select-dropdown-enter-active,
.searchable-select-dropdown-leave-active {
  transition:
    opacity 0.14s ease,
    transform 0.14s ease;
}

.searchable-select-dropdown-enter-from,
.searchable-select-dropdown-leave-to {
  opacity: 0;
  transform: translateY(6px);
}

.searchable-select-page-enter-active {
  transition:
    opacity 0.16s ease,
    transform 0.16s ease;
}

.searchable-select-page-enter-from {
  opacity: 0;
  transform: translateY(4px);
}

@media (prefers-reduced-motion: reduce) {
  .searchable-select-control,
  .searchable-select-dropdown-enter-active,
  .searchable-select-dropdown-leave-active,
  .searchable-select-page-enter-active {
    transition: none;
  }

  .searchable-select-panel,
  .searchable-select-option {
    scroll-behavior: auto;
  }
}
</style>
