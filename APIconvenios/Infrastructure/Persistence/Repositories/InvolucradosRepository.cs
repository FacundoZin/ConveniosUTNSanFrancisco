using APIconvenios.Infrastructure.Persistence.Data;
using APIconvenios.Application.Contracts.DTOs.Involucrado;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace APIconvenios.Infrastructure.Persistence.Repositories
{
    public class InvolucradosRepository : IInvolucradosRepository
    {
        private readonly ApplicationDbContext _context;

        public InvolucradosRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Involucrados>> GetAllInvolucraods()
        {
            return await _context.Involucrados
                .Select(i => new Involucrados
                {
                    Id = i.Id,
                    Nombre = i.Nombre,
                    Apellido = i.Apellido
                })
                .ToListAsync();
        }

        public async Task<List<Involucrados>> GetInvolucradosByArea(int IdArea)
        {
            return await _context.Involucrados
                .Where(i => i.IdCarrera == IdArea)
                .Include(i => i.Carrera)
                .AsNoTracking()
                .ToListAsync();    
        }

        public async Task<List<Involucrados>> GetAvailableForConvenio(int idConvenio)
        {
            return await _context.Involucrados
                .Where(i => !i.ConveniosEspecificos.Any(c => c.Id == idConvenio))
                .ToListAsync();
        }

        public async Task<List<Involucrados>> GetInvolucradosByIds(int[] ids)
        {
            return await _context.Involucrados
                .Where(i => ids.Contains(i.Id))
                .ToListAsync();
        }

        public async Task<bool> involucradoExist(string nombre, string apellido)
        {
            return await _context.Involucrados
                .AnyAsync(i => i.Nombre.ToLower().Trim() == nombre.ToLower().Trim() && i.Apellido.ToLower().Trim() == apellido.ToLower().Trim());
        }

        public async Task<bool> involucradoExistConTelefono(string nombre, string apellido, string telefono)
        {
            var n = nombre.ToLower().Trim();
            var a = apellido.ToLower().Trim();
            var t = telefono.ToLower().Trim();
            return await _context.Involucrados
                .AnyAsync(i => i.Nombre.ToLower().Trim() == n && i.Apellido.ToLower().Trim() == a && i.Telefono != null && i.Telefono.ToLower().Trim() == t);
        }

        public async Task<Involucrados?> GetInvolucradoWithConvenios(int id)
        {
            return await _context.Involucrados
                .Include(i => i.ConveniosEspecificos)
                    .ThenInclude(ce => ce.empresa)
                .FirstOrDefaultAsync(i => i.Id == id);
        }
    }
}
