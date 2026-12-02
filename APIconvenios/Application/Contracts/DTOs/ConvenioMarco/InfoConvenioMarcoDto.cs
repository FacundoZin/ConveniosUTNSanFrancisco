using APIconvenios.Domain.Enums;
using APIconvenios.Application.Contracts.DTOs.Archivo;
using APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico;
using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace APIconvenios.Application.Contracts.DTOs.ConvenioMarco
{
    public class InfoConvenioMarcoDto
    {
        public int Id { get; set; }
        public string? numeroconvenio { get; set; }
        public string? Titulo { get; set; }
        public DateOnly? FechaFirmaConvenio { get; set; }
        public DateOnly? FechaFin { get; set; }
        public string? ComentarioOpcional { get; set; }
        public EstadoConvenio Estado { get; set; }
        public string? NumeroResolucion { get; set; }
        public bool Refrendado { get; set; } = false;

        public EmpresaDto? empresa { get; set; }
        public List<ConvenioEspecificoDto>? ConveniosEspecificos { get; set; }
        public List<Area>? AreasInvolucradas { get; set; }
        public List<viewArchivoDto>? ArchivosAdjuntos { get; set; }
    }
}
