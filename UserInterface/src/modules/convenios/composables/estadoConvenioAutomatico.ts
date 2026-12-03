import { computed, ref, watch, type ComputedRef, type WritableComputedRef } from 'vue'
import { EstadoConvenio } from '@/Types/Enums/Enums'

type DateValue = string | null | undefined

export function getEstadoConvenioSugerido(
  fechaFirma: DateValue,
  fechaFin: DateValue,
  fechaActual: string = getFechaActualLocal(),
): EstadoConvenio {
  if (!fechaFirma || fechaFirma > fechaActual) {
    return EstadoConvenio.Borrador
  }

  if (fechaFin && fechaFin <= fechaActual) {
    return EstadoConvenio.Finalizado
  }

  return EstadoConvenio.Vigente
}

export function useEstadoConvenioAutomatico(
  fechaFirma: ComputedRef<DateValue>,
  fechaFin: ComputedRef<DateValue>,
  estado: WritableComputedRef<EstadoConvenio>,
) {
  const esAutomatico = ref(true)
  const estadoSugerido = computed(() => getEstadoConvenioSugerido(fechaFirma.value, fechaFin.value))

  watch(
    [fechaFirma, fechaFin],
    () => {
      if (esAutomatico.value) {
        estado.value = estadoSugerido.value
      }
    },
    { immediate: true },
  )

  const marcarEstadoManual = () => {
    esAutomatico.value = false
  }

  const usarEstadoAutomatico = () => {
    esAutomatico.value = true
    estado.value = estadoSugerido.value
  }

  return {
    esAutomatico,
    marcarEstadoManual,
    usarEstadoAutomatico,
  }
}

function getFechaActualLocal(): string {
  const hoy = new Date()
  const mes = String(hoy.getMonth() + 1).padStart(2, '0')
  const dia = String(hoy.getDate()).padStart(2, '0')

  return `${hoy.getFullYear()}-${mes}-${dia}`
}
