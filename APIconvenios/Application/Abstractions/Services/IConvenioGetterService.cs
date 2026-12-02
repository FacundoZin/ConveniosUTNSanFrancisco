using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Contracts.DTOs.Involucrado;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IConvenioGetterService
    {
        Task<Result<EmpresaWithConveniosDto>> ListarConveniosPorEmpresa(int empresaId);
        Task<Result<InvolucradosWithConveniosDto>> ListarConveniosPorInvolucrado(int involucradoId);
        Task<Result<UltimosConveniosDto>> ObtenerUltimosConvenios(int cantidad = 5);
    }
}
