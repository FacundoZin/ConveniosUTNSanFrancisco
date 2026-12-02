using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Involucrado;
using APIconvenios.Application.Contracts.DTOs.Involucrados;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Application.Abstractions.Services;

namespace APIconvenios.Application.Services
{
    public class InvolucradosService : IInvolucradosService
    {
        private readonly IInvolucradosRepository _involucradosRepository;

        public InvolucradosService(IInvolucradosRepository involucradosRepository)
        {
            _involucradosRepository = involucradosRepository;
        }

        public async Task<Result<InvolucradoExistDto>> ValidateInvolucrado(ValidateInvolucradoDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.nombre) || string.IsNullOrWhiteSpace(dto.apellido))
            {
                return Result<InvolucradoExistDto>.Error(
                    "el involucrado debe tener nombre y apellido para validarlo",
                    400);
            }

            var existe = !string.IsNullOrWhiteSpace(dto.telefono)
                ? await _involucradosRepository.involucradoExistConTelefono(
                    dto.nombre,
                    dto.apellido,
                    dto.telefono)
                : await _involucradosRepository.involucradoExist(dto.nombre, dto.apellido);

            var result = new InvolucradoExistDto
            {
                existe = existe,
                message = existe ? "el involucrado que quiere agregar ya existe" : "-"
            };

            return Result<InvolucradoExistDto>.Exito(result);
        }

        public async Task<Result<List<ComboBoxInvolucradosDto>>> GetAllInvolucrados()
        {
            var involucrados = await _involucradosRepository.GetAllInvolucraods();
            var dto = involucrados.Select(i => new ComboBoxInvolucradosDto
            {
                Id = i.Id,
                FullName = $"{i.Nombre} {i.Apellido}",
                IdCarrera = i.IdCarrera
            }).ToList();

            return Result<List<ComboBoxInvolucradosDto>>.Exito(dto);
        }

        public async Task<Result<List<ComboBoxInvolucradosDto>>> GetAvailableInvolucrados(int idConvenio)
        {
            var involucrados = await _involucradosRepository.GetAvailableForConvenio(idConvenio);
            var dto = involucrados.Select(i => new ComboBoxInvolucradosDto
            {
                Id = i.Id,
                FullName = $"{i.Nombre} {i.Apellido}",
                IdCarrera = i.IdCarrera
            }).ToList();

            return Result<List<ComboBoxInvolucradosDto>>.Exito(dto);
        }

        public async Task<Result<TableInvolucradosByAreaDto>> GetInvolucradosByArea(int areaId)
        {
            if (areaId <= 0)
                return Result<TableInvolucradosByAreaDto>.Error("El área no es válida.", 400);

            var involucrados = await _involucradosRepository.GetInvolucradosByArea(areaId);
            var dto = new TableInvolucradosByAreaDto
            {
                cantidad = involucrados.Count,
                Involucrados = involucrados.Select(i => new InvolucradosDto
                {
                    Id = i.Id,
                    Nombre = i.Nombre,
                    Apellido = i.Apellido,
                    Email = i.Email,
                    Telefono = i.Telefono,
                    Legajo = i.Legajo,
                    area = i.Carrera?.Nombre,
                    RolInvolucrado = i.RolInvolucrado.ToString()
                }).ToList()
            };

            return Result<TableInvolucradosByAreaDto>.Exito(dto);
        }
    }
}
