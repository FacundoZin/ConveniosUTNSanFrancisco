using APIconvenios.Application.Contracts.DTOs.Auth;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IAuthService
    {
        Task<UsuarioAutenticadoDto?> LoginAsync(LoginRequestDto request);
    }
}
