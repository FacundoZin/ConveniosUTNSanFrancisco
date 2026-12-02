import EmpresaService from '@/modules/empresas/services/EmpresaService'
import type { SearchableSelectPage } from '@/modules/shared/components/SearchableSelect.vue'

export const loadEmpresaSelectOptions = async (
  searchTerm: string,
  page: number,
  pageSize: number,
): Promise<SearchableSelectPage> => {
  const result = await EmpresaService.GetEmpresasPaginado(page, pageSize, searchTerm)
  if (!result.exit) {
    throw new Error(result.errormessage || 'Error al cargar empresas.')
  }

  return {
    options: result.data.map((empresa) => ({
      id: empresa.idEmpresa,
      label: empresa.nombreEmpresa,
    })),
    totalItems: result.totalItems,
    totalPages: result.totalPages,
    currentPage: result.currentPage,
  }
}
