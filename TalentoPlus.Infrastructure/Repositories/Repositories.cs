using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces;
using TalentoPlus.Infrastructure.Persistence;

namespace TalentoPlus.Infrastructure.Repositories
{
    public class DepartamentoRepository : IDepartamentoRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartamentoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Departamento>> GetAllAsync()
        {
            return await _context.Departamentos.ToListAsync();
        }

        public async Task<Departamento?> GetByNombreAsync(string nombre)
        {
            return await _context.Departamentos
                .FirstOrDefaultAsync(d => d.Nombre == nombre);
        }

        public async Task AddAsync(Departamento departamento)
        {
            await _context.Departamentos.AddAsync(departamento);
        }

        public async Task<Departamento?> GetByIdAsync(int id)
        {
            return await _context.Departamentos.FindAsync(id);
        }

        public void Update(Departamento departamento)
        {
            _context.Departamentos.Update(departamento);
        }

        public void Delete(Departamento departamento)
        {
            _context.Departamentos.Remove(departamento);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly ApplicationDbContext _context;

        public EmpleadoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Empleado>> GetAllAsync()
        {
            return await _context.Empleados.ToListAsync();
        }

        public async Task<Empleado?> GetByDocumentoAsync(string documento)
        {
            return await _context.Empleados
                .FirstOrDefaultAsync(e => e.Documento == documento);
        }

        public async Task<Empleado?> GetByEmailAsync(string email)
        {
            return await _context.Empleados
                .FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task AddAsync(Empleado empleado)
        {
            await _context.Empleados.AddAsync(empleado);
        }

        public Task UpdateAsync(Empleado empleado)
        {
            _context.Empleados.Update(empleado);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
