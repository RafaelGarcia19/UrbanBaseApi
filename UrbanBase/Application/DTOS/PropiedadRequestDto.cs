namespace UrbanBase.Application.DTOS
{
    public class PropiedadRequestDto
    {
        public string Titulo { get; set; }
        public int CodigoTipo { get; set; }
        public decimal PrecioBase { get; set; }
        public decimal Area { get; set; }
        public int CodigoAgente { get; set; }
    }
}