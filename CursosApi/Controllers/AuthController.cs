using CursosApi.DTOs;
using CursosApi.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CursosApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<RegistroDto> _registroValidator;
    private readonly IValidator<LoginDto> _loginValidator;

    public AuthController(IAuthService authService, IValidator<RegistroDto> registroValidator, IValidator<LoginDto> loginValidator)
    {
        _authService = authService;
        _registroValidator = registroValidator;
        _loginValidator = loginValidator;
    }

    [HttpPost("registro")]
    public async Task<ActionResult<UsuarioDto>> Registro(RegistroDto registroDto)
    {
        var validacion = await _registroValidator.ValidateAsync(registroDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        if (!await _authService.ValidateRegistro(registroDto))
            return BadRequest(new { errores = _authService.Errors });

        var usuario = await _authService.Registrar(registroDto);
        return StatusCode(StatusCodes.Status201Created, usuario);
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto loginDto)
    {
        var validacion = await _loginValidator.ValidateAsync(loginDto);
        if (!validacion.IsValid)
            return BadRequest(new { errores = validacion.Errors.Select(e => e.ErrorMessage) });

        var token = await _authService.Login(loginDto);
        if (token == null)
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos" });

        return Ok(token);
    }
}
