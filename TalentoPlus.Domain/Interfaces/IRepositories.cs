using System.Threading.Tasks;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces
{
    public interface IDepartamentoRepository
    {
        Task<IEnumerable<Departamento>> GetAllAsync();
        Task<Departamento?> GetByNombreAsync(string nombre);
        Task<Departamento?> GetByIdAsync(int id);
        Task AddAsync(Departamento departamento);
        void Update(Departamento departamento);
        void Delete(Departamento departamento);
        Task SaveChangesAsync();
    }

    public interface IEmpleadoRepository
    {
        Task<IEnumerable<Empleado>> GetAllAsync();
        Task<Empleado?> GetByDocumentoAsync(string documento);
        Task<Empleado?> GetByEmailAsync(string email);
        Task AddAsync(Empleado empleado);
        Task UpdateAsync(Empleado empleado);
        Task SaveChangesAsync();
    }
}
