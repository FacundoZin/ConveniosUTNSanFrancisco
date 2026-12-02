using APIconvenios.Application.Common;
using APIconvenios.Domain.Enums;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class SearchByAreasCmd : IFilterCommands
    {
        private readonly ConvenioQueryObject _query;
        private readonly ByAreaInvolucradaDto _Dto;
        public SearchByAreasCmd(ConvenioQueryObject query)
        {
            _query = query;
            _Dto = query.ByArea!;
        }

        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            var page = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                convenio =>
                     convenio.CarrerasInvolucradas.Any(carrera => carrera.Nombre == _Dto.nombreArea) ||
                     convenio.Involucrados!.Any(involucrado =>
                         involucrado.IdCarrera != null &&
                         involucrado.RolInvolucrado != Roles.Externo &&
                         involucrado.Carrera!.Nombre == _Dto.nombreArea),
                (_query.PaginaActual - 1) * _query.CantidadResultados,
                _query.CantidadResultados);

            return FilterResultMapper.ToPaginatedResult(
                page,
                _query.PaginaActual,
                _query.CantidadResultados,
                convenios => convenios.ToDto(),
                "no se encontraron convenios asociados al área seleccionada");
        }
    }
}
