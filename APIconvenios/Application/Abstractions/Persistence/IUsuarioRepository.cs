using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface IUsuarioRepository
    {
        Task<List<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario?> GetByUsernameAsync(string username);
        Task<bool> ExistsByUsernameAsync(string username);
        Task<bool> HasOtherAdministratorAsync(int userId);
        Task<Usuario> AddAsync(Usuario usuario);
        Task<bool> ChangePasswordAsync(int id, string passwordHash);
        Task<bool> DeleteAsync(int id);
    }
}
