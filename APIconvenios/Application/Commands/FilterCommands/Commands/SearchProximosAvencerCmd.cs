using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class SearchProximosAvencerCmd : IFilterCommands
    {
        private readonly ConvenioQueryObject _query;
        private readonly ByProximosAvencerDto _Dto;
        public SearchProximosAvencerCmd(ConvenioQueryObject query)
        {
            _query = query;
            _Dto = query.ByProximosAvencer;
        }

        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            if (_Dto.convenioType == "marco")
            {
                var page = await _UnitOfWork._ConvenioMarcoReadRepository.GetOrderedPageAsync(
                    c => c.FechaFin != null,
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados,
                    c => c.FechaFin,
                    descending: true);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto(),
                    "no hay convenios marcos registrados");
            }
            else if (_Dto.convenioType == "especifico")
            {
                var page = await _UnitOfWork._ConvEspReadRepository.GetOrderedPageAsync(
                    c => c.FechaFinConvenio != null,
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados,
                    c => c.FechaFinConvenio,
                    descending: true);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto(),
                    "no hay convenios especificos registrados");
            }
            else
            {
                int skip = (_query.PaginaActual - 1) * _query.CantidadResultados;
                int take = _query.CantidadResultados;

                var marcos = await _UnitOfWork._ConvenioMarcoReadRepository.GetOrderedPageAsync(
                    c => c.FechaFin != null,
                    skip,
                    take,
                    c => c.FechaFin,
                    descending: true);
                var especificos = await _UnitOfWork._ConvEspReadRepository.GetOrderedPageAsync(
                    c => c.FechaFinConvenio != null,
                    skip,
                    take,
                    c => c.FechaFinConvenio,
                    descending: true);

                return FilterResultMapper.ToCombinedPaginatedResult(
                    marcos,
                    especificos,
                    _query.PaginaActual,
                    take,
                    "no hay convenios que coincidan con la busqueda");
            }
        }
    }
}
