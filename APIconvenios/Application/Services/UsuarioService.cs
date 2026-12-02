using APIconvenios.Application.Common;
using APIconvenios.Domain.Enums;
using APIconvenios.Domain.Entities;
using APIconvenios.Application.Contracts.DTOs.Usuario;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Application.Abstractions.Services;

namespace APIconvenios.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private const int MinimoCaracteresPassword = 8;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Result<List<UsuarioDto>>> ListarUsuariosAsync()
        {
            var usuarios = await _usuarioRepository.GetAllAsync();
            var usuariosDto = usuarios
                .Select(usuario => new UsuarioDto
                {
                    Id = usuario.Id,
                    Username = usuario.Username,
                    Nombre = usuario.Nombre,
                    Rol = usuario.Rol.ToString()
                })
                .ToList();

            return Result<List<UsuarioDto>>.Exito(usuariosDto);
        }

        public async Task<Result<UsuarioDto>> CrearUsuarioAsync(InsertUsuarioDto dto)
        {
            var errorValidacion = ValidarCampos(dto.Username, dto.Password, dto.Nombre);
            if (errorValidacion != null)
                return Result<UsuarioDto>.Error(errorValidacion, 400);

            if (!Enum.TryParse<RolUsuario>(dto.Rol, ignoreCase: true, out var rol) || !Enum.IsDefined(rol))
                return Result<UsuarioDto>.Error("El rol especificado no es válido.", 400);

            if (await _usuarioRepository.ExistsByUsernameAsync(dto.Username))
                return Result<UsuarioDto>.Error("El nombre de usuario ya está en uso.", 409);

            var usuario = await _usuarioRepository.AddAsync(new Usuario
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Nombre = dto.Nombre,
                Rol = rol,
                FechaCreacion = DateTime.UtcNow
            });

            return Result<UsuarioDto>.Exito(new UsuarioDto
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Nombre = usuario.Nombre,
                Rol = usuario.Rol.ToString()
            });
        }

        public async Task<Result<bool>> CambiarPasswordAsync(int id, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < MinimoCaracteresPassword)
                return Result<bool>.Error($"La contraseña debe tener al menos {MinimoCaracteresPassword} caracteres.", 400);

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            if (!await _usuarioRepository.ChangePasswordAsync(id, passwordHash))
                return Result<bool>.Error("No existe un usuario con el id indicado.", 404);

            return Result<bool>.Exito(true);
        }

        public async Task<Result<bool>> EliminarUsuarioAsync(int id)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null)
                return Result<bool>.Error("No existe un usuario con el id indicado.", 404);

            if (usuario.Rol == RolUsuario.Administrador)
            {
                if (!await _usuarioRepository.HasOtherAdministratorAsync(id))
                    return Result<bool>.Error("No se puede eliminar al último administrador restante.", 400);
            }

            if (!await _usuarioRepository.DeleteAsync(id))
                return Result<bool>.Error("No existe un usuario con el id indicado.", 404);

            return Result<bool>.Exito(true);
        }

        private static string? ValidarCampos(string? username, string? password, string? nombre)
        {
            if (string.IsNullOrWhiteSpace(username))
                return "El campo Username es obligatorio.";

            if (string.IsNullOrWhiteSpace(password) || password.Length < MinimoCaracteresPassword)
                return $"La contraseña debe tener al menos {MinimoCaracteresPassword} caracteres.";

            if (string.IsNullOrWhiteSpace(nombre))
                return "El campo Nombre es obligatorio.";

            return null;
        }
    }
}
