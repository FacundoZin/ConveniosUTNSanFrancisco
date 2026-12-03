using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface IEmpresaRepository
    {
        Task<List<Empresa>> GetAll();
        Task<Empresa> GetById(int id);
        Task<int> Add(Empresa empresa);
        Task<Result<object?>> CuitEmpresaExist(string cuit);
        Task<Result<object?>> CuitEmpresaExistForUpdate(string cuit, int idEmpresa);
        Task<Empresa?> GetEmpresaWithConvenios(int id);
        Task EditEmpresaDto(int idEmpresa, EditEmpresaDto dto);
        IQueryable<Empresa> GetAllAsQueryable();
    }
}
