using APIconvenios.Domain.Enums;
using APIconvenios.Application.Contracts.DTOs.Archivo;
using APIconvenios.Application.Contracts.DTOs.ConvenioMarco;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Contracts.DTOs.Involucrados;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico
{
    public class InfoConvenioEspeficoDto
    {
        public int Id { get; set; }
        public string? numeroconvenio { get; set; }
        public string? Titulo { get; set; }
        public DateOnly? FechaFirmaConvenio { get; set; }
        public DateOnly? FechaInicioActividades { get; set; }
        public DateOnly? FechaFinConvenio { get; set; }
        public string? ComentarioOpcional { get; set; }
        public EstadoConvenio Estado { get; set; }
        public bool EsActa { get; set; } = false;
        public string? NumeroResolucion { get; set; }
        public bool Refrendado { get; set; } = false;


        public int? ConvenioMarcoId { get; set; }
        public ConvenioMarcoDto? convenioMarco { get; set; }
        public EmpresaDto? empresa { get; set; }
        public List<InvolucradosDto>? Involucrados { get; set; }
        public List<viewArchivoDto>? DocumentosAdjuntos { get; set; }
        public List<Area>? AreasManuales { get; set; }
        public List<Area>? AreasInvolucradas { get; set; }
    }
}
