namespace UrbanBase.Application.DTOS
{
    public class AgenteResponseDto
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
