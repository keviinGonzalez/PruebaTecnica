using Microsoft.Data.SqlClient;
using System.Data;

namespace PruebaTecnica.Repositories
{
    public class SqlExecutor : ISqlExecutor
    {
        private readonly string _connectionString;
        public SqlExecutor(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión.");
        }

        public async Task<int> ExecuteNonQueryAsync(string storedProcedure, IEnumerable<SqlParameter>? parameters = null)
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, storedProcedure, parameters);

            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }

        public async Task<List<T>> ExecuteReaderAsync<T>(string storedProcedure, Func<SqlDataReader, T> map, IEnumerable<SqlParameter>? parameters = null)
        {
            var list = new List<T>();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, storedProcedure, parameters);

            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(map(reader));
            }

            return list;
        }

        public async Task<T?> ExecuteScalarAsync<T>(string storedProcedure, IEnumerable<SqlParameter>? parameters = null)
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, storedProcedure, parameters);

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            if (result is null || result == DBNull.Value)
                return default;

            return (T)Convert.ChangeType(result, typeof(T));
        }

        private static SqlCommand CreateCommand(
       SqlConnection connection,
       string storedProcedure,
       IEnumerable<SqlParameter>? parameters)
        {
            var command = new SqlCommand(storedProcedure, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters is not null)
            {
                foreach (var param in parameters)
                {
                    param.Value ??= DBNull.Value;
                    command.Parameters.Add(param);
                }
            }

            return command;
        }
    }
}
