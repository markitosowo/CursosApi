using CursosApi.DTOs;
using FluentValidation;

namespace CursosApi.Validators;

public class AlumnoUpdateValidator : AbstractValidator<AlumnoUpdateDto>
{
    public AlumnoUpdateValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del alumno es obligatorio")
            .MaximumLength(150).WithMessage("El nombre no puede tener más de 150 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio")
            .EmailAddress().WithMessage("El email no tiene un formato válido")
            .MaximumLength(150).WithMessage("El email no puede tener más de 150 caracteres");

        RuleFor(x => x.Telefono)
            .MaximumLength(20).WithMessage("El teléfono no puede tener más de 20 caracteres");

        RuleFor(x => x.Edad)
            .InclusiveBetween(12, 99).WithMessage("La edad debe estar entre 12 y 99 años");
    }
}
