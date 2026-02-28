using FluentValidation;
using UrbanBase.Application.DTOS;

namespace UrbanBase.Application.Validators
{
    public class PropiedadesMayorPrecioRequestDtoValidator : AbstractValidator<PropiedadesMayorPrecioRequestDto>
    {
        private static readonly string[] SortByPermitidos = ["pro_preciobase", "pro_titulo", "pro_area"];
        private static readonly string[] SortDirPermitidos = ["ASC", "DESC"];

        public PropiedadesMayorPrecioRequestDtoValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");

            RuleFor(x => x.SortBy)
                .Must(v => SortByPermitidos.Contains(v))
                .WithMessage($"SortBy debe ser uno de: {string.Join(", ", SortByPermitidos)}.");

            RuleFor(x => x.SortDir)
                .Must(v => SortDirPermitidos.Contains(v.ToUpper()))
                .WithMessage("SortDir debe ser ASC o DESC.");
        }
    }
}
