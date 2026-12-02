using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;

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

        public async Task<Result<object>> ExecuteAsync(_UnitOfWork _UnitOfWork)
        {
            if(_Dto.convenioType == "marco")
            {
                var query = _UnitOfWork._ConvenioMarcoRepository.GetQueryByFiltering()
                    .Where(c => c.FechaFirmaConvenio.HasValue
                        && c.FechaFirmaConvenio.Value >= _Dto.desde
                        && c.FechaFirmaConvenio.Value <= _Dto.hasta);

                int total = await query.CountAsync();
                var convenios = await query
                    .Skip((_query.PaginaActual - 1) * _query.CantidadResultados)
                    .Take(_query.CantidadResultados)
                    .ToListAsync();

                return PaginatedResult<object>.ExitoPaginado(convenios.ToDto(), total, _query.PaginaActual, _query.CantidadResultados);
            }
            else if(_Dto.convenioType == "especifico")
            {
                var query = _UnitOfWork._ConvenioEspecificoRepository.GetQueryByFiltering()
                    .Where(c => c.FechaFirmaConvenio.HasValue
                        && c.FechaFirmaConvenio.Value >= _Dto.desde
                        && c.FechaFirmaConvenio.Value <= _Dto.hasta);

                int total = await query.CountAsync();
                var convenios = await query
                    .Skip((_query.PaginaActual - 1) * _query.CantidadResultados)
                    .Take(_query.CantidadResultados)
                    .ToListAsync();

                return PaginatedResult<object>.ExitoPaginado(convenios.ToDto(), total, _query.PaginaActual, _query.CantidadResultados);
            }
            else
            {
                var context1 = await _UnitOfWork._ContextFactory.CreateDbContextAsync();
                var context2 = await _UnitOfWork._ContextFactory.CreateDbContextAsync();

                var q1 = context1.ConveniosEspecificos.Where(c => c.FechaFirmaConvenio.HasValue
                    && c.FechaFirmaConvenio.Value >= _Dto.desde
                    && c.FechaFirmaConvenio.Value <= _Dto.hasta);
                var q2 = context2.ConveniosMarcos.Where(c => c.FechaFirmaConvenio.HasValue
                    && c.FechaFirmaConvenio.Value >= _Dto.desde
                    && c.FechaFirmaConvenio.Value <= _Dto.hasta);

                var taskTotal1 = q1.CountAsync();
                var taskTotal2 = q2.CountAsync();
                await Task.WhenAll(taskTotal1, taskTotal2);
                
                int maxTotal = System.Math.Max(taskTotal1.Result, taskTotal2.Result);

                if (maxTotal == 0)
                    return Result<object>.Error("no hay convenios que coincidan con la busqueda", 404);

                int skip = (_query.PaginaActual - 1) * _query.CantidadResultados;
                int take = _query.CantidadResultados;

                var task1 = q1.Skip(skip).Take(take).ToListAsync();
                var task2 = q2.Skip(skip).Take(take).ToListAsync();

                await Task.WhenAll(task1, task2);

                var conveniosEspecificos = await task1;
                var conveniosMarcos = await task2;

                var Data = new ListConveniosDto
                {
                    conveniosMarcos = conveniosMarcos.ToDto(),
                    convenioEspecificos = conveniosEspecificos.ToDto(),
                };

                return PaginatedResult<object>.ExitoPaginado(Data, maxTotal, _query.PaginaActual, take);
            }
        }
    }
}
