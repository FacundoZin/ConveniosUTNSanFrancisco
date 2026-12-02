using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Domain.Entities;
using APIconvenios.Domain.Enums;
using APIconvenios.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace APIconvenios.Infrastructure.Persistence.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public UsuarioRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Usuario>> GetAllAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Usuarios.AsNoTracking().ToListAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Usuarios.AsNoTracking().FirstOrDefaultAsync(usuario => usuario.Id == id);
        }

        public async Task<Usuario?> GetByUsernameAsync(string username)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(usuario => usuario.Username == username);
        }

        public async Task<bool> ExistsByUsernameAsync(string username)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Usuarios.AnyAsync(usuario => usuario.Username == username);
        }

        public async Task<bool> HasOtherAdministratorAsync(int userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Usuarios.AnyAsync(usuario =>
                usuario.Id != userId && usuario.Rol == RolUsuario.Administrador);
        }

        public async Task<Usuario> AddAsync(Usuario usuario)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            context.Usuarios.Add(usuario);
            await context.SaveChangesAsync();
            return usuario;
        }

        public async Task<bool> ChangePasswordAsync(int id, string passwordHash)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var usuario = await context.Usuarios.FirstOrDefaultAsync(usuario => usuario.Id == id);
            if (usuario == null)
                return false;

            usuario.PasswordHash = passwordHash;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var usuario = await context.Usuarios.FirstOrDefaultAsync(usuario => usuario.Id == id);
            if (usuario == null)
                return false;

            context.Usuarios.Remove(usuario);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
