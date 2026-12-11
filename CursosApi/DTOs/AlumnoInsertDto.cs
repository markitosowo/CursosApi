namespace CursosApi.DTOs;

public class AlumnoInsertDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public int Edad { get; set; }
}
