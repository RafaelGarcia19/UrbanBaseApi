namespace UrbanBase.Core.Entities
{
    public class Agente
    {
        public int Codigo { get; set; }              // agt_codigo
        public string Nombre { get; set; } = string.Empty; // agt_nombre
        public string Email { get; set; } = string.Empty;  // agt_email
        public bool Activo { get; set; }             // agt_activo
        public DateTime FechaCreacion { get; set; }  // agt_fechacreacion
    }
}
