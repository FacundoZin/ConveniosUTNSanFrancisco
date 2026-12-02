using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Contracts.DTOs.Involucrados;
using APIconvenios.Domain.Entities;
using System.ComponentModel;

namespace APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico
{
    public class UpdateConvenioEspecificoRequestDto
    {
        public UpdateConvenioEspecificoDto UpdateConvenioDto { get; set; }
        public List<InsertInvolucradosDto>? InsertInvolucradosDtos { get; set; } 
        public int[]? idCarreras { get; set; }
        public InsertEmpresaDto? InsertEmpresaDto { get; set; }
        public int[]? IdsInvolucraodsEliminados { get; set; }
        public int? idMarcoVinculado { get; set; }
        public int[]? idsInvolucradosExistentes { get; set; }

        [DefaultValue(false)]
        public bool DesvincularConvenioMarco { get; set; } = false;

        [DefaultValue(false)]
        public bool DesvincularEmpresa { get; set; } = false;
    }
}
