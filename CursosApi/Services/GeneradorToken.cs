using System.Security.Claims;
using System.Text;
using CursosApi.DTOs;
using CursosApi.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CursosApi.Services;

public class GeneradorToken : IGeneradorToken
{
    private readonly IConfiguration _configuration;

    public GeneradorToken(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public TokenDto Generar(Usuario usuario)
    {
        var jwt = _configuration.GetSection("Jwt");
        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var expira = DateTime.UtcNow.AddMinutes(jwt.GetValue<int>("ExpiraMinutos"));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.UsuarioId.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreUsuario)
            }),
            Issuer = jwt["Issuer"],
            Audience = jwt["Audience"],
            Expires = expira,
            SigningCredentials = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256)
        };

        return new TokenDto
        {
            Token = new JsonWebTokenHandler().CreateToken(descriptor),
            Expira = expira
        };
    }
}
