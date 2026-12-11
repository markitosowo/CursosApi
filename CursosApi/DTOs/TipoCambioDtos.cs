namespace CursosApi.DTOs;

public class FrankfurterRespuestaDto
{
    public decimal Amount { get; set; }
    public string Base { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public Dictionary<string, decimal> Rates { get; set; } = new();
}

public class TipoCambioDto
{
    public string MonedaOrigen { get; set; } = string.Empty;
    public string MonedaDestino { get; set; } = string.Empty;
    public decimal Tasa { get; set; }
    public string Fecha { get; set; } = string.Empty;
}

public class PrecioConvertidoDto
{
    public int CursoId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public decimal PrecioMxn { get; set; }
    public string Moneda { get; set; } = string.Empty;
    public decimal TipoCambio { get; set; }
    public decimal PrecioConvertido { get; set; }
    public string FechaTipoCambio { get; set; } = string.Empty;
}
