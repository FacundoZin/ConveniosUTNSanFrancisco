using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class SearchByAnioCmd : IFilterCommands
    {
        private readonly ConvenioQueryObject _query;
        private readonly ByAnioDto _byAnioDto;

        public SearchByAnioCmd(ConvenioQueryObject query)
        {
            _query = query;
            _byAnioDto = query.ByAnio;
        }   
        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            if(_byAnioDto.convenioType == "marco")
            {
                var page = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _byAnioDto.year,
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto());
            }
            else if(_byAnioDto.convenioType == "especifico")
            {
                var page = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _byAnioDto.year,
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
                    c => c.FechaFirmaConvenio.Value.Year == _byAnioDto.year,
                    skip,
                    take);
                var marcos = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _byAnioDto.year,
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
