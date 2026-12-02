using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Empresa;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IEmpresaService
    {
        Task<PaginatedResult<List<ComboBoxEmpresasDto>>> ListarEmpresasPaginado(
            int pagina,
            int cantidad,
            string? busqueda = null);
        Task<Result<int>> CrearEmpresa(InsertEmpresaDto dto);
        Task<Result<bool>> EditarEmpresa(int idEmpresa, EditEmpresaDto dto);
        Task<Result<List<ComboBoxEmpresasDto>>> ListarTodasLasEmpresas();
        Task<Result<EmpresaDto>> ObtenerEmpresaPorId(int id);
    }
}
