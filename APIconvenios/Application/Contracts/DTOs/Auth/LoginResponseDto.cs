namespace APIconvenios.Application.Contracts.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Username { get; set; }
        public string? Nombre { get; set; }
        public string Rol { get; set; }
    }
}
