namespace CursosApi.DTOs;

public class InscripcionDto
{
    public int InscripcionId { get; set; }
    public int AlumnoId { get; set; }
    public int CursoId { get; set; }
    public DateTime FechaInscripcion { get; set; }
    public decimal? Calificacion { get; set; }
}
