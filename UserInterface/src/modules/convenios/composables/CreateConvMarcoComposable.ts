import ConvenioService from '@/modules/convenios/services/ConvenioService'
import {
  createRequestConvMarc,
  type CargarConvenioMarcoRequestDto,
} from '@/Types/ConvenioMarco/CreateConvenioMarco'
import type { InsertEmpresaDto } from '@/Types/Empresa/InsertEmpresa'
import type { ConvenioCreated } from '@/Types/ViewModels/ViewModels'
import { isAxiosError } from 'axios'
import { getErrorMessage } from '@/Services/apiBaseService'
import { computed, ref, watch, type Ref } from 'vue'

// Define el tipo de retorno para que TypeScript sepa qué devuelve el composable
interface CreateConvenioMarcoComposable {
  IsLoading: Ref<boolean>
  ConvenioMarcoRequest: Ref<CargarConvenioMarcoRequestDto>
  errorMensaje: Ref<string | null>
  cargarNuevaEmpresa: Ref<boolean>
  ConvenioCreado: Ref<ConvenioCreated | null>
  empresaForm: Ref<InsertEmpresaDto> // Es un computed, pero se trata como Ref en el retorno
  selectedEmpresaId: Ref<number | null>
  submitForm: () => Promise<ConvenioCreated | null>
  resetForm: () => void
}

export function useCreateConvMarcoComposable(): CreateConvenioMarcoComposable {
  // --- ESTADO REACTIVO ---
  const IsLoading = ref(false)
  const ConvenioMarcoRequest = ref<CargarConvenioMarcoRequestDto>(createRequestConvMarc())
  const errorMensaje = ref<string | null>(null)
  const cargarNuevaEmpresa = ref(false)
  const selectedEmpresaId = ref<number | null>(null)
  const ConvenioCreado = ref<ConvenioCreated | null>(null)

  // --- COMPUTED PROPERTY ---
  const empresaForm = computed<InsertEmpresaDto>({
    get() {
      return (
        ConvenioMarcoRequest.value.insertEmpresaDto ?? {
          id: null,
          nombre: '',
          razonSocial: '',
          cuit: '',
          direccion: '',
          telefono: '',
          email: '',
        }
      )
    },
    set(value) {
      const allEmpty =
        !value.id &&
        (
          [
            'nombre',
            'razonSocial',
            'cuit',
            'direccion',
            'telefono',
            'email',
          ] as (keyof InsertEmpresaDto)[]
        ).every((key) => !value[key] || value[key] === '')

      if (allEmpty) {
        ConvenioMarcoRequest.value.insertEmpresaDto = null
      } else {
        // Clonamos el objeto para que Vue detecte la actualización
        ConvenioMarcoRequest.value.insertEmpresaDto = { ...value }
      }
    },
  })

  const submitForm = async (): Promise<ConvenioCreated | null> => {
    IsLoading.value = true
    errorMensaje.value = null
    try {
      console.log('Payload enviado al backend:', JSON.stringify(ConvenioMarcoRequest.value, null, 2))
      const result = await ConvenioService.CreateConvenioMarco(ConvenioMarcoRequest.value)
      if (!result.isSuccess) {
        IsLoading.value = false
        errorMensaje.value = result.error.message
        return null
      }
      IsLoading.value = false
      return result.value
    } catch (error) {
      IsLoading.value = false
      errorMensaje.value = isAxiosError(error)
        ? getErrorMessage(error)
        : 'Ocurrió un error al cargar el convenio'
      console.error('Error al cargar el convenio:', error)
      return null
    }
  }

  const resetForm = () => {
    ConvenioMarcoRequest.value = createRequestConvMarc()
    cargarNuevaEmpresa.value = false
    selectedEmpresaId.value = null
  }

  watch(cargarNuevaEmpresa, (nuevoValor) => {
    if (nuevoValor) {
      selectedEmpresaId.value = null
      // Siempre reiniciamos el DTO para una nueva empresa, asegurando que el ID sea null
      ConvenioMarcoRequest.value.insertEmpresaDto = {
        id: null,
        nombre: '',
        razonSocial: '',
        cuit: '',
        direccion: '',
        telefono: '',
        email: '',
      }
    } else {
      // Si se desmarca "Cargar nueva empresa", limpiamos el DTO si no hay empresa seleccionada
      if (!selectedEmpresaId.value) {
        ConvenioMarcoRequest.value.insertEmpresaDto = null
      }
    }
  })

  watch(selectedEmpresaId, (newId) => {
    if (newId) {

      ConvenioMarcoRequest.value.insertEmpresaDto = {
        id: newId,
        nombre: null,
        razonSocial: null,
        cuit: null,
        direccion: null,
        telefono: null,
        email: null
      }
    } else if (!cargarNuevaEmpresa.value) {
       ConvenioMarcoRequest.value.insertEmpresaDto = null
    }
  })

  return {
    IsLoading,
    ConvenioMarcoRequest,
    errorMensaje,
    cargarNuevaEmpresa,
    ConvenioCreado,
    empresaForm,
    selectedEmpresaId,
    submitForm,
    resetForm,
  }
}
