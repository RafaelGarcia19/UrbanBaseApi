using FluentValidation;
using UrbanBase.Application.DTOS;

namespace UrbanBase.Application.Validators
{
    public class AgenteRequestDtoValidator : AbstractValidator<AgenteRequestDto>
    {
        public AgenteRequestDtoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre del agente es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email del agente es obligatorio.")
                .EmailAddress().WithMessage("El formato del email no es válido.")
                .MaximumLength(100).WithMessage("El email no puede superar los 100 caracteres.");
        }
    }
}
