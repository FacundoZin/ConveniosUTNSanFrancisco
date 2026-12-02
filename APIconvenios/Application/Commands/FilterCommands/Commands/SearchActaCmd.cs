using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class SearchActaCmd : IFilterCommands
    {
        private readonly ConvenioQueryObject _query;
        private readonly ByIsActaDto _Dto;
        public SearchActaCmd(ConvenioQueryObject query)
        {
            _query = query;
            _Dto = query.ByIsActa;
        }
        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            var page = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                c => c.EsActa == true,
                (_query.PaginaActual - 1) * _query.CantidadResultados,
                _query.CantidadResultados);

            return FilterResultMapper.ToPaginatedResult(
                page,
                _query.PaginaActual,
                _query.CantidadResultados,
                convenios => convenios.ToDto(),
                "No se encontraron convenios especificos de tipo acta");
        }
    }
}
