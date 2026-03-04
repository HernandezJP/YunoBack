using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;
using Yuno.Repository.Abstractions;
using Yuno.Utilities.Infraestructure;
using Yuno.Model;

namespace Yuno.Repository.Catalogos
{
    public class RolRepository : IRolRepository
    {
        private readonly DbConnectionFactory _factory;

        public RolRepository(DbConnectionFactory factory)
        {
            _factory = factory;
        }

        public async Task<IEnumerable<Rol>> ObtenerTodosAsync()
        {
            const string sql = """
                SELECT ROL_Rol AS RolRol,
                       ROL_Nombre AS RolNombre
                FROM YUN_ROL
            """;

            using var db = _factory.CreateConnection();
            return await db.QueryAsync<Rol>(sql);
        }

        public async Task<Rol?> ObtenerPorIdAsync(int id)
        {
            const string sql = """
                SELECT ROL_Rol AS RolRol,
                       ROL_Nombre AS RolNombre
                FROM YUN_ROL
                WHERE ROL_Rol = @Id
            """;

            using var db = _factory.CreateConnection();
            return await db.QueryFirstOrDefaultAsync<Rol>(sql, new { Id = id });
        }

        public async Task<int> CrearAsync(Rol rol)
        {
            const string sql = """
                INSERT INTO YUN_ROL (ROL_Nombre)
                VALUES (@RolNombre);
                SELECT SCOPE_IDENTITY();
            """;

            using var db = _factory.CreateConnection();
            return await db.ExecuteScalarAsync<int>(sql, rol);
        }

        public async Task<bool> ActualizarAsync(Rol rol)
        {
            const string sql = """
                UPDATE YUN_ROL
                SET ROL_Nombre = @RolNombre
                WHERE ROL_Rol = @RolRol
            """;

            using var db = _factory.CreateConnection();
            return await db.ExecuteAsync(sql, rol) > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            const string sql = """
                DELETE FROM YUN_ROL
                WHERE ROL_Rol = @Id
            """;

            using var db = _factory.CreateConnection();
            return await db.ExecuteAsync(sql, new { Id = id }) > 0;
        }
    }
}
