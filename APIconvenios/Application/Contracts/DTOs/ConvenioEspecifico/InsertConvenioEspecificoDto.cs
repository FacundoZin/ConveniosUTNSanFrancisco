using APIconvenios.Domain.Enums;
using APIconvenios.Application.Validation;
using APIconvenios.Domain.Entities;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico
{
    public class InsertConvenioEspecificoDto
    {
        public string? numeroconvenio { get; set; }
        public string Titulo { get; set; }
        public DateOnly? FechaFirmaConvenio { get; set; }
        public DateOnly? FechaInicioActividades { get; set; }
        public DateOnly? FechaFinConvenio { get; set; }
        public int? ConvenioMarcoId { get; set; }
        public string? ComentarioOpcional { get; set; }

        [DefaultValue(EstadoConvenio.Borrador)]
        public EstadoConvenio Estado { get; set; }

        [DefaultValue(false)]
        public bool EsActa { get; set; } = false;
        public string? NumeroResolucion { get; set; }

        [DefaultValue(false)]
        public bool Refrendado { get; set; } = false;
    }
}
