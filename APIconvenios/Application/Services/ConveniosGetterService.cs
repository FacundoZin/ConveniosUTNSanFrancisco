using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Contracts.DTOs.Involucrado;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Application.Abstractions.Services;

namespace APIconvenios.Application.Services
{
    public class ConveniosGetterService : IConvenioGetterService
    {
        private readonly IUnitOfWork _UnitOfWork;

        public ConveniosGetterService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        public async Task<Result<EmpresaWithConveniosDto>> ListarConveniosPorEmpresa(int empresaId)
        {
            var empresa = await _UnitOfWork._EmpresaRepository.GetEmpresaWithConvenios(empresaId);
            if (empresa == null)
                return Result<EmpresaWithConveniosDto>.Error("Empresa no encontrada", 404);

            return Result<EmpresaWithConveniosDto>.Exito(new EmpresaWithConveniosDto
            {
                IdEmpresa = empresa.Id,
                NombreEmpresa = empresa.Nombre,
                ConvenioMarco = empresa.ConvenioMarco?.ToDto(),
                conveniosEspecificos = empresa.ConveniosEspecificos.ToDto()
            });
        }

        public async Task<Result<InvolucradosWithConveniosDto>> ListarConveniosPorInvolucrado(int involucradoId)
        {
            var involucrado = await _UnitOfWork._InvolucradosRepository.GetInvolucradoWithConvenios(involucradoId);
            if (involucrado == null)
                return Result<InvolucradosWithConveniosDto>.Error("Involucrado no encontrado", 404);

            return Result<InvolucradosWithConveniosDto>.Exito(new InvolucradosWithConveniosDto
            {
                Id = involucrado.Id,
                Nombre = involucrado.Nombre,
                Apellido = involucrado.Apellido,
                conveniosEspecificos = involucrado.ConveniosEspecificos.ToDto()
            });
        }

        public async Task<Result<UltimosConveniosDto>> ObtenerUltimosConvenios(int cantidad = 5)
        {
            var taskMarcos = _UnitOfWork._ConvenioMarcoReadRepository.GetUltimosConvenios(cantidad);
            var taskEspecificos = _UnitOfWork._ConvEspReadRepository.GetUltimosConvenios(cantidad);
            await Task.WhenAll(taskMarcos, taskEspecificos);

            var conveniosMarcos = await taskMarcos;
            var conveniosEspecificos = await taskEspecificos;

            var dto = new UltimosConveniosDto
            {
                ConveniosMarcos = conveniosMarcos.Select(c => new ConvenioUltimoDto
                {
                    Id = c.Id,
                    Titulo = c.Titulo,
                    ConvenioType = "marco",
                    NombreEmpresa = c.Empresa?.Nombre,
                    Estado = c.Estado
                }).ToList(),
                ConveniosEspecificos = conveniosEspecificos.Select(c => new ConvenioUltimoDto
                {
                    Id = c.Id,
                    Titulo = c.TituloConvenio,
                    ConvenioType = "especifico",
                    NombreEmpresa = c.empresa?.Nombre,
                    Estado = c.Estado
                }).ToList()
            };

            return Result<UltimosConveniosDto>.Exito(dto);
        }
    }
}
