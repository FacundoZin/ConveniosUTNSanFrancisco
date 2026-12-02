using APIconvenios.Infrastructure.Persistence.Data;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace APIconvenios.Infrastructure.Persistence.Repositories
{
    public class CarrerasRepository : ICarreraRepository
    {
        private readonly ApplicationDbContext _context;

        public CarrerasRepository(ApplicationDbContext context)
        {
            _context = context;
        }   
        public async Task<List<Area>> GetCarrerasByID(int[] ids)
        {
            return await _context.Carreras.Where(c => ids.Contains(c.Id)).ToListAsync();
        }
    }
}
