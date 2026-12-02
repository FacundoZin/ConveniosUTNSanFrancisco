
using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;

namespace APIconvenios.Application.Contracts.DTOs.Convenios
{
    public class ListConveniosDto
    {
        public List<ConvenioMarcoDto> conveniosMarcos { get; set; }
        public List<ConvenioEspecificoDto> convenioEspecificos { get; set; }
    }
}
