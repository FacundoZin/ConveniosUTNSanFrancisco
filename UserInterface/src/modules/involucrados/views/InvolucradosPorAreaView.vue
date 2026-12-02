<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import InvolucradoService from '@/modules/involucrados/services/InvolucradoService'
import type { InvolucradosDto } from '@/Types/Involucrados/InvolucradosByArea'
import { useAppToast } from '@/Services/toastService'

const toast = useAppToast()
const router = useRouter()

const loading = ref(false)
const areaSeleccionada = ref<number | null>(null)
const involucrados = ref<InvolucradosDto[]>([])
const cantidadTotal = ref<number | null>(null)
const busquedaRealizada = ref(false)
let searchRequestId = 0
const minimumLoadingDurationMs = 360

const areas = [
  { id: 1, nombre: 'Ingeniería Química', icono: 'bi-flask' },
  { id: 2, nombre: 'Ingeniería en Sistemas', icono: 'bi-laptop' },
  { id: 3, nombre: 'Ingeniería Electrónica', icono: 'bi-cpu' },
  { id: 4, nombre: 'Ingeniería Electromecánica', icono: 'bi-gear' },
  { id: 5, nombre: 'Tecnicatura en Programación', icono: 'bi-code-slash' },
  { id: 6, nombre: 'Materias Básicas', icono: 'bi-book' },
  { id: 7, nombre: 'SEU', icono: 'bi-people' },
  { id: 8, nombre: 'Vinculación Tecnológica', icono: 'bi-briefcase' },
]

const seleccionarArea = (id: number) => {
  if (areaSeleccionada.value === id) {
    searchRequestId += 1
    loading.value = false
    areaSeleccionada.value = null
    involucrados.value = []
    cantidadTotal.value = null
    busquedaRealizada.value = false
    return
  }
  areaSeleccionada.value = id
  void handleSearch(id)
}

const handleSearch = async (areaId: number) => {
  const requestId = ++searchRequestId
  const startedAt = performance.now()

  loading.value = true

  try {
    const result = await InvolucradoService.GetInvolucradosByArea(areaId)
    if (requestId !== searchRequestId) return

    await keepLoadingVisible(startedAt)
    if (requestId !== searchRequestId) return

    busquedaRealizada.value = true

    if (result.isSuccess) {
      involucrados.value = result.value.involucrados
      cantidadTotal.value = result.value.cantidad
    } else {
      involucrados.value = []
      cantidadTotal.value = null
      toast.error(result.error?.message || 'Error al obtener los involucrados')
    }
  } catch {
    if (requestId !== searchRequestId) return

    await keepLoadingVisible(startedAt)
    if (requestId !== searchRequestId) return

    busquedaRealizada.value = true
    involucrados.value = []
    cantidadTotal.value = null
    toast.error('Error al obtener los involucrados')
  } finally {
    if (requestId === searchRequestId) loading.value = false
  }
}

const keepLoadingVisible = async (startedAt: number) => {
  const remaining = minimumLoadingDurationMs - (performance.now() - startedAt)
  if (remaining > 0) {
    await new Promise<void>((resolve) => window.setTimeout(resolve, remaining))
  }
}

const handleVerConvenios = (id: number) => {
  router.push({ name: 'InvolucradoConvenios', params: { id } })
}
</script>

<template>
  <div class="container-fluid px-4 py-4">
    <div class="row mb-4">
      <div class="col-12">
        <h2 class="text-primary fw-bold mb-2">
          <i class="bi bi-people-fill me-2"></i>Involucrados por área
        </h2>
        <p class="text-muted mb-0">
          Seleccione un área para ver el listado de personas involucradas en convenios.
        </p>
      </div>
    </div>

    <!-- Selector de Áreas -->
    <div class="card border-0 shadow-sm rounded-4 mb-4">
      <div class="card-body p-4">
        <label class="form-label fw-semibold text-muted small text-uppercase mb-3">
          <i class="bi bi-funnel me-1"></i>Filtrar por área
        </label>
        <div class="d-flex flex-wrap gap-2">
          <button
            v-for="area in areas"
            :key="area.id"
            class="area-pill btn rounded-pill px-3 py-2 d-flex align-items-center gap-2 transition-all"
            :class="areaSeleccionada === area.id ? 'active' : ''"
            @click="seleccionarArea(area.id)"
          >
            <i :class="`bi ${area.icono}`"></i>
            <span class="fw-medium small">{{ area.nombre }}</span>
            <span
              v-if="areaSeleccionada === area.id"
              class="area-indicator-stage ms-1"
              aria-hidden="true"
            >
              <Transition name="area-indicator" appear>
                <span
                  v-if="loading"
                  key="loading"
                  class="spinner-border spinner-border-sm area-indicator-item"
                ></span>
                <i v-else key="selected" class="bi bi-check-circle-fill area-indicator-item"></i>
              </Transition>
            </span>
          </button>
        </div>
      </div>
    </div>

    <!-- Resultado Cantidad -->
    <Transition name="count-panel">
      <div
        v-if="cantidadTotal !== null || (loading && busquedaRealizada)"
        class="d-flex justify-content-end mb-4"
      >
        <div
          class="d-flex align-items-center bg-primary-subtle px-4 py-3 rounded-pill border border-primary-subtle shadow-sm"
        >
          <div class="me-3 text-primary">
            <i class="bi bi-person-lines-fill fs-3"></i>
          </div>
          <div>
            <h6 class="mb-0 text-primary small text-uppercase fw-semibold">Total Involucrados</h6>
            <div class="count-value-stage">
              <Transition name="count-value">
                <span
                  v-if="loading"
                  key="loading"
                  class="spinner-border spinner-border-sm text-primary"
                  aria-hidden="true"
                ></span>
                <h4 v-else key="count" class="mb-0 fw-bold text-dark">{{ cantidadTotal }}</h4>
              </Transition>
            </div>
          </div>
        </div>
      </div>
    </Transition>

    <!-- Resultados Tabla -->
    <Transition name="results-panel">
      <div v-if="busquedaRealizada || loading" class="results-panel" :aria-busy="loading">
        <div
          v-if="loading || involucrados.length > 0"
          class="card border-0 shadow-sm rounded-4 position-relative overflow-hidden"
        >
          <div class="card-body p-0">
            <div class="table-responsive">
              <table
                class="table table-hover align-middle mb-0 results-table"
                :class="{ 'results-table-refreshing': loading && involucrados.length > 0 }"
              >
                <thead class="bg-light">
                  <tr>
                    <th class="py-3 ps-4">Nombre Completo</th>
                    <th class="py-3">Email</th>
                    <th class="py-3">Teléfono</th>
                    <th class="py-3">Legajo</th>
                    <th class="py-3">Rol</th>
                    <th class="py-3 text-end pe-4">Acciones</th>
                  </tr>
                </thead>
                <tbody v-if="involucrados.length === 0">
                  <tr>
                    <td colspan="6" class="py-5">
                      <div
                        class="d-flex align-items-center justify-content-center gap-2 text-muted"
                        role="status"
                      >
                        <span
                          class="spinner-border spinner-border-sm text-primary"
                          aria-hidden="true"
                        ></span>
                        <span>Cargando involucrados…</span>
                      </div>
                    </td>
                  </tr>
                </tbody>
                <TransitionGroup v-else name="involucrado-row" tag="tbody" appear>
                  <tr v-for="involucrado in involucrados" :key="involucrado.id">
                    <td class="ps-4">
                      <div class="fw-bold text-dark">
                        {{ involucrado.nombre }} {{ involucrado.apellido }}
                      </div>
                    </td>
                    <td>
                      <span v-if="involucrado.email" class="text-muted">
                        {{ involucrado.email }}
                      </span>
                      <span v-else class="text-muted fst-italic">No especificado</span>
                    </td>
                    <td>
                      <span v-if="involucrado.telefono">
                        {{ involucrado.telefono }}
                      </span>
                      <span v-else class="text-muted fst-italic">-</span>
                    </td>
                    <td>
                      <span v-if="involucrado.legajo" class="badge bg-light text-dark border">
                        {{ involucrado.legajo }}
                      </span>
                      <span v-else class="text-muted fst-italic small">N/A</span>
                    </td>
                    <td>
                      <span
                        class="badge bg-primary-subtle text-primary border border-primary-subtle rounded-pill"
                      >
                        {{ involucrado.rolInvolucrado }}
                      </span>
                    </td>
                    <td class="text-end pe-4">
                      <button
                        class="btn btn-sm btn-outline-primary rounded-pill px-3"
                        @click="handleVerConvenios(involucrado.id)"
                        title="Ver convenios"
                      >
                        <i class="bi bi-eye me-1"></i>
                        Ver convenios
                      </button>
                    </td>
                  </tr>
                </TransitionGroup>
              </table>
            </div>
          </div>
          <Transition name="results-refresh">
            <div
              v-if="loading && involucrados.length > 0"
              class="results-refresh-overlay"
              role="status"
            >
              <span class="spinner-border text-primary" aria-hidden="true"></span>
              <span>Actualizando involucrados…</span>
            </div>
          </Transition>
        </div>

        <div v-else-if="!loading" class="text-center py-5 text-muted">
          <i class="bi bi-inbox fs-1 d-block mb-3 opacity-50"></i>
          <h5>No se encontraron resultados</h5>
          <p>No hay involucrados registrados para el área seleccionada.</p>
        </div>
      </div>
    </Transition>
  </div>
</template>

<style scoped>
.area-pill {
  color: #6c757d;
  background: #f8f9fa;
  border: 2px solid #e9ecef;
  transition: all 0.28s ease;
}

.area-pill:hover {
  color: var(--bs-primary);
  background: var(--bs-primary-bg-subtle);
  border-color: var(--bs-primary-border-subtle);
  transform: translateY(-1px);
}

.area-pill.active {
  color: #fff;
  background: var(--bs-primary);
  border-color: var(--bs-primary);
  box-shadow: 0 2px 8px rgba(13, 110, 253, 0.3);
}

.area-indicator-stage {
  display: inline-grid;
  width: 1rem;
  height: 1rem;
  flex: 0 0 1rem;
  place-items: center;
}

.area-indicator-stage > * {
  grid-area: 1 / 1;
  margin: 0;
}

.area-indicator-item.bi::before {
  vertical-align: 0;
}

.count-value-stage {
  display: grid;
  min-height: 1.5rem;
  grid-template-columns: max-content;
  align-items: center;
}

.count-value-stage > * {
  grid-area: 1 / 1;
  margin: 0;
}

.results-table {
  transition: opacity 320ms ease-in-out;
}

.results-table-refreshing {
  opacity: 0.42;
}

.results-refresh-overlay {
  position: absolute;
  z-index: 1;
  inset: 0;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 0.75rem;
  color: var(--bs-primary);
  background: rgb(255 255 255 / 78%);
  backdrop-filter: blur(2px);
}

.results-panel-enter-active,
.results-panel-leave-active {
  transition:
    opacity 280ms ease,
    transform 280ms ease;
}

.results-panel-enter-from,
.results-panel-leave-to {
  opacity: 0;
  transform: translateY(0.5rem);
}

.results-refresh-enter-active,
.results-refresh-leave-active {
  transition: opacity 280ms ease;
}

.results-refresh-enter-from,
.results-refresh-leave-to {
  opacity: 0;
}

.area-indicator-enter-active,
.area-indicator-leave-active {
  transition:
    opacity 280ms ease,
    transform 280ms ease;
}

.area-indicator-enter-from,
.area-indicator-leave-to {
  opacity: 0;
  transform: scale(0.8);
}

.count-panel-enter-active,
.count-panel-leave-active,
.count-value-enter-active,
.count-value-leave-active {
  transition: opacity 280ms ease;
}

.count-panel-enter-from,
.count-panel-leave-to,
.count-value-enter-from,
.count-value-leave-to {
  opacity: 0;
}

.involucrado-row-enter-active,
.involucrado-row-appear-active {
  transition:
    opacity 420ms ease-in-out,
    transform 420ms ease-in-out;
}

.involucrado-row-enter-from,
.involucrado-row-appear-from {
  opacity: 0;
  transform: translateY(0.35rem);
}

@media (prefers-reduced-motion: reduce) {
  .results-table,
  .results-panel-enter-active,
  .results-panel-leave-active,
  .results-refresh-enter-active,
  .results-refresh-leave-active,
  .area-indicator-enter-active,
  .area-indicator-leave-active,
  .count-panel-enter-active,
  .count-panel-leave-active,
  .count-value-enter-active,
  .count-value-leave-active,
  .involucrado-row-enter-active,
  .involucrado-row-appear-active {
    transition: none;
  }
}
</style>
