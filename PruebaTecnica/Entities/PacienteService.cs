using Microsoft.Data.SqlClient;
using PruebaTecnica.Dtos;
using PruebaTecnica.Mappers;
using PruebaTecnica.Repositories;

namespace PruebaTecnica.Entities
{
    public interface IPacienteService
    {
        Task<List<Paciente>> GetAllAsync();
        Task<Paciente?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreatePacienteDto paciente);
        Task<bool> UpdateAsync(int Id,UpdatePacienteDto paciente);
        Task<bool> DeleteAsync(int id);
    }

    public class PacienteService : IPacienteService
    {
        private readonly IPacientesRepository _repository;

        public PacienteService(IPacientesRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateAsync(CreatePacienteDto paciente)
        {
            var entity = paciente.ToEntity();
            ValidarDatosPaciente(entity);
            entity.Activo = true; // Por defecto todo paciente nuevo entra activo

            try
            {
                return await _repository.CreateAsync(entity);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new InvalidOperationException(
                    "Ya existe un paciente registrado con el mismo tipo y número de documento.", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del paciente debe ser mayor a cero.");

            return await _repository.DeleteAsync(id);
        }

        public async Task<List<Paciente>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Paciente?> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del paciente debe ser mayor a cero.");

            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePacienteDto paciente)
        {
            var entity = paciente.ToEntity(id);
            if (entity.Id <= 0)
                throw new ArgumentException("El ID del paciente es obligatorio para actualizar.");

            ValidarDatosPaciente(entity);

            try
            {
                return await _repository.UpdateAsync(entity);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new InvalidOperationException(
                    "Ya existe otro paciente registrado con ese tipo y número de documento.", ex);
            }
        }

        private static void ValidarDatosPaciente(Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.NumeroDoc))
                throw new ArgumentException("El número de documento es obligatorio.");

            if (string.IsNullOrWhiteSpace(paciente.Nombre))
                throw new ArgumentException("El nombre del paciente es obligatorio.");

            if (paciente.FechaNac > DateTime.Today)
                throw new ArgumentException("La fecha de nacimiento no puede ser futura.");

            // Normalizar espacios antes de enviar a base de datos
            paciente.NumeroDoc = paciente.NumeroDoc.Trim();
            paciente.Nombre = paciente.Nombre.Trim();
            paciente.Correo = paciente.Correo?.Trim();
        }
    }
}
