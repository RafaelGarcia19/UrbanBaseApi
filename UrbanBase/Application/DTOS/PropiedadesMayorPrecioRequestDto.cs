namespace UrbanBase.Application.DTOS
{
    /// <summary>Parámetros de paginación para el reporte de propiedades por mayor precio.</summary>
    public class PropiedadesMayorPrecioRequestDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>Columna de ordenamiento: pro_preciobase | pro_titulo | pro_area</summary>
        public string SortBy { get; set; } = "pro_preciobase";

        /// <summary>Dirección: ASC | DESC</summary>
        public string SortDir { get; set; } = "DESC";
    }
}
