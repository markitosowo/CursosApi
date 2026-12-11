using CursosApi.DTOs;
using CursosApi.Models;
using CursosApi.Repository;
using FluentValidation;

namespace CursosApi.Validators;

public class CursoUpdateValidator : AbstractValidator<CursoUpdateDto>
{
    public CursoUpdateValidator(IRepository<Categoria> categoriaRepository, IRepository<Instructor> instructorRepository)
    {
        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("El título del curso es obligatorio")
            .MaximumLength(200).WithMessage("El título no puede tener más de 200 caracteres");

        RuleFor(x => x.Descripcion)
            .MaximumLength(1000).WithMessage("La descripción no puede tener más de 1000 caracteres");

        RuleFor(x => x.Precio)
            .InclusiveBetween(0m, 100000m).WithMessage("El precio debe estar entre 0 y 100,000");

        RuleFor(x => x.DuracionHoras)
            .InclusiveBetween(1, 500).WithMessage("La duración debe estar entre 1 y 500 horas");

        RuleFor(x => x.CategoriaId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El id de la categoría es obligatorio")
            .MustAsync(async (id, _) => await categoriaRepository.Exists(c => c.CategoriaId == id))
            .WithMessage("La categoría indicada no existe");

        RuleFor(x => x.InstructorId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0).WithMessage("El id del instructor es obligatorio")
            .MustAsync(async (id, _) => await instructorRepository.Exists(i => i.InstructorId == id))
            .WithMessage("El instructor indicado no existe");
    }
}
