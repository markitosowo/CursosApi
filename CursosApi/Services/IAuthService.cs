using CursosApi.DTOs;

namespace CursosApi.Services;

public interface IAuthService
{
    List<string> Errors { get; }
    Task<bool> ValidateRegistro(RegistroDto registroDto);
    Task<UsuarioDto> Registrar(RegistroDto registroDto);
    Task<TokenDto?> Login(LoginDto loginDto);
}
