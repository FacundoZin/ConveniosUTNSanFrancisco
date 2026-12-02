using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IValidateConveniosService
    {
        Task<Result<object?>> ValidateCargaConvenioMarco(CargarConvenioMarcoRequestDto _Dto);
        Task<Result<object?>> ValidateCargaConvenioEspecifico(CargarConvenioEspecificoRequestDto _Dto);
        Task<Result<object?>> ValidateUpdateConvenioMarco(UpdateConvenioMarcoRequetsDto _Dto);
        Task<Result<object?>> ValidateUpdateConvenioEspecifico(UpdateConvenioEspecificoRequestDto _Dto);
    }
}
