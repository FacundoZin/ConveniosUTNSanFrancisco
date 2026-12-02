using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Contracts.DTOs.Involucrados;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico
{
    public class CargarConvenioEspecificoRequestDto
    {
        public InsertConvenioEspecificoDto InsertConvenioDto { get; set; }
        public List<InsertInvolucradosDto>? InsertInvolucradosDto { get; set; }
        public int[]? idCarreras { get; set; }
        public InsertEmpresaDto? InsertEmpresaDto { get; set; }
        public int? idConvenioMarco { get; set; }
        public int[]? idsInvolucradosExistentes { get; set; }
    }
}
