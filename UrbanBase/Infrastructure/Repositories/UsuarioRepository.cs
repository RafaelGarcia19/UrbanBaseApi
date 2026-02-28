using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using UrbanBase.Core.Entities;
using UrbanBase.Core.Interfaces;
using UrbanBase.Infrastructure.Persistence;

namespace UrbanBase.Infrastructure.Repositories
{
    public class UsuarioRepository : BaseRepository, IUsuarioRepository
    {
        public UsuarioRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<Usuario?> ObtenerPorEmailAsync(string email)
        {
            using var connection = await GetConnectionAsync();
            using var command = CreateStoredProcedureCommand("sec.sp_usr_obtener_por_email", connection);
            command.Parameters.AddWithValue("@Email", email);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Usuario
                {
                    Codigo = (int)reader["usr_codigo"],
                    Email = reader["usr_email"].ToString()!,
                    PasswordHash = reader["usr_passwordhash"].ToString()!,
                    CodigoRol = (int)reader["usr_codrol"],
                    Rol = reader["rol_nombre"].ToString()!
                };
            }
            return null;
        }
        
        public async Task<int> RegistrarAsync(string email, string passwordHash, int codigoRol)
        {
            using var connection = await GetConnectionAsync();
            using var command    = CreateStoredProcedureCommand("sec.sp_usr_registrar", connection);
            command.Parameters.AddWithValue("@Email",        email);
            command.Parameters.AddWithValue("@PasswordHash", passwordHash);
            command.Parameters.AddWithValue("@CodigoRol",    codigoRol);

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }
    }
}
