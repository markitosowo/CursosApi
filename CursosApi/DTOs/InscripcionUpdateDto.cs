namespace CursosApi.DTOs;

public class InscripcionUpdateDto
{
    public int AlumnoId { get; set; }
    public int CursoId { get; set; }
    public decimal? Calificacion { get; set; }
}
