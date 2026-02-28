using FluentValidation;
using UrbanBase.Application.DTOS;

namespace UrbanBase.Application.Validators
{
    public class PropiedadRequestDtoValidator : AbstractValidator<PropiedadRequestDto>
    {
        public PropiedadRequestDtoValidator()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("El título es obligatorio.")
                .MaximumLength(150).WithMessage("El título no puede superar los 150 caracteres.");

            RuleFor(x => x.CodigoTipo)
                .GreaterThan(0).WithMessage("El tipo de propiedad es obligatorio.");

            RuleFor(x => x.PrecioBase)
                .GreaterThan(0).WithMessage("El precio base debe ser mayor a cero.")
                .LessThanOrEqualTo(500000).WithMessage("El precio base no puede superar los $500,000.");

            RuleFor(x => x.Area)
                .InclusiveBetween(20, 10000).WithMessage("El área debe estar entre 20 m² y 10,000 m².");

            RuleFor(x => x.CodigoAgente)
                .GreaterThan(0).WithMessage("El agente es obligatorio.");
        }
    }
}
