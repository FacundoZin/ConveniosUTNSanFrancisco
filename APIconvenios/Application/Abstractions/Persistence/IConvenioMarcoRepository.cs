using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface IConvenioMarcoRepository
    {
        Task<ConvenioMarco?> GetByid(int id);
        void Delete(ConvenioMarco convenio);
        void CreateConvenio(ConvenioMarco convenioMarco);
        void ModificarConvenioMarco(ConvenioMarco convenioMarcoActualizado);
        IQueryable<ConvenioMarco> GetQueryByFiltering();

        Task SetStateToFinish(DateOnly date);
        Task<ConvenioMarco?> GetByNumeroConvenio(string Numero);
    }
}
