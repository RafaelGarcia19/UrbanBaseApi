using FluentValidation;
using UrbanBase.Application.DTOS;

namespace UrbanBase.Application.Validators
{
    public class PropiedadesPorTipoRequestDtoValidator : AbstractValidator<PropiedadesPorTipoRequestDto>
    {
        private static readonly string[] SortByPermitidos = ["pro_titulo", "pro_preciobase", "pro_area"];
        private static readonly string[] SortDirPermitidos = ["ASC", "DESC"];

        public PropiedadesPorTipoRequestDtoValidator()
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

            RuleFor(x => x.TipoPropiedadFiltro)
                .MaximumLength(50).WithMessage("El filtro de tipo no puede superar los 50 caracteres.")
                .When(x => x.TipoPropiedadFiltro != null);
        }
    }
}
