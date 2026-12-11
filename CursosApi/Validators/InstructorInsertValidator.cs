using CursosApi.DTOs;
using FluentValidation;

namespace CursosApi.Validators;

public class InstructorInsertValidator : AbstractValidator<InstructorInsertDto>
{
    public InstructorInsertValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del instructor es obligatorio")
            .MaximumLength(150).WithMessage("El nombre no puede tener más de 150 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio")
            .EmailAddress().WithMessage("El email no tiene un formato válido")
            .MaximumLength(150).WithMessage("El email no puede tener más de 150 caracteres");

        RuleFor(x => x.Especialidad)
            .NotEmpty().WithMessage("La especialidad es obligatoria")
            .MaximumLength(100).WithMessage("La especialidad no puede tener más de 100 caracteres");
    }
}
