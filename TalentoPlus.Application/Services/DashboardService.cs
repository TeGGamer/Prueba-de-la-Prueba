using System.Linq;
using System.Threading.Tasks;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IEmpleadoRepository _empleadoRepository;
        private readonly IDepartamentoRepository _departamentoRepository;

        public DashboardService(
            IEmpleadoRepository empleadoRepository,
            IDepartamentoRepository departamentoRepository)
        {
            _empleadoRepository = empleadoRepository;
            _departamentoRepository = departamentoRepository;
        }

        public async Task<DashboardDto> GetResumenAsync()
        {
            var empleados = await _empleadoRepository.GetAllAsync();
            var empleadosList = empleados.ToList();

            var totalEmpleados = empleadosList.Count;

            // Distribución de estados
            var activos = empleadosList.Count(e => e.Estado == "Activo");
            var inactivos = empleadosList.Count(e => e.Estado == "Inactivo");
            var vacaciones = empleadosList.Count(e => e.Estado == "Vacaciones");

            // Porcentaje de vacaciones
            var porcentajeVacaciones = totalEmpleados > 0 
                ? (decimal)vacaciones / totalEmpleados * 100 
                : 0;

            // Empleados por departamento
            var departamentos = await _departamentoRepository.GetAllAsync();
            var empleadosPorDepartamento = departamentos.Select(d => new EmpleadosPorDepartamentoDto
            {
                Departamento = d.Nombre,
                Cantidad = empleadosList.Count(e => e.DepartamentoId == d.Id)
            }).ToList();

            return new DashboardDto
            {
                TotalEmpleados = totalEmpleados,
                PorcentajeVacaciones = Math.Round(porcentajeVacaciones, 2),
                EmpleadosPorDepartamento = empleadosPorDepartamento,
                DistribucionEstados = new DistribucionEstadosDto
                {
                    Activos = activos,
                    Inactivos = inactivos,
                    Vacaciones = vacaciones
                }
            };
        }
    }
}
