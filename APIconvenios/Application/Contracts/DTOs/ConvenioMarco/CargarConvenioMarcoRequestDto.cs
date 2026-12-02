using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Contracts.DTOs.ConvenioMarco
{
    public class CargarConvenioMarcoRequestDto
    {
        public InsertConvenioMarcoDto InsertConvenioDto { get; set; }
        public InsertEmpresaDto? InsertEmpresaDto { get; set; }   
        public List<string> NumerosConvEspecificosParaVincular { get; set; } = new();
    }
}
