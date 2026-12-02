namespace APIconvenios.Application.Contracts.DTOs.Involucrado
{
    public class ValidateInvolucradoDto
    {
        public string nombre { get; set; } = string.Empty;
        public string apellido { get; set; } = string.Empty;
        public string? telefono { get; set; }
    }
}
