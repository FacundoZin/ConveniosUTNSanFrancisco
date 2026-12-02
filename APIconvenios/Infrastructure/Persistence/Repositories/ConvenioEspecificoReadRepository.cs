using APIconvenios.Application.Common;
using APIconvenios.Infrastructure.Persistence.Data;
using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace APIconvenios.Infrastructure.Persistence.Repositories
{
    public class ConvenioEspecificoReadRepository : IConvenioEspecificoReadRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _ContextFactory;
        private readonly ApplicationDbContext _context;

        public ConvenioEspecificoReadRepository(ApplicationDbContext context,
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _context = context;
            _ContextFactory = contextFactory;
        }

        public async Task<int> CountAsync(Expression<Func<ConvenioEspecifico, bool>> predicate)
        {
            return await _context.ConveniosEspecificos
                .Where(predicate)
                .CountAsync();
        }

        public async Task<FilteredPage<ConvenioEspecifico>> GetPageAsync(
            Expression<Func<ConvenioEspecifico, bool>> predicate,
            int skip,
            int take)
        {
            var query = _context.ConveniosEspecificos
                .Include(convenio => convenio.empresa)
                .AsNoTracking()
                .Where(predicate);

            var totalItems = await query.CountAsync();
            var items = await query.Skip(skip).Take(take).ToListAsync();

            return new FilteredPage<ConvenioEspecifico>(items, totalItems);
        }

        public async Task<FilteredPage<ConvenioEspecifico>> GetOrderedPageAsync<TKey>(
            Expression<Func<ConvenioEspecifico, bool>> predicate,
            int skip,
            int take,
            Expression<Func<ConvenioEspecifico, TKey>> orderBy,
            bool descending)
        {
            var query = _context.ConveniosEspecificos
                .Include(convenio => convenio.empresa)
                .AsNoTracking()
                .Where(predicate);

            var totalItems = await query.CountAsync();
            var orderedQuery = descending
                ? query.OrderByDescending(orderBy)
                : query.OrderBy(orderBy);
            var items = await orderedQuery.Skip(skip).Take(take).ToListAsync();

            return new FilteredPage<ConvenioEspecifico>(items, totalItems);
        }

        public async Task<List<ConvenioEspecifico>> GetUltimosConvenios(int cantidad)
        {
            await using var context = await _ContextFactory.CreateDbContextAsync();

            return await context.ConveniosEspecificos
                .Include(convenio => convenio.empresa)
                .AsNoTracking()
                .OrderByDescending(convenio => convenio.FechaFirmaConvenio != null)
                .ThenByDescending(convenio => convenio.FechaFirmaConvenio)
                .ThenByDescending(convenio => convenio.Id)
                .Take(cantidad)
                .ToListAsync();
        }

        public async Task<Result<object?>> TitleConvenioExist(string title)
        {
            var context = _ContextFactory.CreateDbContext();
            bool Exist = await context.ConveniosEspecificos.AnyAsync(c => c.TituloConvenio.ToLower() == title.ToLower());

            if(Exist) return Result<object?>.Error("Ya existe un convenio especifico con ese titulo", 400);

            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> NumeroConvenioExist(string numeroConvenio)
        {
            var context = _ContextFactory.CreateDbContext();
            bool Exist = await context.ConveniosEspecificos.AnyAsync(c => c.numeroconvenio == numeroConvenio);

            if (Exist) return Result<object?>.Error("Ya existe un convenio especifico con ese numero", 400);

            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> TitleConvenioExistForUpdate(string title, int id)
        {
            var context = _ContextFactory.CreateDbContext();
            bool Exist = await context.ConveniosEspecificos.AnyAsync(c => c.TituloConvenio.ToLower() == title.ToLower() && c.Id != id);

            if (Exist) return Result<object?>.Error("Ya existe un convenio especifico con ese titulo", 400);

            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> NumeroConvenioExistForUpdate(string numeroConvenio, int id)
        {
            var context = _ContextFactory.CreateDbContext();
            bool Exist = await context.ConveniosEspecificos.AnyAsync(c => c.numeroconvenio == numeroConvenio && c.Id != id);

            if (Exist) return Result<object?>.Error("Ya existe un convenio especifico con ese numero", 400);

            return Result<object?>.Exito(null);
        }

        public async Task<List<ComboBoxConvenioEspecificoDto>> GetAllWithoutTracking()
        {
            var convenios =  await _context.ConveniosEspecificos.AsNoTracking()
                .Select(ce => new ComboBoxConvenioEspecificoDto { Id = ce.Id, Titulo = ce.TituloConvenio}).ToListAsync();

            if (convenios == null || convenios.Count == 0) return new List<ComboBoxConvenioEspecificoDto>();

            return convenios;
        }

        public async Task<InfoConvenioEspeficoDto?> GetConvenioEspecificoCompleto(int id)
        {
            var convenio = await _context.ConveniosEspecificos
                .Include(c => c.empresa)
                .Include(c => c.ConvenioMarco)
                .Include(c => c.ArchivosAdjuntos)
                .Include(c => c.Involucrados!).ThenInclude(i => i.Carrera)
                .Include(c => c.CarrerasInvolucradas)
                .FirstOrDefaultAsync(c => c.Id == id);

            return convenio != null ? convenio.ToFullInfo() : null;
        }

        public async Task<ConvenioEspecifico?> GetConvenioWithRelations(int id)
        {
            var convenio = await _context.ConveniosEspecificos
            .Include(c => c.empresa)
            .Include(c => c.ConvenioMarco)
            .Include(c => c.ArchivosAdjuntos)
            .Include(c => c.Involucrados)
            .Include(c => c.CarrerasInvolucradas)
            .FirstOrDefaultAsync(c => c.Id == id);

            return convenio != null ? convenio : null;
        }
    }
}
