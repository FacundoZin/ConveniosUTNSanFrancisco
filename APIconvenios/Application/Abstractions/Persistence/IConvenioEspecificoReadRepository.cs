using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Domain.Entities;
using System.Linq.Expressions;

namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface IConvenioEspecificoReadRepository : IFilterableReadRepository<ConvenioEspecifico>
    {
        Task<InfoConvenioEspeficoDto?> GetConvenioEspecificoCompleto(int id);
        Task<ConvenioEspecifico?> GetConvenioWithRelations(int id);
        Task<List<ComboBoxConvenioEspecificoDto>> GetAllWithoutTracking();
        Task<List<ConvenioEspecifico>> GetUltimosConvenios(int cantidad);

        Task<Result<object?>> TitleConvenioExist(string title);
        Task<Result<object?>> NumeroConvenioExist(string numeroConvenio);
        Task<Result<object?>> TitleConvenioExistForUpdate(string title, int id);
        Task<Result<object?>> NumeroConvenioExistForUpdate(string numeroConvenio, int id);

    }
}
