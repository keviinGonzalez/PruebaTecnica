using PruebaTecnica.Entities;

namespace PruebaTecnica.Repositories
{
    public interface IPacientesRepository
    {
        Task<List<Paciente>> GetAllAsync();
        Task<Paciente?> GetByIdAsync(int id);
        Task<int> CreateAsync(Paciente paciente);
        Task<bool> UpdateAsync(Paciente paciente);
        Task<bool> DeleteAsync(int id);
    }
}
