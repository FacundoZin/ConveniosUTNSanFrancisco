using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Involucrado;
using APIconvenios.Application.Contracts.DTOs.Involucrados;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IInvolucradosService
    {
        Task<Result<InvolucradoExistDto>> ValidateInvolucrado(ValidateInvolucradoDto dto);
        Task<Result<List<ComboBoxInvolucradosDto>>> GetAllInvolucrados();
        Task<Result<List<ComboBoxInvolucradosDto>>> GetAvailableInvolucrados(int idConvenio);
        Task<Result<TableInvolucradosByAreaDto>> GetInvolucradosByArea(int areaId);
    }
}
