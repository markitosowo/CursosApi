using System.Text.Json;
using CursosApi.DTOs;

namespace CursosApi.Services;

public class TipoCambioService : ITipoCambioService
{
    private const string MonedaBase = "MXN";
    private static readonly JsonSerializerOptions OpcionesJson = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _httpClient;

    public TipoCambioService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<TipoCambioDto?> ObtenerTipoCambio(string monedaDestino)
    {
        var moneda = monedaDestino.ToUpperInvariant();

        try
        {
            var respuesta = await _httpClient.GetAsync($"latest?base={MonedaBase}&symbols={Uri.EscapeDataString(moneda)}");
            if (!respuesta.IsSuccessStatusCode) return null;

            var json = await respuesta.Content.ReadAsStringAsync();
            var datos = JsonSerializer.Deserialize<FrankfurterRespuestaDto>(json, OpcionesJson);

            if (datos == null || !datos.Rates.TryGetValue(moneda, out var tasa)) return null;

            return new TipoCambioDto
            {
                MonedaOrigen = datos.Base,
                MonedaDestino = moneda,
                Tasa = tasa,
                Fecha = datos.Date
            };
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}
