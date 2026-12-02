using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class SearchByTitleCmd : IFilterCommands
    {
        private readonly ConvenioQueryObject _query;
        private readonly ByTitleDto _dto;
        
        public SearchByTitleCmd(ConvenioQueryObject query)
        {
            _query = query;
            _dto = query.ByTitulo;
        }
        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            if(_dto.convenioType == "especifico")
            {
                var page = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                    c => c.TituloConvenio != null &&
                         c.TituloConvenio.ToLower().Contains(_dto.Title.ToLower()),
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto(),
                    "No se encontraron convenios con ese título");
            }
            else if(_dto.convenioType == "marco")
            {
                var page = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.Titulo != null &&
                         c.Titulo.ToLower().Contains(_dto.Title.ToLower()),
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto(),
                    "No se encontraron convenios con ese título");
            }
            else
            {
                int skip = (_query.PaginaActual - 1) * _query.CantidadResultados;
                int take = _query.CantidadResultados;

                var especificos = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                    c => c.TituloConvenio != null &&
                         c.TituloConvenio.ToLower().Contains(_dto.Title.ToLower()),
                    skip,
                    take);
                var marcos = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.Titulo != null &&
                         c.Titulo.ToLower().Contains(_dto.Title.ToLower()),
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
