namespace UrbanBase.Core.Entities
{
    public class Propiedad
    {
        public int Codigo { get; set; }           // pro_codigo
        public string Titulo { get; set; }        // pro_titulo
        public int CodigoTipo { get; set; }       // pro_codtip
        public decimal PrecioBase { get; set; }    // pro_preciobase
        public decimal Area { get; set; }          // pro_area
        public int CodigoAgente { get; set; }     // pro_codagt
        public DateTime FechaCreacion { get; set; } // pro_fechacreacion
    }
}
