namespace APIconvenios.Application.Contracts.DTOs.ConvenioEspecifico
{
    public class ReactivarConvenioEspecificoDto
    {
        public DateOnly? FechaFirmaConvenio { get; set; }
        public DateOnly? FechaInicioActividades { get; set; }
        public DateOnly? FechaFinConvenio { get; set; }
    }
}
