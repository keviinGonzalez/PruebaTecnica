using Microsoft.Data.SqlClient;

namespace PruebaTecnica.Repositories
{
    public interface ISqlExecutor
    {
        Task<int> ExecuteNonQueryAsync(string storedProcedure, IEnumerable<SqlParameter>? parameters = null);
        
        Task<T?> ExecuteScalarAsync<T>(string storedProcedure, IEnumerable<SqlParameter>? parameters = null);

        // Para SELECT que devuelve una lista de objetos
        Task<List<T>> ExecuteReaderAsync<T>(
            string storedProcedure,
            Func<SqlDataReader, T> map,
            IEnumerable<SqlParameter>? parameters = null);
    }
}
