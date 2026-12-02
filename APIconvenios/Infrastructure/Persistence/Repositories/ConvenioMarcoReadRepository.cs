using APIconvenios.Application.Common;
using APIconvenios.Infrastructure.Persistence.Data;
using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Mappers;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace APIconvenios.Infrastructure.Persistence.Repositories
{
    public class ConvenioMarcoReadRepository : IConvenioMarcoReadRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _ContextFactory;
        private readonly ApplicationDbContext _Context;

        public ConvenioMarcoReadRepository(ApplicationDbContext context,
            IDbContextFactory<ApplicationDbContext> contextfactory)
        {
            _Context = context;
            _ContextFactory = contextfactory;
        }

        public async Task<int> CountAsync(Expression<Func<ConvenioMarco, bool>> predicate)
        {
            return await _Context.ConveniosMarcos
                .Where(predicate)
                .CountAsync();
        }

        public async Task<FilteredPage<ConvenioMarco>> GetPageAsync(
            Expression<Func<ConvenioMarco, bool>> predicate,
            int skip,
            int take)
        {
            var query = _Context.ConveniosMarcos
                .Include(convenio => convenio.Empresa)
                .AsNoTracking()
                .Where(predicate);

            var totalItems = await query.CountAsync();
            var items = await query.Skip(skip).Take(take).ToListAsync();

            return new FilteredPage<ConvenioMarco>(items, totalItems);
        }

        public async Task<FilteredPage<ConvenioMarco>> GetOrderedPageAsync<TKey>(
            Expression<Func<ConvenioMarco, bool>> predicate,
            int skip,
            int take,
            Expression<Func<ConvenioMarco, TKey>> orderBy,
            bool descending)
        {
            var query = _Context.ConveniosMarcos
                .Include(convenio => convenio.Empresa)
                .AsNoTracking()
                .Where(predicate);

            var totalItems = await query.CountAsync();
            var orderedQuery = descending
                ? query.OrderByDescending(orderBy)
                : query.OrderBy(orderBy);
            var items = await orderedQuery.Skip(skip).Take(take).ToListAsync();

            return new FilteredPage<ConvenioMarco>(items, totalItems);
        }

        public async Task<List<ConvenioMarco>> GetUltimosConvenios(int cantidad)
        {
            await using var context = await _ContextFactory.CreateDbContextAsync();

            return await context.ConveniosMarcos
                .Include(convenio => convenio.Empresa)
                .AsNoTracking()
                .OrderByDescending(convenio => convenio.FechaFirmaConvenio != null)
                .ThenByDescending(convenio => convenio.FechaFirmaConvenio)
                .ThenByDescending(convenio => convenio.Id)
                .Take(cantidad)
                .ToListAsync();
        }

        public async Task<List<ComboBoxConvenioMarcoDto>> GetAllWithoutTracking()
        {
            var convenios = await _Context.ConveniosMarcos.AsNoTracking()
                .Select(cm => new ComboBoxConvenioMarcoDto
                {
                    Id = cm.Id,
                    Titulo = cm.Titulo,
                    NumeroConvenio = cm.numeroconvenio
                })
                .ToListAsync();

            if(convenios == null || convenios.Count == 0) return new List<ComboBoxConvenioMarcoDto>();

            return convenios;
        }

        public async Task<PaginatedResult<List<ComboBoxConvenioMarcoDto>>> GetOpcionesPaginadas(
            int pagina,
            int cantidad,
            string? busqueda = null)
        {
            pagina = Math.Max(1, pagina);
            cantidad = Math.Clamp(cantidad, 1, 50);

            var query = _Context.ConveniosMarcos.AsNoTracking();
            var term = busqueda?.Trim().ToLowerInvariant();
            if (!string.IsNullOrWhiteSpace(term))
            {
                query = query.Where(cm =>
                    cm.Titulo.ToLower().Contains(term) ||
                    (cm.numeroconvenio != null && cm.numeroconvenio.ToLower().Contains(term)));
            }

            var totalItems = await query.CountAsync();
            pagina = Math.Min(pagina, Math.Max(1, (int)Math.Ceiling(totalItems / (double)cantidad)));
            var convenios = await query
                .OrderBy(cm => cm.Titulo)
                .ThenBy(cm => cm.Id)
                .Skip((pagina - 1) * cantidad)
                .Take(cantidad)
                .Select(cm => new ComboBoxConvenioMarcoDto
                {
                    Id = cm.Id,
                    Titulo = cm.Titulo,
                    NumeroConvenio = cm.numeroconvenio
                })
                .ToListAsync();

            return PaginatedResult<List<ComboBoxConvenioMarcoDto>>.ExitoPaginado(
                convenios,
                totalItems,
                pagina,
                cantidad);
        }

        public async Task<ComboBoxConvenioMarcoDto?> GetOpcion(int id)
        {
            return await _Context.ConveniosMarcos
                .AsNoTracking()
                .Where(cm => cm.Id == id)
                .Select(cm => new ComboBoxConvenioMarcoDto
                {
                    Id = cm.Id,
                    Titulo = cm.Titulo,
                    NumeroConvenio = cm.numeroconvenio
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ConvenioMarco?> GetByidWithConvEspecifico(int id)
        {
            var convenio = await _Context.ConveniosMarcos.Include(c => c.ConveniosEspecificos)
            .FirstOrDefaultAsync(c => c.Id == id);
            if (convenio == null) return null;
            return convenio;
        }

        public async Task<InfoConvenioMarcoDto?> GetConvenioMarcosCompleto(int id)
        {
            var convenio = await _Context.ConveniosMarcos
                .Include(cm => cm.Empresa)
                .Include(cm => cm.ConveniosEspecificos)
                    .ThenInclude(ce => ce.CarrerasInvolucradas)
                .Include(cm => cm.ConveniosEspecificos)
                    .ThenInclude(ce => ce.Involucrados!)
                        .ThenInclude(i => i.Carrera)
                .Include(cm => cm.ArchivosAdjuntos)
                .FirstOrDefaultAsync(cm => cm.Id == id);


            return convenio != null ? convenio.ToFullInfo() : null;
        }

        public async Task<Result<object?>> TitleConvenioExist(string Title)
        {
            var context = _ContextFactory.CreateDbContext();
            bool Exist = await context.ConveniosMarcos.AnyAsync(c => c.Titulo.ToLower() == Title.ToLower());

            if (Exist) return Result<object?>.Error("Ya existe un convenio marco con ese titulo", 400);

            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> TitleConvenioExistForUpdate(string title, int id)
        {
            var context = _ContextFactory.CreateDbContext();
            bool Exist = await context.ConveniosMarcos.AnyAsync(c => c.Titulo.ToLower() == title.ToLower() && c.Id != id);

            if (Exist) return Result<object?>.Error("Ya existe un convenio marco con ese titulo", 400);

            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> NumeroConvenioExist(string numeroConvenio)
        {
            var context = _ContextFactory.CreateDbContext();
            bool Exist = await context.ConveniosMarcos.AnyAsync(c => c.numeroconvenio == numeroConvenio);

            if (Exist) return Result<object?>.Error("Ya existe un convenio marco con ese numero", 400);

            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> NumeroConvenioExistForUpdate(string numeroConvenio, int id)
        {
            var context = _ContextFactory.CreateDbContext();
            bool Exist = await context.ConveniosEspecificos.AnyAsync(c => c.numeroconvenio == numeroConvenio && c.Id != id);

            if (Exist) return Result<object?>.Error("Ya existe un convenio marco con ese numero", 400);

            return Result<object?>.Exito(null);
        }

        public async Task<Result<object?>> EmpresaHasConvenioMarco(int empresaId, int? currentConvenioMarcoId = null)
        {
            var context = _ContextFactory.CreateDbContext();
            bool exist = await context.ConveniosMarcos
                .AnyAsync(cm => cm.EmpresaId == empresaId && (currentConvenioMarcoId == null || cm.Id != currentConvenioMarcoId));

            if (exist) return Result<object?>.Error("La empresa seleccionada ya posee un Convenio Marco asociado.", 400);

            return Result<object?>.Exito(null);
        }

    }
}
