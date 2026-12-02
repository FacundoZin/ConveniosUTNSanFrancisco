using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class SearchByDesdeHastaCmd : IFilterCommands
    {
        private readonly ConvenioQueryObject _query;
        private readonly ByDesdeHastaDto _Dto;
        public SearchByDesdeHastaCmd(ConvenioQueryObject query)
        {
            _query = query;
            _Dto = query.ByDesdeHastaDto;
        }

        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            if(_Dto.convenioType == "marco")
            {
                var page = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.HasValue &&
                         c.FechaFirmaConvenio.Value >= _Dto.desde &&
                         c.FechaFirmaConvenio.Value <= _Dto.hasta,
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto());
            }
            else if(_Dto.convenioType == "especifico")
            {
                var page = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.HasValue &&
                         c.FechaFirmaConvenio.Value >= _Dto.desde &&
                         c.FechaFirmaConvenio.Value <= _Dto.hasta,
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto());
            }
            else
            {
                int skip = (_query.PaginaActual - 1) * _query.CantidadResultados;
                int take = _query.CantidadResultados;

                var especificos = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.HasValue &&
                         c.FechaFirmaConvenio.Value >= _Dto.desde &&
                         c.FechaFirmaConvenio.Value <= _Dto.hasta,
                    skip,
                    take);
                var marcos = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.HasValue &&
                         c.FechaFirmaConvenio.Value >= _Dto.desde &&
                         c.FechaFirmaConvenio.Value <= _Dto.hasta,
                    skip,
                    take);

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
