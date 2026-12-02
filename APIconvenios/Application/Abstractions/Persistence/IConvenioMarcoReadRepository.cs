using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Domain.Entities;
using System.Linq.Expressions;

namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface IConvenioMarcoReadRepository : IFilterableReadRepository<ConvenioMarco>
    {
        Task<List<ComboBoxConvenioMarcoDto>> GetAllWithoutTracking();
        Task<List<ConvenioMarco>> GetUltimosConvenios(int cantidad);
        Task<PaginatedResult<List<ComboBoxConvenioMarcoDto>>> GetOpcionesPaginadas(
            int pagina,
            int cantidad,
            string? busqueda = null);
        Task<ComboBoxConvenioMarcoDto?> GetOpcion(int id);
        Task<InfoConvenioMarcoDto?> GetConvenioMarcosCompleto(int id);
        Task<Result<object?>> TitleConvenioExist(string Title);
        Task<Result<object?>> TitleConvenioExistForUpdate(string title, int id);
        Task<ConvenioMarco?> GetByidWithConvEspecifico(int id);
        Task<Result<object?>> NumeroConvenioExist(string numeroConvenio);
        Task<Result<object?>> NumeroConvenioExistForUpdate(string numeroConvenio, int id);
        Task<Result<object?>> EmpresaHasConvenioMarco(int empresaId, int? currentConvenioMarcoId = null);
    }
}
