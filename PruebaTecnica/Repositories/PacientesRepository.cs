using Microsoft.Data.SqlClient;
using PruebaTecnica.Entities;
using System.Data;

namespace PruebaTecnica.Repositories
{
    public class PacientesRepository : IPacientesRepository
    {
        private readonly ISqlExecutor _sql;

        public PacientesRepository(ISqlExecutor sql)
        {
            _sql = sql;
        }

        public async Task<int> CreateAsync(Paciente paciente)
        {
            var parametros = new SqlParameter[]
            {
                new("@TIPODOC", SqlDbType.Int) { Value = paciente.TipoDoc },
                new("@NUMERODOC", SqlDbType.VarChar, 20) { Value = paciente.NumeroDoc },
                new("@NOMBRE", SqlDbType.VarChar, 100) { Value = paciente.Nombre },
                new("@FECHANAC", SqlDbType.DateTime) { Value = paciente.FechaNac },
                new("@CORREO", SqlDbType.VarChar, 100) { Value = paciente.Correo },
                new("@GENERO", SqlDbType.Int) { Value = paciente.Genero },
                new("@DIRECCION", SqlDbType.VarChar, 100) { Value = paciente.Direccion },
                new("@CELULAR", SqlDbType.VarChar, 15) { Value = paciente.Celular },
                new("@ACTIVO", SqlDbType.Bit) { Value = paciente.Activo }
            };

            return await _sql.ExecuteScalarAsync<int>("dbo.guardar_pacientes", parametros);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var parametros = new SqlParameter[]
            {
                new("@ID", SqlDbType.Int) { Value = id }
            };

            int filasAfectadas = await _sql.ExecuteScalarAsync<int>("dbo.eliminar_pacientes", parametros);
            return filasAfectadas > 0;
        }

        public async Task<List<Paciente>> GetAllAsync()
        {
            return await _sql.ExecuteReaderAsync("dbo.obtener_pacientes", MapearPaciente);
        }

        public async Task<Paciente?> GetByIdAsync(int id)
        {
            var parametros = new SqlParameter[]
            {
                new("@ID", SqlDbType.Int) { Value = id }
            };

            var resultado = await _sql.ExecuteReaderAsync(
                "dbo.obtener_paciente_por_id",
                MapearPaciente,
                parametros);

            return resultado.FirstOrDefault();
        }

        public async Task<bool> UpdateAsync(Paciente paciente)
        {
            var parametros = new SqlParameter[]
           {
                new("@ID", SqlDbType.Int) { Value = paciente.Id },
                new("@TIPODOC", SqlDbType.Int) { Value = paciente.TipoDoc },
                new("@NUMERODOC", SqlDbType.VarChar, 20) { Value = paciente.NumeroDoc },
                new("@NOMBRE", SqlDbType.VarChar, 100) { Value = paciente.Nombre },
                new("@FECHANAC", SqlDbType.DateTime) { Value = paciente.FechaNac },
                new("@CORREO", SqlDbType.VarChar, 100) { Value = paciente.Correo },
                new("@GENERO", SqlDbType.Int) { Value = paciente.Genero },
                new("@DIRECCION", SqlDbType.VarChar, 100) { Value = paciente.Direccion },
                new("@CELULAR", SqlDbType.VarChar, 15) { Value = paciente.Celular },
                new("@ACTIVO", SqlDbType.Bit) { Value = paciente.Activo }
           };

            int filasAfectadas = await _sql.ExecuteScalarAsync<int>("dbo.actualizar_pacientes", parametros);
            return filasAfectadas > 0;
        }

        private static Paciente MapearPaciente(SqlDataReader reader)
        {
            return new Paciente
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                TipoDoc = reader.GetInt32(reader.GetOrdinal("tipo_doc")),
                NumeroDoc = reader.GetString(reader.GetOrdinal("numero_doc")),
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                FechaNac = reader.GetDateTime(reader.GetOrdinal("fecha_nac")),
                Correo = reader.IsDBNull(reader.GetOrdinal("correo")) ? null : reader.GetString(reader.GetOrdinal("correo")),
                Genero = reader.GetInt32(reader.GetOrdinal("genero")),
                Direccion = reader.IsDBNull(reader.GetOrdinal("direccion")) ? null : reader.GetString(reader.GetOrdinal("direccion")),
                Celular = reader.IsDBNull(reader.GetOrdinal("celular")) ? null : reader.GetString(reader.GetOrdinal("celular")),
                Activo = reader.GetBoolean(reader.GetOrdinal("activo"))
            };
        }
    }
}
