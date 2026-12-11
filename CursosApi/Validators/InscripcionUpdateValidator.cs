using CursosApi.DTOs;
using CursosApi.Models;
using CursosApi.Repository;
using FluentValidation;

namespace CursosApi.Validators;

public class InscripcionUpdateValidator : AbstractValidator<InscripcionUpdateDto>
{
    public InscripcionUpdateValidator(IRepository<Alumno> alumnoRepository, IRepository<Curso> cursoRepository)
    {
        RuleFor(x => x.AlumnoId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El id del alumno es obligatorio")
            .MustAsync(async (id, _) => await alumnoRepository.Exists(a => a.AlumnoId == id))
            .WithMessage("El alumno indicado no existe");

        RuleFor(x => x.CursoId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El id del curso es obligatorio")
            .MustAsync(async (id, _) => await cursoRepository.Exists(c => c.CursoId == id))
            .WithMessage("El curso indicado no existe");

        RuleFor(x => x.Calificacion)
            .InclusiveBetween(0m, 100m).WithMessage("La calificación debe estar entre 0 y 100")
            .When(x => x.Calificacion.HasValue);
    }
}
