using APIconvenios.Domain.Enums;

namespace APIconvenios.Application.Contracts.DTOs.Filters
{
    public class ByEstadoConvenioDto
    {
        public EstadoConvenio Estado { get; set; }
        public string convenioType { get; set; } = string.Empty;
    }
}
