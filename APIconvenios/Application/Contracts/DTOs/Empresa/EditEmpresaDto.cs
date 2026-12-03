using System.ComponentModel.DataAnnotations;

namespace APIconvenios.Application.Contracts.DTOs.Empresa
{
    public class EditEmpresaDto
    {
        public string Nombre { get; set; }
        public string? RazonSocial { get; set; }

        [Required(ErrorMessage = "El CUIT de la empresa es obligatorio.")]
        public string? Cuit { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Email inválido.")]
        public string? Email { get; set; }
    }
}
