namespace UrbanBase.Core.Entities
{
    public class Usuario
    {
        public int Codigo { get; set; }           // usr_codigo
        public string Email { get; set; } = string.Empty;        // usr_email
        public string PasswordHash { get; set; } = string.Empty; // usr_passwordhash
        public int CodigoRol { get; set; }        // usr_codrol
        public string Rol { get; set; } = string.Empty;          // rol_nombre (Admin | User)
    }
}
