using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Domain.Entities;
using System.ComponentModel;

namespace APIconvenios.Application.Contracts.DTOs.ConvenioMarco
{
    public class UpdateConvenioMarcoRequetsDto
    {
        public UpdateConvenioMarcoDto UpdateConvenioMarcoDto { get; set; }
        public InsertEmpresaDto? InsertEmpresaDto { get; set; }
        public string? NumeroConvenioEspecificosParaVincular { get; set; }
        public int[]? IdsConveniosEspecificosParaVincular { get; set; }
        public int[]? IdsConveniosEspecificosParaDesvincular { get; set; }

        [DefaultValue(false)]
        public bool EmpresaDesvinculada { get; set; } = false;
    }
}
