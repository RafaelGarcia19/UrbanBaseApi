namespace UrbanBase.Application.DTOS
{
    /// <summary>Parámetros de paginación y filtro para el reporte de propiedades por tipo.</summary>
    public class PropiedadesPorTipoRequestDto
    {
        /// <summary>Filtro opcional por nombre de tipo (Casa, Apartamento, etc.).</summary>
        public string? TipoPropiedadFiltro { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Columna de ordenamiento: pro_titulo | pro_preciobase | pro_area</summary>
        public string SortBy { get; set; } = "pro_titulo";

        /// <summary>Dirección: ASC | DESC</summary>
        public string SortDir { get; set; } = "ASC";
    }
}
