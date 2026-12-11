using CursosApi.DTOs;
using CursosApi.Models;

namespace CursosApi.Services;

public interface IGeneradorToken
{
    TokenDto Generar(Usuario usuario);
}
