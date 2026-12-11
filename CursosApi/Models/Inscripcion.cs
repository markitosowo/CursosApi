using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CursosApi.Models;

[Table("Inscripciones")]
public class Inscripcion
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int InscripcionId { get; set; }

    public int AlumnoId { get; set; }

    [ForeignKey(nameof(AlumnoId))]
    public virtual Alumno? Alumno { get; set; }

    public int CursoId { get; set; }

    [ForeignKey(nameof(CursoId))]
    public virtual Curso? Curso { get; set; }

    [Column(TypeName = "datetime2")]
    public DateTime FechaInscripcion { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal? Calificacion { get; set; }
}
