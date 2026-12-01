import EmpresaService from '@/modules/empresas/services/EmpresaService';
import ConvenioService from '@/modules/convenios/services/ConvenioService'
import { areasList, type Area } from '@/Types/AreasInvolucradas/AreasInvolucradas'
import {
  createRequestConvEspecifico,
  type CargarConvenioEspecificoRequestDto,
} from '@/Types/ConvenioEspecifico/CreateConvenioEspecifico'

import type { ComboBoxEmpresasDto } from '@/Types/Empresa/ComboBoxEmpresaDto'
import type { InsertEmpresaDto } from '@/Types/Empresa/InsertEmpresa'
import type { InsertInvolucradosDto } from '@/Types/Involucrados/InsertInvolucrados'
import type { ConvenioCreated } from '@/Types/ViewModels/ViewModels'
import { isAxiosError } from 'axios'
import { getErrorMessage } from '@/Services/apiBaseService'
import { onMounted, ref, type Ref, watch } from 'vue'
import { useRoute } from 'vue-router'

interface CreateConvenioEspecificoComposable {
  IsLoading: Ref<boolean>
  ConvenioEspecificoRequest: Ref<CargarConvenioEspecificoRequestDto>
  errorMensaje: Ref<string | null>
  empresas: Ref<ComboBoxEmpresasDto[]>
  Carreras: Area[]
  cargarNuevaEmpresa: Ref<boolean>
  ConvenioCreado: Ref<ConvenioCreated | null>
  empresaForm: Ref<InsertEmpresaDto>
  involucradosForm: Ref<InsertInvolucradosDto[]>
  getEmpresas: () => Promise<void>
  submitForm: () => Promise<ConvenioCreated | null>
  resetForm: () => void
}

export function useCreateConvEspComposable(
  empresaIdInicial?: number | null,
): CreateConvenioEspecificoComposable {
  const route = useRoute()
  const IsLoading = ref(false)
  const ConvenioEspecificoRequest = ref<CargarConvenioEspecificoRequestDto>(
    createRequestConvEspecifico(),
  )

  const initMarcoFromRoute = () => {
    const raw = (route.params as Record<string, unknown>).id ?? (route.query as Record<string, unknown>).marcoId
    const val = Array.isArray(raw) ? raw[0] : raw
    const parsed = val != null ? parseInt(String(val), 10) : NaN
    if (!isNaN(parsed) && parsed > 0) {
      ConvenioEspecificoRequest.value.idConvenioMarco = parsed
    }
  }
  const errorMensaje = ref<string | null>(null)
  const empresas = ref<ComboBoxEmpresasDto[]>([])
  const cargarNuevaEmpresa = ref(false)
  const ConvenioCreado = ref<ConvenioCreated | null>(null)
  const Carreras: Area[] = areasList

  const empresaForm = ref<InsertEmpresaDto>({
    id: null,
    nombre: null,
    razonSocial: null,
    cuit: null,
    direccion: null,
    telefono: null,
    email: null,
  })

  const involucradosForm = ref<InsertInvolucradosDto[]>([])

  // Watchers para sincronizar los formularios locales con el request principal

  watch(
    empresaForm,
    (newValue: InsertEmpresaDto) => {
      if (Object.values(newValue).some((v) => v !== '' && v != null)) {
        ConvenioEspecificoRequest.value.insertEmpresaDto = { ...newValue }
      } else {
        ConvenioEspecificoRequest.value.insertEmpresaDto = null
      }
    },
    { deep: true },
  )

  watch(
    involucradosForm,
    (newValue: InsertInvolucradosDto[]) => {
      if (newValue && newValue.length > 0) {
        ConvenioEspecificoRequest.value.insertInvolucradosDto = newValue
      } else {
        ConvenioEspecificoRequest.value.insertInvolucradosDto = null
      }
    },
    { deep: true },
  )

  const getEmpresas = async () => {
    try {
      const response = await EmpresaService.GetEmpresas()
      if (response) empresas.value = response
    } catch (err) {
      console.error('Error al obtener empresas', err)
    }
  }

  const submitForm = async (): Promise<ConvenioCreated | null> => {
    IsLoading.value = true
    errorMensaje.value = null
    try {
      const result = await ConvenioService.CreateConvenioEspecifico(ConvenioEspecificoRequest.value)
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
      console.error('Error al cargar el convenio específico:', error)
      return null
    }
  }

  const resetForm = () => {
    ConvenioEspecificoRequest.value = createRequestConvEspecifico()
    initMarcoFromRoute()
    cargarNuevaEmpresa.value = false
    
    // Resetear formularios locales
    empresaForm.value = {
      id: empresaIdInicial ?? null,
      nombre: null,
      razonSocial: null,
      cuit: null,
      direccion: null,
      telefono: null,
      email: null,
    }
    involucradosForm.value = []
  }

  onMounted(async () => {
    IsLoading.value = true
    initMarcoFromRoute()
    await getEmpresas()
    if (empresaIdInicial != null) {
      empresaForm.value.id = empresaIdInicial
    }
    IsLoading.value = false
  })

  watch(
    () => route.params.id,
    () => initMarcoFromRoute(),
  )

  watch(
    () => (route.query as Record<string, unknown>).marcoId,
    () => initMarcoFromRoute(),
  )

  return {
    IsLoading,
    ConvenioEspecificoRequest,
    errorMensaje,
    empresas,
    Carreras,
    cargarNuevaEmpresa,
    ConvenioCreado,
    empresaForm,
    involucradosForm,
    getEmpresas,
    submitForm,
    resetForm,
  }
}
