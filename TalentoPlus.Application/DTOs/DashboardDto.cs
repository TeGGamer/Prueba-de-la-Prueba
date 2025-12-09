using System.Collections.Generic;

namespace TalentoPlus.Application.DTOs
{
    public class DashboardDto
    {
        public int TotalEmpleados { get; set; }
        public decimal PorcentajeVacaciones { get; set; }
        public List<EmpleadosPorDepartamentoDto> EmpleadosPorDepartamento { get; set; } = new();
        public DistribucionEstadosDto DistribucionEstados { get; set; } = new();
    }

    public class EmpleadosPorDepartamentoDto
    {
        public string Departamento { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    public class DistribucionEstadosDto
    {
        public int Activos { get; set; }
        public int Inactivos { get; set; }
        public int Vacaciones { get; set; }
    }
}
