namespace APIconvenios.Application.Contracts.DTOs.Usuario
{
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string? Nombre { get; set; }
        public string Rol { get; set; }
    }
}
