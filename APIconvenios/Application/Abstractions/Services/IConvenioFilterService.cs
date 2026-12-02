using APIconvenios.Application.Common;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IConvenioFilterService
    {
        Task<Result<object>> ListarConvenios(ConvenioQueryObject queryObject);
    }
}
