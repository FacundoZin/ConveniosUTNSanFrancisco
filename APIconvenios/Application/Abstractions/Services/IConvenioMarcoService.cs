using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Archivo;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Application.Contracts.DTOs.Convenios;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IConvenioMarcoService
    {
        Task<Result<List<ComboBoxConvenioMarcoDto>>> GetAllConveniosMarcos();
        Task<Result<PaginatedResult<List<ComboBoxConvenioMarcoDto>>>> GetConveniosMarcosPaginado(
            int pagina,
            int cantidad,
            string? busqueda = null);
        Task<Result<ComboBoxConvenioMarcoDto?>> GetOpcionConvenioMarco(int id);
        Task<Result<InfoConvenioMarcoDto?>> ObtenerConvenioMarcoCompleto(int id);
        Task<Result<bool>> BorrarConvenioMarco(int id);
        Task<Result<bool>> ActualizarConvenioMarco(UpdateConvenioMarcoRequetsDto requetsDto);
        Task<Result<bool>> ReactivarConvenioMarco(int id, ReactivarConvenioMarcoDto dto);
        Task<Result<ConvenioCreated>> CargarConvenioMarco(CargarConvenioMarcoRequestDto requestDto);
        Task<Result<bool>> DesvincularEspecifico(int IdMarco, int IdEspecifico);
        Task<Result<bool>> DesvincularEmpresa(int IdMarco);
        Task<Result<List<viewArchivoDto>>> ObtenerArchivosDeConvenioMarco(int idConvenio);

        Task<Result<int>> GetIdByNumeroConvenio(string Numero);
    }
}
