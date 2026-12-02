using System.ComponentModel.DataAnnotations;

namespace APIconvenios.Application.Contracts.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
