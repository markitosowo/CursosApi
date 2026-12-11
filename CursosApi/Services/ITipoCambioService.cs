using CursosApi.DTOs;

namespace CursosApi.Services;

public interface ITipoCambioService
{
    Task<TipoCambioDto?> ObtenerTipoCambio(string monedaDestino);
}
