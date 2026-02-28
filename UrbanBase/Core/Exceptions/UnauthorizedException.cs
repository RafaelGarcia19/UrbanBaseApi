namespace UrbanBase.Core.Exceptions
{
    public class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message = "Credenciales inválidas.") : base(message) { }
    }
}
