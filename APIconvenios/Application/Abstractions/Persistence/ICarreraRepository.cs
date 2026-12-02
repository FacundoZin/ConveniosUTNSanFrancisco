using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface ICarreraRepository
    {
        public Task<List<Area>> GetCarrerasByID(int[] ids);
    }
}
