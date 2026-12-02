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
        Task<Result<object?>> NameEmpresaExist(string Name);
        Task<Result<object?>> NameEmpresaExistForUpdate(string Name, int idEmpresa);
        Task<Empresa?> GetEmpresaWithConvenios(int id);
        Task EditEmpresaDto(int idEmpresa, EditEmpresaDto dto);
        IQueryable<Empresa> GetAllAsQueryable();
    }
}
