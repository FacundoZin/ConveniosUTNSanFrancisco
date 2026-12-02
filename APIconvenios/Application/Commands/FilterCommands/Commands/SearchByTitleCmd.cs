using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Convenios;
using APIconvenios.Application.Contracts.DTOs.Filters;
using APIconvenios.Application.Mappers;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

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
        public async Task<Result<object>> ExecuteAsync(_UnitOfWork _UnitOfWork)
        {
            if(_dto.convenioType == "especifico")
            {
                var query = _UnitOfWork._ConvenioEspecificoRepository.GetQueryByFiltering()
                    .Where(c => c.TituloConvenio != null && c.TituloConvenio.ToLower().Contains(_dto.Title.ToLower()));

                int total = await query.CountAsync();
                
                var Convenios = await query
                    .Skip((_query.PaginaActual - 1) * _query.CantidadResultados)
                    .Take(_query.CantidadResultados)
                    .ToListAsync();

                if (total == 0) return Result<object>.
                        Error("No se encontraron convenios con ese título", 404);

                return PaginatedResult<object>.ExitoPaginado(Convenios.ToDto(), total, _query.PaginaActual, _query.CantidadResultados);
            }
            else if(_dto.convenioType == "marco")
            {
                var query = _UnitOfWork._ConvenioMarcoRepository.GetQueryByFiltering()
                    .Where(c => c.Titulo != null && c.Titulo.ToLower().Contains(_dto.Title.ToLower()));

                int total = await query.CountAsync();
                
                var Convenios = await query
                    .Skip((_query.PaginaActual - 1) * _query.CantidadResultados)
                    .Take(_query.CantidadResultados)
                    .ToListAsync();

                if (total == 0) return Result<object>.
                        Error("No se encontraron convenios con ese título", 404);

                return PaginatedResult<object>.ExitoPaginado(Convenios.ToDto(), total, _query.PaginaActual, _query.CantidadResultados);
            }
            else
            {
                var context1 = await _UnitOfWork._ContextFactory.CreateDbContextAsync();
                var context2 = await _UnitOfWork._ContextFactory.CreateDbContextAsync();

                var q1 = context1.ConveniosEspecificos.Where(c => c.TituloConvenio != null && c.TituloConvenio.ToLower().Contains(_dto.Title.ToLower()));
                var q2 = context2.ConveniosMarcos.Where(c => c.Titulo != null && c.Titulo.ToLower().Contains(_dto.Title.ToLower()));

                var taskTotal1 = q1.CountAsync();
                var taskTotal2 = q2.CountAsync();
                await Task.WhenAll(taskTotal1, taskTotal2);
                
                int totalMarcos = taskTotal2.Result;
                int totalEspecificos = taskTotal1.Result;
                int maxTotal = System.Math.Max(totalMarcos, totalEspecificos);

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
