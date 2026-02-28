namespace UrbanBase.Application.DTOS
{
    public class PropiedadResponseDto
    {
        public int Codigo { get; set; }
        public string Titulo { get; set; }
        public string TipoNombre { get; set; } // Nombre desde la tabla bus.tip_tipos
        public decimal PrecioBase { get; set; }
        public decimal Area { get; set; }
        public int CodigoAgente { get; set; }
    }
}
