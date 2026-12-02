using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class SearchByMesCmd : IFilterCommands
    {
        private readonly ConvenioQueryObject _query;
        private readonly ByMesDto _byMesDto;
        public SearchByMesCmd(ConvenioQueryObject query)
        {
            _query = query;
            _byMesDto = query.ByMes;
        }
        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            if ( _byMesDto.convenioType == "marco")
            {
                var page = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _byMesDto.year &&
                         c.FechaFirmaConvenio.Value.Month == _byMesDto.month,
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto());
            }
            else if (_byMesDto.convenioType == "especifico")
            {
                var page = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _byMesDto.year &&
                         c.FechaFirmaConvenio.Value.Month == _byMesDto.month,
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
                    c => c.FechaFirmaConvenio.Value.Year == _byMesDto.year &&
                         c.FechaFirmaConvenio.Value.Month == _byMesDto.month,
                    skip,
                    take);
                var marcos = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.FechaFirmaConvenio.Value.Year == _byMesDto.year &&
                         c.FechaFirmaConvenio.Value.Month == _byMesDto.month,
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
