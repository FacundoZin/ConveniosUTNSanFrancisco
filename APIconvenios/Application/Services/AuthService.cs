using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Application.Contracts.DTOs.Auth;
using APIconvenios.Application.Abstractions.Services;

namespace APIconvenios.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public AuthService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<UsuarioAutenticadoDto?> LoginAsync(LoginRequestDto request)
        {
            var usuario = await _usuarioRepository.GetByUsernameAsync(request.Username);

            if (usuario == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
                return null;

            return new UsuarioAutenticadoDto
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Nombre = usuario.Nombre,
                Rol = usuario.Rol.ToString()
            };
        }
    }
}
