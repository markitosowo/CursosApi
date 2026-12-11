namespace CursosApi.DTOs;

public class CursoDto
{
    public int CursoId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int DuracionHoras { get; set; }
    public int CategoriaId { get; set; }
    public int InstructorId { get; set; }
}
