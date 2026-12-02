using APIconvenios.Application.Contracts.DTOs.Involucrado;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface IInvolucradosRepository
    {
        Task<bool> involucradoExist(string nombre, string apellido);
        Task<bool> involucradoExistConTelefono(string nombre, string apellido, string telefono);
        Task< List<Involucrados>> GetAllInvolucraods();
        Task<List<Involucrados>> GetInvolucradosByIds(int[] ids);
        Task<List<Involucrados>> GetInvolucradosByArea(int IdArea);
        Task<List<Involucrados>> GetAvailableForConvenio(int idConvenio);
        Task<Involucrados?> GetInvolucradoWithConvenios(int id);
    }
}
