using CursosApi.DTOs;
using FluentValidation;

namespace CursosApi.Validators;

public class CategoriaUpdateValidator : AbstractValidator<CategoriaUpdateDto>
{
    public CategoriaUpdateValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la categoría es obligatorio")
            .MaximumLength(100).WithMessage("El nombre no puede tener más de 100 caracteres");

        RuleFor(x => x.Descripcion)
            .MaximumLength(500).WithMessage("La descripción no puede tener más de 500 caracteres");
    }
}
