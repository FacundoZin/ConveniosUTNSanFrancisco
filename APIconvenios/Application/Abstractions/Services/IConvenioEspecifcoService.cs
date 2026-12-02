using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Archivo;
using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Contracts.DTOs.Involucrados;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IConvenioEspecifcoService
    {
        Task<Result<List<ComboBoxConvenioEspecificoDto>>> GetAllConveniosEspecificos();
        Task<Result<ConvenioCreated>> CreateConvenioEspecifico(CargarConvenioEspecificoRequestDto Dto);
        Task<Result<object?>> DeleteConvenioEspecifico(int id);
        Task<Result<InfoConvenioEspeficoDto>> ObtenerConvenioEspecificoCompleto(int id);
        Task<Result<object?>> EditarConvenioEspecifico(UpdateConvenioEspecificoRequestDto Dto);
        Task<Result<bool>> ReactivarConvenioEspecifico(int id, ReactivarConvenioEspecificoDto dto);
        Task<Result<bool>> DesvincularEmpresa(int IdConvEspecifico);
        Task<Result<bool>> DesvincularMarco(int IdConvEspecifico);
        Task<Result<List<viewArchivoDto>>> ObtenerArchivosDeConvenioEspecifico(int idConvenio);

        Task<Result<int>> GetIdByNumeroConvenio(string NumeroConvenio);
    }
}
