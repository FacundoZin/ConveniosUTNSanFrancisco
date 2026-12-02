using APIconvenios.Application.Common;
using APIconvenios.Application.Contracts.DTOs.Usuario;

namespace APIconvenios.Application.Abstractions.Services
{
    public interface IUsuarioService
    {
        Task<Result<List<UsuarioDto>>> ListarUsuariosAsync();
        Task<Result<UsuarioDto>> CrearUsuarioAsync(InsertUsuarioDto dto);
        Task<Result<bool>> CambiarPasswordAsync(int id, string newPassword);
        Task<Result<bool>> EliminarUsuarioAsync(int id);
    }
}
