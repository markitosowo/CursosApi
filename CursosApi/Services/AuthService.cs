using CursosApi.DTOs;
using CursosApi.Models;
using CursosApi.Repository;
using Microsoft.AspNetCore.Identity;

namespace CursosApi.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<Usuario> _usuarioRepository;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly IGeneradorToken _generadorToken;

    public List<string> Errors { get; } = new();

    public AuthService(IRepository<Usuario> usuarioRepository, IPasswordHasher<Usuario> passwordHasher, IGeneradorToken generadorToken)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _generadorToken = generadorToken;
    }

    public async Task<bool> ValidateRegistro(RegistroDto registroDto)
    {
        if (await _usuarioRepository.Exists(u => u.NombreUsuario == registroDto.NombreUsuario))
        {
            Errors.Add("El nombre de usuario ya está registrado");
            return false;
        }
        return true;
    }

    public async Task<UsuarioDto> Registrar(RegistroDto registroDto)
    {
        var usuario = new Usuario
        {
            NombreUsuario = registroDto.NombreUsuario,
            FechaRegistro = DateTime.UtcNow
        };
        usuario.PasswordHash = _passwordHasher.HashPassword(usuario, registroDto.Password);

        await _usuarioRepository.Add(usuario);
        await _usuarioRepository.Save();

        return new UsuarioDto
        {
            UsuarioId = usuario.UsuarioId,
            NombreUsuario = usuario.NombreUsuario,
            FechaRegistro = usuario.FechaRegistro
        };
    }

    public async Task<TokenDto?> Login(LoginDto loginDto)
    {
        var usuario = await _usuarioRepository.FirstOrDefault(u => u.NombreUsuario == loginDto.NombreUsuario);
        if (usuario == null) return null;

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, loginDto.Password);
        if (resultado == PasswordVerificationResult.Failed) return null;

        return _generadorToken.Generar(usuario);
    }
}
