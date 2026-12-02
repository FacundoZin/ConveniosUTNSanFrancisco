using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.FilterCommands.Commands
{
    public class SearchByEmpresaCmd : IFilterCommands
    {
        private readonly ConvenioQueryObject _query;
        private readonly ByEmpresaDto _Dto;
        public SearchByEmpresaCmd(ConvenioQueryObject query)
        {
            _query = query;
            _Dto = query.ByEmpresa;
        }

        public async Task<Result<object>> ExecuteAsync(IUnitOfWork _UnitOfWork)
        {
            if (_Dto.convenioType == "marco")
            {
                var page = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.Empresa != null &&
                         c.Empresa.Nombre.ToLower().Contains(_Dto.EmpresaName.ToLower()),
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto(),
                    "No se encontraron convenios con la empresa especificada.");
            }
            else if(_Dto.convenioType == "especifico")
            {
                var page = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                    c => c.empresa != null &&
                         c.empresa.Nombre.ToLower().Contains(_Dto.EmpresaName.ToLower()),
                    (_query.PaginaActual - 1) * _query.CantidadResultados,
                    _query.CantidadResultados);

                return FilterResultMapper.ToPaginatedResult(
                    page,
                    _query.PaginaActual,
                    _query.CantidadResultados,
                    convenios => convenios.ToDto(),
                    "No se encontraron convenios con la empresa especificada.");
            }
            else
            {
                int skip = (_query.PaginaActual - 1) * _query.CantidadResultados;
                int take = _query.CantidadResultados;

                var especificos = await _UnitOfWork._ConvEspReadRepository.GetPageAsync(
                    c => c.empresa != null &&
                         c.empresa.Nombre.ToLower().Contains(_Dto.EmpresaName.ToLower()),
                    skip,
                    take);
                var marcos = await _UnitOfWork._ConvenioMarcoReadRepository.GetPageAsync(
                    c => c.Empresa != null &&
                         c.Empresa.Nombre.ToLower().Contains(_Dto.EmpresaName.ToLower()),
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
