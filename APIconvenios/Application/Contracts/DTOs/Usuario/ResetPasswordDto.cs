using System.ComponentModel.DataAnnotations;

namespace APIconvenios.Application.Contracts.DTOs.Usuario
{
    public class ResetPasswordDto
    {
        [Required]
        public string NewPassword { get; set; }
    }
}
