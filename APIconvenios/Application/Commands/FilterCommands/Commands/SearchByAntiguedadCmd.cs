using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Domain.Entities;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class SearchByAntiguedadCmd : IFilterCommands
    {
        private readonly ConvenioQueryObject _query;
        private readonly ByAntiguedadDto _Dto;

        public SearchByAntiguedadCmd(ConvenioQueryObject query)
        {
            _query = query;
            _Dto = query.ByAntiguedadDto;
        }

        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            if (_Dto.convenioType == "marco")
            {
                var page = await _UnitOfWork._ConvenioMarcoReadRepository.GetOrderedPageAsync(
                    c => c.FechaFirmaConvenio != null,
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados,
                    c => c.FechaFirmaConvenio,
                    descending: !_Dto.ascendente);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto(),
                    "no hay convenios marcos registrados");
            }
            else if(_Dto.convenioType == "especifico")
            {
                var page = await _UnitOfWork._ConvEspReadRepository.GetOrderedPageAsync(
                    c => c.FechaFirmaConvenio != null,
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados,
                    c => c.FechaFirmaConvenio,
                    descending: !_Dto.ascendente);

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

                var especificos = await _UnitOfWork._ConvEspReadRepository.GetOrderedPageAsync(
                    c => c.FechaFirmaConvenio != null,
                    skip,
                    take,
                    c => c.FechaFirmaConvenio,
                    descending: !_Dto.ascendente);
                var marcos = await _UnitOfWork._ConvenioMarcoReadRepository.GetOrderedPageAsync(
                    c => c.FechaFirmaConvenio != null,
                    skip,
                    take,
                    c => c.FechaFirmaConvenio,
                    descending: !_Dto.ascendente);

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
