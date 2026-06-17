using FluentValidation;
using AvisosAPI.DTOs;

namespace AvisosAPI.Validators;

public class LoginAlumnoValidator : AbstractValidator<LoginAlumnoRequestDTO>
{
    public LoginAlumnoValidator()
    {
        RuleFor(x => x.Clave)
            .NotEmpty().WithMessage("La clave es requerida.")
            .MaximumLength(20).WithMessage("La clave no puede exceder 20 caracteres.");

        RuleFor(x => x.Contraseña)
            .NotEmpty().WithMessage("La contraseña es requerida.");
    }
}

public class LoginMaestroValidator : AbstractValidator<LoginMaestroRequestDTO>
{
    public LoginMaestroValidator()
    {
        RuleFor(x => x.Clave)
            .NotEmpty().WithMessage("La clave es requerida.")
            .MaximumLength(20).WithMessage("La clave no puede exceder 20 caracteres.");

        RuleFor(x => x.Contraseña)
            .NotEmpty().WithMessage("La contraseña es requerida.");

        RuleFor(x => x.IdEscuela)
            .GreaterThan(0).WithMessage("El identificador de la escuela es requerido.");
    }
}
