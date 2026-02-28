using UrbanBase.Core.Entities;

namespace UrbanBase.Core.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObtenerPorEmailAsync(string email);

        Task<int> RegistrarAsync(string email, string passwordHash, int codigoRol);
    }
}
