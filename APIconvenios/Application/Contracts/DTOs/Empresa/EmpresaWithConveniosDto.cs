using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Contracts.DTOs.Empresa
{
    public class EmpresaWithConveniosDto
    {
        public int IdEmpresa { get; set; }
        public string NombreEmpresa { get; set; }
        public ConvenioMarcoDto? ConvenioMarco { get; set; }
        public List<ConvenioEspecificoDto> conveniosEspecificos { get; set; }
    }
}
